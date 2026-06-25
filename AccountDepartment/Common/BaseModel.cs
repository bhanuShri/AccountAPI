namespace AccountDepartment.Common
{
    public static class BaseModel
    {
        public static class BaseConst
        {
            public const string USER_SESSION_KEY = "__USER__SESSION___";
            public const string HTML_PREFIX = "dmx";
            public const string DATE = "dd-MMM-yyyy";
            public const string DATE_NUM = "dd-MM-yyyy";
            public const string MONTH_year = "MMM-yyyy";
            public const string MONTH_YEAR = "MMM-YYYY";
            public const string year_MONTH = "yyyy-MMM";
            public const string TIME = "hh:mm:ss";
            public const string TIME24 = "HH:mm";
            public const string DATETIME = "dd-MMM-yyyy hh:mm";
            public const string DATETIME24 = "dd-MMM-yyyy HH:mm";
            public const string MSG_SUCCESS_CREATE = "{0} {1} created successfully";
            public const string MSG_SUCCESS_UPDATE = "{0} {1} updated successfully";
            public const string MSG_SUCCESS_DELETE = "{0} {1} deleted successfully";
            public const string MSG_SUCCESS = "{0} successfully";
            public const string MSG_ERROR = "something went wrong";
            public const string cmdForGetData = "cmdForGetData";
            public const string cmdForCountOfData = "cmdForCountOfData";

            public const string MSG_CODE_OK = "200";
            public const string MSG_CODE_CREATED = "201";

            public const string MSG_CODE_UNAUTHORIZED = "502";
            public const string MSG_CODE_BADREQUEST = "400";
            public const string MSG_CODE_ERROR = "500";
            public const string MSG_STATUS = "status";
            public const string MSG_MESSAGE = "message";




            /* DATA-TABLE RESULT */
            public const string DATAOBJECT = "dataobject";
            public const string TOTAL = "totalsanction";
            public const string TOTALRECORD = "recordsTotal";
            public const string TOTALFILTEREDRECORD = "recordsFiltered";
            public const string SUMMARY = "summary";



        }

        public class BaseUtil
        {
            public const string DEFAULT_OTP = "2233";
            public static class RegexConst
            {
                public const string PASSWORD = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,15}$";
                public const string EMAIL = @"^([0-9a-zA-Z]([\+\-_\.][0-9a-zA-Z]+)*)+@(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z0-9]{2,3})$";
                public const string DECIMAL = @"^\d{1,}([.]\d{1,2})?$";

                public const string PAN = @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$";
                public const string GST = @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$";
                public const string IFSC = @"^[A-Z|a-z]{4}[0][a-zA-Z0-9]{6}$";
                public const string PINCODE = @"^\d{6}$";
                public const string MOBILENO = @"^[6-9]\d{9}$";
                public const string LANDLINE_NO = @"^[0-9]{10,12}$";
                public const string ACCOUNTNO = @"^[0-9]{9,18}$";
                public const string ONLYNO = @"[0-9]";
                public const string STRINGSCRIPT = @"<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>";
                // public const string AADHARNO = @"^[0-9]\d{12}$";
                public const string PROJECT_STATUS = @"^[1-9]|10$";
                public const string STRING_MAX_100 = @"^[\s\S]{3,100}$"; //@"^([a-zA-Z]{1,100})$";
                public const string STRING_MAX_150 = @"^[\s\S]{2,150}$"; //@"^([a-zA-Z]{1,150})$";
                public const string NUMBERWITHDECIMAL = @"^[0-9.]+$";
                public const string STRING_MAX_300 = @"^[\s\S]{3,300}$";
                public const string ACTIVE_STATUS = @"^[0-1]$";
                public const string AADHARNO = @"^[2-9]{1}[0-9]{3}[0-9]{4}[0-9]{4}$";
                public const string STUDENT_ADDRESS_TYPES = @"^[1-2]$";
                public const string STRING_MAX_350 = @"^[\s\S]{3,350}$";
                public const string NUMBER_WITHOUT_ZERO = @"[1-9]";
                public const string YEAR = @"^\d{4}$";
                public const string NOTNUMBER = "[^0-9.]";
                public const string COMMUNICATION_SERVICE_TYPE = @"^(EMAIL|SMS)$";
                public const string REMOVE_SPECIAL = @"^[a-zA-Z]+$";
            }
        }

        public static class BaseErrorMessageConst
        {
            public const string DEFAULT = "Sorry! Unable to process your request, Please try after some time";
            public const string INVALID_MERCHANT_KEY = "Error:MKEY001: Sorry! Invalid Licence Key provided OR Invalid User";
            public const string INVALID_ACCESS_KEY = "Unauthorized Access! Invalid Access Token";
            public const string UNAUTHORIZE_ACCESS = "Unauthorized Access! Invalid Authorize Token";
            public const string BLOCK_USER_ACCESS = "Unauthorized User Access";
            public const string USER_NOT_IN_SYSTEM = "User not found in the system";
            public const string INVALID_MOBILE_NUMBER = "Please enter valid mobile number";
            public const string USER_MOBILE_EXIST = "Already Registered Please Login or Try Another Mobile Number";
            public const string STUDENT_MOBILE_EXIST = "Already Registered Mobile Number";
            public const string DONT_HAVE_PERMISSION_TO_PERFORM_ACTION = "Don't have permission to perform this action";
            public const string EMPTY_ENTRIES = "Sub Domain Names cannot contain empty entries.";
            public const string STATE_NOT_FOUND = "State Not Found";
            public const string CENTRE_MOBILE_EXIST = "Already Registered With Same Mobile No";
            public const string SORRY_UNABLE_TO_CREATE_CENTER = "Sorry! Unable to create center / organization Account";
            public const string DESIGNATION_DATA_EXIST = "Designation Already Exits !";
            public const string EMAIL_EXIST = "Email Already Exits !";
            public const string DOCUMENT_DOES_NOT_EXIST = "Document File Does Not Exist !";
            public const string DOCUMENT_ALREADY_EXIST = "Document File Already Exist !";
            public const string EMPTY_DATA = "Error : Empty Data !";
            public const string DUPLICATE_MINISTRY = "Ministry Already Exist.!";
            public const string DUPLICATE_MINISTRY_DEPARTMENT = "Ministry Department Already Exist.!";
            public const string DUPLICATE_PACKAGE_MAPPING = "Duplicate Package Mapping!";
            public const string ALREADY_EXIST = "Record Already Exist!";
            public const string DOMAIN_ALREADY_EXIST = "Domain Name Already Exist!";
            public const string RECORD_NOT_EXIST = "Record not found in the system!";
            public const string REQUIRED_SERVICEHUBID = "Required Service Hub ID";
            public const string INVALID_PROJECT_STATUS_ID = "Invalid Project Status ID";
            public const string INVALID_OTP = "Invalid OTP";
            public const string INVALID_OTP_OR_OTP_EXPIRED = "Invalid OTP Or OTP Has Expired";
            public const string ALLOCATION_LIMIT_OVER = "Allocation Target is not allowed, should be lessthen from work order target";
            public const string INVALID_MERCHANT_PEM_FILE = "Error:MK-PEM-001: Sorry! Invalid Licence Key provided OR Invalid User";
            public const string ALLOCATION_NOT_ALLOW = "Allocation not allow in same state, district,program & faculty";
            public const string SERVICE_HUB_ALLOCATION_LIMIT_OVER = "Allocation Target is not allowed, should be lessthen from programme target";
            public const string SERVICE_HUB_ALLOCATION_EDIT_NOT_ALLOW = "Service Hub Allocation Update Not Allow";
            public const string SERVICE_HUB_ALLOCATION_NO_RECORD = "Service Hub Allocation record not found in the system";
            public const string INVALID_AADHAR_PATTERN = "Aadhar Validation Fail! .. Please Enter Valid Aadhar Number";
            public const string STUDENT_NOT_IN_SYSTEM = "Student not found in the system";
            public const string MARRITAL_STATUS_HUSBAND_WIFE_REQUIRED = "Husband or Wife Name Is Required";
            public const string BANK_ACCOUNT_ALREADY_EXIST = "Bank Account Already Exist !";
            public const string BANK_ACCOUNT_NOT_IN_SYSTEM = "Bank Account not found in the system";
            public const string RELATION_TYPE_ALREADY_EXIST = "Guardian Relation Type Already Exist";
            public const string REF_USERID_ALREADY_EXIST = "Ref_UserID Already Exist";
            public const string INVALID_RELATION_TYPE_ID = "Relation Type ID not found in the system";
            public const string RELATION_TYPE_DETAIL_NOT_FOUND = "Guardian Relation Detail not found in the system";
            public const string STUDENT_EXP_RECORD_NOT_EXIST = "Student Experience  Record Not Exist";
            public const string STUDENT_SKILLS_RECORD_NOT_EXIST = "Student Skills  Record Not Exist";
            public const string STUDENT_HEALTH_RECORD_NOT_EXIST = "Student Health  Record Not Exist";
            public const string STUDENT_LANGUAGE_RECORD_NOT_EXIST = "Student Language  Record Not Exist";
            public const string CANNOT_UPDATE = "Cannot Update";
            public const string INVALID_CAMPAIGN = "Invalid Campaign ID";
            public const string PAYLOAD_LARGE = "Payload Is Too Large";

            public const string PERCENTAGE_OR_GRADE_IS_REQUIRED = "Please fill either percentage or grade";
            public const string LANGUAGE_LIST_EMPTY = "Please Input Langauges";
            public const string DUPLICATE_LANGUAGE_FOUND_IN_LIST = "Duplicate Language are found in list";
            public const string DISABLITIES_AND_HANDICAPPED_REQUIRED = "Disability Percentage and Handicapped Category is required";
            public const string EMPLOYEE_NOT_IN_SYSTEM = "Employee not found in the system";
            public const string EMPLOYEE_RECORD_NOT_EXIST = "Employee  Record Not Exist";
            public const string IDENTITY_TYPE_NOT_EXIST = "Identity Type Not Exist";
            public const string EMPLOYEE_DOCUMENT_RECORD_NOT_EXIST = "Employee Document Record Not Exist";
            public const string EMPLOYEE_DOCUMENT_ALREADY_EXIST = "Employee Document Already Exist";
            public const string INVALID_FILETYPE = "Invalid FileType";
            public const string IDENTITY_TYPE_IS_NOT_DELETEABLE = "Identity Type Document Is not Deletable";
            public const string ADDRESS_ALREADY_EXIST = "Employee Address Already Exist";
            public const string ADDRESS_RECORD_NOT_EXIST = "Employee Address Record Not Exist";
            public const string BANK_RECORD_NOT_EXIST = "Bank Record Not Exist";
            public const string HEALTH_RECORD_NOT_EXIST = "Healths Record Not Exist";
            public const string JOB_DETAIL_NOT_IN_SYSTEM = "Job Detail not found in the system";
            public const string SALARY_STRUCTURE_DETAIL_NOT_IN_SYSTEM = "Salary Structure  not found in the system";
            public const string UNAUTHORIZE_ACCESS_RECORD = "Unauthorised Access";
            public const string SALARY_ALLOWANCE_LIST_EMPTY = "Please Select Atleast One Salary Allowance";
            public const string PACKAGE_LIST_EMPTY = "Please Select Atleast One Package";
            public const string DUPLICATE_ALLOWANCE_FOUND_IN_LIST = "Duplicate Allowance are found in list";
            public const string UNABLE_TO_SAVE_RECORD = "Unable To Save Salary Structure Record";
            public const string EMPLOYEE_CANT_SAVE_MOBILE_NUMBER = "Employee can not Update Mobile No.";
            public const string DATE_IN_BETWEEN = "RFP Submission Date must be between RFP Issue Date and RFP Last Date.";
            public const string AnnualIncome_CTC = "Annual Income_CTC is required when Job Joined is true";
            public const string EmploymentStartDate = "Employment Start Date is required when Job Joined is true";
            public const string USERALREADYEXIST = "User Already Exist";
            public const string INVALID_RECORD = "Invalid Record";
            public const string DUPLICATE_LABEL_NAME = "Duplicate Label Name";


            //// For Subject
            public const string OBT_THMAX = "Error : Obtain mark grater then Theory Max No. !";
            public const string OBT_PRMAX = "Error : Practical mark grater then Practical Max No. !";
            public const string OBT_SESS = "Error : Sessional mark grater then Sessional Max No. !";

            public const string PLACEMENT_MONTH_YEAR_ALREADY_EXIST = "Record Already Exist For {0} And {1}";
            public const string PLACEMENT_CANNOT_ADD_NEW_MONTH_RECORD = "Cannot Add New Month Record";
            public const string NO_PERMISSION_APPLY = "No Any Permission Added Yet";
            public const string INVALID_CAPTCHA = "Invalid Captcha";

            public const string INVALID_GATEWAY_TYPE = "Invalid Gateway Type Name";
        }
    }
}
