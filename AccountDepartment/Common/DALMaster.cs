using System;
using System.Collections.Generic;
using AccountDepartment.Model;
using DATAKONNECT;
using System.Data;
using System.Data.Common;
//using Microsoft.Data.SqlTypes;
//using Microsoft.Data.SqlClient;
//using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.IO;
using ServiceStack;



namespace AccountDepartment.Common
{
    public class DALMaster
    {
        internal DALMaster() { }

        #region Module Master

        public Int32 mUserLoginRegistration(MasterModule.UserLoginDataModel model)
        {
            int RetID = 0;
            try
            {
                string spName = "SP_User";
                string flagName = (model.UserID > 0) ? "UPDATE" : "INSERT";
                //string CreatedByOrUpdatedBy = (model.UserID > 0) ? "UpdatedBy" : "CreatedBy";
                string outputParamName = "UserID";
                var paramArray = new string[] { "UserID", "FullName", "Email", "Password", "IsActive" };
                RetID = DALFactory.Instance.objDALMiddleware.queryExecution(spName, flagName, outputParamName, model, paramArray);
                return RetID;

            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public MasterModule.UserLoginDataModel mcheckuserlogin(string Email, string Password)
        {

            MasterModule.UserLoginDataModel mymodel = null;
            SqlDataReader dr = null;
            ///OrganizationDataModel user = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
           
            // List<UseDataModel> resItemList = new List<UseDataModel>();
            IList<DbParameter> obParamList = new List<DbParameter>();
            obParamList.Add(dal.GetParameter("@flag", "Check", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@Email", Email, ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@Password", Password, ParameterDirection.Input, DbType.String));


            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_User"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.UserLoginDataModel();
                        mymodel.UserID = dr["UserID"] != DBNull.Value ? Convert.ToInt32(dr["UserID"]) : 0;
                        mymodel.Email = dr["Email"] != DBNull.Value ? Convert.ToString(dr["Email"]) : "";
                        mymodel.IsActive = dr["IsActive"] != DBNull.Value ? Convert.ToBoolean(dr["IsActive"]) : false;
                        mymodel.FullName = dr["FullName"] != DBNull.Value ? Convert.ToString(dr["FullName"]) : "";

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }
            }
            return mymodel;

        }
        public Int32 mModuleRegistration(MasterModule.ModuleMaster model)
        {
            int RetID = 0;
            try
            {
                string spName = "SP_ModuleMaster";
                string flagName = (model.ModuleID > 0) ? "UPDATE" : "INSERT";
                string CreatedByOrUpdatedBy = (model.ModuleID > 0) ? "UpdatedBy" : "CreatedBy";
                string outputParamName = "ModuleID";
                var paramArray = new string[] { "ModuleID", "ModuleName", CreatedByOrUpdatedBy, "IsActive" };
                RetID = DALFactory.Instance.objDALMiddleware.queryExecution(spName, flagName, outputParamName, model, paramArray);

                return RetID;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public MasterModule.ModuleMaster mModuleDetails(int ModuleID)
        {
            MasterModule.ModuleMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "DETAILS", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@ModuleID", Convert.ToInt32(ModuleID), ParameterDirection.Input, DbType.Int32));
            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_ModuleMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.ModuleMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return mymodel;
        }

        public IList<MasterModule.ModuleMaster> mModuleList()
        {
            MasterModule.ModuleMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<MasterModule.ModuleMaster> resItemList = new List<MasterModule.ModuleMaster>();
            List<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "LIST", ParameterDirection.Input, DbType.String));


            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_ModuleMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.ModuleMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                        resItemList.Add(mymodel);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return resItemList;
        }
        #endregion

        #region Project Master

        public Int32 mProjectRegistration(MasterModule.ProjectMaster model)
        {
            int RetID = 0;
            try
            {
                string spName = "SP_ProjectMaster";
                string flagName = (model.ProjectID > 0) ? "UPDATE" : "INSERT";
                string CreatedByOrUpdatedBy = (model.ProjectID > 0) ? "UpdatedBy" : "CreatedBy";
                string outputParamName = "ProjectID";
                var paramArray = new string[] { "ProjectID", "ProjectName", "ProjectCode", CreatedByOrUpdatedBy, "IsActive" };
                RetID = DALFactory.Instance.objDALMiddleware.queryExecution(spName, flagName, outputParamName, model, paramArray);

                return RetID;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public MasterModule.ProjectMaster mProjectDetails(int ProjectID)
        {
            MasterModule.ProjectMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "DETAILS", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@ProjectID", Convert.ToInt32(ProjectID), ParameterDirection.Input, DbType.Int32));
            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_ProjectMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.ProjectMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return mymodel;
        }

        public List<MasterModule.ProjectMaster> mProjectList()
        {
            MasterModule.ProjectMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            List<MasterModule.ProjectMaster> resItemList = new List<MasterModule.ProjectMaster>();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "LIST", ParameterDirection.Input, DbType.String));


            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_ProjectMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.ProjectMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                        resItemList.Add(mymodel);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return resItemList;
        }
        #endregion

        #region Category Master

        public Int32 mCategoryRegistration(MasterModule.CategoryMaster model)
        {
            int RetID = 0;
            try
            {
                string spName = "SP_CategoryMaster";
                string flagName = (model.CategoryID > 0) ? "UPDATE" : "INSERT";
                string CreatedByOrUpdatedBy = (model.CategoryID > 0) ? "UpdatedBy" : "CreatedBy";
                string outputParamName = "CategoryID";
                var paramArray = new string[] { "CategoryID", "CategoryName", CreatedByOrUpdatedBy };
                RetID = DALFactory.Instance.objDALMiddleware.queryExecution(spName, flagName, outputParamName, model, paramArray);

                return RetID;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public MasterModule.CategoryMaster mCategoryDetails(int CategoryID)
        {
            MasterModule.CategoryMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "DETAILS", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@CategoryID", Convert.ToInt32(CategoryID), ParameterDirection.Input, DbType.Int32));
            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_CategoryMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.CategoryMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return mymodel;
        }

        public List<MasterModule.CategoryMaster> mCategoryList()
        {
            MasterModule.CategoryMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            List<MasterModule.CategoryMaster> resItemList = new List<MasterModule.CategoryMaster>();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "LIST", ParameterDirection.Input, DbType.String));


            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_CategoryMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.CategoryMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                        resItemList.Add(mymodel);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return resItemList;
        }
        #endregion

        #region Vendor Master

        public Int32 mVendorRegistration(MasterModule.VendorMaster model)
        {
            int RetID = 0;
            try
            {
                string spName = "SP_VendorMaster";
                string flagName = (model.VendorID > 0) ? "UPDATE" : "INSERT";
                string CreatedByOrUpdatedBy = (model.VendorID > 0) ? "UpdatedBy" : "CreatedBy";
                string outputParamName = "VendorID";
                var paramArray = new string[] { "VendorID", "VendorName", "Address", "Mobile", CreatedByOrUpdatedBy, "IsActive" };
                RetID = DALFactory.Instance.objDALMiddleware.queryExecution(spName, flagName, outputParamName, model, paramArray);

                return RetID;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public MasterModule.VendorMaster mVendorDetails(int VendorID)
        {
            MasterModule.VendorMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "DETAILS", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@VendorID", Convert.ToInt32(VendorID), ParameterDirection.Input, DbType.Int32));
            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_VendorMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.VendorMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return mymodel;
        }

        public List<MasterModule.VendorMaster> mVendorList()
        {
            MasterModule.VendorMaster mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            List<MasterModule.VendorMaster> resItemList = new List<MasterModule.VendorMaster>();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "LIST", ParameterDirection.Input, DbType.String));


            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_VendorMaster"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.VendorMaster();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                        resItemList.Add(mymodel);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return resItemList;
        }
        #endregion

        #region Agreement 

        public Int32 mAgreementRegistration(MasterModule.AgreementModel model)
        {
            int RetID = 0;
            try
            {
                string spName = "SP_Agreement";
                string flagName = (model.AgreementID > 0) ? "UPDATE" : "INSERT";
                string CreatedByOrUpdatedBy = (model.AgreementID > 0) ? "UpdatedBy" : "CreatedBy";
                string outputParamName = "AgreementID";
                var paramArray = new string[] { "AgreementID", "ModuleID", "ProjectID", "CategoryID", "VendorID", "BudgetAmount",
                    "GSTAmount","TotalAmount","Date","AgreementAmount","AgreementGSTAmount","AgreementTotalAmount","AgreementDate",
                    "RevisedAgreement","RevisedAgreementAmount","RevisedAgreementGSTAmount",CreatedByOrUpdatedBy };
                RetID = DALFactory.Instance.objDALMiddleware.queryExecution(spName, flagName, outputParamName, model, paramArray);

                return RetID;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public MasterModule.AgreementModel mAgreementDetails(int AgreementID)
        {
            MasterModule.AgreementModel mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "DETAILS", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@AgreementID", Convert.ToInt32(AgreementID), ParameterDirection.Input, DbType.Int32));
            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_Agreement"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.AgreementModel();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return mymodel;
        }

        public List<MasterModule.AgreementModel> mAgreementList()
        {
            MasterModule.AgreementModel mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            List<MasterModule.AgreementModel> resItemList = new List<MasterModule.AgreementModel>();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "LIST", ParameterDirection.Input, DbType.String));


            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_Agreement"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.AgreementModel();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                        resItemList.Add(mymodel);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                dr.Close();
            }
            return resItemList;
        }
        #endregion

        #region Payment 

        public Int32 mPaymentRegistration(MasterModule.PaymentModel model)
        {
            int RetID = 0;
            try
            {
                string spName = "SP_Payment";
                string flagName = (model.BillID > 0) ? "UPDATE" : "INSERT";
                string CreatedByOrUpdatedBy = (model.BillID > 0) ? "UpdatedBy" : "CreatedBy";
                string outputParamName = "BillID";
                var paramArray = new string[] { "BillID","AgreementID", "BillNo", "RunningBillPassAmount", "GST", "TotalRunningBillAmount",
                    "SecurityDeposit","TDS","CompensationOfDelay", "LabourCess", "Royalty", "WaterCharges", "TDSonGST", "AnyOtherWithhold",
                    "TotalDeduction","Payable","PaymentAmount",CreatedByOrUpdatedBy };
                RetID = DALFactory.Instance.objDALMiddleware.queryExecution(spName, flagName, outputParamName, model, paramArray);

                return RetID;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public MasterModule.PaymentModel mPaymentDetails(int BillID)
        {
            MasterModule.PaymentModel mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "DETAILS", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@BillID", Convert.ToInt32(BillID), ParameterDirection.Input, DbType.Int32));
            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_Payment"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.PaymentModel();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }
            }
            return mymodel;
        }
        public List<MasterModule.PaymentModel> mPaymentDetailsByAgreementID(int agreementID)
        {
            MasterModule.PaymentModel mymodel = null;
            List<MasterModule.PaymentModel> resItemList = new List<MasterModule.PaymentModel>();
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "DETAILS_BY_AGREEMENT_ID", ParameterDirection.Input, DbType.String));
            obParamList.Add(dal.GetParameter("@AgreementID", Convert.ToInt32(agreementID), ParameterDirection.Input, DbType.Int32));
            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_Payment"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.PaymentModel();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                        resItemList.Add(mymodel);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }
            }
            return resItemList;
        }
        public List<MasterModule.PaymentModel> mPaymentList()
        {
            MasterModule.PaymentModel mymodel = null;
            SqlDataReader dr = null;
            DataBaseHelperSampleOne dal = new DataBaseHelperSampleOne();
            List<MasterModule.PaymentModel> resItemList = new List<MasterModule.PaymentModel>();
            IList<DbParameter> obParamList = new List<DbParameter>(2);
            obParamList.Add(dal.GetParameter("@flag", "LIST", ParameterDirection.Input, DbType.String));


            try
            {
                dr = (SqlDataReader)dal.GetDataReader(("SP_Payment"), obParamList);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        mymodel = new MasterModule.PaymentModel();
                        mymodel = DALFactory.Instance.objDALMiddleware.dataReaderToModel(mymodel, dr);
                        resItemList.Add(mymodel);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }
            }
            return resItemList;
        }
        #endregion


    }
}
