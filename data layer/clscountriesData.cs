using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace data_layer
{
    public class clscountriesData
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


        public static string GetCountryName(int ID)
        {
            string name = "";
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select CountryName from Countries where CountryID = @ID";

            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    name = (string)result;


                
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
            finally
            {

                connection.Close();
            }


            return name;
        }


        public static DataTable getAllCountries()
        {
            DataTable table = new DataTable();

            string name = "";
            SqlConnection connection = new SqlConnection(Connection.connectionString);

            string quere = "select * from Countries ";

            SqlCommand command = new SqlCommand(quere, connection);
            


            try
            {
                connection.Open();
SqlDataReader reader = command.ExecuteReader();
                
                    table.Load(reader);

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


    }






}
