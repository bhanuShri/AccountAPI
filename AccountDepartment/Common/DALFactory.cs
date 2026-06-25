using DATAKONNECT;
using Microsoft.AspNetCore.Builder.Extensions;

namespace AccountDepartment.Common
{
    public sealed class DALFactory
    {
        private DALFactory()
        {

        }

        /// <summary>
        /// DAL Factory object
        /// </summary>
        public static DALFactory Instance
        {
            get
            {
                return new DALFactory();
            }
        }

        public DALMiddleware objDALMiddleware
        {
            get
            {
                return new DALMiddleware();
            }
        }



        public DALMaster objDALMaster
        {
            get
            {
                return new DALMaster();
            }

        }
    }
}
