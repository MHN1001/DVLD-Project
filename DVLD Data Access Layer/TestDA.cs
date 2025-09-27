using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DVLD_Data_Access_Layer.Global;
namespace DVLD_Data_Access_Layer
{
    public class ClsTestDA
    {
        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass
                                                                      (int PersonID, int LicenseClassID, int TestTypeID, ref int TestID,
                                                                        ref int TestAppointmentID, ref bool TestResult,
                                                                        ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  top 1 Tests.TestID, 
                                           Tests.TestAppointmentID,
                                           Tests.TestResult, 
			                               Tests.Notes,
                                           Tests.CreatedByUserID,
                                           Applications.ApplicantPersonID
                              FROM LocalDrivingLicenseApplications INNER JOIN
                                         Tests INNER JOIN
                                         TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                         Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                WHERE        (Applications.ApplicantPersonID = @PersonID) 
                        AND (LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID)
                        AND ( TestAppointments.TestTypeID=@TestTypeID)
                ORDER BY Tests.TestAppointmentID DESC";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {

                    // The record was found
                    isFound = true;
                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    if(reader["Notes"] == DBNull.Value)

                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool FindTestByTestAppointmentID
                                                              (int TestAppointmentID, ref int TestID,
                                                               ref bool TestResult,
                                                                ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Tests.TestID
                                  , Tests.TestResult
	                               ,Tests.Notes
	                               ,Tests.CreatedByUserID

                                    FROM Tests
                                    INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                                    WHERE TestAppointments.TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {

                    // The record was found
                    isFound = true;

                    TestID = (int)reader["TestID"];
                    TestResult = (bool)reader["TestResult"];
                    if(reader["Notes"] == DBNull.Value)

                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewTest(int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            int TestID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into Tests(TestAppointmentID ,TestResult , Notes , CreatedByUserID)
                             values
                             (
                               @TestAppointmentID,
                               @TestResult,
					           case when @Notes = '' then null 
				                    else @Notes
							        end,
					        	@CreatedByUserID
                               )

                                UPDATE TestAppointments 
                                SET IsLocked = 1 WHERE TestAppointmentID = @TestAppointmentID;
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@TestResult", testResult);
            command.Parameters.AddWithValue("@Notes", notes);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    TestID = insertedID;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                TestID = 0;
            }
            finally
            {
                connection.Close();
            }

            return TestID;

        }
        public static bool CheckIfApplicantPersonPassedTheTestSuccesfully(int TestAppointmentID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT y= 'y'   
                             FROM  Tests
                             INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                             WHERE TestAppointments.TestAppointmentID = @TestAppointmentID
                             AND Tests.TestResult = 1 ";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

                reader.Close();
            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                ISFound = false;
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }
        public static bool CheckIfThereIsATestByTestAppointmetID(int TestAppointmentID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT y= 'y'   
                             FROM  Tests
                             INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                             WHERE TestAppointments.TestAppointmentID = @TestAppointmentID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

                reader.Close();
            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                ISFound = false;
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }
        public static bool checkIfThePersonPassedAllTestsSuccessfully(int ApplicantPersonID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Y='Y'   
                             FROM   LocalDrivingLicenseApplications
                             INNER JOIN Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                             WHERE Applications.ApplicantPersonID = @PersonID
                             AND LocalDrivingLicenseApplications.PassedTests = 3;";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", ApplicantPersonID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

                reader.Close();
            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                ISFound = false;
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }
        public static bool IsPassedTheTestSucessfully(int L_D_LicenseAppID, int TestTypeID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  Y='Y'       
                             FROM  Tests
                             INNER JOIN  TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                             INNER JOIN   LocalDrivingLicenseApplications ON TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                             WHERE TestAppointments.TestTypeID = @TestTypeID
                             AND
                             LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_D_LicenseAppID
                             AND
                             Tests.TestResult = 1";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@L_D_LicenseAppID", L_D_LicenseAppID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

                reader.Close();
            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                ISFound = false;
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }

        public static bool UpdateTest(int testID, string Notes)
        {
            string UpdateQuery = @"update Tests 
                                                set
                                                Notes = case when @Notes = '' then null 
												        else @Notes
														end
                                   where TestID = @TestID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@TestID", testID);
            command.Parameters.AddWithValue("@Notes", Notes);



            byte EffectedRows = 0;
            try
            {
                connection.Open();

                EffectedRows = Convert.ToByte(command.ExecuteNonQuery());

            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                EffectedRows = 0;
            }
            finally
            {
                connection.Close();
            }


            return ( EffectedRows > 0 );
        }

    }
}

