using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Policy;
using System.Diagnostics;


namespace data_layer
{
    public class clsDataPeople
    {

        private static void logError(Exception ex)
        {
            string sourceName = "DVLD";


            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");

            }


            EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Information);

        }



        public static DataTable GetAllPeople()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from People";

            SqlCommand command = new SqlCommand(quere, connection);





            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                table.Load(reader);


                connection.Close();
                reader.Close();

            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }




            return table;
        }




     

        public static bool findPerson(int ID, ref string NationalN,ref string PersonName, ref string SecondN, ref string ThirdN, ref string LastN, ref DateTime dateB, ref int gender, ref string address, ref string phone, ref string email, ref int country, ref string Image)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from People where PersonID = @ID ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@ID", ID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())

                {
                    found = true;
                    PersonName = (string)reader["FirstName"];
                    
                    SecondN = (string)reader["SecondName"];
                    if (reader["ThirdName"] != DBNull.Value)
                        ThirdN = (string)reader["ThirdName"];
                    LastN = (string)reader["LastName"];
                    dateB = (DateTime)reader["DateOfBirth"];
                    

                    email = (string)reader["Email"];
                    phone = (string)reader["Phone"];
                    address = (string)reader["Address"];
                    country = (int)reader["NationalityCountryID"];
                    if (reader["ImagePath"] != DBNull.Value)
                        Image = (string)reader["ImagePath"];
                    NationalN = (string)reader["NationalNo"];
                    
                    gender = (byte)reader["Gendor"];

                    
                }


            }
            catch (Exception ex)
            {
                logError(ex);
                
            }
            finally
            {
                connection.Close();

            }
            return found;
        }
        public static bool findPerson(ref int ID, string NationalN,ref string PersonName, ref string SecondN, ref string ThirdN, ref string LastN, ref DateTime dateB, ref int gender, ref string address, ref string phone, ref string email, ref int country, ref string Image)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from People where NationalNo = @NationalN ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@NationalN", NationalN);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())

                {
                    found = true;
                    PersonName = (string)reader["FirstName"];
                    ID = (int)reader["PersonID"];
                    SecondN = (string)reader["SecondName"];
                    if (reader["ThirdName"] != DBNull.Value)
                        ThirdN = (string)reader["ThirdName"];
                    LastN = (string)reader["LastName"];
                    dateB = (DateTime)reader["DateOfBirth"];
                    

                    email = (string)reader["Email"];
                    phone = (string)reader["Phone"];
                    address = (string)reader["Address"];
                    country = (int)reader["NationalityCountryID"];
                    if (reader["ImagePath"] != DBNull.Value)
                        Image = (string)reader["ImagePath"];
                    NationalN = (string)reader["NationalNo"];
                    
                    gender = (byte)reader["Gendor"];

                    
                }


            }
            catch (Exception ex)
            {
                logError(ex);
                
            }
            finally
            {
                connection.Close();

            }
            return found;
        }


        public static bool PersonExist(int ID)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from People where PersonID = @ID ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@ID", ID);


            try
            {

                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    found = true;


            }
            catch (Exception ex)
            {
                logError(ex);
            }
            finally
            {
                connection.Close();

            }
            return found;
        }


        public static bool PersonExist(string  nationalityN)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from People where NationalNo = @nationalityN ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@nationalityN", nationalityN);


            try
            {

                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    found = true;


            }
            catch (Exception ex)
            {
                logError(ex);
            }
            finally
            {
                connection.Close();

            }
            return found;
        }


        public static bool findPerson(string PersonName)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from People where PersonName = @PersonName";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@PersonName", PersonName);

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    found = true;


            }
            catch (Exception ex)
            {
                logError(ex);
            }
            finally
            {
                connection.Close();

            }
            return found;
        }


        public static int addPerson(string NationalN, string FirstN, string SecondN,string ThirdN,string LastN,DateTime dateB,int gender,string address, string phone,string email,int country,string Image )
        {
            int id = -1;


            SqlConnection connection = new SqlConnection(Connection.connectionString);
            string quere = "";

            if (Image != "") {
            quere = @"insert into People values(@NationalN,@FirstN,@SecondN,@ThirdN,@LastN,@dateB,@gender,@address,@phone,@email,@country,@Image)
SELECT SCOPE_IDENTITY()"; }
            else
            {
                 quere = @"insert into People values(@NationalN,@FirstN,@SecondN,@ThirdN,@LastN,@dateB,@gender,@address,@phone,@email,@country,DBNull.Value)
SELECT SCOPE_IDENTITY()";
            }


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@NationalN", NationalN);
            command.Parameters.AddWithValue("@FirstN", FirstN);
            command.Parameters.AddWithValue("@SecondN", SecondN);
            command.Parameters.AddWithValue("@ThirdN", ThirdN);
            command.Parameters.AddWithValue("@LastN", LastN);
            command.Parameters.AddWithValue("@dateB", dateB);
            command.Parameters.AddWithValue("@gender", gender);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@country", country);
            if(Image!="")
            command.Parameters.AddWithValue("@Image", Image);


            try
            {
                connection.Open();
                object result1 = command.ExecuteScalar();
                int result = Convert.ToInt32(result1);
                
                    id = result;

            }
            catch (Exception ex)
            {
                logError(ex);
            }
            finally
            {

                connection.Close();
            }





            return id;
        }


    

        public static bool deletePerson(int PersonID)
        {
            bool deleted = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "delete from People where PersonID=@PersonID";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();

                if (result != 0)
                    deleted = true;


            }

            catch (Exception ex)
            {
                logError(ex);

            }
            finally
            {
                connection.Close();
            }



            return deleted;
        }



        public static bool updatePerson(int id,string NationalN, string FirstN, string SecondN, string ThirdN, string LastN, DateTime dateB, int gender, string address, string phone, string email, int country, string Image)
        {
            bool updated = false;


            SqlConnection connection = new SqlConnection(Connection.connectionString);
            string quere = @"UPDATE People
                      SET NationalNo = @NationalN,
                          FirstName = @FirstN,
                          SecondName = @SecondN,
                          ThirdName = @ThirdN,
                          LastName = @LastN,
                          DateOfBirth = @dateB ,
                          Gendor = @gender,
                          Address = @address,
                          Phone = @phone,
                          Email = @email,
                          NationalityCountryID = @country,
                          ImagePath = @Image
                      WHERE PersonID = @id";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@NationalN", NationalN);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@FirstN", FirstN);
            command.Parameters.AddWithValue("@SecondN", SecondN);
            command.Parameters.AddWithValue("@ThirdN", ThirdN);
            command.Parameters.AddWithValue("@LastN", LastN);
            command.Parameters.AddWithValue("@dateB", dateB);
            command.Parameters.AddWithValue("@gender", gender);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@country", country);
                command.Parameters.AddWithValue("@Image", Image);


            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();
               

                if (result == 1)
                    updated = true;
            }
            catch (Exception ex)
            {
                logError(ex);
            }
            finally
            {

                connection.Close();
            }



            return updated;
        }




        public static string getPersonName(int id)
        {
            string name="";

            SqlConnection connection = new SqlConnection(Connection.connectionString);
            string quere = "select FirstName + ' ' + SecondName+' '+COALESCE(ThirdName,'')+' '+LastName as FullName from People where PersonID=@id";

           


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                object result1 = command.ExecuteScalar();
                name = (string)result1;


            }
            catch (Exception ex)
            {
                logError(ex);
            }
            finally
            {

                connection.Close();
            }





            return name;
        }



    }
}
