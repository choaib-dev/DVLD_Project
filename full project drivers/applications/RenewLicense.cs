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
    public partial class RenewLicense : Form
    {

        public clsApplicationTypes lic = new clsApplicationTypes();
        public RenewLicense()
        {
            InitializeComponent();
        }

        private void RenewLicense_Load(object sender, EventArgs e)
        {
            

        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                clsApplicationTypes cls = new clsApplicationTypes();

                if( cls.GetLicenseInfo( Convert.ToInt32(fuiTextBox1.FastText)))
                {
                    lic = cls;

                    if (DateTime.Now <= cls.l.expir)
                    {
                     MessageBox.Show("Expiration Date has not Arrived yet!");
                        fuiButton2.Enabled = false;
                    }
                    else
                    {
                        fuiButton2.Enabled = true ;

                        if(cls.l.isAct)
                        clsApplicationTypes.changeLicenseActToFalse(cls.l.licID);
                            
                    }


                    driLicenseInfo1.LicenseID = cls.l.licID;
                    driLicenseInfo1.refresh();

                    renewInfo1.OldLicID = cls.l.licID;
                    renewInfo1.refresh();

                }



            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);

            }


        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {
            int LDLid=-1;
            int AppID = clsApplicationTypes.addApp(clsApplicationTypes.getPersonIDbyDri(lic.l.DriID), DateTime.Now, 2, 3, DateTime.Now, Convert.ToSingle(renewInfo1.totalFees), global.global.userID, lic.l.licClass,ref LDLid);
            if (AppID != -1)
            {
                if((LDLid= clsApplicationTypes.AddNewLicense(AppID, lic.l.DriID, lic.l.licClass, DateTime.Now, DateTime.Now.AddYears(clsApplicationTypes.GetDefaultLicenseExp(lic.l.licClass)), renewInfo1.Notes, renewInfo1.totalFees, true, 2, global.global.userID))!=-1)
                {

                 renewInfo1.AfterIssue(AppID, LDLid);
                }
                else
                {
                    MessageBox.Show("New License was not made!");
                }


            }

            else
            {
                MessageBox.Show("New Application was not made!");
            }

        }
    }
}
