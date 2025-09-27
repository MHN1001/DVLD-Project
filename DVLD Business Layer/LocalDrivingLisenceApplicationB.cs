using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;
namespace DVLD_Business_Layer
{
    public class ClsLocalDrivingLisenceApplication : CLsApplication
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }


        public enum enMode { Add, Update };
        public enMode _Mode;

        public ClsLocalDrivingLisenceApplication()
        {
            this.LocalDrivingLicenseApplicationID = 0;
            this.LicenseClassID = 0;

            this._Mode = enMode.Add;
        }

        private ClsLocalDrivingLisenceApplication(int applicationID, int ApplicantPersonID, DateTime ApplicationDate,
                                                  int ApplicationTypeID, byte ApplicationStatus, DateTime LastStatusDate, float PaidFees,
                                                  int CreatedBaseAppByUserID,



                                                   int localDrivingLicenseApplicationID,/* byte PassedTests,*/
                                                   int licenseClassID)
        {


            this.ApplicationID = applicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.PersonInfo = ClsPerson.FindPersonbyID(ApplicantPersonID);
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeinfo = ClsApplicationType.FindApplicationTypeByID(ApplicationTypeID);
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedBaseAppByUserID = CreatedBaseAppByUserID;
            this.CreatedBaseAppinfo = ClsUser.FindUserByID(CreatedBaseAppByUserID);



            this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;

            this.LicenseClassID = licenseClassID;


            _Mode = enMode.Update;
        }

        public static int GetApplicationIDBy_L_D_LicenseAppID(int localDrivingLicenseApplicationID)
        {
            return CLsLocalDrivingLisenceApplicationDA.GetApplicationID_ByLocalDrivingLisenceApplicationID(localDrivingLicenseApplicationID);
        }

        public static DataTable GetLocalApplicantionsTable()
        {
            return CLsLocalDrivingLisenceApplicationDA.GetLocalApplicantionsTable();
        }


        public static ClsLocalDrivingLisenceApplication FindLocalApplicatoin(int LocalApplicationID)
        {
            int _applicationID = -1; int _licenseClassID = -1;

            if(CLsLocalDrivingLisenceApplicationDA.FindLocalApplicationBylocalDrivingLicenseApplicationID(LocalApplicationID
                                                                                                          , ref _applicationID, ref _licenseClassID))
            {
                CLsApplication applicatinInfo = CLsApplication.FindApplicationByID(_applicationID);

                return new ClsLocalDrivingLisenceApplication(applicatinInfo.ApplicationID, applicatinInfo.ApplicantPersonID,
                                                             applicatinInfo.ApplicationDate, applicatinInfo.ApplicationTypeID,
                                                             applicatinInfo.ApplicationStatus, applicatinInfo.LastStatusDate,
                                                             applicatinInfo.PaidFees, applicatinInfo.CreatedBaseAppByUserID,

                                                              LocalApplicationID, _licenseClassID);
            }
            else
                return null;

        }

        //Add 
        public bool AddNew_L_D_LicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = CLsLocalDrivingLisenceApplicationDA.AddingLocalApplication(/*this.PassedTests,*/
                                                                                                               this.ApplicationID, this.LicenseClassID);

            return ( this.LocalDrivingLicenseApplicationID > 0 ? true : false );
        }

        //Befor Delete We Should Check Application If in New Mode Status
        public static bool DeleteApplication(int LocalDrivingLicenseApplicationID)
        {
            return ( CLsLocalDrivingLisenceApplicationDA.DeleteLocalDrivingLisenceApplication(LocalDrivingLicenseApplicationID) );
        }

        public bool Save()
        {

            //Because of inheritance first we call the save method in the base class,
            //it will take care of adding all information to the application table.
            base._Mode = (CLsApplication.enMode)_Mode;
            if(!base.Save())
                return false;


            //After we save the main application now we save the sub application.
            switch(_Mode)
            {
                case enMode.Add:
                if(AddNew_L_D_LicenseApplication())
                {

                    _Mode = enMode.Update;
                    return true;
                }
                else
                {
                    return false;
                }

                case enMode.Update:

                return true;

            }

            return false;
        }

        public static int CheckIfTheApplicantAlreadyHasApplicationWithTheSameLicenseClass(int Applicant, int LicenseClassID)
        {
            return CLsLocalDrivingLisenceApplicationDA.CheckIfTheApplicantAlreadyHasApplicationWithTheSameLicenseClass(Applicant, LicenseClassID);
        }

        public static int GetPersonIDBy_L_D_LicenseAppID(int L_D_LicenseAppID)
        {
            return CLsLocalDrivingLisenceApplicationDA.GetPersonIDBy_L_D_LicenseAppID(L_D_LicenseAppID);
        }

        public static int GetPassedTests(int L_D_LicenseAppID)
        {
            return CLsLocalDrivingLisenceApplicationDA.GetPassedTests(L_D_LicenseAppID);
        }

        public byte TotalTrialsPerTest(ClsTestType.enTestType TestTypeID)
        {
            return CLsLocalDrivingLisenceApplicationDA.TotalTrialsPerTest(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }


        public static byte TotalTrialsPerTest(int L_d_L_AppID, int TestTypeID)
        {
            return CLsLocalDrivingLisenceApplicationDA.TotalTrialsPerTest(L_d_L_AppID, TestTypeID);
        }

    }
}
