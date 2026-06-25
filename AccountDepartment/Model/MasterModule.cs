namespace AccountDepartment.Model
{
    public class MasterModule
    {

        public class UserLoginDataModel
        {
            public int UserID { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public Boolean IsActive { get; set; } = true;


        }
        public class ModuleMaster
        {
            public int ModuleID { get; set; }
            public string? ModuleName { get; set; }
            public string? CreatedDate { get; set; }
            public int? CreatedBy { get; set; }
            public string? UpdatedDate { get; set; }
            public int? UpdatedBy { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public class ProjectMaster
        {
            public int ProjectID { get; set; }
            public string ProjectName { get; set; }
            public string ProjectCode { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public class CategoryMaster
        {
            public int CategoryID { get; set; }
            public string? CategoryName { get; set; }

        }

        public class VendorMaster
        {
            public int VendorID { get; set; }
            public string VendorName { get; set; }
            public string Address { get; set; }
            public string Mobile { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public class AgreementModel
        {
            public int AgreementID { get; set; }
            public int ModuleID { get; set; }
            public string ModuleName { get; set; }
            public int ProjectID { get; set; }
            public string ProjectName { get; set; }
            public int CategoryID { get; set; }
            public string CategoryName { get; set; }
            public int VendorID { get; set; }
            public string VendorName { get; set; }

            public decimal BudgetAmount { get; set; }
            public decimal GSTAmount { get; set; }
            public decimal TotalAmount { get; set; }
            public string Date { get; set; }
            public decimal AgreementAmount { get; set; }
            public decimal AgreementGSTAmount { get; set; }
            public decimal AgreementTotalAmount { get; set; }
            public string AgreementDate { get; set; }
            public bool RevisedAgreement { get; set; }
            public decimal RevisedAgreementAmount { get; set; }
            public decimal RevisedAgreementGSTAmount { get; set; }

        }

        public class PaymentModel
        {
            public int BillID { get; set; }
            public int AgreementID { get; set; }
            public int BillNo { get; set; }
            public decimal RunningBillPassAmount { get; set; }
            public decimal GST { get; set; } = 0;
            public decimal TotalRunningBillAmount { get; set; }
            public decimal SecurityDeposit { get; set; }
            public decimal TDS { get; set; }
            public int CompensationOfDelay { get; set; }
            public decimal LabourCess { get; set; }
            public decimal Royalty { get; set; }
            public decimal WaterCharges { get; set; }
            public decimal TDSonGST { get; set; }
            public decimal AnyOtherWithhold { get; set; }
            public decimal TotalDeduction { get; set; }
            public decimal Payable { get; set; }
            public decimal PaymentAmount { get; set; }
        }
    }
}
