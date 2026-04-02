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
using full_project_drivers.test;

namespace full_project_drivers
{
    public partial class FormX : Form
    {
        public FormX()
        {
            InitializeComponent();
        }



        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {

            label3.Text = dataGridView1.Rows.Count.ToString();


        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if(label1.Text== "manage  app types")
            {
                updateappTypes frm = new updateappTypes(Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value));
                frm.ShowDialog();


            }

            else
            {

                UpdateTestForm frm = new UpdateTestForm( Convert.ToInt16( dataGridView1.CurrentRow.Cells[0].Value));
                frm.ShowDialog();
                

            }

        }

        private void FormX_Activated(object sender, EventArgs e)
        {
            if (label1.Text == "manage  app types")
            {
                dataGridView1.DataSource = clsApplicationTypes.getAll();


            }
            else
            {
                dataGridView1.DataSource = clsApplicationTypes.getAllTest();



            }


        }

        private void FormX_Load(object sender, EventArgs e)
        {
            if (label1.Text == "manage  app types")
            {
                dataGridView1.DataSource = clsApplicationTypes.getAll();


            }
            else
            {
                dataGridView1.DataSource = clsApplicationTypes.getAllTest();



            }



        }
    }
}
