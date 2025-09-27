using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using DVLD_Data_Access_Layer.Global;
using System.Configuration;

namespace DVLD_Data_Access_Layer
{
    public class ClsApplicationDA
    {

        //public int GetAppIdByLicenseID(int LicenseID)
        //{
        //    int applicationID = 0;

        //    SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

        //    string query = @"";

        //    SqlCommand command = new SqlCommand(query, connection);

        //    command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
        //    command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
        //    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
        //    command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
        //    command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
        //    command.Parameters.AddWithValue("@PaidFees", PaidFees);
        //    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


        //    try
        //    {
        //        connection.Open();

        //        object Result = command.ExecuteScalar();

        //        if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
        //        {
        //            applicationID = insertedID;
        //        }


        //    }
        //    catch
        //    {
        //        applicationID = 0;
        //    }
        //    finally
        //    {
        //        connection.Close();
        //    }

        //    return applicationID;

        //}

        public static bool FindApplicationByID(int applicationID, ref int ApplicantPersonID, ref DateTime ApplicationDate,
                                             ref int ApplicationTypeID, ref byte ApplicationStatus, ref DateTime LastStatusDate, ref float PaidFees,
                                            ref int CreatedByUserID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    ApplicantPersonID,
                                    ApplicationDate,
					                ApplicationTypeID,
                                    ApplicationStatus,
                                    LastStatusDate,
                                    PaidFees,
					                CreatedByUserID
                                    from Applications 
                                    where ApplicationID  = @ApplicationID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;

                    ApplicantPersonID = (int)reader["ApplicantPersonID"];
                    ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    LastStatusDate = Convert.ToDateTime(reader["LastStatusDate"]);
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];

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
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }


        public static int Add_Application(int ApplicantPersonID, DateTime ApplicationDate,
                                          int ApplicationTypeID, byte ApplicationStatus, DateTime LastStatusDate, float PaidFees,
                                          int CreatedByUserID)
        {
            int applicationID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            string query = @"insert into Applications(ApplicantPersonID ,ApplicationDate
                                                     , ApplicationTypeID , ApplicationStatus,
						                               LastStatusDate , PaidFees , CreatedByUserID)
                             values
                             (
                               @ApplicantPersonID,
                               @ApplicationDate,
					        	@ApplicationTypeID,
					        	@ApplicationStatus,
								@LastStatusDate,
								@PaidFees, 
								@CreatedByUserID
                               )
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    applicationID = insertedID;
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

            return applicationID;

        }

        public static bool Update_Application(int ApplicationID, byte ApplicationStatus, DateTime LastStatusDate)
        {
            string UpdateQuery = @"update Applications 
                                                set
						                    	ApplicationStatus = @ApplicationStatus,
                                                LastStatusDate = @LastStatusDate   	 
                                   where ApplicationID = @ApplicationID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);



            byte EffectedRows = 0;

            try
            {
                connection.Open();

                EffectedRows = Convert.ToByte(command.ExecuteNonQuery());

            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }


            return ( EffectedRows > 0 );
        }


        public static bool CheckIfApplicationInNewMode(int ApplicationID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            string query = @"select y='Y' from Applications
                              where ApplicationID = @ApplicationID
							  and ApplicationStatus = 1";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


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
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }

        //
        public static bool DeleteApplication(int ApplicationID)
        {
            string DeleteQuery = @"delete from Applications
                                       where ApplicationID = @ApplicationID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            SqlCommand command = new SqlCommand(DeleteQuery, connection);


            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);



            int EffectedRows = 0;
            try
            {
                connection.Open();

                EffectedRows = command.ExecuteNonQuery();

            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }


            return ( EffectedRows > 0 );
        }


        public static int CheckIfApplicantHasAlreadyTheChoosenAppLicationType(int ApplicantID, int ApplicationTypeID)
        {
            int ApplicationID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            string query = @"SELECT top 1 ApplicationID   
                             FROM  Applications
                             where ApplicantPersonID = @ApplicantPersonID
                               and ApplicationTypeID = @ApplicationTypeID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantID);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);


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
            }
            finally
            {
                connection.Close();
            }

            return ApplicationID;
        }


        public static float GetApplicationFeesByL_D_LAppID(int L_d_licenseAppID)
        {
            float ApplicationFees = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            string query = @"SELECT Applications.PaidFees
                             FROM  Applications
                             INNER JOIN LocalDrivingLicenseApplications ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_D_LicenseAppID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@L_D_LicenseAppID", L_d_licenseAppID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && float.TryParse(Result.ToString(), out float Fees))
                {
                    ApplicationFees = Fees;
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

            return ApplicationFees;
        }


        public static int GetApplicationIDBy_L_D_LicenseID(int LocalLicenseID)
        {
            int ApplicationID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            string query = @"SELECT  Applications.ApplicationID
                             FROM  Applications INNER JOIN
                            Licenses ON Applications.ApplicationID = Licenses.ApplicationID
						    WHERE Licenses.LicenseID = @LocalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalLicenseID", LocalLicenseID);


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
            }
            finally
            {
                connection.Close();
            }

            return ApplicationID;
        }


        public static int GetApplicationIDBy_L_D_LicenseAppID(int L_d_licenseAppID)
        {
            int ApplicationID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            string query = @"SELECT Applications.ApplicationID
                             FROM  Applications
                             INNER JOIN LocalDrivingLicenseApplications ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
						     WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_d_licenseAppID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@L_d_licenseAppID", L_d_licenseAppID);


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
            }
            finally
            {
                connection.Close();
            }

            return ApplicationID;
        }

        public static bool IsTheApplicationIsCanceled(int ApplicationID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);
            string query = @"select y='Y' from Applications
                              where ApplicationID = @ApplicationID
							  and ApplicationStatus = 2";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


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
            }
            finally
            {
                connection.Close();
            }

            return ISFound;
        }
    }
}
