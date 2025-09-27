using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer.Global;
namespace DVLD_Data_Access_Layer
{
    public class ClsTestTypeDA
    {
        public static bool FindTestTypeByID(int TestTypeID, ref string Title, ref string Description, ref float Fees)
        {
            bool ISFound = false;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select
                                    TestTypeTitle,
					                TestTypeDescription,
									TestTypeFees
									from TestTypes 
                                    where TestTypeID  = @TestTypeID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    ISFound = true;

                    Title = Convert.ToString(reader["TestTypeTitle"]);
                    Description = Convert.ToString(reader["TestTypeDescription"]);
                    Fees = Convert.ToSingle(reader["TestTypeFees"]);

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

        public static bool UpdateTestType(int TestTypeID, string Title, string Description, float Fees)
        {
            string UpdateQuery = @"update TestTypes 
                                                set
						                    	TestTypeTitle = @TestTypeTitle,
						                    	TestTypeDescription = @TestTypeDescription,
                                                TestTypeFees = @TestTypeFees
                                   where TestTypeID = @TestTypeID";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);


            SqlCommand command = new SqlCommand(UpdateQuery, connection);


            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@TestTypeTitle", Title);
            command.Parameters.AddWithValue("@TestTypeDescription", Description);
            command.Parameters.AddWithValue("@TestTypeFees", Fees);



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

        public static DataTable GetAllTestTypes()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select  * from TestTypes";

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

        public static float GetTestTypeFeesByID(int TestTypeID)
        {
            float TestTypeFees = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select TestTypeFees from TestTypes
							where TestTypeID = @TestTypeID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && float.TryParse(result.ToString(), out float Fees))
                {
                    TestTypeFees = Fees;
                }
                else
                {
                    TestTypeFees = -1;
                }

            }

            catch(Exception ex) 
            {
                 Util.LogExeptionInTheEventLog(ex);
                TestTypeFees = -1;
            }
            finally
            {
                connection.Close();
            }

            return TestTypeFees;
        }
    }
}
