using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;


namespace data_layer
{
     static class Connection
    {
      private static string ka = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        public static string connectionString = ka;
    }
}
