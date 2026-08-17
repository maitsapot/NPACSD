using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Interfaces;
using NPA.XRM.EF;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace NPA.CSD.Repositories
{
    public class LinkRepository : BaseRepository, ILinkRepository
    {
        List<KeyValuePair<Guid, Entity>> existingCommodityGroupItems = new List<KeyValuePair<Guid, Entity>>();
        ILookup<Guid, Entity> groupedCommodityGroupItems;
        List<CommoditiesFlat_Result> commoditiesFlat = new List<CommoditiesFlat_Result>();

        public LinkRepository(IOrganizationService organizationService,IImportConfiguration config) : base(config)
        {
             try
            {
                Trace.WriteLine("Initializing Link Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;

                Trace.WriteLine("Fetching flattened commodities");
                commoditiesFlat = crmDatabase.CommoditiesFlat().ToList();

                existingCommodityGroupItems = GetExistingGroupItems();
                groupedCommodityGroupItems = existingCommodityGroupItems.ToLookup(a => a.Key, a => a.Value);
            }
            catch (Exception ex)
            {
                FailureNotification("linkgrouptoitems", ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        public void LinkItems()
        {
            try
            {
                UpdateCommodityGroups();

                ProcessBatchRequests();

                WriteFailures();
            }
            catch (Exception ex)
            {
                FailureNotification("linkgrouptoitems", ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        private void UpdateCommodityGroups()
        {
            commoditiesFlat.ForEach(c =>
            {
                var commodityGroupIds = groupedCommodityGroupItems[c.nvi_commodityId].ToList();

                if (commodityGroupIds.Any())
                {
                    commodityGroupIds.ForEach(cgi =>
                    {
                        var commodityGroupItem = cgi.ToEntity<nvi_commoditygroupitem>();

                        var groupUpdate = new nvi_commoditygroups();
                        groupUpdate.Id = commodityGroupItem.nvi_CommodityGroupId.Id;
                        groupUpdate.nvi_commoditygroupsId = commodityGroupItem.nvi_CommodityGroupId.Id;
                        groupUpdate.nvi_SegmentId = new EntityReference(nvi_segment.EntityLogicalName, c.nvi_segmentid);
                        groupUpdate.nvi_FamilyId = new EntityReference(nvi_family.EntityLogicalName, c.nvi_familyId);
                        groupUpdate.nvi_ClassId = new EntityReference(nvi_class.EntityLogicalName, c.nvi_classId);
                        groupUpdate.nvi_CommodityId = new EntityReference(nvi_commodity.EntityLogicalName, c.nvi_commodityId);

                        var updateReq = new UpdateRequest
                        {
                            Target = groupUpdate
                        };

                        updateRequests.Add(updateReq);
                    });

                    
                }

                
            });

            
        }

        private List<KeyValuePair<Guid, Entity>> GetExistingGroupItems()
        {
            Trace.WriteLine("Fetching existing group items");

            var commmodityGroups = new EntityCollection();

            

            var commodityGroupQuery = new QueryExpression
            {
                EntityName = nvi_commoditygroupitem.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_suppliercommoditygroupitemid", "nvi_commoditygroupitemid", "nvi_commoditygroupid", "nvi_commodityid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_suppliercommoditygroupitemid", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_suppliercommoditygroupitemid", ConditionOperator.NotEqual, 0)
                    }
                }
            };

            int pageNumber = 1;
            RetrieveMultipleRequest multiRequest;
            RetrieveMultipleResponse multiResponse = new RetrieveMultipleResponse();

            do
            {
                commodityGroupQuery.PageInfo.Count = 5000;
                commodityGroupQuery.PageInfo.PagingCookie = (pageNumber == 1) ? null : multiResponse.EntityCollection.PagingCookie;
                commodityGroupQuery.PageInfo.PageNumber = pageNumber++;

                multiRequest = new RetrieveMultipleRequest();
                multiRequest.Query = commodityGroupQuery;
                multiResponse = (RetrieveMultipleResponse)service.Execute(multiRequest);

                commmodityGroups.Entities.AddRange(multiResponse.EntityCollection.Entities);
                Trace.WriteLine($"{commmodityGroups.Entities.Count} existing supplier commodity group items found");
            }
            while (multiResponse.EntityCollection.MoreRecords);

            var groups = commmodityGroups.Entities.Select(e => new KeyValuePair<Guid, Entity>(e.Contains("nvi_commodityid") ? e.GetAttributeValue<EntityReference>("nvi_commodityid").Id : Guid.Empty, e )).ToList();

            groups = groups.Where(g => g.Value.ToEntity<nvi_commoditygroupitem>().nvi_CommodityGroupId != null).ToList();

            return groups;
        }

    }
}
