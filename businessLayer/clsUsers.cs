using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using data_layer;
namespace businessLayer
{
    public class clsUsers
    {

        public enum EMode { AddNew, Update }

        public EMode Mode;

        public int UserID { get; set; }

        public int PersonID { get; set; }

        public string UserName { set; get; }

        public string Password { set; get; }
        public bool isActive { set; get; }



        public clsUsers(int personid) 
        {
            this.PersonID = personid;
            Mode = EMode.Update;

        }
        public clsUsers(int Personid,string userName,string password,bool act) 
        {
            this.PersonID = Personid;
            this.UserName = userName;
            this.Password = password;
            this.isActive = act;
            Mode = EMode.AddNew;
        }

        public clsUsers(string password,string userName)
        {

            this.Password = password;
            this.UserName = userName;

        }


        public static bool checkUser_Password(string password,string userName)
        {
            return clsDataUser.UserExist(password, userName);

        }

        public static bool IsActive(string userName)
        {
            return clsDataUser.isActive(userName);


        }

        public static DataTable getallUsers()
        {
            DataTable table = clsDataUser.GetAllUsers();

            table.Columns.Remove(table.Columns["Password"]);




            return table;
        }

        public static DataTable getUsersPass()
        {
            return clsDataUser.GetAllUsers();

        }

        public  bool save()
        {

            if (this.Mode == EMode.AddNew)
            {
                UserID = clsDataUser.addUser(PersonID, UserName, Password, isActive);

                return UserID != -1;
            }


            if (this.Mode == EMode.Update)
            {

                return clsDataUser.Update(PersonID, Password,UserName,isActive);
            }
            return false;
        }


        public static bool findByPersonID(int id)
        {


            return clsDataUser.findUserPersonID(id);

        }

        public bool getUserByPerId()
        {
            int  u = -1;
            string us = "";
            bool c = false;

            if( clsDataUser.getUser(this.PersonID,ref u, ref us,ref c))
            {
                UserName = us;
                UserID = u;
                isActive = c;
                return true;
            }
            return false;
        }


        public static int getPersonID(string pass,string usern)
        {
            return clsDataUser.getPersonID(pass, usern);

        }

        public static string getusername(int pid)
        {

            return clsDataUser.getuserName(pid);
        }


        public static int getuseridBypid(int pid)
        {

            return clsDataUser.getUserID(pid);
        }

    }
}
