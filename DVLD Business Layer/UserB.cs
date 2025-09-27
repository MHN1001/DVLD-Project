using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;
using static DVLD_Business_Layer.ClsPerson;

namespace DVLD_Business_Layer
{
    public class ClsUser
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        ClsPerson  personinfo { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }


        public enum enUserMode { Add, Update };
        public enUserMode _UserMode;

        public ClsUser()
        {
            this.UserID = 0;
            this.PersonID = 0;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;


            _UserMode = enUserMode.Add;
        }


        private ClsUser(int userID, int personID, string userName, string password, bool isActive)
        {
            UserID = userID;
            PersonID = personID;
            this.personinfo = ClsPerson.FindPersonbyID(personID);
            UserName = userName;
            Password = password;
            IsActive = isActive;

            _UserMode = enUserMode.Update;
        }
        public static ClsUser FindUserByID(int UserID)
        {

            string _UserName = "", _Password = "";
            int _PersonID = -1;
            bool _IsActive = false;



            if(ClsUserDA.FindUserByUserID(UserID, ref _PersonID, ref _UserName, ref _Password, ref _IsActive))

            {
                return new ClsUser(UserID, _PersonID, _UserName, _Password, _IsActive);
            }
            else
                return null;
        }
        protected bool _AddingUser()
        {

            this.UserID = ClsUserDA.AddingUser(this.PersonID, this.UserName, this.Password, this.IsActive);


            if(this.UserID > 0)
            {
                return true;
            }
            return false;
        }

        protected bool _UpdateUser()
        {
            if(ClsUserDA.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool saveUser()
        {
            switch(_UserMode)
            {
                case enUserMode.Add:
                {
                    if(_AddingUser())
                    {
                        _UserMode = enUserMode.Update;
                        return true;
                    }
                    else
                        return false;
                }
                case enUserMode.Update:
                {
                    return _UpdateUser();
                }
            }
            return false;
        }

        public static int GetUserIDByUserNameAndPassword(string UserName, string PassWord)
        {
            return ClsUserDA.GetUserIDByUserNameAndPassword(UserName, PassWord);
        }

        public static bool IsUserActive(string UserName)
        {
            return ClsUserDA.IsUserActive(UserName);
        }
        public static bool DeleteUser(int UserID)
        {
            return ClsUserDA.DeleteUser(UserID);
        }
        public static bool IsUserExistByPersonID(int PersonID)
        {
            return ClsUserDA.IsUserExistByPersonID(PersonID);
        }

        public static string GetUserNameByID(int UserID)
        {
            return ClsUserDA.GetUserNameByID(UserID);
        }

        public static DataTable getALlUsers()
        {
            return ClsUserDA.getALlUsers();
        }

        public static DataTable GetUserByUserID(string UserID)
        {
            return ClsUserDA.GetUserByUserID(UserID);
        }

        public static DataTable GetUserByUserName(string UserName)
        {
            return ClsUserDA.GetUserByUserName(UserName);
        }

        public static DataTable GetUserByPersonID(string PersonID)
        {
            return ClsUserDA.GetUserByPersonID(PersonID);
        }

        public static DataTable GetUserByFullName(string FullName)
        {
            return ClsUserDA.GetUserByFullName(FullName);
        }

        public static DataTable GetUsersByIsActiveType(bool IsActive)
        {
            return ClsUserDA.GetUsersByIsActiveType(IsActive);
        }


        public static bool isUserExist(string UserName)
        {
            return ClsUserDA.IsUserExist(UserName);
        }
    }
}
