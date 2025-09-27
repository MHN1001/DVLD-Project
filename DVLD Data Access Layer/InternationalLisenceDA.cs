using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using DVLD_Data_Access_Layer.Global;



namespace DVLD_Data_Access_Layer
{
    public class ClsInternationalLisenceDA
    {

        public static bool FindInternationalLicenseByInternationalLicenseID(int InternationallicenseID, ref int applicationID, ref int driverID,
                                                  ref int IssuedUsingLocalLicenseID, ref DateTime issueDate, ref DateTime expirationDate,
                                                  ref bool isActive, ref int createdByUserID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    ApplicationID,
					                DriverID,
					                IssuedUsingLocalLicenseID ,
                                    IssueDate,
                                    ExpirationDate,
					                IsActive,
					                CreatedByUserID
                                    from InternationalLicenses 
                                    where InternationalLicenseID  = @InternationalLicenseID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID", InternationallicenseID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;


                    applicationID = (int)reader["ApplicationID"];
                    driverID = (int)reader["DriverID"];
                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    issueDate = (DateTime)reader["IssueDate"];
                    expirationDate = (DateTime)reader["ExpirationDate"];
                    isActive = (bool)reader["IsActive"];
                    createdByUserID = (int)reader["CreatedByUserID"];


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

        public static DataTable GetInternationallLicensesListHistoryByPersonID(int PersonID)
        {
            DataTable datatable = null;


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT InternationalLicenseID AS [Int Lic ID], ApplicationID AS [App ID] ,
                                    DriverID,
								    IssueDate,
									ExpirationDate,
									IsActive
		                     FROM InternationalLicenses
							 WHERE DriverID = (select DriverID from Drivers
                             WHERE PersonID = @PersonID)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);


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


        public static int AddNewInternationalLicense(int applicationID, int driverID,
                                                   int IssuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate,
                                                   bool isActive, int createdByUserID)
        {
            int internationaLicenseID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"
                               Update InternationalLicenses 
                               set IsActive=0
                               where DriverID=@DriverID;



                             insert into InternationalLicenses(ApplicationID ,DriverID , IssuedUsingLocalLicenseID , IssueDate ,
                                                ExpirationDate, IsActive,CreatedByUserID)
				                                
                             values
                             (
                                @ApplicationID,
                                @DriverID,
					        	@IssuedUsingLocalLicenseID,
					        	@IssueDate,
					        	@ExpirationDate,
					        	@IsActive,
					        	@CreatedByUserID
								)
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    internationaLicenseID = insertedID;
                }


            }
            catch(Exception ex) 
            {
                internationaLicenseID = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return internationaLicenseID;
        }


        public static DataTable GetAllInternationalLicenses()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT InternationalLicenseID AS [int License ID], ApplicationID AS [Application ID] ,
                                    [Driver ID] = DriverID,
									[Local License ID] = IssuedUsingLocalLicenseID,
								    IssueDate,
									ExpirationDate,
									IsActive
		                     FROM InternationalLicenses";

            SqlCommand command = new SqlCommand(query, connection);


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

        public static DataTable GetInternationalLicenseByInternationalLicenseID(string InternationalLicenseID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT InternationalLicenseID AS [Int Lic ID], ApplicationID AS [App ID] ,
                                    DriverID,
									[L License ID] = IssuedUsingLocalLicenseID,
								    IssueDate,
									ExpirationDate,
									IsActive
		                     FROM InternationalLicenses
							 WHERE InternationalLicenseID like  @InternationalLicenseID + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);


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

        public static DataTable GetInternationalLicenseByApplicationID(string ApplicationID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT InternationalLicenseID AS [Int Lic ID], ApplicationID AS [App ID] ,
                                    DriverID,
									[L License ID] = IssuedUsingLocalLicenseID,
								    IssueDate,
									ExpirationDate,
									IsActive
		                     FROM InternationalLicenses
							 WHERE ApplicationID like @ApplicationID + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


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

        public static DataTable GetInternationalLicenseByDriverID(string DriverID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT InternationalLicenseID AS [Int Lic ID], ApplicationID AS [App ID] ,
                                    DriverID,
									[L License ID] = IssuedUsingLocalLicenseID,
								    IssueDate,
									ExpirationDate,
									IsActive
		                     FROM InternationalLicenses
							 WHERE DriverID like @DriverID + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);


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

        public static DataTable GetInternationalLicenseByLoCalLicenseID(string LocalLicenseID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT InternationalLicenseID AS [Int Lic ID], ApplicationID AS [App ID] ,
                                    DriverID,
									[L License ID] = IssuedUsingLocalLicenseID,
								    IssueDate,
									ExpirationDate,
									IsActive
		                     FROM InternationalLicenses
							 WHERE IssuedUsingLocalLicenseID like @IssuedUsingLocalLicenseID + '%' ";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", LocalLicenseID);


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


        public static int GetAnActiveIntLicenseIDByApplicationIDAndLocalLicenseID(int L_d_LicenseID,int AppID)
        {
            int internationaLicenseID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT top 1 InternationalLicenses.InternationalLicenseID     
                             FROM  InternationalLicenses
                             INNER JOIN  Licenses ON InternationalLicenses.IssuedUsingLocalLicenseID = Licenses.LicenseID 
                              WHERE Licenses.LicenseID = @LocalLicenseID
                              AND 
                              'Y' = (select Y='Y' from LocalDrivingLicenseApplications
                                     where LocalDrivingLicenseApplications.ApplicationID = @ApplicationID
                              	     AND LocalDrivingLicenseApplications.LicenseClassID = 3)
                              AND
                              InternationalLicenses.IsActive = 1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalLicenseID", L_d_LicenseID);
            command.Parameters.AddWithValue("@ApplicationID", AppID);



            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int IntLIcenseID))
                {
                    internationaLicenseID = IntLIcenseID;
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

            return internationaLicenseID;
        }
    }
}
