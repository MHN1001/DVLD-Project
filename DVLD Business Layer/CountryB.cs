using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;

namespace DVLD_Business_Layer
{
    public class clsCountryB
    {
        public static string GetCountryNameByCountryID(int CountryID)
        {
            return clsCountryDA.GetCountryNameByCountryID(CountryID);
        }

        public static int GetCountryIDByCountryName(string Countryname)
        {
            return clsCountryDA.GetCountryIDByCountryName(Countryname);
        }
    }
}
