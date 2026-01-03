using ContactsBussinessLayer;
using System;
using System.Data;
using System.Diagnostics.Contracts;

namespace ContactConsoleApp_PresentationLayer
{
    internal class Program
    {
        static void TestFindContact(int ID)
        {
            clsContact Contact1 = clsContact.Find(ID);
            if (Contact1 != null)
            {
                Console.WriteLine($"Contact.ID           : {Contact1.ID}");
                Console.WriteLine($"Contact Full Name    : {Contact1.FirstName + " " + Contact1.LastName}");
                Console.WriteLine($"Contact Phone Number : {Contact1.Phone}");
                Console.WriteLine($"Email                : {Contact1.Email}");
                Console.WriteLine($"Address              : {Contact1.Address}");
                Console.WriteLine($"Date Of Birth        : {Contact1.DateOfBirth}");
                Console.WriteLine($"Country ID           : {Contact1.CountryID}");
                Console.WriteLine($"Image Path           : {Contact1.ImagePath}");
            }
            else
            {
                Console.WriteLine("Contact [{0}] Was Not Found", ID);
            }
        }
        static void TestAddNewContact()
        {
            clsContact Contact1 = new clsContact();
            Contact1.FirstName = "Sadeq";
            Contact1.LastName = "Alsafi";
            Contact1.Email = "sadeq88888888@gmail.com";
            Contact1.Address = "Jeddah";
            Contact1.DateOfBirth = new DateTime(1992, 11, 21, 12, 30, 0);
            Contact1.CountryID = 1;
            Contact1.ImagePath = "null";

            if (Contact1.Save())
            {
                Console.WriteLine("Contact Added Successfully With ID " + Contact1.ID);
            }
        }
        static void TestUpdateContact(int ID)
        {
            clsContact Contact1 = clsContact.Find(ID);
            if(Contact1!=null)
            {
                Contact1.FirstName = "Sadeq";
                Contact1.LastName = "Alsafi";
                Contact1.Email = "sadeq88888888@gmail.com";
                Contact1.Phone = "51541545454";
                Contact1.Address = "Jeddah";
                Contact1.DateOfBirth = new DateTime(1992, 11, 21, 12, 30, 0);
                Contact1.CountryID = 1;
                Contact1.ImagePath = "null";
                if(Contact1.Save())
                {
                    Console.WriteLine("Contact Updated Successfully");
                }
                else
                {
                    Console.WriteLine("Update Contact Failed");
                }
            }
            else
            {
                Console.WriteLine("There is no Contact With this ID to update");
            }
        }
        static void TestDeleteContact(int ID)
        {
            if (clsContact.IsContactExist(ID))
            {

                if (clsContact.DeleteContact(ID))
                {
                    Console.WriteLine("Contact Deleted Successfully");
                }
                else
                {
                    Console.WriteLine("Failed To Delete Contact");
                }
            }
            else
            {
                Console.WriteLine("No, Contact With ID " + ID + " Does Not Exist");
            }
        }
        static void ListContact()
        {
            DataTable dt = clsContact.GetAllContacts();

            Console.WriteLine("Contacts Data:");
            foreach(DataRow row in dt.Rows)
            {
                Console.WriteLine($"{row["ContactID"]}, { row["FirstName"]}, { row["LastName"]}, {row["Phone"]}, { row["Email"]}");
            }
        }
        static void IsContactExist(int ID)
        {
            if(clsContact.IsContactExist(ID))
            {
                Console.WriteLine("Yes, Contact Exists");
            }
            else
            {
                Console.WriteLine("No, Contact With ID " + ID + " Does Not Exist");
            }
        }

        static void TestFindCountry(string CountryName)
        {
            clsCountry Country = clsCountry.Find(CountryName);

            if (Country != null)
            {
                Console.WriteLine("Country ID        : {0}", Country.ID);
                Console.WriteLine("Country Name      : {0}", Country.CountryName);
                Console.WriteLine("Country Code      : {0}", Country.Code);
                Console.WriteLine("Country Phone Code: {0}", Country.PhoneCode);
                Console.WriteLine("\n");
            }
            else
            {
                Console.WriteLine("Country Was Not Found");
            }
        }
        static void TestFindCountry(int ID)
        {
            clsCountry Country = clsCountry.Find(ID);

            if(Country != null)
            {
                Console.WriteLine("Country ID        : {0}", Country.ID);
                Console.WriteLine("Country Name      : {0}", Country.CountryName);
                Console.WriteLine("Country Code      : {0}", Country.Code);
                Console.WriteLine("Country Phone Code: {0}", Country.PhoneCode);
                Console.WriteLine("\n");
            }
            else
            {
                Console.WriteLine("Country Was Not Found");
            }
        }
        static void TestAddNewCountry()
        {
            clsCountry Country = new clsCountry();
            Country.CountryName = "Yemen";
            Country.Code = "YEM";
            Country.PhoneCode = "006";
            if(Country.Save())
            {
                Console.WriteLine("The Was Saved Successfully With Country ID of {0}", Country.ID);
            }
        }
        static void TestUpdateCountry(int ID)
        {
            clsCountry Country = clsCountry.Find(ID);
            if (Country != null)
            {
                Country.CountryName = "Yemen";
                Country.Code = "YEM";
                Country.PhoneCode = "006";
                if (Country.Save())
                {
                    Console.WriteLine("Country Update Successfully");
                }
                else
                {
                    Console.WriteLine("Country Update Failed");
                }
            }
            else
            {
                Console.WriteLine("Country Was Not Found");
            }
        }
        static void TestDeleteCountry(int ID)
        {
            if (clsCountry.IsCountryExist(ID))
            {
                if (clsCountry.DeleteCountry(ID))
                {
                    Console.WriteLine("Country Deleted Successfully");
                }
                else
                {
                    Console.WriteLine("Deleting Country Failed");
                }
            }
            else
            {
                Console.WriteLine("Country Does Not Exist");
            }
        }
        static void ListCountries()
        {
            DataTable dt = clsCountry.GetAllClountries();
            Console.WriteLine("Countries Data:");
            foreach(DataRow row in dt.Rows)
            {
                Console.WriteLine($"{row["CountryID"]},{row["CountryName"]},{ row["Code"]},{row ["PhoneCode"]}");
            }

        }
        static void IsCountryExist(string CountryName)
        {
            if (clsCountry.IsCountryExist(CountryName))
            {
                Console.WriteLine("Yes, Country Exists");
            }
            else
            {
                Console.WriteLine("No, Country Does Not Exist");
            }
        }
        static void IsCountryExist(int ID)
        {
            if(clsCountry.IsCountryExist(ID))
            {
                Console.WriteLine("Yes, Country Exists");
            }
            else
            {
                Console.WriteLine("No, Country Does Not Exist");
            }
        }
        static void Main(string[] args)
        {
            //TestFindContact(8);
            //TestAddNewContact();
            //TestUpdateContact(9);
            //TestDeleteContact(9);
            //ListContact();
            //IsContactExist(1);
            //IsContactExist(100);
            //------------------------
            //TestFindCountry(1);
            TestAddNewCountry();
            //TestUpdateCountry(6);
            //TestDeleteCountry(6);
            //ListCountries();

            //IsCountryExist(1);
            //IsCountryExist("yemen");

            //TestFindCountry("germany");
            Console.ReadKey();
        }
    }
}
