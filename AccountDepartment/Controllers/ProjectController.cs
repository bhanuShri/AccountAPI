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
    [Route("api/Project/")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        [Route("list")]
        [HttpGet]
        public IActionResult Project()
        {
            
            var ResponseProperties = new Dictionary<string, object>();
            var objModel = DALFactory.Instance.objDALMaster.mModuleList();
            if (objModel != null)
            {
                //Set Message and Status Code
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, "Project List"));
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
        public IActionResult projectregistration()
        {
            var ResponseProperties = new Dictionary<string, object>();

            //  var claimContext = HttpContext.Items[BaseConst.JWT_CLIAM_KEY];
            //  JwtClaimModel claimObj = claimContext != null ? (JwtClaimModel)claimContext : new JwtClaimModel();
            ////  bool isValidUser = claimObj.UserID > 0 && (claimObj.EntityTypeID == ENTITY_TYPE.BRANCH || claimObj.EntityTypeID == ENTITY_TYPE.SERVICEHUB || claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE) ? true : false;
            //  int ownerUserRefId = claimObj.EntityTypeID == ENTITY_TYPE.EMPLOYEE ? claimObj.ParentID : claimObj.UserID;
            // Model Validation Start
            dynamic validationRulesObj = new JObject();
            MasterModule.ProjectMaster objModel = new MasterModule.ProjectMaster();
            validationRulesObj.ProjectName = "";
            validationRulesObj.ProjectCode = "";

            formUtilityService<MasterModule.ProjectMaster> formUtilityService = new formUtilityService<MasterModule.ProjectMaster>(objModel, validationRulesObj);
            try
            {

                dynamic formUtilityServiceInstance = formUtilityService.setInputs(HttpContext.Request.Form).mapValidationModelRegexPattern(typeof(BaseUtil.RegexConst)).doValidateModel();

                if (formUtilityServiceInstance.hasError)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, formUtilityServiceInstance.ErrorObj);
                    return Ok(ResponseProperties);
                }

                bool isUpdate = (objModel.ProjectID > 0);
                if (isUpdate)
                {
                    MasterModule.ProjectMaster projectDetail = DALFactory.Instance.objDALMaster.mProjectDetails(Convert.ToInt32(objModel.ProjectID));

                    if (projectDetail == null)
                    {
                        ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                        ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.CANNOT_UPDATE);
                        return Ok(ResponseProperties);
                    }
                }

                // objModel.CreatedBy = objModel.UpdatedBy = ownerUserRefId;
                int resId = DALFactory.Instance.objDALMaster.mProjectRegistration(objModel);

                if (resId > 0)
                {
                    //Set Message and Status Code
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, isUpdate ? "Project Updated" : "Project Registered"));
                    objModel.ProjectID = resId;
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
