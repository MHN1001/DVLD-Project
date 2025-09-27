using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;
using System.Data;

namespace DVLD_Business_Layer
{
    public class ClsApplicationType
    {
        public int ApplicationTypeID { get; set; }
        public string Title { get; set; }
        public float Fees { get; set; }


        public static DataTable GetAllApplicationTypes()
        {
            return ClsApplicationTypeDA.GetAllApplicationTypes();
        }

        private ClsApplicationType(int ApplicationTypeID, string Title, float Fees)
        {
            this.ApplicationTypeID = ApplicationTypeID;
            this.Title = Title;
            this.Fees = Fees;
        }

        public static ClsApplicationType FindApplicationTypeByID(int ApplicationTypeID)
        {
            string _Title = "";
            float _Fees = -1;

            if(ClsApplicationTypeDA.FindApplicationTypeByID(ApplicationTypeID, ref _Title, ref _Fees))

            {
                return new ClsApplicationType(ApplicationTypeID, _Title, _Fees);
            }
            else
                return null;
        }

        public static float GetApplicationTypeFeesByID(int ApplicationTypeID)
        {
            return  ClsApplicationTypeDA.GetApplicationTypeFeesByID(ApplicationTypeID);
        }

        public  static string GetApplicationTypeNameByID(int ApplicationTypeID)
        {
            return ClsApplicationTypeDA.GetApplicationTypeNameByID(ApplicationTypeID);
        }

        public bool Update()
        {
            if(ClsApplicationTypeDA.UpdateApplicationType(this.ApplicationTypeID, this.Title, this.Fees))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
