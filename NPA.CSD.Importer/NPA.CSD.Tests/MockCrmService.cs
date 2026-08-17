using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Moq;
using NPA.Bindings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NPA.CSD.RepositoryTests
{
    public static class MockCrmService
    {
        public static IOrganizationService Create()
        {
            var service = new Mock<IOrganizationService>();
            SetupDefaultReturn(service);

            return service.Object;
        }

        private static void SetupDefaultReturn(Mock<IOrganizationService> service)
        {
            Guid entityId = Guid.NewGuid();

            service.Setup(s =>
                s.RetrieveMultiple(It.Is<QueryExpression>(q => !string.IsNullOrEmpty(q.EntityName))))
                .Returns((QueryExpression q) => new EntityCollection
                {
                    EntityName = q.EntityName,
                    Entities =
                    {
                        new Entity
                        {
                            Id = entityId,
                            Attributes =
                            {
                                { $"{q.EntityName}Id", entityId }
                            },
                            LogicalName = q.EntityName
                        }
                    }
                });
        }

        private static void SetupWard(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_ward.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_ward.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_ward
                                        {
                                            nvi_wardId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupSuburb(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_suburb.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_suburb.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_suburb
                                        {
                                            nvi_suburbId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupProvinces(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(new_provinces.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = new_provinces.EntityLogicalName,
                                    Entities =
                                    {
                                        new new_provinces
                                        {
                                            new_provincesId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupMunicipality(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_municipality.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_municipality.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_municipality
                                        {
                                            nvi_municipalityId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupDistrict(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_district.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_district.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_district
                                        {
                                            nvi_districtId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupCity(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_city.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_city.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_city
                                        {
                                            nvi_cityId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupGovernmentTypeCode(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_governmenttypecode.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_governmenttypecode.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_governmenttypecode
                                        {
                                            nvi_governmenttypecodeId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupIdType(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_idtypeid.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_idtypeid.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_idtypeid
                                        {
                                            nvi_idtypeidId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupCountryOfOrigin(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_countryoforigin.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_countryoforigin.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_countryoforigin
                                        {
                                            nvi_countryoforiginId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupBusinessStatus(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_businessstatuscode.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_businessstatuscode.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_businessstatuscode
                                        {
                                            nvi_businessstatuscodeId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupAccreditationBody(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_accreditationbody.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_accreditationbody.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_accreditationbody
                                        {
                                            nvi_accreditationbodyId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupSupplier(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(Account.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = Account.EntityLogicalName,
                                    Entities =
                                    {
                                        new Account
                                        {
                                            AccountId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupDirector(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(new_director.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = new_director.EntityLogicalName,
                                    Entities =
                                    {
                                        new new_director
                                        {
                                            new_directorId = Guid.NewGuid()
                                        }
                                    }
                                });
        }

        private static void SetupSegment(Mock<IOrganizationService> service)
        {
            service.Setup(s =>
                                s.RetrieveMultiple(It.Is<QueryExpression>(q => q.EntityName.Equals(nvi_segment.EntityLogicalName))))
                                .Returns(new EntityCollection
                                {
                                    EntityName = nvi_segment.EntityLogicalName,
                                    Entities =
                                    {
                                        new nvi_segment
                                        {
                                            nvi_segmentId = Guid.NewGuid()
                                        }
                                    }
                                });
        }
    }
}
