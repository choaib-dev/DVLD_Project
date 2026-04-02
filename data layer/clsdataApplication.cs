using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Policy;
using System.Net;
using System.Diagnostics.SymbolStore;
using System.Net.Sockets;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Diagnostics;


namespace data_layer
{
    public class clsdataApplication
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



        public static DataTable GetAllappTypes()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from ApplicationTypes";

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

        public static DataTable GetAlltestTypes()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from TestTypes";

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


        public static DataTable getlicenseClasses()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select ClassName from LicenseClasses";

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


        public static DataTable checkPersonAplications(int id, int type)
        {

            DataTable table=new DataTable();



            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select ApplicationID from Applications where ApplicantPersonID=@id and ApplicationTypeID=@type and ApplicationStatus = 1";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@type", type);




            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();


                table.Load(reader);

                connection.Close();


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


        public static bool checkPerson(int id)
        {
            bool found = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Applications where ApplicantPersonID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);





            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    found = true;

                connection.Close();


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


        public static int addAplication(int personID,DateTime date,int typeID,int status,DateTime ldate,float fees,int userid)
        {
            int id = -1;



            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"
        INSERT INTO Applications
        VALUES(@personID, @date, @typeID, @status, @ldate, @fees, @userid);
        SELECT SCOPE_IDENTITY();
    ";



            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@userid", userid);
            command.Parameters.AddWithValue("@personID", personID);
            command.Parameters.AddWithValue("@date", date);
            command.Parameters.AddWithValue("@typeID", typeID);
            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@ldate", ldate);
            command.Parameters.AddWithValue("@fees", fees);





            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    id = Convert.ToInt32(result);

                connection.Close();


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


        public static DataTable getallApps()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Applications";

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


        public static bool checklocalL(int id,int lic) 
        {
            bool found = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from LocalDrivingLicenseApplications where ApplicationID=@id and LicenseClassID=@lic";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);

            
            command.Parameters.AddWithValue("@lic", lic);





            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    found = true;

                connection.Close();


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

        
        public static int addLicApp(int id,int lic)
        {
            int done =-1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "insert into LocalDrivingLicenseApplications values(@id,@lic);SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);


            command.Parameters.AddWithValue("@lic", lic);





            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    done = Convert.ToInt32( result);

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }



            return done;



        }


        public static bool deleteLicApp(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "delete from LocalDrivingLicenseApplications where ApplicationID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);







            try
            {
                connection.Open();

                object result = command.ExecuteNonQuery();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }



            return done;


        }

        public static bool deleteApp(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "delete from Applications where ApplicationID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);







            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }



            return done;

        }


        public static bool changeStatus(int id,int stat)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"update Applications set ApplicationStatus=@stat where ApplicationID=@id" ;

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@stat", stat);







            try
            {
                connection.Open();

                object result = command.ExecuteNonQuery();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }



            return done;

        }

        
        public static bool checkStatus(int id,int stat)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select 1 from Applications where ApplicationID=@id and ApplicationStatus=@stat" ;

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@stat", stat);







            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }



            return done;

        }


        public static string getLicenseclass(int appID)
        {
            string lic = "";


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select lc.ClassName from LicenseClasses lc join LocalDrivingLicenseApplications lda ON lc.LicenseClassID = lda.LicenseClassID WHERE lda.ApplicationID = @appID;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@appID", appID);







            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    lic = (string)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }




            return lic;
        }






        public static string getLicenseclassByClass(int Clas)
        {
            string lic = "";


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select ClassName from LicenseClasses  where LicenseClassID = @Clas;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@Clas", Clas);







            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    lic = (string)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }




            return lic;
        }








        public static int getLocalDLIDbyAppID(int id)
        {
            int licID=-1;



            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"
        select LocalDrivingLicenseApplicationID from LocalDrivingLicenseApplications where ApplicationID=@id
    ";



            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
           





            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    licID = Convert.ToInt32(result);

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }



            return licID;



        }

        public static bool getAppInfo(int id, ref int personID,ref DateTime date,ref int typeID,ref int status,ref DateTime ldate,ref decimal fees,ref int userid)
        {


            bool found = false;
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Applications where ApplicationID = @id ";

            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@id", id);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())

                {
                    found = true;


                    personID = Convert.ToInt32(reader["ApplicantPersonID"]);
                    ldate = Convert.ToDateTime(reader["LastStatusDate"]);
                    typeID = Convert.ToInt32(reader["ApplicationTypeID"]);
                    status = Convert.ToInt32(reader["ApplicationStatus"]);
                    
                    fees = Convert.ToDecimal(reader["PaidFees"]); 
                    userid = Convert.ToInt32(reader["CreatedByUserID"]);
                    

                    date = Convert.ToDateTime(reader["ApplicationDate"]);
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


        public static string getAppType(int id)
        {

            string type = "";


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select ApplicationTypeTitle from ApplicationTypes where ApplicationTypeID = @id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);







            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    type = (string)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }




            return type;




        }


     
        public static DataTable getAppointments(int id,int test)
        {
            DataTable table = new DataTable();




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select TestAppointmentID ,AppointmentDate,PaidFees,IsLocked from TestAppointments where LocalDrivingLicenseApplicationID=@id and TestTypeID=@test";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@test", test);
            




            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();


                table.Load(reader);

                connection.Close();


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



        public static int getPassedTestes(int appid)
        {
            int result = 0;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select count(*) from Tests t inner join TestAppointments a on t.TestAppointmentID = a.TestAppointmentID where a.LocalDrivingLicenseApplicationID=@appid  and t.TestResult=1";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@appid", appid);







            try
            {
                connection.Open();

                object k = command.ExecuteScalar();
                if (k != null)
                    result = (int)k;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }





            return result;
        }


        public static bool checkIfhadTestAppo(int Dlid,int testType)
        {
            bool result = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select IsLocked from TestAppointments  where LocalDrivingLicenseApplicationID=@Dlid and IsLocked =0 and TestType=@testType ";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@Dlid", Dlid);

            
            command.Parameters.AddWithValue("@testType", testType);







            try
            {
                connection.Open();

                object k = command.ExecuteScalar();
                if (k != null)
                    result = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }







            return result;
        }


        public static bool AddAppointment(int test,int dlid,DateTime date,decimal fees,int user,bool locked)
        {
            bool done = false;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "insert into TestAppointments values(@test,@dlid,@date,@fees,@user,@locked,NULL)";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@test", test);


            command.Parameters.AddWithValue("@dlid", dlid);
            
            command.Parameters.AddWithValue("@date", date);


            command.Parameters.AddWithValue("@fees", fees);


            command.Parameters.AddWithValue("@user", user);


            command.Parameters.AddWithValue("@locked", locked);





            try
            {
                connection.Open();

                object result = command.ExecuteNonQuery();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }










            return done;
        }




        public static bool passedTest(int oppTestID,int test)
        {
            bool done = false;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select 1 from TestAppointments inner join Tests on TestAppointments.TestAppointmentID=Tests.TestAppointmentID where TestAppointments.TestTypeID=@test and Tests.TestResult=1 and TestAppointments.LocalDrivingLicenseApplicationID=@oppTestID; ";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@test", test);


            command.Parameters.AddWithValue("@oppTestID", oppTestID);

            




            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }










            return done;






        }



        public static string getApplicationClassbyDLAID(int dlaid)
        {


            string done = "";


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select ClassName from  LocalDrivingLicenseApplications a inner join LicenseClasses b on a.LicenseClassID=b.LicenseClassID where a.LocalDrivingLicenseApplicationID=@dlaid";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@dlaid", dlaid);








            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    done = result.ToString();

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }










            return done;




        }




        public static int getApplicationIDbyDLAID(int dlaid)
        {



            int done=-1 ;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select ApplicantPersonID from LocalDrivingLicenseApplications a inner join Applications b on a.ApplicationID=b.ApplicationID where  LocalDrivingLicenseApplicationID=@dlaid;";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@dlaid", dlaid);








            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    done =(int) result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }










            return done;

        }



        public static int getTrails(int id,int test)
        {


            int done = 0;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select count(*) from TestAppointments  where LocalDrivingLicenseApplicationID=@id and TestTypeID=@test";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@test", test);








            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    done = (int)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }










            return done;


        }


        public static float getFees(int testTypeid)
        {

            float done = 0;

            decimal k = 0;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select TestTypeFees from TestTypes where TestTypeID=@testTypeid";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@testTypeid", testTypeid);
            








            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    k = (decimal)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }







            done = (float)k;


            return done;








        }



        public static bool getTestInfo(int id,ref string title,ref string desc,ref int fees)
        {
            bool done = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from TestTypes where TestTypeID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())

                {
                    title = (string)reader["TestTypeTitle"];

                    desc = (string)reader["TestTypeDescription"];

                    decimal number = (decimal)reader["TestTypeFees"];

                    fees =Convert.ToInt32(number);

                    done = true;

                }
                

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }





            return done;
        }




        public static bool updateTestType(int id,decimal fees,string title,string desc)
        {

            bool done = false;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "update TestTypes set TestTypeTitle=@title ,TestTypeDescription=@desc,TestTypeFees=@fees  where TestTypeID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@fees", fees);
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@desc", desc);









            try
            {
                connection.Open();

                object result = command.ExecuteNonQuery();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }





            return done;


        }



        public static bool getAppTypeinfo(int id,ref int fees,ref string desc)
        {
            bool done = false;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select * from ApplicationTypes where ApplicationTypeID = @id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);







            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    desc = (string)reader[1];
                    decimal k = (decimal)reader[2];

                    fees = Convert.ToInt32(k);
                    done = true;

                }

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }




            return done;




        }

        
        public static bool UpdateAppType(int id, decimal fees, string desc)
        {
            bool done = false;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"update ApplicationTypes set ApplicationTypeTitle = @desc,ApplicationFees=@fees  where ApplicationTypeID = @id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@fees", fees);
            command.Parameters.AddWithValue("@desc", desc);







            try
            {
                connection.Open();

                object result = command.ExecuteNonQuery();
                if (result != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }




            return done;




        }



        public static int TakeTest(int appoID,bool result,string Note,int user)
        {
            int id = -1;



            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"insert into Tests values(@appoID,@result,@Note,@user);SELECT SCOPE_IDENTITY();";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@appoID", appoID);
            command.Parameters.AddWithValue("@result", result);
            command.Parameters.AddWithValue("@Note", Note);
            command.Parameters.AddWithValue("@user", user);







            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    id =Convert.ToInt32( result1);



                connection.Close();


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



        public static DateTime getTestdate(int id)
        {
            DateTime date=new DateTime();

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select AppointmentDate from TestAppointments where LocalDrivingLicenseApplicationID=@id and IsLocked=0";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                {
                    date = (DateTime)result;
                }


                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }





            return date;
        }


        public static int getAppointmentidbyDLID(int Dlid)
        {
            int id = -1;



            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select TestAppointmentID from  TestAppointments where LocalDrivingLicenseApplicationID=@Dlid;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@Dlid", Dlid);
            







            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    id = (int)result1;



                connection.Close();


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






        public static bool lockTest(int ldid )
        {
            bool done = false;





            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"update TestAppointments set IsLocked=1  where LocalDrivingLicenseApplicationID=@ldid;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@ldid", ldid);








            try
            {
                connection.Open();

                object result1 = command.ExecuteNonQuery();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }







            return done;
        }





        public static bool CompliteLiecense(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"update Applications set ApplicationStatus=3  where ApplicationID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteNonQuery();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;
        }



        public static int AddNewDriver(int personid,int user,DateTime credate)
        {
            int done = -1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"insert into Drivers values(@personid,@user,@credate);SELECT SCOPE_IDENTITY();";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@personid", personid);
            command.Parameters.AddWithValue("@user", user);
            command.Parameters.AddWithValue("@credate", credate);








            try
            {
                connection.Open();

                object result1 = command.ExecuteNonQuery();
                if (result1 != null)
                    done = (int)result1;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;
        }



        public static int AddNewLicense(int AppID,int DriID,int licClass,DateTime issu,DateTime expir,string Notes,decimal fees,bool isAct,int IssuReason,int user)
        {
            int done = -1;


            string quere = "";

            SqlConnection connection = new SqlConnection(Connection.connectionString);
            if (Notes != "")
            {
 quere = @"insert into  Licenses values(@AppID,@DriID,@LicClass,@issu,@expir,@Notes,@fees,@isAct,@IssuReason,@user);SELECT SCOPE_IDENTITY();";

            }
            else
            {
                 quere = @"insert into  Licenses values(@AppID,@DriID,@LicClass,@issu,@expir,Null,@fees,@isAct,@IssuReason,@user);SELECT SCOPE_IDENTITY();";

            }


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@AppID", AppID);
            command.Parameters.AddWithValue("@DriID", DriID);
            command.Parameters.AddWithValue("@licClass", licClass);
            command.Parameters.AddWithValue("@issu", issu);
            command.Parameters.AddWithValue("@expir", expir);
            if(Notes!="")
            command.Parameters.AddWithValue("@Notes", Notes);
            command.Parameters.AddWithValue("@fees", fees);
            command.Parameters.AddWithValue("@isAct", isAct);
            command.Parameters.AddWithValue("@IssuReason", IssuReason);
            command.Parameters.AddWithValue("@user", user);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    done =Convert.ToInt32( result1);



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;
        }

        
        public static int AddNewInternationalLicense(int AppID,int DriID,int LocalLicID,DateTime issu,DateTime expir ,bool isAct,int user)
        {
            int done = -1;


            

            SqlConnection connection = new SqlConnection(Connection.connectionString);
           
             string  quere = @"insert into  InternationalLicenses values(@AppID,@DriID,@LocalLicID,@issu,@expir,@isAct,@user);SELECT SCOPE_IDENTITY();";

           


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@AppID", AppID);
            command.Parameters.AddWithValue("@DriID", DriID);
            command.Parameters.AddWithValue("@LocalLicID", LocalLicID);
            command.Parameters.AddWithValue("@issu", issu);
            command.Parameters.AddWithValue("@expir", expir);
            
            command.Parameters.AddWithValue("@isAct", isAct);
            
            command.Parameters.AddWithValue("@user", user);








            try
            {
                connection.Open();

                object result1 = command.ExecuteNonQuery();
                if (result1 != null)
                    done =Convert.ToInt32( result1);



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;
        }


        public static bool checkIfHadLicenseByAppid(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select * from Licenses where ApplicationID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;


        }

        
        public static bool checkIfHadLicense(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select * from Licenses where LicenseID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;


        }

        
        public static bool checkIfLicenseAct(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select * from Licenses where LicenseID=@id and IsActive=1;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;


        }
        
        public static bool changeLicenseActToFalse(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"update Licenses set IsActive=0 where LicenseID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteNonQuery();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;


        }

        
        public static bool checkIfHadInternationalLicense(int id)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select * from InternationalLicenses where IssuedUsingLocalLicenseID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;


        }
        
        
        public static int GetInternationalLicenseID(int id)
        {
            int done = -1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select InternationalLicenseID from InternationalLicenses where IssuedUsingLocalLicenseID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    done = Convert.ToInt32(result1);



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;


        }

        
        public static int GetLicenseClass(int id)
        {
            int Class = -1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select LicenseClassID from LocalDrivingLicenseApplications where ApplicationID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    Class =Convert.ToInt32(result1);



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return Class;


        }




        public static int GetLicenseID(int Appid)
        {
            int Class = -1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select LicenseID from Licenses where ApplicationID=@Appid;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@Appid", Appid);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    Class = (int)result1;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return Class;


        }






        public static int GetDefaultLicenseExp(int id)
        {
            int Class = 0;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select DefaultValidityLength from LicenseClasses where LicenseClassID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    Class =Convert.ToInt32( (byte)result1);



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return Class;


        }


        public static int GetDriId(int personID)
        {
            int Class = -1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select DriverID from Drivers where PersonID=@personID;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@personID", personID);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    Class = (int)result1;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return Class;


        }


        
        public static int getPersonIDbyApp(int id)
        {
            int Class = -1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"select ApplicantPersonID from Applications where ApplicationID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    Class = (int)result1;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return Class;


        }



        public static decimal GetLicenseFees(int id)
        {


            decimal k = 0;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select ClassFees from LicenseClasses where LicenseClassID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    k = (decimal)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }








            return k;








        }
        
        public static decimal GetAppTypeFees(int id)
        {


            decimal k = 0;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select ApplicationFees from ApplicationTypes where ApplicationTypeID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    k = (decimal)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }








            return k;








        }
        
        public static int getPersonIDbyDri(int id)
        {


            int k = 0;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select PersonID from Drivers where DriverID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    k = (int)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }








            return k;








        }
        
        public static int getPersonIDbyLicID(int id)
        {


            int k = 0;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select PersonID from Licenses a inner join Drivers b on a.DriverID=b.DriverID where LicenseID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    k = (int)result;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }








            return k;








        }




        public static bool GetLicenseInfo(int id,ref int AppID, ref int DriID, ref int licClass, ref DateTime issu, ref DateTime expir, ref string Notes, ref decimal fees, ref bool isAct, ref int IssuReason, ref int user)
        {
            bool done = false;


            


            SqlConnection connection = new SqlConnection(Connection.connectionString);
          
           
                string quere = @"select * from Licenses where LicenseID=@id";
            
            


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            








            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    done = true;

                    AppID = (int)reader[1];
                    DriID = (int)reader[2];
                    licClass = (int)reader[3];
                    issu = (DateTime)reader[4];
                    expir = (DateTime)reader[5];
                    
                    fees = (decimal)reader[7];
                    isAct = (bool)reader[8];
                    
                    user = (int)reader[10];
                    Notes = reader[6]==DBNull.Value ?  "" : (string)reader[6] ;
                    IssuReason =Convert.ToInt32( reader[9]);


                    





                }



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;
        }

        

        public static bool GetInterLicenseInfo(int id,ref int AppID, ref int DriID, ref int LicID, ref DateTime issu, ref DateTime expir, ref bool isAct, ref int user)
        {
            bool done = false;


            


            SqlConnection connection = new SqlConnection(Connection.connectionString);
          
           
                string quere = @"select * from InternationalLicenses where InternationalLicenseID=@id";
            
            


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            








            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    done = true;

                    AppID = (int)reader[1];
                    DriID = (int)reader[2];
                    LicID = (int)reader[3];
                    issu = (DateTime)reader[4];
                    expir = (DateTime)reader[5];
                    
                    isAct = (bool)reader[6];
                    
                    user = (int)reader[7];
                 


                }



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;
        }




        public static DataTable GetLocalLicenses(int driID)
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Licenses where DriverID=@driID";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@driID", driID);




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


        
        public static DataTable GetInterNationalLicenses(int driID)
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from InternationalLicenses where DriverID=@driID";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@driID", driID);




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

        
        public static DataTable GetAllInterNationalLicenses()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from InternationalLicenses";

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





        public static DataTable getAllDriers()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select DriverID,FirstName+' '+SecondName+' '+ThirdName+' '+LastName as fullName,CreatedDate from People a inner join Drivers b on a.PersonID=b.PersonID";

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




        public static int AddDetainLicense(int licID,DateTime date,decimal fees,int user)
        {
            int done = -1;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"insert into  DetainedLicenses values(@licID,@date,@fees,@user,0,Null,Null,Null);SELECT SCOPE_IDENTITY();";




            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@licID", licID);
            command.Parameters.AddWithValue("@date", date);
            command.Parameters.AddWithValue("@fees", fees);

            command.Parameters.AddWithValue("@user", user);








            try
            {
                connection.Open();

                object result1 = command.ExecuteScalar();
                if (result1 != null)
                    done = Convert.ToInt32(result1);



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;
        }



        public static DataTable GetAllDetained()
        {
            DataTable table = new DataTable();


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from DetainedLicenses";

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



        public static int getDetainIDbyLicID(int id)
        {
            

            int k = -1;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select DetainID from DetainedLicenses  where LicenseID=@id";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    k =Convert.ToInt32( result);

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }


            return k;

        }


        public static bool ReleaseLicense(int DetID,DateTime releaseDate,int user,int appID)
        {
            bool done = false;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "update DetainedLicenses set IsReleased=1,ReleaseDate=@releaseDate,ReleasedByUserID=@user,ReleaseApplicationID=@appID where DetainID=@DetID; ";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@user", user);


            command.Parameters.AddWithValue("@releaseDate", releaseDate);
            
            command.Parameters.AddWithValue("@appID", appID);
            command.Parameters.AddWithValue("@DetID", DetID);






            try
            {
                connection.Open();

                object result = command.ExecuteNonQuery();
                if (result != null)
                    done = true;

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }










            return done;



        }

        
        public static decimal GetDateandFeesDetain(int DetID,ref DateTime date)
        {
            decimal done =0;


            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select FineFees,DetainDate from DetainedLicenses where DetainID=@DetID; ";

            SqlCommand command = new SqlCommand(quere, connection);


            command.Parameters.AddWithValue("@DetID", DetID);






            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    done = Convert.ToDecimal(reader[0]);
                    date = (DateTime)reader[1];

                }
                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }










            return done;



        }



        public static bool changeLicenseActTo(int id,bool Act)
        {
            bool done = false;




            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = @"update Licenses set IsActive=@Act where LicenseID=@id;";


            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@Act", Act);








            try
            {
                connection.Open();

                object result1 = command.ExecuteNonQuery();
                if (result1 != null)
                    done = true;



                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }






            return done;


        }




        public static int checkIfDetained(int id)
        {


            int k = -1;

            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select 1 from DetainedLicenses  where LicenseID=@id and IsReleased=0";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@id", id);









            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                    k =Convert.ToInt32( result);

                connection.Close();


            }
            catch (Exception ex)
            {
                logError(ex);


            }
            finally
            {
                connection.Close();
            }


            return k;

        }




    }
}
