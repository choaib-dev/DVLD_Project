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
    public partial class interLicInfo : UserControl
    {

        public int LicenseID;

        public interLicInfo()
        {
            InitializeComponent();
        }



        
        public void refresh()
        {
            clsApplicationTypes lic = new clsApplicationTypes();

            if (lic.GetInterLicenseInfo(LicenseID))
            {
                IDlab.Text = LicenseID.ToString();
                label12.Text = lic.l.licID.ToString();

                label7.Text = lic.l.issu.ToShortDateString();

                label3.Text = lic.l.expir.ToShortDateString();

              

                label18.Text = "no";

                label20.Text = lic.l.DriID.ToString();

                label24.Text = lic.l.isAct.ToString();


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





        private void interLicInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
