using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DVLD_Data_Access_Layer.Global;
namespace DVLD_Data_Access_Layer
{
    public class ClsUserDA
    {
        public static bool FindUserByUserID(int UserID, ref int PersonID, ref string UserName, ref string PAssword
                                                 , ref bool IsActive)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    PersonID,
					                UserName,
					                Password,
                                    IsActive
									from Users 
                                    where UserID  = @UserID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = Convert.ToString(reader["UserName"]);
                    PAssword = Convert.ToString(reader["Password"]);
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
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

        public static int AddingUser(int PersonID, string UserName, string PAssword
                                                 , bool IsActive)
        {
            int UserID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"insert into Users(PersonID ,UserName , Password , IsActive)
                             values
                             (
                               @PersonID,
                               @UserName,
					        	@Password,
					        	@IsActive
                               )
                               select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", PAssword);
            command.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
                }


            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                UserID = 0;
            }
            finally
            {
                connection.Close();
            }

            return UserID;

        }

        public static bool UpdateUser(int UserID, int PersonID, string UserName, string PAssword
                                                 , bool IsActive)
        {
            string UpdateQuery = @"update Users 
                                                set
						                    	PersonID = @PersonID,
                                                UserName = @UserName, 
						                    	Password = @Password,
						                    	IsActive = @IsActive
						                    	 
                                   where UserID = @UserID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", PAssword);
            command.Parameters.AddWithValue("@IsActive", IsActive);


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

        public static int GetUserIDByUserNameAndPassword(string UserName, string PassWord)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select UserID from Users
							where UserName = @UserName
							and
                            Password = @Password";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", PassWord);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int num))
                {
                    UserID = num;
                }
                else
                {
                    UserID = -1;
                }

            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                UserID = -1;
            }
            finally
            {
                connection.Close();
            }

            return UserID;


        }

        public static bool IsUserActive(string UserName)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from Users
							where UserName = @UserName
							and
                            IsActive = 1";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);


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

        public static bool IsUserExistByPersonID(int PersonID)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select y='Y' from Users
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

        public static bool DeleteUser(int UserID)
        {
            string DeleteQuery = @"delete from Users
                                       where UserID = @UserID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            SqlCommand command = new SqlCommand(DeleteQuery, connection);


            command.Parameters.AddWithValue("@UserID", UserID);



            int EffectedRows = 0;
            try
            {
                connection.Open();

                EffectedRows = command.ExecuteNonQuery();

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

        public static DataTable getALlUsers()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  UserID , People.PersonID ,
                                     [FullName] =  People.FirstName + ' ' + People.SecondName + ' ' + ISNULL( People.ThirdName,'') +' ' + People.LastName,
                                     Users.UserName,
				                     Users.IsActive
                            FROM Users
							INNER JOIN People ON Users.PersonID = People.PersonID";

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

        public static DataTable GetUserByUserID(string UserID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  UserID , PersonID , [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                        FROM  People
										                                where People.PersonID = Users.PersonID )
                            , UserName, IsActive
                            from Users
                            Where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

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

        public static DataTable GetUserByUserName(string UserName)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  UserID , PersonID , [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                        FROM  People
										                                where People.PersonID = Users.PersonID )
                            , UserName, IsActive
                            from Users
                            Where UserName like @UserName + '%'";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);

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

        public static DataTable GetUserByPersonID(string PersonID)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  UserID , PersonID , [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                        FROM  People
										                                where People.PersonID = Users.PersonID )
                            , UserName, IsActive
                            from Users
                            Where PersonID like @PersonID + '%'";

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

        public static DataTable GetUserByFullName(string Name)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  UserID , PersonID , [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                        FROM  People
										                                where People.PersonID = Users.PersonID )
                            , UserName , IsActive
                            from Users
                            Where Users.PersonID = (select PersonID from People 
							                         where
													 (FirstName + ' ' + SecondName +
                                                      ' ' + ThirdName + ' ' + LastName) like @Name + '%') ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", Name);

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

        public static DataTable GetUsersByIsActiveType(bool IsActive)
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  UserID , PersonID , [Full Name] = (SELECT CASE WHEN People.ThirdName is  null then (People.FirstName + ' ' + People.SecondName +
                                                                                                                         ' ' + People.LastName)
														                      ELSE (People.FirstName + ' ' + People.SecondName +
                                                                                    ' ' + People.ThirdName + ' ' + People.LastName)
													                          END
                                                                        FROM  People
										                                where People.PersonID = Users.PersonID )
                            , UserName , IsActive
                            from Users
                            Where IsActive = @IsActive";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@IsActive", IsActive);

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


        public static string GetUserNameByID(int UserID)
        {
            string UserName = string.Empty;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT UserName
                             FROM Users
                             WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null)
                {
                    UserName = Result.ToString();
                }

            }
            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                UserName = string.Empty;
            }
            finally
            {
                connection.Close();
            }

            return UserName;
        }



        public static bool IsUserExist(string UserName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = "SELECT Found=1 FROM Users WHERE UserName = @UserName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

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

    }
}
