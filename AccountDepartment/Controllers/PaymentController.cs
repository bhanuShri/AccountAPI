using AccountDepartment.Common;
using AccountDepartment.Model;
using DATAKONNECTMW;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using static AccountDepartment.Common.BaseModel;

namespace AccountDepartment.Controllers
{
    [Route("api/payment/")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        [Route("list")]
        [HttpGet]
        public IActionResult PaymentList()
        {

            var ResponseProperties = new Dictionary<string, object>();
            var objModel = DALFactory.Instance.objDALMaster.mPaymentList();
            if (objModel != null)
            {
                //Set Message and Status Code
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, "Payment List"));
                ResponseProperties.Add(BaseConst.DATAOBJECT, objModel);
            }
            else
            {
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.EMPTY_DATA);
            }

            return Ok(ResponseProperties);
        }

        [Route("registration")]
        [HttpPost]
        //[Authorize]
        public IActionResult paymentRegistration()
        {
            var ResponseProperties = new Dictionary<string, object>();

            //  var claimContext = HttpContext.Items[BaseConst.JWT_CLIAM_KEY];
            //  JwtClaimModel claimObj = claimContext != null ? (JwtClaimModel)claimContext : new JwtClaimModel();
            ////  bool isValidUser = claimObj.UserID > 0 && (claimObj.EntityTypeID == ENTITY_TYPE.BRANCH || claimObj.EntityTypeID == ENTITY_TYPE.SERVICEHUB || claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE) ? true : false;
            //  int ownerUserRefId = claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE ? claimObj.ParentID : claimObj.UserID;
            // Model Validation Start
            dynamic validationRulesObj = new JObject();
            MasterModule.PaymentModel objModel = new MasterModule.PaymentModel();
            validationRulesObj.AgreementID = "";
            validationRulesObj.BillNo = "";
            validationRulesObj.RunningBillPassAmount = "";
            validationRulesObj.GST = "";
            validationRulesObj.TotalRunningBillAmount = "";
            validationRulesObj.SecurityDeposit = "";
            validationRulesObj.TDS = "";
            validationRulesObj.CompensationOfDelay = "";
            validationRulesObj.LabourCess = "";
            validationRulesObj.Royalty = "";
            validationRulesObj.WaterCharges = "";
            validationRulesObj.TDSonGST = "";
            validationRulesObj.AnyOtherWithhold = "";
            validationRulesObj.TotalDeduction = "";
            validationRulesObj.Payable = "";
            validationRulesObj.PaymentAmount = "";



            formUtilityService<MasterModule.PaymentModel> formUtilityService = new formUtilityService<MasterModule.PaymentModel>(objModel, validationRulesObj);
            try
            {

                dynamic formUtilityServiceInstance = formUtilityService.setInputs(HttpContext.Request.Form).mapValidationModelRegexPattern(typeof(BaseUtil.RegexConst)).doValidateModel();

                if (formUtilityServiceInstance.hasError)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, formUtilityServiceInstance.ErrorObj);
                    return Ok(ResponseProperties);
                }

                bool isUpdate = (objModel.BillID > 0);
                if (isUpdate)
                {
                    MasterModule.PaymentModel paymentDetail = DALFactory.Instance.objDALMaster.mPaymentDetails(Convert.ToInt32(objModel.BillID));

                    if (paymentDetail == null)
                    {
                        ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                        ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.CANNOT_UPDATE);
                        return Ok(ResponseProperties);
                    }
                }

                // objModel.CreatedBy = objModel.UpdatedBy = ownerUserRefId;
                int resId = DALFactory.Instance.objDALMaster.mPaymentRegistration(objModel);

                if (resId > 0)
                {
                    //Set Message and Status Code
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, isUpdate ? "Payment Updated" : "Payment Registered"));
                    objModel.BillID = resId;
                    ResponseProperties.Add(BaseConst.DATAOBJECT, objModel);
                }
                else
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.EMPTY_DATA);
                }


            }
            catch (Exception ex)
            {
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, "Error : Empty Data: " + ex.Message);
            }

            return Ok(ResponseProperties);
        }

        [Route("DetailByAgreement")]
        [HttpGet]
        public IActionResult PaymentDetailsByAgreementID(int agreementID)
        {

            var ResponseProperties = new Dictionary<string, object>();
            List<MasterModule.PaymentModel> objModelList = new List<MasterModule.PaymentModel>();
           
            if (agreementID > 0)
            {
                objModelList = DALFactory.Instance.objDALMaster.mPaymentDetailsByAgreementID(agreementID);
            }
            if (objModelList != null && objModelList.Count > 0)
            {
                //Set Message and Status Code
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, "Payment List"));
                ResponseProperties.Add(BaseConst.DATAOBJECT, objModelList);
            }
            else
            {
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.EMPTY_DATA);
            }

            return Ok(ResponseProperties);
        }
    }
}
