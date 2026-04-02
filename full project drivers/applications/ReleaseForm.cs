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
using FastUI.FastUILibrary.Components;

namespace full_project_drivers.applications
{
    public partial class ReleaseForm : Form
    {

        public int LicID;
        public ReleaseForm()
        {
            InitializeComponent();
        }

        private void ReleaseForm_Load(object sender, EventArgs e)
        {
            
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            int licid = Convert.ToInt32(fuiTextBox1.FastText);

            if (clsApplicationTypes.checkIfDetained(licid)!=-1)
            {
                fuiButton2.Enabled = true;

                LicID = licid;

                driLicenseInfo1.LicenseID = licid;
                releaseInfo1.LicenseID = licid;

                driLicenseInfo1.refresh();
                releaseInfo1.refresh();
            }

            else
            {
                fuiButton2.Enabled = false;

                MessageBox.Show("this license doesn't exist or it is not Detained ");
            }
        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {

            if (clsApplicationTypes.changeLicenseActTo(LicID, true))
            {
                int k=0;

                int appID = clsApplicationTypes.addApp(clsApplicationTypes.getPersonIDbyLicID(LicID), DateTime.Now, 5, 3, DateTime.Now, (float)releaseInfo1.totalFees, global.global.userID, 1, ref k);
                if (appID != -1)
                {
                    releaseInfo1.afterRelease(appID);

                    if (clsApplicationTypes.ReleaseLicense(clsApplicationTypes.getDetainIDbyLicID(LicID), DateTime.Now, global.global.userID, appID))
                    {
                        MessageBox.Show("done!");
                    }
                    else
                        MessageBox.Show("something went wrong when releasing!");

                }

                else
                {

                    MessageBox.Show("something went wrong !");


                }



            }
            else
            {
                MessageBox.Show("something went wrong !");
                clsApplicationTypes.changeLicenseActTo(LicID, false);
            }

           
        }
    }
}
