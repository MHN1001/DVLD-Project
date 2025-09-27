using System;
using System.Data;
using DVLD_Data_Access_Layer;

namespace DVLD_Business_Layer
{
    public class ClsTestAppointment
    {
        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public ClsLocalDrivingLisenceApplication L_d_Licenseinfo { get; set; }
        public DateTime AppointmentDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public  ClsUser userinfo { get; set; }

        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public CLsApplication R_appInfo { get; set; }


        public enum enMode { Add, Update };
        public enMode _Mode;

        public ClsTestAppointment()
        {
            this.TestAppointmentID = 0;
            this.TestTypeID = 0;
            this.LocalDrivingLicenseApplicationID = 0;
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = 0;
            this.IsLocked = false;
            this.RetakeTestApplicationID = 0;

            _Mode = enMode.Add;
        }

        private ClsTestAppointment(int testAppointmentID, int testTypeID, int localDrivingLicenseApplicationID,
                                   DateTime appointmentDate, float paidFees, int createdByUserID, bool isLocked,
                                   int retakeTestApplicationID)
        {
            this.TestAppointmentID = testAppointmentID;
            this.TestTypeID = testTypeID;
            this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.L_d_Licenseinfo = ClsLocalDrivingLisenceApplication.FindLocalApplicatoin(localDrivingLicenseApplicationID);

            this.AppointmentDate = appointmentDate;
            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;
            this.userinfo = ClsUser.FindUserByID(createdByUserID);
            this.IsLocked = isLocked;
            this.RetakeTestApplicationID = retakeTestApplicationID;
            this.R_appInfo = CLsApplication.FindApplicationByID(retakeTestApplicationID);

            this._Mode = enMode.Update;
        }


        public static ClsTestAppointment FindTestAppointmentByID(int testAppointmentID)
        {
            int _TestTypeID = 0;
            int _LocalDrivingLicenseApplicationID = 0;
            DateTime _AppointmentDate = new DateTime();
            float _PaidFees = 0;
            int _CreatedByUserID = 0;
            bool _IsLocked = false;
            int _RetakeTestApplicationID = 0;

            if(ClsTestAppointmentDA.FindTestAppointmentByID(testAppointmentID, ref _TestTypeID, ref _LocalDrivingLicenseApplicationID,
                                                           ref _AppointmentDate, ref _PaidFees, ref _CreatedByUserID, ref _IsLocked,
                                                           ref _RetakeTestApplicationID))
            {
                return new ClsTestAppointment(testAppointmentID, _TestTypeID, _LocalDrivingLicenseApplicationID,
                                                            _AppointmentDate, _PaidFees, _CreatedByUserID, _IsLocked,
                                                            _RetakeTestApplicationID);
            }
            else
                return null;
        }


        public static DataTable GetTestAppointmentsDataTableBy_L_D_LicenseAppID_And_TestTypeID(int LocalDrivingLicenseApplicationID, int TestTypeId)
        {
            return ClsTestAppointmentDA.GetTestAppointmentsDataTableBy_L_D_LicenseAppID_And_TestTypeID(LocalDrivingLicenseApplicationID, TestTypeId);
        }


        private bool AddTestAppointment()
        {
            this.TestAppointmentID = ClsTestAppointmentDA.AddTestAppointment(this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                                                                             this.AppointmentDate, this.PaidFees,
                                                                             this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);


            return this.TestAppointmentID > 0;
        }
        private bool UpdateTestAppintment()
        {
            return ClsTestAppointmentDA.UpdateTestAppintment(this.TestAppointmentID, this.AppointmentDate);
        }
        public bool SaveTestAppointment()
        {
            switch(_Mode)
            {
                case enMode.Add:
                {
                    if(AddTestAppointment())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                }
                case enMode.Update:
                {
                    return UpdateTestAppintment();
                }
            }
            return false;
        }



        public static bool ISThereIsTestAppointments(int L_D_LicenseAppID, int TestTypeID)
        {
            return ClsTestAppointmentDA.ISThereIsTestAppointments(L_D_LicenseAppID, TestTypeID);
        }


        //public static bool LockTheTestAppointmentAfterPassedTheTest(int testAppointmentID)
        //{
        //    return ClsTestAppointmentDA.LockTheTestAppointmentAfterPassedTheTest(testAppointmentID);
        //}

        public static bool IsTestAppointmentIsLocked(int testAppointmentID)
        {
            return ClsTestAppointmentDA.IsTestAppointmentIsLocked(testAppointmentID);
        }
    }
}
