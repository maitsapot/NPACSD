using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierAccount
    {
        public string BbbeeCertificateNumber { get; set; }
        public string BbbeeCertificateType { get; set; }
        public DateTime? BbbeeExpireyDate { get; set; }
        public DateTime? BbbeeIssueDate { get; set; }
        public decimal? BlackOwnership { get; set; }
        public decimal? BlackWomanOwnership { get; set; }
        public string BusinessStatusCodeId { get; set; }
        public string CertificateSignDate { get; set; }
        public string CertificateSignedBy { get; set; }
        public string ContactId { get; set; }
        public string CountryOfOriginCodeId { get; set; }
        public string CSDSupplierNr { get; set; }
        public string ForeignCompanyRegistrationNumber { get; set; }
        public string ForeignIdNumber { get; set; }
        public string ForeignPassportNumber { get; set; }
        public string ForeignTrustRegistrationNumber { get; set; }
        public string GovernmentTypeCodeId { get; set; }
        public string IdNumberNew { get; set; }
        public string IdTypeCodeId { get; set; }
        public DateTime? InactiveDate { get; set; }//new
        public string InactiveReason { get; set; }//new
        public string IncomeTaxNumber { get; set; }
        public string IrbaRegisteredAuditorCode { get; set; }
        public bool? IsAcceptedUnderStandAffidavid { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsListedOnStockExchange { get; set; }
        public bool? IsOwnedByNaturalSAPerson { get; set; }
        public bool? IsPinProvided { get; set; }
        public bool? IsRegistered { get; set; }
        public bool? IsValidCertificate { get; set; }
        public bool? IsVatVendor { get; set; }
        public DateTime? LastDateModified { get; set; }
        public string LastVerification { get; set; }
        public string Name { get; set; }
        public string NonProfitOrganisationNumber { get; set; }
        public string OosIdNumber { get; set; }
        public string PayeNumber { get; set; }
        public string SACompanyNumber { get; set; }
        public string SanasAccreditedAgencyCode { get; set; }
        public string SATrustReistratioNnumber { get; set; }
        public string SupplierFlagDescription { get; set; }
        public string SupplierFlagDetails { get; set; }
        public string SupplierFlagLastVerificationDate { get; set; }
        public string SupplierFlagType { get; set; }
        public bool? SupplierFlagvalueo { get; set; }
        public string SupplierLegalName { get; set; }
        public string SupplierReferenceNumber { get; set; }
        public string SupplierStateCode { get; set; }//new
        public string SupplierSubTypeCode { get; set; }//new
        public string SupplierTradingName { get; set; }
        public string UniqueRegistrationReferencenNumber { get; set; }
        public string ValidationResponse { get; set; }
        public string WorkPermitNumber { get; set; }
        public string SupplierTypeCode { get; set; }
        public string BbbeeStatusLevel { get; set; }
        public string VATNumber { get; set; }
        public string ContactCellPhone { get; set; }
        public string ContactEmail { get; set; }
        public string ContactFullName { get; set; }
        public DateTime? TaxVerificationDate { get; set; }
        public DateTime? EditDate { get; set; }
        public bool? ContainsStateEmployedDirector { get; set; }
    }
}
