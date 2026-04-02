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
    public partial class ReleaseInfo : UserControl
    {
        public int LicenseID;
        public decimal totalFees;

        public ReleaseInfo()
        {
            InitializeComponent();
        }


        public void afterRelease(int releaseid)
        {
            label6.Text = releaseid.ToString();

        }

        public void refresh()
        {
            label5.Text = LicenseID.ToString();
            int DetID = clsApplicationTypes.getDetainIDbyLicID(LicenseID);

            label3.Text = DetID.ToString();
            DateTime date = new DateTime();

            totalFees = clsApplicationTypes.GetDateandFeesDetain(DetID, ref date)+clsApplicationTypes.GetAppFees(5);

            label10.Text = (totalFees).ToString();


            label7.Text = date.ToShortDateString();

        }

        private void ReleaseInfo_Load(object sender, EventArgs e)
        {
            label9.Text = clsUsers.getusername(global.global.personUserId);

        }
    }
}
