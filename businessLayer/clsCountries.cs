using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using data_layer;


namespace businessLayer
{
    public class clsCountries
    {
        public static DataTable getAllcountries()
        {
            DataTable table = clscountriesData.getAllCountries();


            return table;
        }




    }
}
