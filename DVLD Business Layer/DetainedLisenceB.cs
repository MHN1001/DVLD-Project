using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLD_Data_Access_Layer;

namespace DVLD_Business_Layer
{
    public class ClsDetainedLisence
    {
        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public ClsLisence LicenseInfo { get; set; }     
        public DateTime DetainDate { get; set; }
        public float FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public ClsUser TheCreateuserinfo { get; set; }

        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public ClsUser TheReleaseduserinfo { get; set; }
        public int ReleaseApplicationID { get; set; }
        public CLsApplication AppInfo { get; set; }

        private enum enMode { Add, Update };
        private enMode _Mode;

        public ClsDetainedLisence()
        {
            this.DetainID = 0;
            this.LicenseID = 0;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = 0;
            this.IsReleased = false;
            this.ReleaseDate = new DateTime();
            this.ReleasedByUserID = 0;
            this.ReleaseApplicationID = 0;

            _Mode = enMode.Add;

        }

        private ClsDetainedLisence(int detainID, int licenseID, DateTime detainDate,
                                   float fineFees, int createdByUserID, bool isReleased, DateTime releaseDate,
                                   int releasedByUserID, int releaseApplicationID)
        {
            this.DetainID = detainID;
            this.LicenseID = licenseID;
            this.LicenseInfo =  ClsLisence.FindLicenseByLicenseID(licenseID);
            this.DetainDate = detainDate;
            this.FineFees = fineFees;
            this.CreatedByUserID = createdByUserID;
            this.TheCreateuserinfo = ClsUser.FindUserByID(createdByUserID);
            this.IsReleased = isReleased;
            this.ReleaseDate = releaseDate;
            this.ReleasedByUserID = releasedByUserID;
            this.TheReleaseduserinfo = ClsUser.FindUserByID(releasedByUserID);
            this.ReleaseApplicationID = releaseApplicationID;
            this.AppInfo = CLsApplication.FindApplicationByID(releaseApplicationID);
            

            _Mode = enMode.Update;
        }





        public static ClsDetainedLisence FindDetainedLicenseByDetainID(int detainID)
        {
            int _licenseID = -1, _createdByUserID = -1, _releasedByUserID = -1, _releaseApplicationID = -1;
            DateTime _detainDate = new DateTime(), _releaseDate = new DateTime();
            float _fineFees = -1;
            bool _isReleased = false;

            if(ClsDetainedLisenceDA.FindDetainedLicenseByDetainID(detainID, ref _licenseID, ref _detainDate,
                                                               ref _fineFees, ref _createdByUserID,
                                                               ref _isReleased, ref _releaseDate, ref _releasedByUserID,
                                                               ref _releaseApplicationID))

            {
                return new ClsDetainedLisence(detainID, _licenseID, _detainDate, _fineFees, _createdByUserID, _isReleased
                                               , _releaseDate, _releasedByUserID, _releaseApplicationID);
            }
            else return null;
        }
        public static int GetDetainIDByLicenseID(int licenseID)
        {
            return ClsDetainedLisenceDA.GetDetainIDByLicenseID(licenseID);
        }
        private bool AddDetainedLicense()
        {
            this.DetainID = ClsDetainedLisenceDA.AddNewLicense(this.LicenseID, this.DetainDate,
                                                               this.FineFees, this.CreatedByUserID, this.IsReleased);

            return this.DetainID > 0;
        }
        private bool UpdateDetainedLicense()
        {
            return ClsDetainedLisenceDA.UpdateDetainedLicense(this.DetainID, this.IsReleased, this.ReleaseDate,
                                                              this.ReleasedByUserID, this.ReleaseApplicationID);
        }
        public static bool DeleteDetainedLicenese(int DetainID)
        {
            return ClsDetainedLisenceDA.DeleteDetainedLicenese(DetainID);
        }

        public bool DeleteDetainedLicenese()
        {
            return ClsDetainedLisenceDA.DeleteDetainedLicenese(this.DetainID);
        }


        public bool save()
        {
            switch(_Mode)
            {
                case enMode.Add:
                {
                    if(AddDetainedLicense())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                }
                case enMode.Update:
                {
                    return UpdateDetainedLicense();
                }
            }
            return false;
        }
        public static int CheckTheSelectedLicenseIsAlreadyDetained(int licenseID)
        {
            //if return  > 0 that means the selected  license already detained
            return ClsDetainedLisenceDA.CheckTheSelectedLicenseIsAlreadyDetained(licenseID);
        }
        public static DataTable GetAllDetainedLicenses()
        {
            return ClsDetainedLisenceDA.GetAllDetainedLicenses();
        }
        public static DataTable GetAllDetainedByIsReleaseStatus(bool IsReleased)
        {
            return ClsDetainedLisenceDA.GetAllDetainedByIsReleaseStatus(IsReleased);
        }
        public static DataTable GetDetainedLicenseByOrder(string TargetField, string Value = null)
        {
            switch(TargetField.ToUpper().Trim())
            {

                case "DETAIN ID":
                {
                    return ClsDetainedLisenceDA.GetDetainedLicenseByDetainID(Value);
                }

                case "NATIONAL NO":
                {
                    return ClsDetainedLisenceDA.GetAllDetainedByNationalNo(Value);
                }

                case "FULL NAME":
                {
                    return ClsDetainedLisenceDA.GetAllDetainedByFullName(Value);
                }

                case "RELEASE APPLICATION ID":
                {
                    return ClsDetainedLisenceDA.GetAllDetainedByReleaseApp_ID(Value);
                }

                default:
                {
                    return GetAllDetainedLicenses();
                }
            }
        }
    }
}
