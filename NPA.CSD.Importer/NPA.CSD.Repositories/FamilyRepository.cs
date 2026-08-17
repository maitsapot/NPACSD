using System;
using System.Collections.Generic;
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
    public class FamilyRepository : BaseRepository, IFamilyRepository
    {
        List<KeyValuePair<string, Guid>> existingFamilies = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedFamilies;

        List<KeyValuePair<string, Guid>> existingSegments = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSegments;

        public FamilyRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Family Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.family.ToString();
                stats = new RepoStatistics(importType);

                existingFamilies = GetExistingFamilies();
                groupedFamilies = existingFamilies.ToLookup(c => c.Key, c => c.Value);

                existingSegments = GetExistingSegments();
                groupedSegments = existingSegments.ToLookup(c => c.Key, c => c.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        public async Task ImportFamilies()
        {
            try
            {
                Trace.WriteLine("Fetching commmodity classes from CSD Database");
                var csdFamilies = csdDatabase.uspGetCommodityFamily().ToList();
                stats.totalRecords = csdFamilies.Count;
                Trace.WriteLine($"{csdFamilies.Count} commmodity classes retrieved");

                Trace.WriteLine($"Mapping to local Commodity Class objects");
                List<Objects.CommodityFamily> csdCommodityFamilies = MapStoredProcResultsToCommodityFamilies(csdFamilies);

                int total = csdCommodityFamilies.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_family> crmFamilies = csdCommodityFamilies.Select((f, index) => SetCommodityFamily(f, index, total)).ToList();

                crmFamilies.Where(f => f != null).ToList();
                
                stats.mappingSuccessCount = crmFamilies.Count;
                stats.excludedByDate = 0;

                crmFamilies.ForEach(family =>
                {
                    var existingFamiliesById = CheckIfCommodityFamilyExists(family.nvi_commodityfamilyid);

                    if (existingFamiliesById.Count > 0)
                    {
                        UpdateExisting(family, existingFamiliesById);
                    }
                    else
                    {
                        CreateNew(family);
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
                throw ex;
            }
        }

        private void UpdateExisting(nvi_family family, List<nvi_family> existingFamiliesById)
        {
            foreach (var fam in existingFamiliesById)
            {
                var existingId = fam.Id;

                var updateFam = family;
                updateFam.Id = existingId;
                updateFam.nvi_familyId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateFam
                };

                updateRequests.Add(updateReq);
            }
        }

        private void CreateNew(nvi_family family)
        {
            var createReq = new CreateRequest()
            {
                Target = family
            };

            createRequests.Add(createReq);
        }

        private List<CommodityFamily> MapStoredProcResultsToCommodityFamilies(List<uspGetCommodityFamily_Result> csdFamilies)
        {
            var families = new List<Objects.CommodityFamily>();

            foreach (var Family in csdFamilies)
            {
                try
                {
                    var fam = new CommodityFamily()
                    {
                        Code = Family.Code,
                        EffectiveDate = string.IsNullOrEmpty(Family.EffectiveDate) ? null : (DateTime?)DateTime.Parse(Family.EffectiveDate),
                        FamilyId = Family.MDCommodityFamilyID.ToString(),
                        IsActive = string.IsNullOrEmpty(Family.IsActive) ? (bool?)null : (Family.IsActive.Equals("1") || Family.IsActive.ToLower().Equals("true")),
                        Name = Family.Name,
                        SegmentId = Family.SegmentID
                    };

                    families.Add(fam);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return families;
        }

        private List<KeyValuePair<string, Guid>> GetExistingSegments()
        {
            Trace.WriteLine("Fetching existing Commodity Segments");

            var segments = new EntityCollection();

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

        private List<KeyValuePair<string, Guid>> GetExistingFamilies()
        {
            Trace.WriteLine("Fetching existing Commodity Families");

            var families = new EntityCollection();



            var familyQuery = new QueryExpression
            {
                EntityName = nvi_family.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_commodityfamilyid", "nvi_familyid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_commodityfamilyid", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_commodityfamilyid", ConditionOperator.NotEqual, string.Empty)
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

                families.Entities.AddRange(multiResponse.EntityCollection.Entities);
                Trace.WriteLine($"{families.Entities.Count} existing families found");
            }
            while (multiResponse.EntityCollection.MoreRecords);

            return families.Entities.Select(e => new KeyValuePair<string, Guid>(e["nvi_commodityfamilyid"] as string, e.Id)).ToList();
        }

        public List<nvi_family> CheckIfCommodityFamilyExists(string FamilyCode)
        {
            var matchingFamilies = groupedFamilies[FamilyCode];

            var existingFamilies = matchingFamilies.Select(f => new nvi_family() { Id = f, nvi_familyId = f }).ToList();

            return existingFamilies;
        }

        public EntityReference GetSegmentReferenceById(int segmentID)
        {
            var matchingSegments = groupedSegments[segmentID.ToString()];

            var existingSegments = matchingSegments.Select(f => new nvi_segment() { Id = f, nvi_segmentId = f }).ToList();

            if (existingSegments.Count == 0)
            {
                return null;
            }

            var segmentRef = existingSegments.FirstOrDefault().ToEntityReference();

            return segmentRef;
        }

        public nvi_family SetCommodityFamily(CommodityFamily Family, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }

            try
            {
                nvi_family commodityfamily = new nvi_family();

                commodityfamily.nvi_code = Family.Code;
                commodityfamily.nvi_commodityfamilyid = Family.FamilyId;
                commodityfamily.nvi_effectivedate = Family.EffectiveDate;
                commodityfamily.nvi_Isactive = Family.IsActive;
                commodityfamily.nvi_segmentid = Family.SegmentId.ToString();
                commodityfamily.nvi_name = Family.Name;

                if (Family.SegmentId.HasValue)
                {
                    commodityfamily.nvi_mdsegmentId = GetSegmentReferenceById((int)Family.SegmentId);
                }

                return commodityfamily;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"Unable to map commodity family {Family.FamilyId} - {e.Message} - {e.StackTrace}");
                return null;
            }
        }

        public nvi_family SetCommodityFamily(CommodityFamily Family, nvi_family commodityfamily)
        {
            commodityfamily.nvi_code = Family.Code;
            commodityfamily.nvi_commodityfamilyid = Family.FamilyId;
            commodityfamily.nvi_effectivedate = Family.EffectiveDate;
            commodityfamily.nvi_Isactive = Family.IsActive;
            commodityfamily.nvi_segmentid = Family.SegmentId.ToString();

            return commodityfamily;
        }
    }
}
