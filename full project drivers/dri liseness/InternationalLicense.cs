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
using static businessLayer.clsApplicationTypes;

namespace full_project_drivers.dri_liseness
{
    public partial class InternationalLicense : Form
    {

        public clsApplicationTypes lic = new clsApplicationTypes();

        public int IntLicID;

        public InternationalLicense()
        {
            InitializeComponent();
        }

        private void InternationalLicense_Load(object sender, EventArgs e)
        {
            



        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            try
            {
               int LicenseID= Convert.ToInt32(fuiTextBox1.FastText);

                if (clsApplicationTypes.checkIfHadLicense(LicenseID))
                {

                    driLicenseInfo1.LicenseID = LicenseID;
                    driLicenseInfo1.refresh();

                    lic.GetLicenseInfo(LicenseID);

                    Label lab11 = (Label)internationInfo1.Controls["groupBox1"].Controls["label11"];
                    Label lab8 = (Label)internationInfo1.Controls["groupBox1"].Controls["label8"];

                    lab11.Text = LicenseID.ToString();
                    lab8.Text = lic.l.AppID.ToString();


                    linkLabel1.Enabled = true;
                    


                    if (!clsApplicationTypes.checkIfHadInternationalLicense(LicenseID))
                    {
                        linkLabel2.Enabled = false;

                        if (lic.l.isAct)
                    fuiButton3.Enabled = true;

     
                    }
                    else
                    {

                        Label lab12 = (Label)internationInfo1.Controls["groupBox1"].Controls["label12"];
                        lab12.Text = clsApplicationTypes.GetInternationalLicenseID(LicenseID).ToString();

                        IntLicID = Convert.ToInt32(lab12.Text);

                        fuiButton3.Enabled = false;
                        linkLabel2.Enabled = true;


                    }

                   



                }
                else
                {
                    MessageBox.Show("there is no License ID with that number !");
                    fuiButton3.Enabled = false;

                    linkLabel1.Enabled = false;
                    linkLabel2.Enabled = false;
                }
            }

            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void fuiButton3_Click(object sender, EventArgs e)
        {

            if(lic.l!=null)
            {
                clsApplicationTypes.License l = lic.l;
                int intLicID = clsApplicationTypes.AddNewInternationalLicense(l.AppID, l.DriID, l.licID, DateTime.Now, DateTime.Now.AddYears(1), l.isAct, global.global.userID);


                if (intLicID != -1)
                {
                    IntLicID = intLicID;
                    Label lab12 = (Label)internationInfo1.Controls["groupBox1"].Controls["label12"];
                    lab12.Text = intLicID.ToString();
                  

                    MessageBox.Show("done!");

                }
                

            }
            else
            {
                MessageBox.Show("something is wrong !");
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicHistory frm = new ShowLicHistory(clsApplicationTypes.getPersonIDbyDri(lic.l.DriID));
            frm.ShowDialog();

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            interLicInfoForm frm = new interLicInfoForm(IntLicID);
            frm.ShowDialog();


        }
    }
}
