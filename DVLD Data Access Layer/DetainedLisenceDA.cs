using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer.Global;



namespace DVLD_Data_Access_Layer
{
    public class ClsDetainedLisenceDA
    {
        public static bool FindDetainedLicenseByDetainID(int detainID, ref int licenseID, ref DateTime detainDate,
                                                  ref float fineFees, ref int createdByUserID, ref bool isReleased, ref DateTime releaseDate,
                                                 ref int releasedByUserID, ref int releaseApplicationID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    LicenseID,
					                DetainDate,
					                FineFees ,
                                    CreatedByUserID,
                                    IsReleased,
                                    releasedate = case When ReleaseDate is null then CAST('0001-01-01' AS datetime2)
									                   Else ReleaseDate
										               End,
					                releasedByuserID = case when ReleasedByUserID is null then 0
                                                       else ReleasedByUserID
                                                       End,
					                releaseapplicationID = case when ReleaseApplicationID is null then 0
                                                           else ReleaseApplicationID
                                                           End
                                    from DetainedLicenses 
                                    where DetainID  = @DetainID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DetainID", detainID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;


                    licenseID = (int)reader["LicenseID"];
                    detainDate = (DateTime)reader["DetainDate"];
                    fineFees = Convert.ToSingle(reader["FineFees"]);
                    createdByUserID = (int)reader["CreatedByUserID"];
                    isReleased = Convert.ToBoolean(reader["IsReleased"]);
                    releaseDate = Convert.ToDateTime(reader["releasedate"]);
                    releasedByUserID = (int)reader["releasedByuserID"];
                    releaseApplicationID = (int)reader["releaseapplicationID"];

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


        public static int AddNewLicense(int licenseID, DateTime detainDate,
                                   float fineFees, int createdByUserID, bool isReleased)
        {
            int DetainID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into DetainedLicenses(LicenseID ,DetainDate , FineFees , CreatedByUserID ,
                                                IsReleased, ReleaseDate , ReleasedByUserID,
				                                ReleaseApplicationID)
                             values
                             (
                                @LicenseID,
                                @DetainDate,
					        	@FineFees,
								@CreatedByUserID,
					        	@IsReleased,
					        	Case WHEN  @ReleaseDate = '0001-01-01' then null
								     Else  @ReleaseDate
									 END,
                                Case WHEN @ReleasedByUserID = 0 then null
								     Else @ReleasedByUserID
									 END,
                                Case WHEN @ReleaseApplicationID = 0 then null
								     Else @ReleaseApplicationID
							         END
								)
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@DetainDate", detainDate);
            command.Parameters.AddWithValue("@FineFees", fineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
            command.Parameters.AddWithValue("@IsReleased", isReleased);
            command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
            command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
            command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);



            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    DetainID = insertedID;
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

            return DetainID;
        }





        public static bool UpdateDetainedLicense(int detainID, bool isReleased, DateTime releaseDate,
                                                  int releasedByUserID, int releaseApplicationID)
        {
            string UpdateQuery = @"update DetainedLicenses 
                                                set
						                    	IsReleased = @IsReleased,
                                                ReleaseDate = Case WHEN  @ReleaseDate = CAST('0001-01-01' AS datetime2) then null
								                                   Else  @ReleaseDate
									                               END, 
						                    	ReleasedByUserID =     Case WHEN @ReleasedByUserID = 0 then null
								                                            Else @ReleasedByUserID
									                                        END,
						                    	ReleaseApplicationID = Case WHEN @ReleaseApplicationID = 0 then null
								                                            Else @ReleaseApplicationID
							                                                END
						                    	 
                                   where DetainID = @DetainID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@DetainID", detainID);
            command.Parameters.AddWithValue("@IsReleased", isReleased);
            command.Parameters.AddWithValue("@ReleaseDate", releaseDate);
            command.Parameters.AddWithValue("@ReleasedByUserID", releasedByUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", releaseApplicationID);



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

        public static int CheckTheSelectedLicenseIsAlreadyDetained(int licenseID)
        {
            int DetainID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select DetainID from DetainedLicenses
                             where LicenseID = @LicenseID
							 AND IsReleased = 0;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int detainID))
                {
                    DetainID = detainID;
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

            return DetainID;
        }


        public static DataTable GetAllDetainedLicenses()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        [Detain ID] = DetainID,
                                           DetainedLicenses.LicenseID,
	                                   	   DetainDate,
		                                   [Is Released] = IsReleased,
		                                   FineFees,
		                                   [Release date] = ReleaseDate,
		                                   [National No] = (SELECT People.NationalNo
                                                             FROM People 
		 				                                     WHERE People.PersonID = Drivers.PersonID),
       
                                           [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                       FROM  People
										             where People.PersonID = Drivers.PersonID ),          
		                                   [Release Application ID] =  ReleaseApplicationID 
                                                                  
		                   FROM  DetainedLicenses
						  INNER JOIN Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID
                          INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID  ";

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

        public static DataTable GetDetainedLicenseByDetainID(string DetainID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        DetainID,
                                           DetainedLicenses.LicenseID,
	                                   	   DetainDate,
		                                   IsReleased,
		                                   FineFees,
		                                   ReleaseDate,
		                                   [National No] = (SELECT People.NationalNo
                                                             FROM People 
		 				                                     WHERE People.PersonID = Drivers.PersonID),
       
                                           [Full Name] = (SELECT [Full Name] = (People.FirstName + ' ' + People.SecondName + ' ' +
		                                                                        People.ThirdName + ' ' + People.LastName)
                                                          FROM People 
														  WHERE People.PersonID = Drivers.PersonID),           
		                                   ReleaseApplicationID 
		                   FROM  DetainedLicenses
						   INNER JOIN Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID
                           INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                           WHERE DetainID like @DetainID + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DetainID", DetainID);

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

        public static DataTable GetAllDetainedByIsReleaseStatus(bool IsReleased)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        DetainID,
                                           LicenseID,
	                                   	   DetainDate,
		                                   IsReleased,
		                                   FineFees,
		                                   ReleaseDate,
		                                   [National No] = (SELECT People.NationalNo
                                                             FROM People 
                                                             INNER JOIN  Drivers ON People.PersonID = Drivers.PersonID
                                                             INNER JOIN Licenses ON Drivers.DriverID = Licenses.DriverID
		 				                                     WHERE Licenses.LicenseID = DetainedLicenses.LicenseID),
       
                                           [Full Name] = (SELECT [Full Name] = (People.FirstName + ' ' + People.SecondName + ' ' +
		                                                                        People.ThirdName + ' ' + People.LastName)
                                                          FROM People 
                                                          INNER JOIN  Drivers ON People.PersonID = Drivers.PersonID
                                                          INNER JOIN Licenses ON Drivers.DriverID = Licenses.DriverID
		 				                                  WHERE Licenses.LicenseID = DetainedLicenses.LicenseID),           
		                                   ReleaseApplicationID 
		                   FROM  DetainedLicenses
                           WHERE IsReleased = @IsReleased";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@IsReleased", IsReleased);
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


        public static DataTable GetAllDetainedByNationalNo(string NationalNo)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        DetainID,
                                           DetainedLicenses.LicenseID,
	                                   	   DetainDate,
		                                   IsReleased,
		                                   FineFees,
		                                   ReleaseDate,
		                                   [National No] = (SELECT People.NationalNo
                                                             FROM People 
															 WHERE People.PersonID = Drivers.PersonID),
       
                                           [Full Name] = (SELECT [Full Name] = (People.FirstName + ' ' + People.SecondName + ' ' +
		                                                                        People.ThirdName + ' ' + People.LastName)
                                                          FROM People 
														  WHERE People.PersonID = Drivers.PersonID),           
		                                   ReleaseApplicationID 
		                   FROM  DetainedLicenses
						   INNER JOIN Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID
                           INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                           INNER JOIN People ON Drivers.PersonID = People.PersonID

                           WHERE People.NationalNo like @NationalNo + '%'  ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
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

        public static DataTable GetAllDetainedByFullName(string FullName)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        DetainID,
                                           DetainedLicenses.LicenseID,
	                                   	   DetainDate,
		                                   IsReleased,
		                                   FineFees,
		                                   ReleaseDate,
		                                   [National No] = (SELECT People.NationalNo
                                                             FROM People
															 WHERE People.PersonID = Drivers.PersonID ),
															 
                                                           
                                           [Full Name] = (SELECT [Full Name] = (People.FirstName + ' ' + People.SecondName + ' ' +
		                                                                        People.ThirdName + ' ' + People.LastName)
                                                          FROM People 
                                                          WHERE People.PersonID = Drivers.PersonID ),
														 
		                                   ReleaseApplicationID 
		                   FROM  DetainedLicenses
                           INNER JOIN Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID
                           INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                           INNER JOIN People ON Drivers.PersonID = People.PersonID
                        
                           WHERE  Upper(People.FirstName + ' ' + People.SecondName + ' ' +
			                           People.ThirdName + ' ' + People.LastName) like Upper(@Name + '%')    ";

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

        public static DataTable GetAllDetainedByReleaseApp_ID(string R_App_ID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        DetainID,
                                           DetainedLicenses.LicenseID,
	                                   	   DetainDate,
		                                   IsReleased,
		                                   FineFees,
		                                   ReleaseDate,
		                                   [National No] = (SELECT People.NationalNo
                                                             FROM People 
		 				                                     WHERE People.PersonID = Drivers.PersonID),
       
                                           [Full Name] = (SELECT [Full Name] = (People.FirstName + ' ' + People.SecondName + ' ' +
		                                                                        People.ThirdName + ' ' + People.LastName)
                                                          FROM People 
		 				                                  WHERE People.PersonID = Drivers.PersonID),           
		                                   ReleaseApplicationID 
		                   FROM  DetainedLicenses

						   INNER JOIN Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID
                           INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID

                           WHERE ReleaseApplicationID = @ReleaseApplicationID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReleaseApplicationID", R_App_ID);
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

        public static bool DeleteDetainedLicenese(int DetainID)
        {
            string DeleteQuery = @"delete from DetainedLicenses
                                       where DetainID = @DetainID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            SqlCommand command = new SqlCommand(DeleteQuery, connection);


            command.Parameters.AddWithValue("@DetainID", DetainID);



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



        public static int GetDetainIDByLicenseID(int licenseID)
        {
            int DetainID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select top  1 DetainID 
                             from DetainedLicenses
                             where DetainedLicenses.LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int detainID))
                {
                    DetainID = detainID;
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

            return DetainID;
        }
    }
}
