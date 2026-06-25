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
    [Route("api/category/")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [Route("list")]
        [HttpGet]
        public IActionResult Category()
        {

            var ResponseProperties = new Dictionary<string, object>();
            var objModel = DALFactory.Instance.objDALMaster.mCategoryList();
            if (objModel != null)
            {
                //Set Message and Status Code
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, "Category List"));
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
        public IActionResult categoryregistration()
        {
            var ResponseProperties = new Dictionary<string, object>();

            //  var claimContext = HttpContext.Items[BaseConst.JWT_CLIAM_KEY];
            //  JwtClaimModel claimObj = claimContext != null ? (JwtClaimModel)claimContext : new JwtClaimModel();
            ////  bool isValidUser = claimObj.UserID > 0 && (claimObj.EntityTypeID == ENTITY_TYPE.BRANCH || claimObj.EntityTypeID == ENTITY_TYPE.SERVICEHUB || claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE) ? true : false;
            //  int ownerUserRefId = claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE ? claimObj.ParentID : claimObj.UserID;
            // Model Validation Start
            dynamic validationRulesObj = new JObject();
            MasterModule.CategoryMaster objModel = new MasterModule.CategoryMaster();
            validationRulesObj.CategoryName = "";
            

            formUtilityService<MasterModule.CategoryMaster> formUtilityService = new formUtilityService<MasterModule.CategoryMaster>(objModel, validationRulesObj);
            try
            {

                dynamic formUtilityServiceInstance = formUtilityService.setInputs(HttpContext.Request.Form).mapValidationModelRegexPattern(typeof(BaseUtil.RegexConst)).doValidateModel();

                if (formUtilityServiceInstance.hasError)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, formUtilityServiceInstance.ErrorObj);
                    return Ok(ResponseProperties);
                }

                bool isUpdate = (objModel.CategoryID > 0);
                if (isUpdate)
                {
                    MasterModule.CategoryMaster categoryDetail = DALFactory.Instance.objDALMaster.mCategoryDetails(Convert.ToInt32(objModel.CategoryID));

                    if (categoryDetail == null)
                    {
                        ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                        ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.CANNOT_UPDATE);
                        return Ok(ResponseProperties);
                    }
                }

                // objModel.CreatedBy = objModel.UpdatedBy = ownerUserRefId;
                int resId = DALFactory.Instance.objDALMaster.mCategoryRegistration(objModel);

                if (resId > 0)
                {
                    //Set Message and Status Code
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, isUpdate ? "Category Updated" : "Category Registered"));
                    objModel.CategoryID = resId;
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
