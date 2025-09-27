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
    public class ClsLisenceClassDa
    {
        public static DataTable GetLicenseClassesNames()
        {
            DataTable datatable = new DataTable();


            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"select LicenseClasses.ClassName  
                            from LicenseClasses";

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


        public static int GetLicenseClassValidityByLicenseClassID(int LicenseClassID)
        {

            byte DefaultValidityLength = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT DefaultValidityLength
                             FROM LicenseClasses
                             WHERE LicenseClassID = @LicenseClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && byte.TryParse(Result.ToString(), out byte Validity))
                {
                    DefaultValidityLength = Validity;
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

            return DefaultValidityLength;

        }

        public static int GetLicenseClassIDByLicenseClassName(string LicenseClassName)
        {

            int LicenseClassID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT LicenseClassID
                             FROM LicenseClasses
                             WHERE ClassName = @ClassName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClassName", LicenseClassName);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int Validity))
                {
                    LicenseClassID = Validity;
                }

            }
            catch(Exception ex) 
            {
                LicenseClassID = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseClassID;
        }


        public static string GetLicenseClassNameByLicenseClassID(int LicenseClassID)
        {
            string LicenseClassName = string.Empty;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT LicenseClasses.ClassName
                             FROM LicenseClasses
                             WHERE LicenseClassID = @LicenseClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null)
                {
                    LicenseClassName = Result.ToString();
                }

            }
            catch(Exception ex) 
            {
                LicenseClassName = string.Empty;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseClassName;
        }

        public static int GetLicenseClassIDByL_D_LicenseAppID(int L_D_LicenseAppID)
        {
            int LicenseClassID = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        LicenseClasses.LicenseClassID
                             FROM  LicenseClasses
                             INNER JOIN LocalDrivingLicenseApplications ON LicenseClasses.LicenseClassID = LocalDrivingLicenseApplications.LicenseClassID
                             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_D_LicenseAppID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@L_D_LicenseAppID", L_D_LicenseAppID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    LicenseClassID = ID;
                }

            }
            catch(Exception ex) 
            {
                LicenseClassID = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseClassID;
        }

        public static float GetLicenseClassFeesByID(int LicenseClassID)
        {
            float LicenseClassFees = 0;

            SqlConnection connection = new SqlConnection(ClsSettingDA.ConnectionString);

            string query = @"SELECT        LicenseClasses.ClassFees
                             FROM  LicenseClasses
                             WHERE LicenseClasses.LicenseClassID = @LicenseClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if(Result != null && float.TryParse(Result.ToString(), out float Fees))
                {
                    LicenseClassFees = Fees;
                }

            }
            catch(Exception ex) 
            {
                LicenseClassFees = 0;
                 Util.LogExeptionInTheEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseClassFees;
        }
    }
}
