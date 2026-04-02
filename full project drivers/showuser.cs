using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using businessLayer;

namespace full_project_drivers
{
    public partial class showuser : Form
    {
        public int personID=-1;
        
        public showuser()
        {
            InitializeComponent();
        }
        public showuser(int personid)
        {
            personID = personid;
            

            InitializeComponent();
        }

        private void showuser_Load(object sender, EventArgs e)
        {

            if (personID != -1)
            {


                personDetail1.filltheForm(personID);

                clsUsers user = new clsUsers(personID);
                

                user.getUserByPerId();
                

                userLabel.Text = user.UserName;

                label4.Text = user.UserID.ToString();
                if (user.isActive)
                    label2.Text = "Yes";
                else
                    label2.Text = "No";

            }


        }
    }
}
