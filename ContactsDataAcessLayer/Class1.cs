using Microsoft.SqlServer.Server;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;

namespace ContactsDataAcessLayer
{
    public class clsContactDataAccess
    {


        public static bool GetContactInfoByID(int ID, ref string FirstName, ref string LastName,
                ref string Email, ref string Phone, ref string Address, ref DateTime DateOfBirth, ref int CountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select * from Contacts where ContactID=@ContactID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@ContactID", ID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    FirstName = (string)Reader["FirstName"];
                    LastName = (string)Reader["LastName"];
                    Email = (string)Reader["Email"];
                    Phone = (string)Reader["Phone"];
                    Address = (string)Reader["Address"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    CountryID = (int)Reader["CountryID"];
                    ImagePath = Reader["ImagePath"] == DBNull.Value ? "NULL" : (string)Reader["ImagePath"];
                    isFound = true;
                }
                else
                {
                    isFound = false;
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                Connection.Close();
            }
            return isFound;
        }
        public static int AddNewContact(string FirstName, string LastName, string Email, string Phone, string Address, DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            int ContactID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"insert into Contacts (FirstName, LastName, Email, Phone, Address, DateOfBirth,CountryID,ImagePath)
            values (@FirstName, @LastName, @Email, @Phone, @Address, @DateOfBirth, @CountryID, @ImagePath);
            SELECT SCOPE_IDENTITY();";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@CountryID", CountryID);
            if (ImagePath != "")
            {
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            }
            else
            {
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
            }
            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                Connection.Close();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ContactID = insertedID;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return ContactID;
        }
        public static bool UpdateContact(int ID,string FirstName, string LastName, string Email, string Phone, string Address, DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"update Contacts 
                            set FirstName = @FirstName,
                                LastName = @LastName,
                                Email = @Email,
                                Phone = @Phone,
                                Address = @Address,
                                DateOfBirth = @DateOfBirth,
                                CountryID = @CountryID,
                                ImagePath = @ImagePath
                                where ContactID = @ContactID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@ContactID", ID);
            Command.Parameters.AddWithValue("@FirstName",FirstName);
            Command.Parameters.AddWithValue("@LastName",LastName);
            Command.Parameters.AddWithValue("@Email",Email);
            Command.Parameters.AddWithValue("@Phone",Phone);
            Command.Parameters.AddWithValue("@Address",Address);
            if (ImagePath != "")
            {
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            }
            else
            {
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
            }
            Command.Parameters.AddWithValue("@DateOfBirth",DateOfBirth);
            Command.Parameters.AddWithValue("@CountryID",CountryID);
            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
               // Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
            return (rowsAffected > 0);
        }
        public static bool DeleteContact(int ID)
        {
            int rowsEffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"delete from Contacts where ContactID = @ContactID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@ContactID", ID);

            try
            {
                Connection.Open();
                rowsEffected = Command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                //Console.WriteLine(ex.Message);
                
            }
            finally
            {
                Connection.Close();
            }

            return (rowsEffected > 0);
        }
        public static DataTable GetAllContacts()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select * from Contacts";
            SqlCommand Command = new SqlCommand(query, Connection);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if(Reader.HasRows)
                {
                    dt.Load(Reader);
                }
                Reader.Close();
                Connection.Close();
            }
            catch(Exception ex)
            {
               //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return dt;
        }
        public static bool IsContactExist(int ID)
        {
            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select Found=1 from Contacts where ContactID = @ContactID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@ContactID", ID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                isFound = Reader.HasRows;
                Connection.Close();
            }
            catch(Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return isFound;
        }
        
    }
    public class clsCountryDataAccess
    {
        public static bool GetCountryInfoByID(int ID, ref string CountryName, ref string Code, ref string PhoneCode)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select * from Countries where CountryID = @CountryID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CountryID", ID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    CountryName = (string)Reader["CountryName"];
                    Code = (string)Reader["Code"];
                    PhoneCode = (string)Reader["PhoneCode"];
                    isFound = true;
                }
                Connection.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return isFound;
        }
        public static bool GetCountryInfoByName(ref int ID, string CountryName, ref string Code, ref string PhoneCode)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select * from Countries where CountryName = @CountryName";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    ID = (int)Reader["CountryID"];
                    Code = (string)Reader["Code"];
                    PhoneCode = (string)Reader["PhoneCode"];
                    isFound = true;
                }
                Connection.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return isFound;
        }
        public static int AddNewCountry(string CountryName, string Code, string PhoneCode)
        {
            int CountryID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"insert into Countries (CountryName, Code, PhoneCode)
            values (@CountryName, @Code, @PhoneCode);
            SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CountryName", CountryName);
            Command.Parameters.AddWithValue("@Code", Code);
            Command.Parameters.AddWithValue("@PhoneCode", PhoneCode);
            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                Connection.Close();

                if(result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    CountryID = InsertedID;
                }
            }
            catch(Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return CountryID;
        }
        public static bool UpdateCountry(int ID, string CountryName, string Code, string PhoneCode)
        {
            int rowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"update Countries set CountryName = @CountryName, Code = @Code, PhoneCode = @PhoneCode where CountryID = @CountryID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CountryID", ID);
            Command.Parameters.AddWithValue("@CountryName", CountryName);
            Command.Parameters.AddWithValue("@Code", Code);
            Command.Parameters.AddWithValue("@PhoneCode", PhoneCode);

            try
            {
                Connection.Open();
                rowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return (rowAffected > 0);
        }
        public static bool DeleteCountry(int ID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"delete from Countries where CountryID = @CountryID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CountryID", ID);
            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch(Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }


            return (RowAffected > 0);

        }
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select * from Countries";
            SqlCommand Command = new SqlCommand(query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if(Reader.HasRows)
                {
                    dt.Load(Reader);
                }

                Connection.Close();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }


            return dt;
        }
        public static bool IsCountryExist(int ID)
        {
            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select Found=1 from Countries where CountryID = @CountryID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CountryID", ID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                isFound = Reader.HasRows;
                Connection.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return isFound;
        }
        public static bool IsCountryExist(string CountryName)
        {
            bool isFound = false;


            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select Found=1 from Countries where CountryName = @CountryName";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                isFound = Reader.HasRows;
                Connection.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return isFound;

            
        }
    }
}
