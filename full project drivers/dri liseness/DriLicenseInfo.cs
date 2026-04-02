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
    public partial class DriLicenseInfo : UserControl
    {

        public int LicenseID;

        public DriLicenseInfo()
        {
            InitializeComponent();
        }

        private void IDlab_Click(object sender, EventArgs e)
        {

        }

        private void lab5(int k)
        {

            switch (k)
            {
                case 1:
                    label5.Text = "First Time";
                    break;
                    
                case 2:
                    label5.Text = "ReNew";
                    break;
                    
                case 3:
                    label5.Text = "replacement for lost";
                    break;
                    
                case 4:
                    label5.Text = "replacement for Damage";
                    break;
                    
                case 5:
                    label5.Text = "Release Detain license";
                    break;
                    
                case 6:
                    label5.Text = "New International license";
                    break;

                default:
                    label5.Text = "None";
                    break;

            }




        }


        public void refresh()
        {
            clsApplicationTypes lic = new clsApplicationTypes();

           if( lic.GetLicenseInfo(LicenseID))
            {
                IDlab.Text = LicenseID.ToString();
                label12.Text = clsApplicationTypes.getLicenseClassbyClass(lic.l.licClass);

                label7.Text = lic.l.issu.ToShortDateString();

                label3.Text = lic.l.expir.ToShortDateString();

                lab5(lic.l.IssuReason);

                label18.Text = "no";

                label20.Text = lic.l.DriID.ToString();

                label24.Text = lic.l.isAct.ToString();

                if (lic.l.Notes != "")
                    label13.Text = lic.l.Notes;

                clsPeople p = clsPeople.getPerson(clsApplicationTypes.getPersonIDbyDri(lic.l.DriID));

                namelab.Text = p.FName + " " + p.SName + " " + p.ThName + " " + p.LName;
                nationllab.Text = p.nationalityN;
                if (p.gender != 0)
                    genderlab.Text = "female";
                else
                    genderlab.Text = "male";

                label22.Text = p.Birth.ToShortDateString();

                pictureBox1.ImageLocation = p.Image;

            }

            else
            {
                MessageBox.Show("something is wrong");
            }


        }


        private void DriLicenseInfo_Load(object sender, EventArgs e)
        {
            
        }
    }
}
