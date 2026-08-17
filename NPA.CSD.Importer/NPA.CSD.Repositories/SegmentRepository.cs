using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class SegmentRepository : BaseRepository,ISegmentRepository
    {
        List<KeyValuePair<string, Guid>> existingSegments = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSegments;
        private IImportConfiguration _config;

        public SegmentRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Segment Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                stats = new RepoStatistics(ImportType.segment.ToString());

                existingSegments = GetExistingSegments();
                groupedSegments = existingSegments.ToLookup(c => c.Key, c => c.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                Trace.WriteLine($"{ex.Message} \n{ex.StackTrace}");
                throw ex;
            }
        }

        public async System.Threading.Tasks.Task ImportSegments()
        {
            try
            {
                Trace.WriteLine("Fetching segments from CSD Database");
                var csdSegments = csdDatabase.uspGetCommoditySegment().ToList();

                stats.totalRecords = csdSegments.Count;
                Trace.WriteLine($"{stats.totalRecords} segments retrieved");

                Trace.WriteLine($"Mapping to local Segment objects");
                List<Objects.CommoditySegment> commoditySegments = MapStoredProcResultToCommoditySegment(csdSegments);

                int total = commoditySegments.Count;


                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_segment> crmSegments = commoditySegments.Select((s, index) => SetCommoditySegment(s, index, total)).ToList();

                crmSegments = crmSegments.Where(s => s != null).ToList();

                stats.mappingSuccessCount = crmSegments.Count;
                Trace.WriteLine($"{stats.mappingSuccessCount} segments mapped successfully");

                stats.excludedByDate = 0;

                crmSegments.ForEach(segment =>
                {
                    var existingSegmentsById = CheckIfCommoditySegmentExist(segment.nvi_name);

                    if (existingSegments.Count > 0)
                    {
                        UpdateExisting(segment, existingSegmentsById);
                    }
                    else
                    {
                        CreateNew(segment);
                    }
                });

                stats.totalInserts = createRequests.Count;
                stats.totalUpdates = updateRequests.Count;

                Trace.WriteLine($"{stats.totalUpdates} updates");
                Trace.WriteLine($"{stats.totalInserts} creations");
                
                Trace.WriteLine($"Running insert batches");
                var insertRunner = new InsertBatchRunner(service,_config,stats);
                await insertRunner.QueueBatches(createRequests);
                await insertRunner.ProcessBatches();
                
                Trace.WriteLine($"Running update batches");
                var updateRunner = new UpdateBatchRunner(service,_config,stats);
                await updateRunner.QueueBatches(updateRequests);
                await updateRunner.ProcessBatches();
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                Trace.WriteLine($"{ex.Message} \n{ex.StackTrace}");
                throw ex;
            }
        }

        private List<CommoditySegment> MapStoredProcResultToCommoditySegment(List<uspGetCommoditySegment_Result> csdSegments)
        {
            var comSegs = new List<CommoditySegment>();

            foreach (var CSDCommoditySegment in csdSegments)
            {
                try
                {
                    var comSeg = new CommoditySegment()
                    {
                        Name = !string.IsNullOrEmpty(CSDCommoditySegment.Name) ? CSDCommoditySegment.Name : string.Empty,
                        Code = !string.IsNullOrEmpty(CSDCommoditySegment.Code) ? CSDCommoditySegment.Code : string.Empty,
                        CommoditySegmentID = CSDCommoditySegment.CommoditySegmentID,
                        IsActive = !string.IsNullOrEmpty(CSDCommoditySegment.IsActive) ? ((CSDCommoditySegment.IsActive.Equals(1) || CSDCommoditySegment.IsActive.ToLower().Equals("true")) ? true : false) : (bool?)null,
                        EffectiveDate = !string.IsNullOrEmpty(CSDCommoditySegment.EffectiveDate) ? Convert.ToDateTime(CSDCommoditySegment.EffectiveDate) : (DateTime?)null
                    };

                    comSegs.Add(comSeg);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return comSegs;
        }

        private List<KeyValuePair<string, Guid>> GetExistingSegments()
        {
            Trace.WriteLine("Fetching existing Commodity Segments");

            var segments = new EntityCollection();

            //            new nvi_segment().nvi_commoditysegmentid

            var familyQuery = new QueryExpression
            {
                EntityName = nvi_segment.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_commoditysegmentid", "nvi_segmentid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_commoditysegmentid", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_commoditysegmentid", ConditionOperator.NotEqual, string.Empty)
                    }
                }
            };

            int pageNumber = 1;
            RetrieveMultipleRequest multiRequest;
            RetrieveMultipleResponse multiResponse = new RetrieveMultipleResponse();

            do
            {
                familyQuery.PageInfo.Count = 5000;
                familyQuery.PageInfo.PagingCookie = (pageNumber == 1) ? null : multiResponse.EntityCollection.PagingCookie;
                familyQuery.PageInfo.PageNumber = pageNumber++;

                multiRequest = new RetrieveMultipleRequest();
                multiRequest.Query = familyQuery;
                multiResponse = (RetrieveMultipleResponse)service.Execute(multiRequest);

                segments.Entities.AddRange(multiResponse.EntityCollection.Entities);
                Trace.WriteLine($"{segments.Entities.Count} existing Commodity Segments found");
            }
            while (multiResponse.EntityCollection.MoreRecords);

            return segments.Entities.Select(e => new KeyValuePair<string, Guid>(e["nvi_commoditysegmentid"] as string, e.Id)).ToList();
        }

        public List<nvi_segment> CheckIfCommoditySegmentExist(string RowName)
        {
            if (string.IsNullOrEmpty(RowName))
            {
                return new List<nvi_segment>();
            }

            QueryExpression qry = new QueryExpression(nvi_segment.EntityLogicalName);
            ColumnSet columns = new ColumnSet(new string[] { "nvi_name", "nvi_code", "nvi_isactive", "nvi_effectivedate", "modifiedon" });
            qry.ColumnSet = columns;
            FilterExpression fe = new FilterExpression(LogicalOperator.And); //Creating object for where clause
            fe.AddCondition(new ConditionExpression("nvi_name", ConditionOperator.Equal, RowName)); //Where clause condition
            qry.Criteria.Filters.Add(fe); //Add where clause condition to table

            EntityCollection entityColl = service.RetrieveMultiple(qry);

            var segments = entityColl.Entities.Select(s => s.ToEntity<nvi_segment>()).ToList();

            return segments; //Return entity collection
        }

        public nvi_segment SetCommoditySegment(CommoditySegment csdData, int index, int total)
        {
            Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");

            try
            {
                nvi_segment commodityGroup = new nvi_segment();

                //Mapping csd data to the commidity
                commodityGroup.nvi_code = csdData.Code;
                commodityGroup.nvi_commoditysegmentid = csdData.CommoditySegmentID != null ? csdData.CommoditySegmentID.ToString() : null;
                commodityGroup.nvi_effectivedate = csdData.EffectiveDate;
                commodityGroup.nvi_isactive = csdData.IsActive;
                commodityGroup.nvi_name = csdData.Name;

                return commodityGroup;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"Unable to map segment - {e.Message} - {e.StackTrace}");
                return null;
            }
        }

        public void CreateNew(nvi_segment segment)
        {
            var createRequest = new CreateRequest
            {
                Target = segment
            };

            createRequests.Add(createRequest);
        }

        public void UpdateExisting(nvi_segment segment, List<nvi_segment> segments)
        {
            foreach (nvi_segment seg in segments)
            {
                var updateSeg = segment;
                updateSeg.Id = seg.Id;
                updateSeg.nvi_segmentId = seg.Id;

                var updateReq = new UpdateRequest
                {
                    Target = updateSeg
                };

                updateRequests.Add(updateReq);
            }
        }

        public void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage)
        {
            //Inserts errors into error table
            SqlCommand sqlCmd = new SqlCommand("uspSaveErrorDetail", sqlConn);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.Add("@tblname", SqlDbType.NVarChar).Value = tblName;
            sqlCmd.Parameters.Add("@SupplierNumber", SqlDbType.NVarChar).Value = supplierNumber;
            sqlCmd.Parameters.Add("@Identifier", SqlDbType.UniqueIdentifier).Value = identifier;
            sqlCmd.Parameters.Add("@TransactionType", SqlDbType.NVarChar).Value = transactionType;
            sqlCmd.Parameters.Add("@createdon", SqlDbType.DateTime).Value = DateTime.Now;
            sqlCmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = errorMessage;
            sqlCmd.ExecuteNonQuery();
        }
    }
}
