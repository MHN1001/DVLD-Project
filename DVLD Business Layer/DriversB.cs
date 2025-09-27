using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLD_Data_Access_Layer;

namespace DVLD_Business_Layer
{
    public class ClsDriver
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public ClsPerson Personinfo { get; set; }
        public int CreatedByUserID { get; set; }
        public ClsUser useerinfo  { get; set; }
        private DateTime CreatedDate { get; set; }


        public ClsDriver()
        {
            this.DriverID = 0;
            this.PersonID = 0;
            this.CreatedByUserID = 0;
            this.CreatedDate = DateTime.Now;
        }

        private ClsDriver(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            this.DriverID = driverID;
            this.PersonID = personID;
            this.Personinfo = ClsPerson.FindPersonbyID(personID);    
            this.CreatedByUserID = createdByUserID;
            this.useerinfo = ClsUser.FindUserByID(createdByUserID);
            this.CreatedDate = createdDate;
        }

        public static ClsDriver FindByDriverID(int DriverID)
        {

            int PersonID = -1; int CreatedByUserID = -1; DateTime CreatedDate = DateTime.Now;

            if(ClsDriverDA.GetDriverInfoByDriverID(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))

                return new ClsDriver(DriverID, PersonID, CreatedByUserID, CreatedDate);
            else
                return null;

        }


        public bool AddNewDriver()
        {
            this.DriverID = ClsDriverDA.AddingDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);

            return this.DriverID > 0;
        }
        public static DataTable GetAllDrivers()
        {
            return ClsDriverDA.GetAllDrivers();
        }
        //public static DataTable GetDriversByOrder(string TargetField, string Value = null)
        //{
        //    switch(TargetField.ToUpper().Trim())
        //    {

        //        case "DRIVER ID":
        //        {
        //            return ClsDriverDA.GetDriverByDiriverID(Value);
        //        }

        //        case "PERSON ID":
        //        {
        //            return ClsDriverDA.GetDriverByPersonID(Value);
        //        }

        //        case "NATIONAL NO":
        //        {
        //            return ClsDriverDA.GetDriverByNationaNO(Value);
        //        }

        //        case "FULL NAME":
        //        {
        //            return ClsDriverDA.GetDriverByFullName(Value);
        //        }

        //        default:
        //        {
        //            return GetAllDrivers();
        //        }
        //    }
        //}

        public static int GetDriverIDByApplicationID(int AppID)
        {
            return ClsDriverDA.GetDriverIDByApplicationID(AppID);
        }

        public static int GetDriverIDByLocalLocenseID(int L_LicenseID)
        {
            return ClsDriverDA.GetDriverIDByLocalLocenseID(L_LicenseID);
        }
    }
}
