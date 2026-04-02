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

namespace full_project_drivers.applications
{
    public partial class RenewInfo : UserControl
    {
        public int OldLicID;
        public decimal totalFees;
        public string Notes ="";

        public RenewInfo()
        {
            InitializeComponent();
        }

        public void AfterIssue(int Appid,int LDLid)
        {

            label12.Text = Appid.ToString();

            label16.Text = LDLid.ToString();
            


        }

        public void refresh()
        {

            if (clsApplicationTypes.checkIfHadLicense(OldLicID))
            {
                clsApplicationTypes cls = new clsApplicationTypes();
               if(cls.GetLicenseInfo(OldLicID))
                {

                    label9.Text = clsApplicationTypes.GetAppFees(cls.l.licClass).ToString();
                    totalFees = Convert.ToDecimal(label9.Text) + Convert.ToDecimal(label10.Text);
                    label13.Text = totalFees.ToString();

                    label15.Text = OldLicID.ToString();
                    label14.Text = DateTime.Now.AddYears(clsApplicationTypes.GetDefaultLicenseExp(cls.l.licID)).ToShortDateString();



                }

            }


        }




        private void RenewInfo_Load(object sender, EventArgs e)
        {

            label11.Text = DateTime.Now.ToShortDateString();
            label8.Text = label11.Text;

            label7.Text =clsUsers.getusername(global.global.personUserId);

            label10.Text = clsApplicationTypes.GetAppFees(2).ToString();



        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            Notes = richTextBox1.Text;
        }
    }
}
