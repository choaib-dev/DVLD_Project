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

namespace full_project_drivers.applications
{
    public partial class manageDetained : Form
    {
        DataTable table =new DataTable();

        public manageDetained()
        {
            InitializeComponent();
        }

        public void refresh()
        {

            table = clsApplicationTypes.GetAllDetained();

            table.Columns.RemoveAt(6);
            table.Columns.RemoveAt(6);
            table.Columns.RemoveAt(6);
            dataGridView1.DataSource = table;



        }


        private void manageDetained_Load(object sender, EventArgs e)
        {
            refresh();

            for (int i = 0; i < 6; i++)
            {
                
                    comboBox1.Items.Add(table.Columns[i].ColumnName);


            }

        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {
            label4.Text = dataGridView1.Rows.Count.ToString();
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {



        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                maskedTextBox1.Visible = false;
            }

            else
                maskedTextBox1.Visible = true;
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            DetainLicense frm = new DetainLicense();
            frm.ShowDialog();
        }

        private void manageDetained_Activated(object sender, EventArgs e)
        {
            refresh();
        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {

            if (maskedTextBox1.Text != "")
            {
                string quere = comboBox1.Text + " = " + maskedTextBox1.Text;

                DataRow[] rows = table.Select(quere);
                if (rows.Length > 0)
                    dataGridView1.DataSource = rows.CopyToDataTable();
                else
                {
                    dataGridView1.DataSource = table.Clone();
                    label4.Text = "0";
                }


            }
            else
            {

                refresh();
            }
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            personInfo frm = new personInfo(clsApplicationTypes.getPersonIDbyLicID((int)dataGridView1.CurrentRow.Cells[1].Value));
            frm.ShowDialog();


        }

        private void showPersonLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLicense frm = new ShowLicense((int)dataGridView1.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void showLiceneseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLicHistory frm = new ShowLicHistory(clsApplicationTypes.getPersonIDbyLicID((int)dataGridView1.CurrentRow.Cells[1].Value));
            frm.ShowDialog();
            
        }
    }
}
