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
using full_project_drivers.applications;
using full_project_drivers.dri_liseness;

namespace full_project_drivers
{

   



    public partial class afterLogin : Form
    {

        public int perID = full_project_drivers.global.global.personUserId;

        public afterLogin()
        {
            
            
            InitializeComponent();
        }

        private void afterLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            managePeople frm = new managePeople();
            frm.ShowDialog();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            manage_users frm = new manage_users();
            frm.ShowDialog();
        }

        private void button4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                contextMenuStrip1.Show(button4, e.Location);

            }
        }

        private void showtoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            showuser frm1 = new showuser(global.global.personUserId);
            frm1.ShowDialog();


        }

        private void logoutStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            userFormInfo frm = new userFormInfo(global.global.personUserId);
            frm.ShowDialog();
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                contextMenuStrip2.Show(button1, e.Location);

            }
        }

        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            FormX frm = new FormX();

            ((DataGridView)frm.Controls["dataGridView1"]).DataSource=clsApplicationTypes.getAll();
            


            frm.ShowDialog();
        }

        private void manageApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormX frm = new FormX();

            ((DataGridView)frm.Controls["dataGridView1"]).DataSource = clsApplicationTypes.getAllTest();

            frm.Controls["Label1"].Text = "manage test types";

            frm.ShowDialog();
                
        }


        private void localToolStripMenuItem_Click(object sender, EventArgs e)
        {
            userFormInfo frm = new userFormInfo(true,perID);

            

            frm.ShowDialog();
        }

        private void manageApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Driers frm = new Driers();
            frm.ShowDialog();
        }

        private void drierLisenseSiricesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newDringLisenessToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void afterLogin_Load(object sender, EventArgs e)
        {

        }

        private void internationalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InternationalLicense frm = new InternationalLicense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            managePeople frm = new managePeople(perID);

            frm.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ManageInternationalLicenses frm = new ManageInternationalLicenses();
            frm.ShowDialog();
        }

        private void renewDringLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RenewLicense frm = new RenewLicense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            ReplacementForm frm = new ReplacementForm();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DetainLicense frm = new DetainLicense();
            frm.ShowDialog();
        }

        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manageDetained frm = new manageDetained();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseForm frm = new ReleaseForm();
            frm.ShowDialog();
        }
    }
}
