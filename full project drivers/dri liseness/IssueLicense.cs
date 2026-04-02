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
    public partial class IssueLicense : Form
    {
        public int ApplicationID;

        public IssueLicense(int id)
        {
            ApplicationID = id;
            InitializeComponent();
        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            int DriId;

            if((DriId =clsApplicationTypes.getDriID(clsApplicationTypes.getPersonIDbyApp(ApplicationID)))==-1)
             DriId = clsApplicationTypes.AddNewDriver(lisenessInfo1.personid, global.global.userID, DateTime.Now);


            if ( DriId!= -1)
            {
                int cls = clsApplicationTypes.getLicID(ApplicationID);

                DateTime Expier = DateTime.Now.AddYears(clsApplicationTypes.GetDefaultLicenseExp(cls));

                decimal fees = clsApplicationTypes.GetLicenseFees(cls);

                if (clsApplicationTypes.AddNewLicense(ApplicationID, DriId, cls, DateTime.Now, Expier, richTextBox1.Text, fees, true, 1, global.global.userID) != -1)
                {
                    clsApplicationTypes.changeStatus(ApplicationID,3);
                    MessageBox.Show("done!");

                }
                else
                {
                    MessageBox.Show("the license was not issued ");

                }


            }
            else
            {
                MessageBox.Show("something is wrong");
            }


        }

        private void IssueLicense_Load(object sender, EventArgs e)
        {
            lisenessInfo1.ID = ApplicationID;
            lisenessInfo1.refresh();


        }
    }
}
