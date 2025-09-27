using System;

using System.Windows.Forms;
using DVLD_Business_Layer;
using Microsoft.Win32;

    public static class clsGlobal
    {
        public static ClsUser CurrentUser;

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {

            string KeyName = "LoginData";
            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD_Login";
            try
            {
                // concatonate username and passwrod with seperator.
                string dataToSave = Username + "#//#" + Password;

                Registry.SetValue(KeyPath, KeyName, dataToSave);
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }


        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD_Login";
            string KeyName = "LoginData";

            try
            {
                string Value = Registry.GetValue(KeyPath, KeyName, null) as string;

                if(Value != null)
                {
                    Console.WriteLine(Value); // Output each line of data to the console
                    string[] result = Value.Split(new string[] { "#//#" }, StringSplitOptions.None);

                    Username = result[0];
                    Password = result[1];

                    return true;
                }
                else
                    return false;
            }

            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }
    }



