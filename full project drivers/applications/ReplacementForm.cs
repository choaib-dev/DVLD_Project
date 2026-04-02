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
    public partial class ReplacementForm : Form
    {

        public clsApplicationTypes lis = new clsApplicationTypes();

        public ReplacementForm()
        {
            InitializeComponent();
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            if(clsApplicationTypes.checkIfHadLicense(Convert.ToInt32(fuiTextBox1.FastText)))
            {
                clsApplicationTypes lic = new clsApplicationTypes();
                
                lic.GetLicenseInfo(Convert.ToInt32(fuiTextBox1.FastText));
                lis = lic;
                  if (lic.l.isAct)
                {
                driLicenseInfo1.LicenseID = Convert.ToInt32(fuiTextBox1.FastText);
                driLicenseInfo1.refresh();
                replacement1.licID = Convert.ToInt32(fuiTextBox1.FastText);
                replacement1.refresh();

                    fuiButton2.Enabled = true;

                }
                else
                {
                    fuiButton2.Enabled = false ;
                    MessageBox.Show("you can't this license is not actie");

                }


            }

            else
            {
                MessageBox.Show("there is no license with that number!");
            }

        }

        private void ReplacementForm_Load(object sender, EventArgs e)
        {
            


        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {
            int type,k=0;
            if (radioButton1.Checked)
                type = 4;
            else
                type = 3;

            int NewAppID = clsApplicationTypes.addApp(clsApplicationTypes.getPersonIDbyDri(lis.l.DriID), DateTime.Now, type, 3, lis.l.expir, (float)replacement1.Fees, global.global.userID, lis.l.licClass, ref k);

            if (NewAppID != -1)
            {
                int newLicID= clsApplicationTypes.AddNewLicense(NewAppID,lis.l.DriID,lis.l.licClass,DateTime.Now,lis.l.expir,lis.l.Notes,lis.l.fees+replacement1.Fees,true,type,global.global.userID);

                if (newLicID != -1)
                    clsApplicationTypes.changeLicenseActToFalse(lis.l.licID);
                replacement1.AfterIsuue(NewAppID, newLicID);


            }



        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton2.Checked)
            {
               

                replacement1.ChangeFees(3);
            }
            
            else
            {

                replacement1.ChangeFees(4);
            }

        }
    }
}
