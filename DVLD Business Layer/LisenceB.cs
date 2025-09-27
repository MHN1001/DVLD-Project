using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;
using System.Data;
using static DVLD_Business_Layer.ClsPerson;
using static DVLD_Business_Layer.ClsUser;

namespace DVLD_Business_Layer
{
    public class ClsLisence
    {

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public CLsApplication applicationinfo { get; set; }
        public int DriverID { get; set; }
        public ClsDriver driverinfo { get; set; }
        public int LicenseClassID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float PaidFees { get; set; }
        public bool IsActive { get; set; }
        public bool IsDetained { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUserID { get; set; }
        ClsUser userinfo { get; set; }

        public enum enMode { Add, Update };
        public enMode _Mode;

        public ClsLisence()
        {
            this.LicenseID = 0;
            this.ApplicationID = 0;
            this.DriverID = 0;
            this.LicenseClassID = 0;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = new DateTime();
            this.Notes = string.Empty;
            this.IsActive = false;
            this.IsDetained = false;
            this.IssueReason = 0;
            this.CreatedByUserID = 0;

            _Mode = enMode.Add;
        }

        private ClsLisence(int licenseID, int applicationID, int driverID,
                           int licenseClassID, DateTime issueDate, DateTime expirationDate,
                           string notes, float paidFees, bool isActive, bool IsDetained, byte issueReason,
                           int createdByUserID)
        {
            this.LicenseID = licenseID;
            this.ApplicationID = applicationID;
            this.applicationinfo = CLsApplication.FindApplicationByID(this.ApplicationID);
            this.DriverID = driverID;
            this.driverinfo = ClsDriver.FindByDriverID(this.DriverID);
            this.LicenseClassID = licenseClassID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.Notes = notes;
            this.PaidFees = paidFees;
            this.IsActive = isActive;
            this.IsDetained = IsDetained;
            this.IssueReason = issueReason;
            this.CreatedByUserID = createdByUserID;
            this.userinfo = ClsUser.FindUserByID(licenseID);

            _Mode = enMode.Update;
        }








        public static ClsLisence FindLicenseByLicenseID(int licenseID)
        {
            int _applicationID = -1, _driverID = -1, _licenseClassID = -1, _createdByUserID = -1;
            DateTime _issueDate = new DateTime(), _expirationDate = new DateTime();
            string _notes = string.Empty;
            float _PaidFees = -1;
            bool _isActive = false, _IsDetained = false;
            byte _issueReason = 0;

            if(ClsLisenceDA.FindLicenseByLicenseID(licenseID, ref _applicationID, ref _driverID, ref _licenseClassID, ref _issueDate,
                                                  ref _expirationDate, ref _notes, ref _PaidFees, ref _isActive, ref _IsDetained, ref _issueReason, ref _createdByUserID))
            {
                return new ClsLisence(licenseID, _applicationID, _driverID, _licenseClassID, _issueDate, _expirationDate
                                      , _notes, _PaidFees, _isActive, _IsDetained, _issueReason, _createdByUserID);
            }
            else return null;
        }
        public static int CheckIfTheApplicantHasAlreadyActiveLicense(int LicenseClassID, int ApplicantID)
        {
            return ClsLisenceDA.CheckIfTheApplicantHasAlreadyActiveLicense(LicenseClassID, ApplicantID);
        }
        private bool AddNewLicense()
        {
            this.LicenseID = ClsLisenceDA.AddNewLicense(this.ApplicationID, this.DriverID,
                                                         this.LicenseClassID, this.IssueDate, this.ExpirationDate,
                                                         this.Notes, this.PaidFees, this.IsActive, this.IsDetained, this.IssueReason,
                                                         this.CreatedByUserID);


            return this.LicenseID > 0;
        }
        private bool UpdateLicense()
        {
            return ClsLisenceDA.UpdateLicense(this.LicenseID, this.IsActive, this.IsDetained, this.IssueReason);
        }
        public bool saveLicense()
        {
            switch(_Mode)
            {
                case enMode.Add:
                {
                    if(AddNewLicense())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                }
                case enMode.Update:
                {
                    return UpdateLicense();
                }
            }
            return false;
        }
        public static bool CheckIfLicenseIsExpired(int licenseID)
        {
            return ClsLisenceDA.CheckIfLicenseIsExpired(licenseID);
        }
        public static int GetLicenseIDByApplicationID(int AppID)
        {
            return ClsLisenceDA.GetLicenseIDByApplicationID(AppID);
        }

        public static int GetLicenseIDByDetainID(int DetainID)
        {
            return ClsLisenceDA.GetLicenseIDByDetainID(DetainID);
        }


        public static bool IsLicenseExistByID(int licenseID)
        {
            return ClsLisenceDA.IsLicenseExistByID(licenseID);
        }

        public static bool CheckIfLicenseISActive(int licenseID)
        {
            return ClsLisenceDA.CheckIfLicenseISActive(licenseID);
        }


        public static bool CheckIfLicenseIfIsDetained(int licenseID)
        {
            return ClsLisenceDA.CheckIfLicenseIfIsDetained(licenseID);
        }



        public static DataTable GetLocalLicensesListHistoryByPersonID(int PersonID)
        {
            return ClsLisenceDA.GetLocalLicensesListHistoryByPersonID(PersonID);
        }

        public bool DeactivateCurrentLicense()
        {
            return ( ClsLisenceDA.DeactivateLicense(this.LicenseID) );
        }

        public ClsLisence RenewLicense(string Notes, int CreatedByUserID)
        {
            CLsApplication RenewLicense_LicenseAppObj = new CLsApplication();

            RenewLicense_LicenseAppObj.ApplicantPersonID = driverinfo.PersonID;
            RenewLicense_LicenseAppObj.ApplicationTypeID = 2; //Renew Driving License Service
            RenewLicense_LicenseAppObj.ApplicationStatus = 3; //Completed
            RenewLicense_LicenseAppObj.PaidFees = ClsApplicationType.GetApplicationTypeFeesByID(RenewLicense_LicenseAppObj.ApplicationTypeID);

            RenewLicense_LicenseAppObj.CreatedBaseAppByUserID = CreatedByUserID;

            if(!RenewLicense_LicenseAppObj.Save())
            {
                return null;
            }


            ClsLisence NewLicenseObj = new ClsLisence();


            NewLicenseObj.ApplicationID = RenewLicense_LicenseAppObj.ApplicationID;
            NewLicenseObj.DriverID = this.DriverID;
            NewLicenseObj.LicenseClassID = this.LicenseClassID;
            NewLicenseObj.IssueDate = DateTime.Now;
            NewLicenseObj.ExpirationDate = NewLicenseObj.IssueDate.AddYears(ClsLisenceClass.GetLicenseClassValidityByLicenseClassID(NewLicenseObj.LicenseClassID));
            NewLicenseObj.Notes = Notes;
            NewLicenseObj.PaidFees = ClsLisenceClass.GetLicenseClassFeesByID(NewLicenseObj.LicenseClassID);//RenewLicense_LicenseAppObj.PaidFees;
            NewLicenseObj.IsActive = true;
            NewLicenseObj.IsDetained = false;
            NewLicenseObj.IssueReason = 2; // 2 = Renew
            NewLicenseObj.CreatedByUserID = CreatedByUserID;


            if(!NewLicenseObj.saveLicense())
            {
                RenewLicense_LicenseAppObj.DeleteApplication();
                return null;
            }

            DeactivateCurrentLicense();

            return NewLicenseObj;
        }
        public int Detain(float FineFees, int CreatedByUserID)
        {
            ClsDetainedLisence DetainedLicenseObj = new ClsDetainedLisence();

            DetainedLicenseObj.LicenseID = this.LicenseID;
            DetainedLicenseObj.DetainDate = DateTime.Now;
            DetainedLicenseObj.FineFees = FineFees;
            DetainedLicenseObj.CreatedByUserID = CreatedByUserID;
            DetainedLicenseObj.IsReleased = false;
            DetainedLicenseObj.ReleaseDate = new DateTime();
            DetainedLicenseObj.ReleasedByUserID = 0;
            DetainedLicenseObj.ReleaseApplicationID = 0;


            if(!DetainedLicenseObj.save())
            {
                return -1;
            }

            this.IsActive = false;
            this.IsDetained = true;

            if(!this.saveLicense())
            {
                DetainedLicenseObj.DeleteDetainedLicenese();
                return -1;
            }

            return DetainedLicenseObj.DetainID;
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            CLsApplication ReleaseLicenseApplication = new CLsApplication();

            ReleaseLicenseApplication.ApplicantPersonID = driverinfo.PersonID;
            ReleaseLicenseApplication.ApplicationTypeID = 5; //Release License application
            ReleaseLicenseApplication.ApplicationStatus = 3; //Completed
            ReleaseLicenseApplication.PaidFees = ClsApplicationType.GetApplicationTypeFeesByID(ReleaseLicenseApplication.ApplicationTypeID);
            ReleaseLicenseApplication.CreatedBaseAppByUserID = ReleasedByUserID;

            if(!ReleaseLicenseApplication.Save())
            {
                return false;
            }

            ApplicationID = ReleaseLicenseApplication.ApplicationID;


            this.IsActive = true;
            this.IsDetained = false;

            if(!this.saveLicense())
            {
                ReleaseLicenseApplication.DeleteApplication();

                return false;
            }

            int DetainID = ClsDetainedLisence.GetDetainIDByLicenseID(this.LicenseID);

            ClsDetainedLisence DetainedLicenseObj = ClsDetainedLisence.FindDetainedLicenseByDetainID(DetainID);

            DetainedLicenseObj.IsReleased = true;
            DetainedLicenseObj.ReleaseDate = DateTime.Now;
            DetainedLicenseObj.ReleasedByUserID = ReleasedByUserID;
            DetainedLicenseObj.ReleaseApplicationID = ReleaseLicenseApplication.ApplicationID;

            if(!DetainedLicenseObj.save())
            {
                ReleaseLicenseApplication.DeleteApplication();
                this.IsActive = false;
                this.IsDetained = true;
                this.saveLicense();
                return false;
            }

            return true;

        }

        public ClsLisence Replace(int IssueReason, int CreatedByUserID)
        {
            CLsApplication ReplacementLicense_AppObj = new CLsApplication();

            ReplacementLicense_AppObj.ApplicantPersonID = this.driverinfo.PersonID;
            ReplacementLicense_AppObj.ApplicationTypeID = IssueReason; //for lost  = 3 or  for damage = 4
            ReplacementLicense_AppObj.ApplicationStatus = 3; //Completed
            ReplacementLicense_AppObj.PaidFees = ClsApplicationType.GetApplicationTypeFeesByID(ReplacementLicense_AppObj.ApplicationTypeID);
            ReplacementLicense_AppObj.CreatedBaseAppByUserID = CreatedByUserID;


            if(!ReplacementLicense_AppObj.Save())
            {
                return null;
            }

            ClsLisence NewLicenseObj = new ClsLisence();


            NewLicenseObj.ApplicationID = ReplacementLicense_AppObj.ApplicationID;
            NewLicenseObj.DriverID = this.DriverID;
            NewLicenseObj.LicenseClassID = this.LicenseClassID;
            NewLicenseObj.IssueDate = DateTime.Now;
            NewLicenseObj.ExpirationDate = NewLicenseObj.IssueDate.AddYears(ClsLisenceClass.GetLicenseClassValidityByLicenseClassID(NewLicenseObj.LicenseClassID));
            NewLicenseObj.Notes = this.Notes;
            NewLicenseObj.PaidFees = ClsLisenceClass.GetLicenseClassFeesByID(NewLicenseObj.LicenseClassID);
            NewLicenseObj.IsActive = true;
            NewLicenseObj.IsDetained = false;
            NewLicenseObj.IssueReason = (byte)IssueReason;
            NewLicenseObj.CreatedByUserID = CreatedByUserID;

            if(!NewLicenseObj.saveLicense())
            {
                ReplacementLicense_AppObj.DeleteApplication();
                return null;
            }

            DeactivateCurrentLicense();

            return NewLicenseObj;
        }
    }
}
