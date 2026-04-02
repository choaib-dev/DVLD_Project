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
using full_project_drivers.dri_liseness;

namespace full_project_drivers.test
{
    public partial class sightTest : Form
    {

        public int id = -1;

        public sightTest(int kid)
        {
            id = kid;
            InitializeComponent();
        }

        private void sightTest_Load(object sender, EventArgs e)
        {
            lisenessInfo k = new lisenessInfo(id);

            k.Location = new Point(12, 125);

            

            this.Controls.Add(k);


            dataGridView1.DataSource= clsApplicationTypes.getAppointment(clsApplicationTypes.getlicenseDApidbyAppid(id),1);

            




        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            schedule__test frm = new schedule__test(clsApplicationTypes.getlicenseDApidbyAppid( id));
            frm.ShowDialog();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            schedule__test frm = new schedule__test(clsApplicationTypes.getlicenseDApidbyAppid(id), true);
            frm.ShowDialog();
        }

        private void sightTest_Activated(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsApplicationTypes.getAppointment(clsApplicationTypes.getlicenseDApidbyAppid(id), 1);
        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {

            foreach(DataGridViewRow row in dataGridView1.Rows)
            {
                if (!(bool)row.Cells["IsLocked"].Value)
                {
                    fuiButton1.Enabled = false;

                }
            }


        }
    }
}
