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
    public partial class DetainLicense : Form
    {
        public int licID;

        public DetainLicense()
        {
            InitializeComponent();
        }

        private void DetainLicense_Load(object sender, EventArgs e)
        {
            
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
           int licid = Convert.ToInt32(fuiTextBox1.FastText);

            if (clsApplicationTypes.checkIfHadLicense(licid) && clsApplicationTypes.checkIfLicenseAct(licid))
            {
                fuiButton2.Enabled = true;

                licID = licid;

                driLicenseInfo1.LicenseID = licid;
                detainInfo1.LicID = licid;

                driLicenseInfo1.refresh();
                detainInfo1.refresh();





            }

            else
            {
                fuiButton2.Enabled = false;

                MessageBox.Show("this license is not actie or doesn't exist ");
            }
        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {
            detainInfo1.getFees();

            if (clsApplicationTypes.changeLicenseActToFalse(licID))
            {
                int detainID = clsApplicationTypes.AddDetainLicense(licID, DateTime.Now, detainInfo1.Fees, global.global.userID);

                if (detainID != -1)
                {
                    detainInfo1.afterIssue(detainID);
                }

                else
                {

                    MessageBox.Show("something went wrong !");


                }


            }


        }
    }
}
