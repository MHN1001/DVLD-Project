using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DVLD_Data_Access_Layer
{
    public  class ClsSettingDA
    {

        public static string ConnectionString = ConfigurationManager.ConnectionStrings["MyDBconnection"].ConnectionString;
       
        public static DataTable GetAllCountries()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select CountryName  
                            from Countries";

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

            //catch(Exception ex)
            //{
            //}
            finally
            {
                connection.Close();
            }

            return datatable;
        }
    }
}


