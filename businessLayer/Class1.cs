using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using data_layer;
using Microsoft.SqlServer.Server;
using System.IO;
using System.Net;
using System.Security.Policy;
using System.Web;


namespace businessLayer
{
    public class clsPeople
    {
        public enum EMode { AddNew , Update}
        private EMode Mode;

        public int ID { set; get; }
        public string nationalityN { set; get; }
        public string FName { set; get; }
        public string SName { set; get; }
        public string ThName { set; get; }
        public string LName { set; get; }
        public DateTime Birth { set; get; }
        public string bir { get; set; }
        public int gender { set; get; }
        public string Address { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public int Country { set; get; }

        public string countryName { set; get; }
        public string Image { set; get; }
        
        public clsPeople (int id,string n,string f,string s ,string t,string l,DateTime b,int g,string a,string e,string p,int c,string i)
        {
            ID = id;
            nationalityN = n;
            FName = f;
            SName = s;
            ThName = t;
            LName = l;
            Birth = b;
            gender = g;
            Address = a;
            Email = e;
            Phone = p;
            Country = c;
            Image = i;
            Mode = EMode.Update;

        }

        public clsPeople(string n, string f, string s, string t, string l, DateTime b, int g, string a, string e, string p, int c, string i)
        {

            Mode = EMode.AddNew;

            nationalityN = n;
            FName = f;
            SName = s;
            ThName = t;
            LName = l;
            Birth = b;
            gender = g;
            Address = a;
            Email = e;
            Phone = p;
            Country = c;
            Image = i;


        }


       public static DataTable allPeople()
        {

            DataTable table=clsDataPeople.GetAllPeople();

            table.Columns.Add("gender", typeof(string));
            table.Columns.Add("national", typeof(string));

            foreach(DataRow row in table.Rows)
            {
                if (Convert.ToBoolean(row["Gendor"]))
                    row["gender"] = "female";
                else
                    row["gender"] = "male";


            }

            foreach (DataRow row in table.Rows)
            {
           

                row["national"] = clscountriesData.GetCountryName(Convert.ToInt32(row["NationalityCountryID"]));



            }

            
            table.Columns.Remove(table.Columns["Gendor"]);
            table.Columns.Remove(table.Columns["ImagePath"]);
            table.Columns.Remove(table.Columns["NationalityCountryID"]);



            return table;
        }



        public static clsPeople getPerson(int id)
        {
            

            int c=0;
            string f="", s = "", t = "", l = "", a = "", p = "", e = "", i = "",n="";
            DateTime b = new DateTime();
            int g = 0;

            if (clsDataPeople.findPerson(id, ref n, ref f, ref s, ref t, ref l, ref b, ref g, ref a, ref p, ref e, ref c, ref i))
            {
                
                
clsPeople person = new clsPeople(id,n, f, s, t, l, b, g, a, e,p, c, i);
                person.ID = id;
                person.bir = person.Birth.ToShortDateString();
                person.countryName = clscountriesData.GetCountryName(c);
                
 return person;
            }

            else
return null;

           
        }
        public static clsPeople getPerson(string n)
        {
            

            int c=0,id=-1;
            string f="", s = "", t = "", l = "", a = "", p = "", e = "", i = "";
            DateTime b = new DateTime();
            int g = 0;

            if (clsDataPeople.findPerson(ref id, n, ref f, ref s, ref t, ref l, ref b, ref g, ref a, ref p, ref e, ref c, ref i))
            {
                
                
clsPeople person = new clsPeople(id,n, f, s, t, l, b, g, a, e,p, c, i);
                person.ID = id;
                person.bir = person.Birth.ToShortDateString();
                person.countryName = clscountriesData.GetCountryName(c);
                
 return person;
            }

            else
return null;

           
        }



        public  bool addPerson()
        {
            bool added = false;
            
            

            


            this.ID = clsDataPeople.addPerson(nationalityN, FName, SName, ThName, LName, Birth, gender, Address, Phone, Email, Country, Image);


            if (ID != -1)
                added = true;


            return added;
        }


        public static bool deletePerson(int personId)
        {

            return clsDataPeople.deletePerson(personId);

        }


        public  bool updatePerson()
        {
            
            return clsDataPeople.updatePerson(ID, nationalityN, FName, SName, ThName, LName, Birth, gender, Address, Phone, Email, Country, Image);

        }


        public static bool personExist(string nationalN)
        {

            return clsDataPeople.PersonExist(nationalN);
        }

       public static bool personExist(int pid)
        {

            return clsDataPeople.PersonExist(pid);
        }



        public static  string getPersonName(int id)
        {

            return clsDataPeople.getPersonName(id);
        }

    }
}
