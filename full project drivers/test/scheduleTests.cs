using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using businessLayer;

namespace full_project_drivers.test
{
    public partial class scheduleTests : UserControl
    {
        public int DLAID, testNumber ;

        public enum emode { app, take }
        

        public emode mode;
        


        public scheduleTests(int dlid,emode k)
        {
            DLAID = dlid;
            mode = k;
            


            InitializeComponent();
        }
        
        public scheduleTests() { 
            
            InitializeComponent();
        }


        public void refresh()
        {

            if (testNumber == 2)
              {
                groupBox1.Text = "paper test";
                pictureBox1.ImageLocation = "C:\\Users\\hp\\Desktop\\programming\\programming advice c++\\cours19\\full project drivers\\Resources\\Written Test 512.png";
                
            }  
            
            




            label13.Text = DLAID.ToString();

            label12.Text = clsApplicationTypes.getLicensebyDLAID(DLAID);

            int applicantID = clsApplicationTypes.getApplicationIDbydlaid(DLAID);

            label11.Text = clsPeople.getPersonName(applicantID);

            label10.Text = clsApplicationTypes.getTrails(DLAID, testNumber).ToString();

            label8.Text = clsApplicationTypes.getFees(testNumber).ToString();


            if (mode == emode.app)
            {
                dateTimePicker1.MinDate = DateTime.Now;




                groupBox2.Visible = false;

            }

            else
            {
                dateTimePicker1.Enabled = false;




                dateTimePicker1.MinDate = clsApplicationTypes.getTestDate(DLAID);
                dateTimePicker1.Value = dateTimePicker1.MinDate;


            }

        }



        private void scheduleTests_Load(object sender, EventArgs e)
        {
            


        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            if (mode == emode.app)
            {
                if (clsApplicationTypes.checkIfhadtestapp(DLAID, testNumber))
                {
                    MessageBox.Show("you already had one !!", "erorr", MessageBoxButtons.OK);
                }

                else
                {
                    if (clsApplicationTypes.addAppointment(testNumber, DLAID, dateTimePicker1.Value, Convert.ToInt32(label8.Text), global.global.userID, false))
                    {
                        MessageBox.Show("done!");


                    }
                    else
                    {
                        MessageBox.Show("something is wrong" + DLAID.ToString());
                    }


                }
            }


            else
            {
                int k;
                if ((k = clsApplicationTypes.TakeTest(clsApplicationTypes.getAppIdByDLID(DLAID), radioButton1.Checked, richTextBox1.Text, global.global.userID)) != -1)
                {

                    label14.Text = k.ToString();
                    if (clsApplicationTypes.lockTest(DLAID))
                        MessageBox.Show("done!");

                }
                else
                {
                    MessageBox.Show("something is wrong!");

                }




            }

        }
    }
}
