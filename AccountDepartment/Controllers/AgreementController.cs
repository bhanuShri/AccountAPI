using AccountDepartment.Common;
using DATAKONNECTMW;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Reflection;
using System.Text;
using AccountDepartment.Model;
using static AccountDepartment.Common.BaseModel;

namespace AccountDepartment.Controllers
{
    [Route("api/agreement/")]
    [ApiController]
    public class AgreementController : ControllerBase
    {
        [Route("list")]
        [HttpGet]
        public IActionResult Agreement()
        {

            var ResponseProperties = new Dictionary<string, object>();
            var objModel = DALFactory.Instance.objDALMaster.mAgreementList();
            if (objModel != null)
            {
                //Set Message and Status Code
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, "Agreement List"));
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
        public IActionResult agreementregistration()
        {
            var ResponseProperties = new Dictionary<string, object>();

            //  var claimContext = HttpContext.Items[BaseConst.JWT_CLIAM_KEY];
            //  JwtClaimModel claimObj = claimContext != null ? (JwtClaimModel)claimContext : new JwtClaimModel();
            ////  bool isValidUser = claimObj.UserID > 0 && (claimObj.EntityTypeID == ENTITY_TYPE.BRANCH || claimObj.EntityTypeID == ENTITY_TYPE.SERVICEHUB || claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE) ? true : false;
            //  int ownerUserRefId = claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE ? claimObj.ParentID : claimObj.UserID;
            // Model Validation Start
            dynamic validationRulesObj = new JObject();
            MasterModule.AgreementModel objModel = new MasterModule.AgreementModel();
            validationRulesObj.ModuleID = "";
            validationRulesObj.ProjectID = "";
            validationRulesObj.CategoryID = "";
            validationRulesObj.VendorID = "";
            validationRulesObj.BudgetAmount = "";
            validationRulesObj.GSTAmount = "";
            validationRulesObj.TotalAmount = "";
            validationRulesObj.Date = "";
            validationRulesObj.AgreementAmount = "";
            validationRulesObj.AgreementGSTAmount = "";
            validationRulesObj.AgreementTotalAmount = "";
            validationRulesObj.AgreementDate = "";
            validationRulesObj.RevisedAgreement = "";
            validationRulesObj.RevisedAgreementAmount = "";
            validationRulesObj.RevisedAgreementGSTAmount = "";
            


            formUtilityService<MasterModule.AgreementModel> formUtilityService = new formUtilityService<MasterModule.AgreementModel>(objModel, validationRulesObj);
            try
            {

                dynamic formUtilityServiceInstance = formUtilityService.setInputs(HttpContext.Request.Form).mapValidationModelRegexPattern(typeof(BaseUtil.RegexConst)).doValidateModel();

                if (formUtilityServiceInstance.hasError)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, formUtilityServiceInstance.ErrorObj);
                    return Ok(ResponseProperties);
                }

                bool isUpdate = (objModel.AgreementID > 0);
                if (isUpdate)
                {
                    MasterModule.AgreementModel agreementDetail = DALFactory.Instance.objDALMaster.mAgreementDetails(Convert.ToInt32(objModel.AgreementID));

                    if (agreementDetail == null)
                    {
                        ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                        ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.CANNOT_UPDATE);
                        return Ok(ResponseProperties);
                    }
                }

                // objModel.CreatedBy = objModel.UpdatedBy = ownerUserRefId;
                int resId = DALFactory.Instance.objDALMaster.mAgreementRegistration(objModel);

                if (resId > 0)
                {
                    //Set Message and Status Code
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, isUpdate ? "Agreement Updated" : "Agreement Registered"));
                    objModel.AgreementID = resId;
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
    }
}
