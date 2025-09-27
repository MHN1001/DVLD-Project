using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLD_Data_Access_Layer;

namespace DVLD_Business_Layer
{
    public class ClsInternationalLicense : CLsApplication
    {
        public int InternationalLicenseID { get; set; }

        public int DriverID { get; set; }
        public ClsDriver Driverinfo { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int createdIntLicenseByUserID { get; set; }
        public ClsUser createdIntLicenseinfo { get; set; }


        public enum enMode { Add, Update };
        public enMode _Mode;

        public ClsInternationalLicense()
        {
            this.InternationalLicenseID = 0;
            this.ApplicationID = 0;
            this.DriverID = 0;
            this.IssuedUsingLocalLicenseID = 0;
            this.IssueDate = new DateTime();
            this.ExpirationDate = new DateTime();
            this.IsActive = false;
            this.createdIntLicenseByUserID = 0;



            _Mode = enMode.Add;
        }

        private ClsInternationalLicense(int applicationID, int ApplicantPersonID, DateTime ApplicationDate,
                               int ApplicationTypeID, byte ApplicationStatus, DateTime LastStatusDate, float PaidFees,
                               int CreatedBaseAppByUserID,

                           int InternationalLicenseID, int driverID,
                           int IssuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate,
                           bool isActive, int createdIntLicenseByUserID)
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


            this.InternationalLicenseID = InternationalLicenseID;
            this.DriverID = driverID;
            this.Driverinfo = ClsDriver.FindByDriverID(this.DriverID);
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IsActive = isActive;
            this.createdIntLicenseByUserID = createdIntLicenseByUserID;
            this.createdIntLicenseinfo = ClsUser.FindUserByID(createdIntLicenseByUserID);

            _Mode = enMode.Update;
        }


        public static ClsInternationalLicense FindInternationalLicenseByInternationalLicenseID(int InternationalLicenseID)
        {
            int _applicationID = -1, _driverID = -1, _IssuedUsingLocalLicenseID = -1, _createdintLicenseByUserID = -1;
            DateTime _issueDate = new DateTime(), _expirationDate = new DateTime();
            bool _isActive = false;

            if(ClsInternationalLisenceDA.FindInternationalLicenseByInternationalLicenseID(InternationalLicenseID, ref _applicationID, ref _driverID, ref _IssuedUsingLocalLicenseID, ref _issueDate,
                                                                                            ref _expirationDate, ref _isActive, ref _createdintLicenseByUserID))
            {

                CLsApplication application = CLsApplication.FindApplicationByID(_applicationID);

                if(application != null)
                {
                    return new ClsInternationalLicense(application.ApplicationID, application.ApplicantPersonID,
                                                       application.ApplicationDate, application.ApplicationTypeID,
                                                       application.ApplicationStatus, application.LastStatusDate,
                                                       application.PaidFees, application.CreatedBaseAppByUserID

                                                       , InternationalLicenseID, _driverID,
                                                       _IssuedUsingLocalLicenseID, _issueDate, _expirationDate,
                                                       _isActive, _createdintLicenseByUserID);

                }


            }
            return null;
        }

        private bool AddNewInternationalLicense()
        {
            this.InternationalLicenseID = ClsInternationalLisenceDA.AddNewInternationalLicense(this.ApplicationID, this.DriverID,
                                                                                               this.IssuedUsingLocalLicenseID,
                                                                                               this.IssueDate, this.ExpirationDate,
                                                                                               this.IsActive, this.createdIntLicenseByUserID);

            return this.InternationalLicenseID > 0;
        }
        public static DataTable GetAllInternationalLicenses()
        {
            return ClsInternationalLisenceDA.GetAllInternationalLicenses();
        }


        public bool Save()
        {

            base._Mode = (CLsApplication.enMode)_Mode;
            if(!base.Save())
                return false;

            switch(_Mode)
            {
                case enMode.Add:
                if(AddNewInternationalLicense())
                {

                    _Mode = enMode.Update;
                    return true;
                }
                else
                {
                    return false;
                }

                case enMode.Update:

                return false;

            }

            return false;
        }



        public static DataTable GetInternationalLicenseByOrder(string TargetField, string Value = null)
        {
            switch(TargetField.ToUpper().Trim())
            {

                case "INT LICENSE ID":
                {
                    return ClsInternationalLisenceDA.GetInternationalLicenseByInternationalLicenseID(Value);
                }

                case "APPLICATION ID":
                {
                    return ClsInternationalLisenceDA.GetInternationalLicenseByApplicationID(Value);
                }

                case "DRIVER ID":
                {
                    return ClsInternationalLisenceDA.GetInternationalLicenseByDriverID(Value);
                }

                case "LOCAL LICENSE ID":
                {
                    return ClsInternationalLisenceDA.GetInternationalLicenseByLoCalLicenseID(Value);
                }

                default:
                {
                    return GetAllInternationalLicenses();
                }
            }
        }
        public static DataTable GetInternationallLicensesListHistoryByPersonID(int PersonID)
        {
            return ClsInternationalLisenceDA.GetInternationallLicensesListHistoryByPersonID(PersonID);
        }

        public static int GetAnActiveIntLicenseIDByApplicationIDAndLocalLicenseID(int L_d_LicenseID)
        {
            int AppID = CLsApplication.GetApplicationIDBy_L_D_LicenseID(L_d_LicenseID);
            return ClsInternationalLisenceDA.GetAnActiveIntLicenseIDByApplicationIDAndLocalLicenseID(L_d_LicenseID, AppID);
        }
    }

}
