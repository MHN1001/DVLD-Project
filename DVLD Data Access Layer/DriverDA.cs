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
    public class ClsDriverDA
    {

        public static bool GetDriverInfoByDriverID(int DriverID,
                                                   ref int PersonID,
                                                   ref int CreatedByUserID,
                                                   ref DateTime CreatedDate)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = "SELECT * FROM Drivers WHERE DriverID = @DriverID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {

                    // The record was found
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];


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
                isFound = false;
                Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddingDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int DriverID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into Drivers(PersonID ,CreatedByUserID , CreatedDate)
                             values
                             (
                               @PersonID,
                               @CreatedByUserID,
					        	@CreatedDate
                               )
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    DriverID = insertedID;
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

            return DriverID;

        }

        public static DataTable GetAllDrivers()
        {
            DataTable datatable = null;


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  DriverID ,
                                     PersonID ,
	                                 [National No] = (SELECT top 1 People.NationalNo FROM People
		                                                 WHERE People.PersonID = Drivers.PersonID),
		                             [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                       FROM  People
										             where People.PersonID = Drivers.PersonID )
	                                 ,CreatedDate As [Date]
	                                 ,[Active Licenses] = (SELECT COUNT(Licenses.LicenseID)
									                       from Licenses
	                                                       WHERE (Licenses.DriverID = Drivers.DriverID)
														   AND
														   Licenses.IsActive = 1 )
														 
                            FROM Drivers";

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

        public static DataTable GetDriverByDiriverID(string driverID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  DriverID ,
                                     PersonID ,
	                                 [Nationality No] = (SELECT top 1 People.NationalNo FROM People
		                                                 WHERE People.PersonID = Drivers.PersonID),
		                             [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                       FROM  People
										             where People.PersonID = Drivers.PersonID )
	                                 ,CreatedDate As [Date]
	                                 ,[Active Licenses] = (SELECT COUNT(Licenses.LicenseID)
									                       from Licenses
	                                                       WHERE (Licenses.DriverID = Drivers.DriverID)
														   AND
														   Licenses.IsActive = 1 )
														 
                            FROM Drivers
							WHERE DriverID like @DriverID + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", driverID);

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

        public static DataTable GetDriverByPersonID(string personID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  DriverID ,
                                     PersonID ,
	                                 [Nationality No] = (SELECT top 1 People.NationalNo FROM People
		                                                 WHERE People.PersonID = Drivers.PersonID),
		                             [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                       FROM  People
										             where People.PersonID = Drivers.PersonID )
	                                 ,CreatedDate As [Date]
	                                 ,[Active Licenses] = (SELECT COUNT(Licenses.LicenseID)
									                       from Licenses
	                                                       WHERE (Licenses.DriverID = Drivers.DriverID)
														   AND
														   Licenses.IsActive = 1 )
														 
                            FROM Drivers
							WHERE PersonID like @PersonID + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", personID);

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

        public static DataTable GetDriverByNationaNO(string NationaNO)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  DriverID ,
                                     PersonID ,
	                                 [Nationality No] = (SELECT top 1 People.NationalNo FROM People
		                                                 WHERE People.PersonID = Drivers.PersonID),
		                             [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                       FROM  People
										             where People.PersonID = Drivers.PersonID )
	                                 ,CreatedDate As [Date]
	                                 ,[Active Licenses] = (SELECT COUNT(Licenses.LicenseID)
									                       from Licenses
	                                                       WHERE (Licenses.DriverID = Drivers.DriverID)
														   AND
														   Licenses.IsActive = 1 )
														 
                            FROM Drivers
							WHERE PersonID = (select PersonID from People
							                  WHERE People.NationalNo like @NationalNo + '%')";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationaNO);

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

        public static DataTable GetDriverByFullName(string FullName)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  DriverID ,
                                     PersonID ,
	                                 [Nationality No] = (SELECT top 1 People.NationalNo FROM People
		                                                 WHERE People.PersonID = Drivers.PersonID),
		                             [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                       FROM  People
										             where People.PersonID = Drivers.PersonID )
	                                 ,CreatedDate As [Date]
	                                 ,[Active Licenses] = (SELECT COUNT(Licenses.LicenseID)
									                       from Licenses
	                                                       WHERE (Licenses.DriverID = Drivers.DriverID)
														   AND
														   Licenses.IsActive = 1 )
														 
                            FROM Drivers
							WHERE PersonID =  (select PersonID from People 
							                   where
										       UPPER(FirstName + ' ' + SecondName +
                                                ' ' + ThirdName + ' ' + LastName) like UPPER(@Name) + '%') ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", FullName);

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



        public static int GetDriverIDByApplicationID(int ApplicationID)
        {
            int DriverID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Drivers.DriverID from Drivers
                             WHERE Drivers.PersonID = (SELECT Applications.ApplicantPersonID      
                                                       FROM Applications
						                               WHERE ApplicationID = @ApplicationID)";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    DriverID = insertedID;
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

            return DriverID;
        }

        public static int GetDriverIDByLocalLocenseID(int L_LicenseID)
        {
            int DriverID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT Drivers.DriverID       
                              FROM Drivers
                              INNER JOIN Licenses ON Drivers.DriverID = Licenses.DriverID
                              WHERE Licenses.LicenseID = @L_d_licenseId";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@L_d_licenseId", L_LicenseID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    DriverID = ID;
                }


            }
            catch(Exception ex) 
            {
                DriverID = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return DriverID;
        }


    }
}
