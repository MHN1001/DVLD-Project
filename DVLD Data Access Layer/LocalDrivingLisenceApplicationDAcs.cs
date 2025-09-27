using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using DVLD_Data_Access_Layer.Global;



namespace DVLD_Data_Access_Layer
{
    public class CLsLocalDrivingLisenceApplicationDA
    {
        public static bool FindLocalApplicationBylocalDrivingLicenseApplicationID(int localDrivingLicenseApplicationID, /*ref byte PassedTests,*/
                                                 ref int applicationID, ref int licenseClassID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    ApplicationID,
					                LicenseClassID
					             
									from LocalDrivingLicenseApplications 
                                    where LocalDrivingLicenseApplicationID  = @LocalDrivingLicenseApplicationID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;

                    applicationID = (int)reader["ApplicationID"];
                    licenseClassID = (int)reader["LicenseClassID"];
                    /*                    PassedTests = (byte)reader["PassedTests"];
                    */
                }
                else
                {
                    ISFound = false;
                }

                reader.Close();
            }
            catch(Exception ex) 
            {
                ISFound = false;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }


        public static int AddingLocalApplication(/*byte PassedTests,*/
                                                  int applicationID, int licenseClassID)
        {
            int LocalApplicationID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into LocalDrivingLicenseApplications(ApplicationID , LicenseClassID)
                             values
                             (
                               @ApplicationID,
					        	@LicenseClassID
                               )
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            /*            command.Parameters.AddWithValue("@PassedTests", PassedTests);
            */
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    LocalApplicationID = insertedID;
                }


            }
               catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                LocalApplicationID = 0;
            }
            finally
            {
                connection.Close();
            }

            return LocalApplicationID;

        }

        public static DataTable GetLocalApplicantionsTable()
        {
            DataTable datatable = null;


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID as [L.D.L App ID],
                                     [Class Name] = (select ClassName from LicenseClasses
		                                             where LicenseClasses.LicenseClassID = LocalDrivingLicenseApplications.LicenseClassID),
		                             People.NationalNo as [National No],
		                             [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                       FROM  People
										             where People.PersonID = Applications.ApplicantPersonID ),
		                             Applications.ApplicationDate as [App Date],
                       
                                      [Passed Tests] = (SELECT  COUNT(dbo.TestAppointments.TestTypeID) AS PassedTestCount
                                      FROM Tests
                                      INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                                      WHERE (TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID)
                                      AND
                                      Tests.TestResult = 1),

		                             [Status] = (case when Applications.ApplicationStatus = 1 then 'New'
									                  when   Applications.ApplicationStatus = 2 then 'Cancelled'
													  else 'Completed'
													  End)


                            FROM    Applications
                            INNER JOIN  LocalDrivingLicenseApplications ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                            INNER JOIN  People ON Applications.ApplicantPersonID = People.PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
                {
                    datatable = new DataTable();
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

        public static int GetPassedTests(int L_D_LicenseAppID)
        {
            short PassedTests = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"(SELECT  COUNT(dbo.TestAppointments.TestTypeID) AS PassedTestCount
                              FROM Tests
                              INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                              inner join LocalDrivingLicenseApplications on TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                              WHERE
                              LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_D_LicenseAppID
                              AND
                              Tests.TestResult = 1)";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@L_D_LicenseAppID", L_D_LicenseAppID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && short.TryParse(Result.ToString(), out short Number))
                {
                    PassedTests = Number;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                PassedTests = -1;
            }
            finally
            {
                connection.Close();
            }

            return PassedTests;
        }

        public static bool DeleteLocalDrivingLisenceApplication(int LocalDrivingLicenseApplicationID)
        {
            string DeleteQuery = @"delete from LocalDrivingLicenseApplications
                                       where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            SqlCommand command = new SqlCommand(DeleteQuery, connection);


            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);



            int EffectedRows = 0;
            try
            {
                connection.Open();

                EffectedRows = command.ExecuteNonQuery();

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

        public static int GetApplicationID_ByLocalDrivingLisenceApplicationID(int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT top 1 ApplicationID   
                             FROM  LocalDrivingLicenseApplications
                             where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int AppID))
                {
                    ApplicationID = AppID;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                ApplicationID = -1;
            }
            finally
            {
                connection.Close();
            }

            return ApplicationID;
        }



        public static int CheckIfTheApplicantAlreadyHasApplicationWithTheSameLicenseClass(int Applicant, int LicenseClassID)
        {
            int ApplicationID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Applications.ApplicationID      
                             FROM  Applications 
                             INNER JOIN People ON Applications.ApplicantPersonID = People.PersonID
                             INNER JOIN LocalDrivingLicenseApplications ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID 
                             INNER JOIN LicenseClasses ON LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID
                             WHERE Applications.ApplicationTypeID = 1
                             AND
                             Applications.ApplicationStatus = 1
                             AND
                             People.PersonID = @PersonID
                             AND
                             LicenseClasses.LicenseClassID = @LicenseClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", Applicant);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int AppID))
                {
                    ApplicationID = AppID;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                ApplicationID = -1;
            }
            finally
            {
                connection.Close();
            }

            return ApplicationID;
        }

        public static int GetPersonIDBy_L_D_LicenseAppID(int L_D_LicenseAppID)
        {
            int ApplicantPersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Applications.ApplicantPersonID
                             FROM   LocalDrivingLicenseApplications
                             INNER JOIN Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_D_LicenseAppID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@L_D_LicenseAppID", L_D_LicenseAppID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int PersonID))
                {
                    ApplicantPersonID = PersonID;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                ApplicantPersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return ApplicantPersonID;
        }

        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {

            byte TotalTrialsPerTest = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @" SELECT TotalTrialsPerTest = count(TestID)
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                       ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && byte.TryParse(result.ToString(), out byte Trials))
                {
                    TotalTrialsPerTest = Trials;
                }
            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
            }

            finally
            {
                connection.Close();
            }

            return TotalTrialsPerTest;

        }

    }
}
