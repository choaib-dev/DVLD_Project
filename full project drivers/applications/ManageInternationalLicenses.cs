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
    public partial class ManageInternationalLicenses : Form
    {
        public DataTable  table= new DataTable();

        public ManageInternationalLicenses()
        {
            InitializeComponent();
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

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {
            label4.Text = dataGridView1.Rows.Count.ToString();
        }


        public void refresh()
        {
            table = clsApplicationTypes.GetAllInterNationalLicenses();
            table.Columns.Remove("CreatedByUserID");
            dataGridView1.DataSource = table;


        }

        private void ManageInternationalLicenses_Load(object sender, EventArgs e)
        {

            refresh();

            for(int i = 0; i <= 6; i++)
            {
                if (i != 4 && i!= 5)
                    comboBox1.Items.Add(table.Columns[i].ColumnName);

                    
            }

        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {

            if (maskedTextBox1.Text != "")
            {
                string quere = comboBox1.Text + " = "+maskedTextBox1.Text;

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

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            InternationalLicense frm = new InternationalLicense();
            frm.ShowDialog();
        }

        private void ManageInternationalLicenses_Activated(object sender, EventArgs e)
        {
            refresh();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLicHistory frm = new ShowLicHistory(clsApplicationTypes.getPersonIDbyDri(Convert.ToInt32( dataGridView1.CurrentRow.Cells[2].Value)));
            frm.ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            personInfo frm = new personInfo(clsApplicationTypes.getPersonIDbyDri(Convert.ToInt32(dataGridView1.CurrentRow.Cells[2].Value)));
            frm.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            interLicInfoForm frm = new interLicInfoForm(Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }
    }
}
