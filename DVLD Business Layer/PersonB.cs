using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;
using System.Data;

namespace DVLD_Business_Layer
{
    public class ClsPerson
    {
        public int PersonID { get; set; }
        public string NationalityNumber { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public int Gender { get; set; }
        public string Adress { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }

        public enum enPersonMode { Add, Update };
        public enPersonMode _PersonMode;

        public ClsPerson()
        {
            this.PersonID = 0;
            this.NationalityNumber = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.BirthDate = DateTime.Now;
            this.Gender = 1;
            this.Adress = "";
            this.PhoneNumber = "";
            this.Email = "";
            this.NationalityCountryID = 0;
            this.ImagePath = "";

            _PersonMode = enPersonMode.Add;
        }

        protected ClsPerson(int PersonID, string NationalityNumber, string FirstName, string SecondName, string ThirdName, string LastName, DateTime BirthDate,
                            int Gender, string PhoneNumber, string Email, string Addresses, int NationalityCountryID, string ImagePath)
        {


            this.PersonID = PersonID;
            this.NationalityNumber = NationalityNumber;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.BirthDate = BirthDate;
            this.Gender = Gender;
            this.Adress = Adress;
            this.PhoneNumber = PhoneNumber;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;

            _PersonMode = enPersonMode.Update;
        }


        public string FullName()
        {
            if(ThirdName == string.Empty)
            {
                return this.FirstName + " " + this.SecondName + " " + this.LastName;
            }
            else
            {
                return this.FirstName + " " + this.SecondName + " " + this.ThirdName + " " + this.LastName;
            }
        }

        public static ClsPerson FindPersonbyID(int PersonID)
        {

            string _NationalityNumber = "", _FirstName = "", _SecondName = "", _ThirdName = "", _LastName = "",
            _PhoneNumber = "", _Email = "", _Adress = "", _ImagePath = "";
            int _Gender = -1, _NationalityCountryID = -1;
            DateTime _BirthDate = new DateTime();



            if(ClsPersonDA.FindPersonByID(PersonID, ref _NationalityNumber, ref _FirstName, ref _SecondName,
                                          ref _ThirdName, ref _LastName, ref _BirthDate, ref _Gender, ref _PhoneNumber,
                                          ref _Email, ref _Adress, ref _NationalityCountryID, ref _ImagePath))

            {



                return new ClsPerson(PersonID, _NationalityNumber, _FirstName, _SecondName, _ThirdName,
                                      _LastName, _BirthDate, _Gender, _PhoneNumber, _Email
                                     , _Adress, _NationalityCountryID, _ImagePath);

            }
            else
                return null;
        }


        public static int GetPersonbyNationalNO(string NationalNO)
        {
            return ClsPersonDA.GetPersonIDByNationalNo(NationalNO);
        }

        public static int GetPersonIDByPhone(string Phone)
        {
            return ClsPersonDA.GetPersonIDByPhoneNumber(Phone);
        }

        public static int GetPersonIDByEmail(string Email)
        {
            return ClsPersonDA.GetPersonIDByEmail(Email);
        }

        public static int GetPersonIDByUserID(int UserID)
        {
            return ClsPersonDA.GetPersonIDByUserID(UserID);
        }

        public static int GetPersonIdByApplicationID(int AppID)
        {
            return ClsPersonDA.GetPersonIdByApplicationID(AppID);
        }

        public static int GetPersonIdByLocalLicenseID(int LocalLicenseID)
        {
            return ClsPersonDA.GetPersonIdByLocalLicenseID(LocalLicenseID);
        }


        public static int GetPersonIdByDetainID(int DetainID)
        {
            return ClsPersonDA.GetPersonIdByDetainID(DetainID);
        }

        protected bool _AddingPerson()
        {

            this.PersonID = ClsPersonDA.AddingPerson(this.NationalityNumber, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                                                     this.BirthDate, this.Gender, this.PhoneNumber, this.Email, this.Adress
                                                    , this.NationalityCountryID, this.ImagePath);


            if(this.PersonID > 0)
            {

                return true;
            }
            return false;
        }

        //Not yet
        protected bool _UpdatePerson()
        {
            if(ClsPersonDA.UpdatePersonInfo(this.PersonID, this.NationalityNumber, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                                                     this.BirthDate, this.Gender, this.PhoneNumber, this.Email, this.Adress
                                                    , this.NationalityCountryID, this.ImagePath))
            {
                return true;
            }
            else { return false; }
        }

        public static bool IsPersonExistByNationalityNumber(string NationaityNumbe)
        {
            return ClsPersonDA.IsPersonExistByNationalityNumber(NationaityNumbe);
        }
        public static bool IsPersonExistByPersonID(int PersonID)
        {
            return ClsPersonDA.IsPersonExistByPersonID(PersonID);
        }
        public static bool DeletePersonInfos(int PersonID)
        {
            return ClsPersonDA.DeletePersonInfos(PersonID);
        }

        public static DataTable GetAllPeople()
        {
            return ClsPersonDA.GetAllPeopleDataTable();
        }

        public static DataTable GetPersonByPersonID(string PersonID)
        {
            return ClsPersonDA.GetPersonDataTableByPersonID(PersonID);
        }

        public static DataTable GetPersonByNationalityNumber(string NationalityNumber)
        {
            return ClsPersonDA.GetPersonDataTableByNationalityNumber(NationalityNumber);
        }

        public static DataTable GetPeopleByFirstName(string FirstName)
        {
            return ClsPersonDA.GetPeopleDataTableByFirstName(FirstName);
        }

        public static DataTable GetPeopleBySecondName(string SecondName)
        {
            return ClsPersonDA.GetPeopleDataTableBySecondName(SecondName);
        }

        public static DataTable GetPeopleByThirdName(string ThirdName)
        {
            return ClsPersonDA.GetPeopleDataTableByThirdName(ThirdName);
        }

        public static DataTable GetPeopleByLastName(string LastName)
        {
            return ClsPersonDA.GetPeopleDataTableByLastName(LastName);
        }

        public static DataTable GetPeopleByNationality(string Nationality)
        {
            return ClsPersonDA.GetPeopleDataTableByNationality(Nationality);
        }

        public static DataTable GetPeopleByGender(string Gender)
        {
            return ClsPersonDA.GetPeopleDataTableByGender(Gender);
        }

        public static DataTable GetPersonByPhoneNumber(string phoneNumber)
        {
            return ClsPersonDA.GetPersonDataTableByPhoneNumber(phoneNumber);
        }

        public static DataTable GetPersonByEmail(string Email)
        {
            return ClsPersonDA.GetPersonDataTableByEmail(Email);
        }


        public bool savePerson()
        {
            switch(_PersonMode)
            {
                case enPersonMode.Add:
                {
                    if(_AddingPerson())
                    {
                        _PersonMode = enPersonMode.Update;
                        return true;
                    }
                    else
                        return false;
                }
                case enPersonMode.Update:
                {
                    return _UpdatePerson();
                }
            }
            return false;
        }
    }
}
