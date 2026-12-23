using System;
using System.Data;
using System.Security.Policy;
using Contacts_DAL;

namespace Contacts_BL
{
    public class clsCountry
    {

        public enum enMode { AddNew = 0,Update};

        public enMode Mode = enMode.AddNew;

        public int CountryID { set; get; }

        public string CountryName { set; get; } 

        public string Code { set; get; }
        public string PhoneCode { set; get; }

        private clsCountry(int CountryID,string CountryName,string Code,string PhoneCode)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
            this.Code = Code;
            this.PhoneCode = PhoneCode;

            Mode = enMode.Update;
        }

        public clsCountry()
        {
            this.CountryID = -1;
            this.CountryName = "";
            this.Code = "";
            this.PhoneCode = "";

            Mode = enMode.AddNew;

        }

        private bool _AddnewCountry()
        {
            this.CountryID = clsCountryDataAccess.AddNewCountry(this.CountryName,this.Code,this.PhoneCode);
            return (this.CountryID != -1);
        }

        public static clsCountry FindByID(int CountryID)
        {
            string CountryName = "",Code = "",PhoneCode = "";

            if (clsCountryDataAccess.GetCountryInfoByID(CountryID, ref CountryName,ref Code,ref PhoneCode))

                return new clsCountry(CountryID,CountryName,Code,PhoneCode);
            else
                return null;

        }

        //Homework1 Requirment 1 : Find Country By Name
        public static clsCountry FindByName(string CountryName)
        {
            int CountryID = -1;string Code = "", PhoneCode = "";

            if (clsCountryDataAccess.GetCountryInfoByName(CountryName, ref CountryID,ref Code,ref PhoneCode))

                return new clsCountry(CountryID, CountryName,Code,PhoneCode);
            else
                return null;

        }

        public bool Save()
        {

            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddnewCountry())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateCountry();

            }

            return false;

        }

        private bool _UpdateCountry()
        {
            return clsCountryDataAccess.UpdateCountry(this.CountryID, this.CountryName,this.Code,this.PhoneCode);
        }

        public static bool DeleteCountry(int CountryID)
        {
            return clsCountryDataAccess.DeleteCountry(CountryID);
        }

        public static DataTable GetAllCountries()
        {
            return clsCountryDataAccess.GetAllCountries();
        }

        public static bool isCountryExistByID(int CountryID)
        {
            return clsCountryDataAccess.IsCountryExist(CountryID);
        }

        //Homework1 Requirment 2 : Check Country Existance by name as well.
        public static bool isCountryExistByName(string CountryName)
        {
            return clsCountryDataAccess.IsCountryExistByName(CountryName);
        }




































    }
}
