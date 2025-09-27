using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;
using System.Data;

namespace DVLD_Business_Layer
{
    public class ClsLisenceClass
    {
        public static DataTable GetLicenseClasses()
        {
            return ClsLisenceClassDa.GetLicenseClassesNames();
        }

        public static int GetLicenseClassValidityByLicenseClassID(int LicenseClassID)
        {
            return ClsLisenceClassDa.GetLicenseClassValidityByLicenseClassID(LicenseClassID);
        }

        public static int GetLicenseClassIDByLicenseClassName(string LicenseClassName)
        {
            return ClsLisenceClassDa.GetLicenseClassIDByLicenseClassName(LicenseClassName);
        }

        public static int GetLicenseClassIDByL_D_LicenseAppID(int L_D_LicenseAppID)
        {
            return ClsLisenceClassDa.GetLicenseClassIDByL_D_LicenseAppID(L_D_LicenseAppID);
        }

        public static string GetLicenseClassNameByLicenseClassID(int LicenseClassID)
        {
            return ClsLisenceClassDa.GetLicenseClassNameByLicenseClassID(LicenseClassID);
        }

        public static float GetLicenseClassFeesByID(int LicenseClassID)
        {
            return ClsLisenceClassDa.GetLicenseClassFeesByID(LicenseClassID);
        }
    }
}
