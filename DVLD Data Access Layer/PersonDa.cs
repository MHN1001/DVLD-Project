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
    public class ClsPersonDA
    {
        public static bool FindPersonByID(int PersonID, ref string NationalityNumber, ref string FirstName,
                                           ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime BirthDate,
                                          ref int Gender, ref string PhoneNumber, ref string Email,
                                          ref string Adress, ref int NationalityCountryID, ref string ImagePath)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    NationalNo,
                                    FirstName,
					                SecondName,
					                ThirdName = case when ThirdName is null then ''
					                            else ThirdName
					              			  end,
                                    LastName,
                                    Gendor,
                                    DateOfBirth,
					                Address,
					                Phone,
					                Email = case when Email is null then ''
					                         else Email
					              			end,
					                NationalityCountryID,
					                ImagePath = case when ImagePath is null then ''
					                         else ImagePath
					              		   end
                                    from People 
                                    where PersonID  = @PersonID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;

                    NationalityNumber = Convert.ToString(reader["NationalNo"]);
                    FirstName = Convert.ToString(reader["FirstName"]);
                    SecondName = Convert.ToString(reader["SecondName"]);
                    ThirdName = Convert.ToString(reader["ThirdName"]);
                    LastName = Convert.ToString(reader["LastName"]);
                    Gender = Convert.ToInt32(reader["Gendor"]);
                    BirthDate = (DateTime)reader["DateOfBirth"];
                    PhoneNumber = Convert.ToString(reader["Phone"]);
                    Email = Convert.ToString(reader["Email"]);
                    Adress = Convert.ToString(reader["Address"]);
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    ImagePath = Convert.ToString(reader["ImagePath"]);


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

        public static int GetPersonIdByDetainID(int DetainID)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT  People.PersonID      
                             FROM Licenses
                             INNER JOIN DetainedLicenses ON Licenses.LicenseID = DetainedLicenses.LicenseID
                             INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID INNER JOIN
                             People ON Drivers.PersonID = People.PersonID
                             Where DetainedLicenses.DetainID = @DetainID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DetainID", DetainID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int num))
                {
                    PersonID = num;
                }
                else
                {
                    PersonID = -1;
                }

            }
            catch(Exception ex)
            {
                PersonID = -1;
                Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }
        public static int GetPersonIDByNationalNo(string NationalityNumber)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID from People
                             where NationalNo  = @NationalNo";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalityNumber);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int num))
                {
                    PersonID = num;
                }
                else
                {
                    PersonID = -1;
                }

            }

            catch(Exception ex)
            {
                Util.LogExeptionInTheEventLog(ex);
            PersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }

        public static int GetPersonIDByPhoneNumber(string Phone)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID from People
                              where Phone  = @Phone";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Phone", Phone);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int num))
                {
                    PersonID = num;
                }
                else
                {
                    PersonID = -1;
                }

            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                PersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }

        public static int GetPersonIDByEmail(string Email)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID from People
                              where Email  = @Email";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", Email);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int num))
                {
                    PersonID = num;
                }
                else
                {
                    PersonID = -1;
                }

            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                PersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }

        public static int GetPersonIDByUserID(int UserID)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID from Users
                              where UserID  = @UserID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int num))
                {
                    PersonID = num;
                }
                else
                {
                    PersonID = -1;
                }

            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                PersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }

        public static int GetPersonIdByApplicationID(int AppID)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT People.PersonID  
                             FROM   Applications
                             INNER JOIN People ON Applications.ApplicantPersonID = People.PersonID
                             WHERE Applications.ApplicationID = @ApplicationID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", AppID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int ID))
                {
                    PersonID = ID;
                }
                else
                {
                    PersonID = -1;
                }

            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                PersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }


        public static int GetPersonIdByLocalLicenseID(int LocalLicenseID)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT People.PersonID    
                             FROM   People 
                             INNER JOIN Drivers ON People.PersonID = Drivers.PersonID
                             INNER JOIN Licenses ON Drivers.DriverID = Licenses.DriverID
                             WHERE Licenses.LicenseID = @LicenseID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LocalLicenseID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int ID))
                {
                    PersonID = ID;
                }
                else
                {
                    PersonID = -1;
                }

            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                PersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }
        public static int AddingPerson(string NationalityNumber, string FirstName
                                       , string SecondName, string ThirdName
                                       , string LastName, DateTime BirthDate
                                       , int Gendor, string PhoneNumber, string Email
                                        , string Adress, int NationalityCountryID, string ImagePath)
        {
            int PersonID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into People(FirstName ,SecondName , ThirdName , LastName ,
                                                NationalNo,
                                                Gendor, DateOfBirth , Address , Phone, Email, 
				                                NationalityCountryID, ImagePath)
                             values
                             (
                               @FirstName,
                               @SecondName,
					        	case WHEN TRIM(@ThirdName) = '' then null
						                    	            else @ThirdName
						                    				end,
					        	@LastName,
								@NationalNo,
					        	@Gendor,
					        	@DateOfBirth,
					        	@Address,
					        	@Phone,
					        	case WHEN TRIM(@Email) = '' then null
						                    	        else @Email 
						                    			end,
					        	@NationalityCountryID,
					        	case WHEN TRIM(@ImagePath) = '' then null
						                    	            else @ImagePath
						                    				end
                               )
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@NationalNo", NationalityNumber);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@DateOfBirth", BirthDate);
            command.Parameters.AddWithValue("@Address", Adress);
            command.Parameters.AddWithValue("@Phone", PhoneNumber);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                PersonID = 0;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }



        //not yet
        public static bool UpdatePersonInfo(int PersonID, string NationalityNumber, string FirstName
                                       , string SecondName, string ThirdName
                                       , string LastName, DateTime BirthDate
                                       , int Gendor, string PhoneNumber, string Email
                                        , string Adress, int NationalityCountryID, string ImagePath)
        {
            string UpdateQuery = @"update People 
                                                set
						                    	NationalNo = @NationalNo,
                                                FirstName = @FirstName, 
						                    	SecondName = @SecondName,
						                    	ThirdName = case WHEN TRIM(@ThirdName) = '' then null
						                    	            else @ThirdName
						                    				end,
						                    	LastName = @LastName,
						                    	Gendor = @Gendor,
						                    	DateOfBirth = @DateOfBirth,
						                    	Address = @Address,
						                    	Phone = @Phone,
						                    	Email = case WHEN TRIM(@Email) = '' then null
						                    	        else @Email 
						                    			end,
						                    	NationalityCountryID = @NationalityCountryID,
						                    	ImagePath = case WHEN TRIM(@ImagePath) = '' then null
						                    	            else @ImagePath
						                    				end
                                     where PersonID = @PersonID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalityNumber);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@DateOfBirth", BirthDate);
            command.Parameters.AddWithValue("@Address", Adress);
            command.Parameters.AddWithValue("@Phone", PhoneNumber);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);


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





        public static bool IsPersonExistByNationalityNumber(string NationalityNumber)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from People
                             where upper(NationalNo) = upper(@NationalNumber)";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNumber", NationalityNumber);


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
        public static bool IsPersonExistByPersonID(int PersonID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from People
                             where PersonID = @PersonID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);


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

        public static bool DeletePersonInfos(int PersonID)
        {
            string DeleteQuery = @"delete from People
                                       where PersonID = @PersonID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            SqlCommand command = new SqlCommand(DeleteQuery, connection);


            command.Parameters.AddWithValue("@PersonID", PersonID);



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

        public static DataTable GetAllPeopleDataTable()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People";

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

        public static DataTable GetPersonDataTableByPersonID(string PersonID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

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

        public static DataTable GetPersonDataTableByNationalityNumber(string NationalityNumber)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where NationalNo Like @NationalNo + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalityNumber);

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

        public static DataTable GetPeopleDataTableByFirstName(string FirstName)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where FirstName like @FirstName + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("FirstName", FirstName);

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

        public static DataTable GetPeopleDataTableBySecondName(string SecondName)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where SecondName like @SecondName + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SecondName", SecondName);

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

        public static DataTable GetPeopleDataTableByThirdName(string ThirdName)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where ThirdName like @ThirdName + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);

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

        public static DataTable GetPeopleDataTableByLastName(string LastName)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where LastName like @LastName + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LastName", LastName);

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

        public static DataTable GetPeopleDataTableByNationality(string Nationality)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where NationalityCountryID = (select CountryID from Countries
                                                                  where CountryName = @CountryName);";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", Nationality);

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

        public static DataTable GetPeopleDataTableByGender(string Gender)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where Gendor = @Gendor";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Gendor", Gender);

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

        public static DataTable GetPersonDataTableByPhoneNumber(string phoneNumber)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where Phone like @Phone + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Phone", phoneNumber);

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

        public static DataTable GetPersonDataTableByEmail(string Email)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select PersonID, NationalNo , FirstName ,
                                    SecondName , ThirdName , LastName ,
	                                Gendor = case when Gendor = 1 then 'Male'
	                                              else 'Female'
				                             end,
	                                DateOfBirth ,
	                                Nationality = (select CountryName from Countries
	                                               where Countries.CountryID = People.NationalityCountryID),
	                                Phone , Email
                                    from People
                                    where Email like @Email + '%' ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", Email);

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
    }
}
