using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLD_Data_Access_Layer;

namespace DVLD_Business_Layer
{
    public class CLsApplication
    {
        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public ClsPerson PersonInfo { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public  ClsApplicationType ApplicationTypeinfo { get; set; }
        public byte ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get;set;  }
        public float PaidFees { get; set; }
        public int CreatedBaseAppByUserID { get; set; }
        public ClsUser CreatedBaseAppinfo { get; set; }


        public enum enMode { Add, Update };
        public enMode _Mode;


        public CLsApplication()
        {
            this.ApplicationID = 0;
            this.ApplicantPersonID = 0;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = 0;
            this.ApplicationStatus = 0;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedBaseAppByUserID = -1;

            _Mode = enMode.Add;
        }

        private CLsApplication( int applicationID, int ApplicantPersonID, DateTime ApplicationDate,
                               int ApplicationTypeID, byte ApplicationStatus, DateTime LastStatusDate, float PaidFees,
                               int CreatedByUserID)
        {
            this.ApplicationID = applicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedBaseAppByUserID = CreatedByUserID;

            _Mode = enMode.Update;
        }

        public static CLsApplication FindApplicationByID(int applicationID)
        {

            int _ApplicantPersonID = -1, _ApplicationTypeID = -1, _CreatedByUserID = -1;
            DateTime _ApplicationDate = new DateTime(), _LastStatusDate = new DateTime();
            byte _ApplicationStatus = 0;
            float _PaidFees = -1;


            if(ClsApplicationDA.FindApplicationByID(applicationID, ref _ApplicantPersonID, ref _ApplicationDate
                                                   , ref _ApplicationTypeID, ref _ApplicationStatus, ref _LastStatusDate, ref _PaidFees
                                                   , ref _CreatedByUserID))

            {
                return new CLsApplication(applicationID, _ApplicantPersonID, _ApplicationDate
                                                   , _ApplicationTypeID, _ApplicationStatus, _LastStatusDate, _PaidFees
                                                   , _CreatedByUserID);
            }
            else
                return null;
        }


        public static int CheckIfApplicantHasAlreadyTheChoosenAppLicationType(int ApplicantID, int ApplicationTypeID)
        {
            return ClsApplicationDA.CheckIfApplicantHasAlreadyTheChoosenAppLicationType(ApplicantID, ApplicationTypeID);
        }
        public static bool CheckIfApplicationInNewMode(int ApplicationID)
        {
            return ClsApplicationDA.CheckIfApplicationInNewMode(ApplicationID);
        }

        //Delete Application After Delete Local Driving License App
        public static bool DeleteApplication(int ApplicationID)
        {
            return ( ClsApplicationDA.DeleteApplication(ApplicationID) );
        }

        public  bool DeleteApplication()
        {
            return ( ClsApplicationDA.DeleteApplication(this.ApplicationID) );
        }

        //public int  GetAppIdByLicenseID(int LicenseID)
        //{

        //}
        private bool Add_Application()
        {
            //int ApplicationID = CheckIfApplicantHasAlreadyTheChoosenAppLicationType(this.ApplicantPersonID, this.ApplicationTypeID);
            //if(ApplicationID > 0)
            //{
            //    if(!CheckIfApplicationInNewMode(ApplicationID))
            //    {
            //       //WeCanAddNewApplication
            //    }
            //}

            this.ApplicationID = ClsApplicationDA.Add_Application(this.ApplicantPersonID, DateTime.Now
                                                                   , this.ApplicationTypeID, this.ApplicationStatus
                                                                   , DateTime.Now, this.PaidFees, this.CreatedBaseAppByUserID);

            return this.ApplicationID > 0;
        }
        private bool Update_Application()
        {
            return ClsApplicationDA.Update_Application(this.ApplicationID, this.ApplicationStatus, DateTime.Now);
        }

        public static bool UpdateApplicationWithoutObject(int ApplicationID, byte AppStatusOrder)
        {
            if(CheckIfApplicationInNewMode(ApplicationID))
            {
                return ClsApplicationDA.Update_Application(ApplicationID, AppStatusOrder, DateTime.Now); //2= canceled
            }
            else
                return false;
        }

        public static bool IsTheApplicationIsCanceled(int ApplicationID)
        {
            return ClsApplicationDA.IsTheApplicationIsCanceled(ApplicationID);
        }

        public bool Save()
        {
            switch(this._Mode)
            {
                case enMode.Add:
                {
                    return Add_Application();
                }

                case enMode.Update:
                {
                    return Update_Application();
                }
                default: return false;
            }



        }
        public static float GetApplicationFeesByL_D_LAppID(int L_d_licenseAppID)
        {
            return ClsApplicationDA.GetApplicationFeesByL_D_LAppID(L_d_licenseAppID);
        }

        public static int GetApplicationIDBy_L_D_LicenseAppID(int L_d_licenseAppID)
        {
            return ClsApplicationDA.GetApplicationIDBy_L_D_LicenseAppID(L_d_licenseAppID);
        }


        public static int GetApplicationIDBy_L_D_LicenseID(int LocalLicenseID)
        {
            return ClsApplicationDA.GetApplicationIDBy_L_D_LicenseID(LocalLicenseID);
        }
    }
}
