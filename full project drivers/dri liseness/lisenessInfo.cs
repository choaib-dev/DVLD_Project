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

namespace full_project_drivers.dri_liseness
{
    public partial class lisenessInfo : UserControl
    {
        public int ID { set; get; }
        public int personid;

        public lisenessInfo(int id)
        {
            ID = id;
            InitializeComponent();
        }
        public lisenessInfo()
        {
            
            InitializeComponent();
        }



        public void showPerson(int a)
        {
            personInfo frm = new personInfo(a);
            frm.ShowDialog();
        }

        public void refresh()
        {

            label7.Text = ID.ToString();

            label2.Text = clsApplicationTypes.getlicenseDApidbyAppid(ID).ToString();


            label4.Text = clsApplicationTypes.getLicenseClassbyAppid(ID);

            label6.Text =clsApplicationTypes.getPassedTests(Convert.ToInt32( label2.Text)).ToString()  + "/3";
            if (clsApplicationTypes.checkStatus(ID, 3))
                label6.Text = "3/3";

            clsApplicationTypes appl = new clsApplicationTypes();

            appl.getApplicationInfo(ID);

            clsApplicationTypes.Application k = appl.app;

            


            personid = k.person;

            switch (k.status)
            {
                case 1:
                    label9.Text = "new";
                    break;
                case 2:
                    label9.Text = "cancel";
                    break;
                case 3:
                    label9.Text = "completed";
                    break;

            }


            label11.Text = k.fees.ToString();

            label13.Text = clsApplicationTypes.getAppType(k.type);

            label15.Text = clsPeople.getPersonName(k.person);

            label17.Text = k.app.ToShortDateString();
            label19.Text = k.statusDate.ToShortDateString();

            label21.Text = clsUsers.getusername(k.person);

            


        }

        private void lisenessInfo_Load(object sender, EventArgs e)
        {
            refresh();
            

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            showPerson(personid);

        }
    }
}
