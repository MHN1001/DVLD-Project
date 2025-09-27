using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using DVLD_Data_Access_Layer.Global;


namespace DVLD_Data_Access_Layer
{
    public class ClsLisenceDA
    {

        public static bool FindLicenseByLicenseID(int licenseID, ref int applicationID, ref int driverID,
                          ref int licenseClassID, ref DateTime issueDate, ref DateTime expirationDate,
                          ref string notes, ref float paidFees, ref bool isActive, ref bool IsDeteined, ref byte issueReason,
                          ref int createdByUserID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    ApplicationID,
					                DriverID,
					                LicenseClassID ,
                                    IssueDate,
                                    ExpirationDate,
                                    Notes,
					                PaidFees,
					                IsActive,
									IsDetained,
					                IssueReason,
					                CreatedByUserID
                                    from Licenses 
                                    where LicenseID  = @LicenseID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", licenseID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;


                    applicationID = (int)reader["ApplicationID"];
                    driverID = (int)reader["DriverID"];
                    licenseClassID = (int)reader["LicenseClassID"];
                    issueDate = (DateTime)reader["IssueDate"];
                    expirationDate = (DateTime)reader["ExpirationDate"];
                    notes = Convert.ToString(reader["Notes"]);
                    paidFees = Convert.ToSingle(reader["PaidFees"]);
                    isActive = (bool)reader["IsActive"];
                    IsDeteined = (bool)reader["IsDetained"];
                    issueReason = (byte)reader["IssueReason"];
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

        public static DataTable GetLocalLicensesListHistoryByPersonID(int PersonID)
        {
            DataTable datatable = null;


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select Licenses.LicenseID AS [Lic ID], Licenses.ApplicationID AS [App ID] ,
                                    [Class Name] = (select ClassName from LicenseClasses
									                WHERE LicenseClasses.LicenseClassID = Licenses.LicenseClassID)
									, Licenses.IssueDate AS [Issue Date] , Licenses.ExpirationDate AS [Expiration Date],
	                                Licenses.IsActive As [Is Active]
                            FROM Licenses

					     	WHERE DriverID = (select top 1 DriverID from Drivers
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

        public static int AddNewLicense(int applicationID, int driverID,
                           int licenseClassID, DateTime issueDate, DateTime expirationDate,
                           string notes, float paidFees, bool isActive, bool IsDeteined, byte issueReason,
                           int createdByUserID)
        {
            int LicenseID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into Licenses(ApplicationID ,DriverID , LicenseClassID , IssueDate ,
                                                ExpirationDate, Notes , PaidFees , IsActive, IsDetained , IssueReason, 
				                                CreatedByUserID)
                             values
                             (
                                @ApplicationID,
                                @DriverID,
					        	@LicenseClassID,
					        	@IssueDate,
					        	@ExpirationDate,
					        	case WHEN TRIM(@Notes) = '' THEN NULL
								     ELSE @Notes
									 END,
					        	@PaidFees,
					        	@IsActive,
								@IsDetained,
					        	@IssueReason,
					        	@CreatedByUserID
								)
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);
            command.Parameters.AddWithValue("@Notes", notes);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IsDetained", IsDeteined);
            command.Parameters.AddWithValue("@IssueReason", issueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }


            }
            catch(Exception ex) 
            {
                LicenseID = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;
        }



        public static bool UpdateLicense(int licenseID, bool isActive, bool IsDeteined, byte issueReason)
        {
            string UpdateQuery = @"update Licenses 
                                                set
						                    	IsActive = @IsActive,
                                                IsDetained = @IsDetained, 
						                    	IssueReason = @IssueReason
						                    	 
                                   where LicenseID = @LicenseID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IsDetained", IsDeteined);
            command.Parameters.AddWithValue("@IssueReason", issueReason);



            byte EffectedRows = 0;

            try
            {
                connection.Open();

                EffectedRows = Convert.ToByte(command.ExecuteNonQuery());

            }
            catch(Exception ex) 
            {
                EffectedRows = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }


            return ( EffectedRows > 0 );
        }



        public static int CheckIfTheApplicantHasAlreadyActiveLicense(int LicenseClassID, int ApplicantID)
        {
            int LicenseID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Licenses.LicenseID       
                             FROM Licenses
                             INNER JOIN  Applications ON Licenses.ApplicationID = Applications.ApplicationID
                             WHERE Applications.ApplicantPersonID = ( SELECT Applications.ApplicantPersonID     
                                                                     FROM Applications
										                             INNER JOIN LocalDrivingLicenseApplications
										                             ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
										                             WHERE Applications.ApplicantPersonID = @ApplicantPersonID
									                                 AND  LocalDrivingLicenseApplications.LicenseClassID =  @LicenseClassID
									                                 AND  Applications.ApplicationStatus = 3 )
                             AND Licenses.IsActive = 1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int LicenseIDFromQuery))
                {
                    LicenseID = LicenseIDFromQuery;
                }

            }
            catch(Exception ex) 
            {
                LicenseID = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;
        }
        public static bool CheckIfLicenseIsExpired(int licenseID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from Licenses
							where LicenseID = @LicenseID
							and
                            ExpirationDate <= GETDATE()";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", licenseID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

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

        public static bool CheckIfLicenseISActive(int licenseID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from Licenses
							where LicenseID = @LicenseID
							and
                            IsActive = 1";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", licenseID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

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

        public static bool CheckIfLicenseIfIsDetained(int licenseID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from Licenses
							where LicenseID = @LicenseID
							and
                            IsDetained = 1";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", licenseID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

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


        public static int GetLicenseIDByApplicationID(int AppID)
        {
            int LicenseID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  Licenses.LicenseID      
                             FROM    Licenses
                             INNER JOIN Applications ON Licenses.ApplicationID = Applications.ApplicationID
                             WHERE Applications.ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", AppID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    LicenseID = ID;
                }

            }
            catch(Exception ex) 
            {
                LicenseID = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;
        }


        public static bool IsLicenseExistByID(int licenseID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from Licenses
							where LicenseID = @LicenseID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", licenseID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                ISFound = reader.Read();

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


        public static int GetLicenseIDByDetainID(int DetainID)
        {
            int LicenseID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  DetainedLicenses.LicenseID      
                             FROM    DetainedLicenses
                             WHERE DetainID = @DetainID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DetainID", DetainID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    LicenseID = ID;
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

            return LicenseID;
        }


        public static bool DeactivateLicense(int LicenseID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"UPDATE Licenses
                             SET 
                              IsActive = 0
                              
                           WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return ( rowsAffected > 0 );
        }

    }
}
