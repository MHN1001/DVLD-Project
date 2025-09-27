using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_Data_Access_Layer;


namespace DVLD_Business_Layer
{
    public class ClsTestType
    {
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };

        public int TestTypeID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public float Fees { get; set; }


        public static DataTable GetAllTestTypes()
        {
            return ClsTestTypeDA.GetAllTestTypes();
        }

        private ClsTestType(int TestTypeID, string Title, string Description, float Fees)
        {
            this.TestTypeID = TestTypeID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
        }

        public static ClsTestType FindTestTypeByID(int TestTypeID)
        {
            string _Title = "";
            string _Description = "";
            float _Fees = -1;

            if(ClsTestTypeDA.FindTestTypeByID(TestTypeID, ref _Title, ref _Description, ref _Fees))

            {
                return new ClsTestType(TestTypeID, _Title, _Description, _Fees);
            }
            else
                return null;
        }

        public bool UpdateTestType()
        {
            if(ClsTestTypeDA.UpdateTestType(this.TestTypeID, this.Title, this.Description, this.Fees))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static float GetTestTypeFeesByID(int TestTypeID)
        {
            return ClsTestTypeDA.GetTestTypeFeesByID(TestTypeID);
        }
    }
}
