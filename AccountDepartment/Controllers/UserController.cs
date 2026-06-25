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
    [Route("api/User/")]
    [ApiController]
    public class UserController : ControllerBase
    {
       public UserController() { }
        [Route("registration")]
        [HttpPost]
        //[Authorize]
        public IActionResult userregistration()
        {
            var ResponseProperties = new Dictionary<string, object>();

            //var claimContext = HttpContext.Items[BaseConst.JWT_CLIAM_KEY];
            //JwtClaimModel claimObj = claimContext != null ? (JwtClaimModel)claimContext : new JwtClaimModel();
            //bool isValidUser = (claimObj.UserID > 1 && claimObj.EntityTypeID == ENTITY_TYPE.BRANCH) ? true : false;

            // Model Validation Start
            dynamic validationRulesObj = new JObject();
            //UserLoginResultDataModel result = new UserLoginResultDataModel();
            MasterModule.UserLoginDataModel objModel = new MasterModule.UserLoginDataModel();
            
            validationRulesObj.FullName = "";
            validationRulesObj.Email = "";           
            validationRulesObj.Password = "";
            

            formUtilityService<MasterModule.UserLoginDataModel> formUtilityService = new formUtilityService<MasterModule.UserLoginDataModel>(objModel, validationRulesObj);

            try
            {

                dynamic formUtilityServiceInstance = formUtilityService.setInputs(HttpContext.Request.Form).doValidateModel();

                if (formUtilityServiceInstance.hasError)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, formUtilityServiceInstance.ErrorObj);
                    return Ok(ResponseProperties);
                }
              var Isexist =  DALFactory.Instance.objDALMaster.mcheckuserlogin(objModel.Email, objModel.Password);
                if (Isexist != null)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseErrorMessageConst.EMAIL_EXIST);
                    return Ok(ResponseProperties);
                }

                //objModel.ExamTypeID = id;

                int resId = DALFactory.Instance.objDALMaster.mUserLoginRegistration(objModel);

                if (resId > 0)
                {
                    //Set Message and Status Code
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, string.Format(BaseConst.MSG_SUCCESS, "User  Register"));
                    objModel.UserID = resId;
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
        

        
        [Route("checkuserlogin")]
        [HttpPost]
        public IActionResult checkuserlogin()
        {
            var ResponseProperties = new Dictionary<string, object>();

            // Model Validation Start
            dynamic validationRulesObj = new JObject();

            validationRulesObj.Email = "";
            validationRulesObj.Password = "";
          //  validationRulesObj.DialCode = "";
           MasterModule.UserLoginDataModel myModel = new MasterModule.UserLoginDataModel();
            formUtilityService<MasterModule.UserLoginDataModel> formUtilityService = new formUtilityService<MasterModule.UserLoginDataModel>(myModel, validationRulesObj);

           // string marchentKey = DALFactory.Instance.objUMDAL.getHeaderValue(HttpContext.Request, BaseModel.BaseUtil.BaseConst.MERCHENTKEY);
            //string DomainName = DALFactory.Instance.objUMDAL.getHostOrigin(HttpContext.Request);
            //string userAgent = DALFactory.Instance.objUMDAL.getHeaderValue(HttpContext.Request, "user-agent");
            //var UserSessionID = HttpContext.Session.Id; // login history table
            //Console.WriteLine(IpAddressString);
            try
            {
                dynamic formUtilityInstance = formUtilityService.setInputs(HttpContext.Request.Form).doValidateModel();
                if (formUtilityInstance.hasError)
                {
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, formUtilityInstance.ErrorObj);
                    return Ok(ResponseProperties);

                }
               
               
               var objRes = DALFactory.Instance.objDALMaster.mcheckuserlogin(myModel.Email, myModel.Password);
               
                if (objRes == null)
                {
                    string ErrorMessage = string.Format(BaseErrorMessageConst.RECORD_NOT_EXIST);
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_UNAUTHORIZED);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, ErrorMessage);
                    return Ok(ResponseProperties);
                }

               
                if (objRes.UserID == null || objRes?.UserID == 0 || !objRes.IsActive)
                {
                    string ErrorMessage = string.Format(BaseErrorMessageConst.USER_NOT_IN_SYSTEM);
                    ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_UNAUTHORIZED);
                    ResponseProperties.Add(BaseConst.MSG_MESSAGE, ErrorMessage);
                    return Ok(ResponseProperties);
                }

                ResponseProperties.Add(BaseConst.DATAOBJECT, objRes);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, BaseConst.MSG_SUCCESS);
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_OK);
              
            }
            catch (Exception ex)
            {
                ResponseProperties.Add(BaseConst.MSG_STATUS, BaseConst.MSG_CODE_ERROR);
                ResponseProperties.Add(BaseConst.MSG_MESSAGE, "Exception Error : " + ex.Message);
            }
            return Ok(ResponseProperties);

        }

    }
}
