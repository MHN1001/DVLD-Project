using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer.Global;


namespace DVLD_Data_Access_Layer
{
    public class clsCountryDA
    {

        public static string GetCountryNameByCountryID(int CountryID)
        {
            string CountryName = "";

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select CountryName  from Countries
                             where CountryID = @CountryID";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && !string.IsNullOrEmpty(result.ToString()))
                {

                    CountryName = result.ToString();
                }
            }
            catch(Exception ex)
            {
                Util.LogExeptionInTheEventLog(ex);
                return "";
            }
            finally
            {
                connection.Close();
            }

            return CountryName;
        }



        public static int GetCountryIDByCountryName(string CountryName)
        {
            int CountryID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select CountryID  from Countries
                             where UPPER(CountryName) = UPPER(@CountryName)";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int ID))
                {

                    CountryID = ID;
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

            return CountryID;
        }

    }
}
