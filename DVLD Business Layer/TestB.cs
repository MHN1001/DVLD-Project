using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLD_Data_Access_Layer;

namespace DVLD_Business_Layer
{
    public class ClsTest
    {
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        ClsTestAppointment testAppointmentinfo { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }


        public enum enMode { Add, Update };
        public enMode _Mode;

        public ClsTest()
        {
            this.TestID = 0;
            this.TestAppointmentID = 0;
            this.TestResult = false;
            this.Notes = string.Empty;
            this.CreatedByUserID = 0;

            _Mode = enMode.Add;
        }

        private ClsTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            this.TestID = testID;
            this.TestAppointmentID = testAppointmentID;
            this.testAppointmentinfo = ClsTestAppointment.FindTestAppointmentByID(testAppointmentID);
            this.TestResult = testResult;
            this.Notes = notes;
            this.CreatedByUserID = createdByUserID;

            _Mode = enMode.Update;
        }

        public static ClsTest FindLastTestPerPersonAndLicenseClass
                                                                  (int PersonID, int LicenseClassID,
                                                                   ClsTestType.enTestType TestTypeID)
        {
            int TestID = -1;
            int TestAppointmentID = -1;
            bool TestResult = false; string Notes = ""; int CreatedByUserID = -1;

            if(ClsTestDA.GetLastTestByPersonAndTestTypeAndLicenseClass
                                                                      (PersonID, LicenseClassID, (int)TestTypeID,
                                                                       ref TestID,
                                                                       ref TestAppointmentID,
                                                                       ref TestResult,
                                                                       ref Notes,
                                                                       ref CreatedByUserID))

                return new ClsTest(TestID,
                                   TestAppointmentID, TestResult,
                                   Notes,
                                   CreatedByUserID);
            else
                return null;

        }
        public static ClsTest FindTestByTestAppointmentID(int TestAppointmentID)
        {
            int TestID = -1;
            bool TestResult = false; string Notes = ""; int CreatedByUserID = -1;

            if(ClsTestDA.FindTestByTestAppointmentID
                                               (TestAppointmentID,
                                                ref TestID,
                                                ref TestResult,
                                                ref Notes,
                                                ref CreatedByUserID))

                return new ClsTest(TestID,
                                   TestAppointmentID, TestResult,
                                   Notes,
                                   CreatedByUserID);
            else
                return null;

        }
        public bool AddNewTest()
        {
            this.TestID = ClsTestDA.AddNewTest(this.TestAppointmentID, this.TestResult,
                                               this.Notes, this.CreatedByUserID);

            return this.TestID > 0;
        }

        public static bool CheckIfApplicantPersonPassedTheTestSuccesfully(int TestAppointmentID)
        {
            return ClsTestDA.CheckIfApplicantPersonPassedTheTestSuccesfully(TestAppointmentID);
        }

        public static bool CheckIfThereIsATestByTestAppointmetID(int TestAppointmentID)
        {
            return ClsTestDA.CheckIfThereIsATestByTestAppointmetID(TestAppointmentID);
        }

        public static bool checkIfThePersonPassedAllTestsSuccessfully(int ApplicantPersonID)
        {
            return ClsTestDA.checkIfThePersonPassedAllTestsSuccessfully(ApplicantPersonID);
        }


        public static bool IsPassedTheTestSucessfully(int L_D_LicenseAppID, int TestTypeID)
        {
            return ClsTestDA.IsPassedTheTestSucessfully(L_D_LicenseAppID, TestTypeID);
        }

        private bool UpdateTest()
        {
            return ClsTestDA.UpdateTest(this.TestID, this.Notes);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.Add:
                {
                    if(AddNewTest())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                }
                case enMode.Update:
                {
                    return UpdateTest();
                }
            }
            return false;
        }
    }
}
