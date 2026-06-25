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
    [Route("api/Vendor/")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        [Route("list")]
        [HttpGet]
        public IActionResult Vendor()
        {

            var ResponseProperties = new Dictionary<string, object>();
            var objModel = DALFactory.Instance.objDALMaster.mVendorList();
            if (objModel != null)
            {
                //Set Message and Status Code
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, "Vendor List"));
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
        public IActionResult vendorregistration()
        {
            var ResponseProperties = new Dictionary<string, object>();

            //  var claimContext = HttpContext.Items[BaseConst.JWT_CLIAM_KEY];
            //  JwtClaimModel claimObj = claimContext != null ? (JwtClaimModel)claimContext : new JwtClaimModel();
            ////  bool isValidUser = claimObj.UserID > 0 && (claimObj.EntityTypeID == ENTITY_TYPE.BRANCH || claimObj.EntityTypeID == ENTITY_TYPE.SERVICEHUB || claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE) ? true : false;
            //  int ownerUserRefId = claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE ? claimObj.ParentID : claimObj.UserID;
            // Model Validation Start
            dynamic validationRulesObj = new JObject();
            MasterModule.VendorMaster objModel = new MasterModule.VendorMaster();
            validationRulesObj.VendorName = "";
            validationRulesObj.Address = "";
            validationRulesObj.Mobile = "NUMBER";
           

            formUtilityService<MasterModule.VendorMaster> formUtilityService = new formUtilityService<MasterModule.VendorMaster>(objModel, validationRulesObj);
            try
            {

                dynamic formUtilityServiceInstance = formUtilityService.setInputs(HttpContext.Request.Form).mapValidationModelRegexPattern(typeof(BaseUtil.RegexConst)).doValidateModel();

                if (formUtilityServiceInstance.hasError)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, formUtilityServiceInstance.ErrorObj);
                    return Ok(ResponseProperties);
                }

                bool isUpdate = (objModel.VendorID > 0);
                if (isUpdate)
                {
                    MasterModule.VendorMaster vendorDetail = DALFactory.Instance.objDALMaster.mVendorDetails(Convert.ToInt32(objModel.VendorID));

                    if (vendorDetail == null)
                    {
                        ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                        ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.CANNOT_UPDATE);
                        return Ok(ResponseProperties);
                    }
                }

                // objModel.CreatedBy = objModel.UpdatedBy = ownerUserRefId;
                int resId = DALFactory.Instance.objDALMaster.mVendorRegistration(objModel);

                if (resId > 0)
                {
                    //Set Message and Status Code
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, isUpdate ? "Vendor Updated" : "Vendor Registered"));
                    objModel.VendorID = resId;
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
