using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;
using System.Diagnostics;


namespace data_layer
{
    public class clsDataUser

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


        public static DataTable GetAllUsers()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users";

            SqlCommand command = new SqlCommand(quere, connection);
            
            

            

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                table.Load(reader);


                connection.Close();
                reader.Close();

            }
            catch(Exception ex)
            {
                logError(ex);

                
            }
            finally
            {
                connection.Close();
            }




            return table;
        } 
    

        public static bool findUser(int ID,string UserName)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users where UserID = @ID and UserName = @UserName";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {

                connection.Open();
                object result =  command.ExecuteScalar();
                if (result != null)
                    found = true;


            }
            catch(Exception ex)
            {
                logError(ex);
            }
            finally
            {
                connection.Close();

            }
            return found;
        }


        public static bool UserExist(string password, string UserName)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users where UserName = @UserName and Password = @password ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@password", password);
            command.Parameters.AddWithValue("@UserName", UserName);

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


        public static bool findUser(int ID)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users where UserID = @ID ";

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


        public static bool findUserPersonID(int ID)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users where PersonID = @ID ";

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




        public static bool findUser( string UserName)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users where UserName = @UserName";

            SqlCommand command = new SqlCommand(quere, connection);
            
            command.Parameters.AddWithValue("@UserName", UserName);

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


        public static int addUser(int personID,string UserName,string Password,bool isActive)
        {
            int id = -1;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"insert into Users values(@personID,@UserName,@Password,@isActive)
SELECT SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@personID",personID);
            command.Parameters.AddWithValue("@UserName",UserName);
            command.Parameters.AddWithValue("@Password",Password);
            command.Parameters.AddWithValue("@isActive",isActive);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null)
                    id = Convert.ToInt32(result);

            }
            catch(Exception ex)
            {
                logError(ex);
            }
            finally
            {

                connection.Close();
            }





            return id;
        }


        public static bool changePassWord(int  UserID,string Password)
        {
            bool changed = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "update users set Password = @Password where UserID=@UserID ";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            
            command.Parameters.AddWithValue("@Password", Password);
            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();

                if (result != 0)
                    changed = true;


            }

            catch(Exception ex)
            {
                logError(ex);

            }
            finally
            {
                connection.Close();
            }





            return changed;
        }
        public static bool Update(int  personid,string Password,string username,bool act)
        {
            bool changed = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "update users set Password = @Password ,UserName=@username,IsActive=@act where PersonID=@personid ";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@personid", personid);
            
            command.Parameters.AddWithValue("@Password", Password);
            
            command.Parameters.AddWithValue("@act", act);
            command.Parameters.AddWithValue("@username", username);
            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();

                if (result != 0)
                    changed = true;


            }

            catch(Exception ex)
            {
                logError(ex);

            }
            finally
            {
                connection.Close();
            }





            return changed;
        }


        public  static bool deleteUser(int UserID)
        {
            bool deleted = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "delete from Users where UserID=@UserID";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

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


        public static bool isActive(string UserName)
        {

            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users where UserName = @UserName and IsActive = 1";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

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


        public static bool getUser(int personID,ref int userid,ref string userN,ref bool act)
        {
            bool found = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Users where  PersonID=@personID";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@personID", personID);



            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    userid = (int)reader["UserID"];
                    userN = (string)reader["UserName"];
                    act = (bool)reader["IsActive"];

                    found = true;


                }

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



            return found;


        }



        public static int getPersonID(string password, string UserName)
        {
            int id = -1;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select PersonID from Users where UserName = @UserName and Password = @password ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@password", password);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    id = (int)result;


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

        
        public static int getUserID(int pid)
        {
            int id = -1;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select UserID from Users where PersonID = @pid ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@pid", pid);
            

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    id = (int)result;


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



        public static string getuserName(int PID)
        {
            
            string name = "";

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select UserName from Users where PersonID = @PID ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@PID", PID);


            try
            {

                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    name = (string)result;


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
