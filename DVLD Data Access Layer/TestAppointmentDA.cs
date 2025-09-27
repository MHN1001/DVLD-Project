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
    public class ClsTestAppointmentDA
    {

        public static bool FindTestAppointmentByID(int testAppointmentID, ref int testTypeID, ref int localDrivingLicenseApplicationID,
                                  ref DateTime appointmentDate, ref float paidFees, ref int createdByUserID, ref bool isLocked,
                                  ref int retakeTestApplicationID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    TestTypeID,
					                LocalDrivingLicenseApplicationID,
					                AppointmentDate,
                                    PaidFees,
									CreatedByUserID,
									IsLocked,
									[RetakeTestApplicationID] = case when RetakeTestApplicationID is null then 0
									          else RetakeTestApplicationID
											  END
									from TestAppointments 
                                    where TestAppointmentID  = @TestAppointmentID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;

                    testTypeID = (int)reader["TestTypeID"];
                    localDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    appointmentDate = (DateTime)reader["AppointmentDate"];
                    paidFees = Convert.ToSingle(reader["PaidFees"]);
                    createdByUserID = (int)reader["CreatedByUserID"];
                    isLocked = (bool)reader["IsLocked"];
                    retakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
                }
                else
                {
                    ISFound = false;
                }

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

        public static int AddTestAppointment(int testTypeID, int localDrivingLicenseApplicationID,
                                   DateTime appointmentDate, float paidFees, int createdByUserID, bool isLocked,
                                   int retakeTestApplicationID)
        {
            int TestAppointmentID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into TestAppointments(testTypeID, localDrivingLicenseApplicationID,
                             appointmentDate,  paidFees,  createdByUserID,  isLocked,
                             retakeTestApplicationID)
                             values
                             (
                                @testTypeID,
                                @localDrivingLicenseApplicationID,
					        	@appointmentDate,
					        	@paidFees,
					        	@createdByUserID,
                                @isLocked,
					        	CASE WHEN @retakeTestApplicationID <= 0 THEN NULL
								     ELSE @retakeTestApplicationID 
									 END
                               )
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@testTypeID", testTypeID);
            command.Parameters.AddWithValue("@localDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@appointmentDate", appointmentDate);
            command.Parameters.AddWithValue("@paidFees", paidFees);
            command.Parameters.AddWithValue("@createdByUserID", createdByUserID);
            command.Parameters.AddWithValue("@isLocked", isLocked);
            command.Parameters.AddWithValue("@retakeTestApplicationID", retakeTestApplicationID);
            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    TestAppointmentID = insertedID;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                TestAppointmentID = 0;
            }
            finally
            {
                connection.Close();
            }

            return TestAppointmentID;
        }

        public static DataTable GetTestAppointmentsDataTableBy_L_D_LicenseAppID_And_TestTypeID(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  TestAppointmentID as [Test AppointmentID],
                                      AppointmentDate as [Appointment Date] ,
			                          PaidFees as [Paid Fees] ,
			                          IsLocked as [Is Locked]
                              FROM  TestAppointments
                              where LocalDrivingLicenseApplicationID = @L_D_License
							  And
							  TestAppointments.TestTypeID = @TestTypeID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@L_D_License", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
                {
                    datatable.Load(reader);
                }

                reader.Close();
            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return datatable;
        }


        public static bool UpdateTestAppintment(int testAppointmentID, DateTime appointmentDate)
        {
            string UpdateQuery = @"update TestAppointments 
                                                set
                                                AppointmentDate = @AppointmentDate
                                   where TestAppointmentID = @TestAppointmentID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);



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

        public static bool ISThereIsTestAppointments(int L_D_LicenseAppID, int TestTypeID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT top 1 Y='Y'
                             FROM TestAppointments
                             INNER JOIN  LocalDrivingLicenseApplications ON TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_D_LicenseAppID
							 And 
							 TestAppointments.TestTypeID = @TestTypeID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@L_D_LicenseAppID", L_D_LicenseAppID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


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


/*        public static bool LockTheTestAppointmentAfterPassedTheTest(int testAppointmentID)
        {
            string UpdateQuery = @"update TestAppointments 
                                                set
                                                IsLocked = 1
                                   where TestAppointmentID = @TestAppointmentID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);



            byte EffectedRows = 0;
            try
            {
                connection.Open();

                EffectedRows = Convert.ToByte(command.ExecuteNonQuery());

            }
            catch
            {
                EffectedRows = 0;
            }
            finally
            {
                connection.Close();
            }


            return ( EffectedRows > 0 );
        }
*/

        public static bool IsTestAppointmentIsLocked(int testAppointmentID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Y='Y'
                             FROM TestAppointments
                             WHERE TestAppointmentID = @TestAppointmentID
							 AND IsLocked = 1";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);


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
    }

}
