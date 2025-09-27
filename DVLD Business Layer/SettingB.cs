using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;
using System.Data;

namespace DVLD_Business_Layer
{
    public class clsSetting
    {
        public static DataTable GetCountries()
        {
            return ClsSettingDA.GetAllCountries();
        }
    }
}
