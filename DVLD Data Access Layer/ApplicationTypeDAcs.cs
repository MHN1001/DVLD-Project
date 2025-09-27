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
    public class ClsApplicationTypeDA
    {

        public static bool FindApplicationTypeByID(int ApplicationTypeID, ref string Title, ref float Fees)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    ApplicationTypeTitle,
					                ApplicationFees
									from ApplicationTypes 
                                    where ApplicationTypeID  = @ApplicationTypeID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;

                    Title = Convert.ToString(reader["ApplicationTypeTitle"]);
                    Fees = Convert.ToSingle(reader["ApplicationFees"]);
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

        public static bool UpdateApplicationType(int ApplicationTypeID, string Title, float Fees)
        {
            string UpdateQuery = @"update ApplicationTypes 
                                                set
						                    	ApplicationTypeTitle = @ApplicationTypeTitle,
                                                ApplicationFees = @ApplicationFees
                                   where ApplicationTypeID = @ApplicationTypeID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", Title);
            command.Parameters.AddWithValue("@ApplicationFees", Fees);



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

        public static DataTable GetAllApplicationTypes()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  * from ApplicationTypes";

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

        public static float GetApplicationTypeFeesByID(int ApplicationTypeID)
        {
            float ApplicationTypeFees = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select ApplicationFees from ApplicationTypes
                              where ApplicationTypeID  = @ApplicationTypeID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && float.TryParse(result.ToString(), out float num))
                {
                    ApplicationTypeFees = num;
                }
                else
                {
                    ApplicationTypeFees = -1;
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

            return ApplicationTypeFees;
        }


        public static string GetApplicationTypeNameByID(int ApplicationTypeID)
        {
            string ApplicationTypeName = string.Empty;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT ApplicationTypes.ApplicationTypeTitle
                             FROM ApplicationTypes
                             WHERE ApplicationTypeID = @ApplicationTypeID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null)
                {
                    ApplicationTypeName = Result.ToString();
                }

            }

            catch(Exception ex)
            {
                ApplicationTypeName = string.Empty;
                Util.LogExeptionInTheEventLog(ex);
            }

            finally
            {
                connection.Close();
            }

            return ApplicationTypeName;
        }
    }
}
