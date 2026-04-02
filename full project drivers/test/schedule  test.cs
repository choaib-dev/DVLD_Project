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
using full_project_drivers.global;

namespace full_project_drivers.test
{
    public partial class schedule__test : Form
    {
        public int DLAID,LDL;
        public enum emode { app,take}

        public emode mode;

        public schedule__test(int id)
        {
            DLAID = id;
            mode = emode.app;
            InitializeComponent();
        }
        public schedule__test(int id,bool f)
        {
            DLAID = id;
            mode = emode.take;
            InitializeComponent();
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            if (mode == emode.app)
            {
                if (clsApplicationTypes.checkIfhadtestapp(DLAID, 1))
                {
                    MessageBox.Show("you already had one !!", "erorr", MessageBoxButtons.OK);
                }

                else
                {
                    if (clsApplicationTypes.addAppointment(1, DLAID, dateTimePicker1.Value, Convert.ToInt32(label8.Text), global.global.userID, false))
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
                if (( k =clsApplicationTypes.TakeTest(clsApplicationTypes.getAppIdByDLID(DLAID), radioButton1.Checked, richTextBox1.Text, global.global.userID) )!= -1)
                {

                    label14.Text = k.ToString();
                    if(clsApplicationTypes.lockTest(DLAID))
                    MessageBox.Show("done!");

                }
                else
                {
                    MessageBox.Show("something is wrong!");

                }




            }




        }

        private void schedule__test_Load(object sender, EventArgs e)
        {

    

                label13.Text = DLAID.ToString();

                label12.Text = clsApplicationTypes.getLicensebyDLAID(DLAID);

                int applicantID = clsApplicationTypes.getApplicationIDbydlaid(DLAID);

                label11.Text = clsPeople.getPersonName(applicantID);

                label10.Text = clsApplicationTypes.getTrails(DLAID, 1).ToString();

                label8.Text = clsApplicationTypes.getFees(1).ToString();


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
    }
}
