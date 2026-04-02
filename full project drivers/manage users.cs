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

namespace full_project_drivers
{
    public partial class manage_users : Form
    {
        public manage_users()
        {
            InitializeComponent();
        }

        private void fillform()
        {

            DataTable table = clsUsers.getallUsers();

            dataGridView1.DataSource = table;
            
            

        }


        private void manage_users_Load(object sender, EventArgs e)
        {
            fillform();

            DataTable table = clsUsers.getallUsers();

            

            comboBox1.Items.Add("non");

            foreach (DataColumn col in table.Columns)
            {
                comboBox1.Items.Add(col.ColumnName);

            }

            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox1.SelectedItem.ToString() == "IsActive")
            {
                maskedTextBox1.Visible = false;
                comboBox2.Visible = true;
                
            }
            else if(comboBox1.SelectedIndex == 0)
            {
            maskedTextBox1.Visible = false;
                comboBox2.Visible = false;
                
            }
            else
            {
                maskedTextBox1.Visible = true;
                comboBox2.Visible = false;

                if (comboBox1.SelectedIndex == 3)
                    maskedTextBox1.Mask = "";
                else
                    maskedTextBox1.Mask = "9999";

            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {
            label2.Text = dataGridView1.Rows.Count.ToString();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            DataTable table = clsUsers.getallUsers();
            if (maskedTextBox1.Text != "")
            {
                string quere = comboBox1.Text;
                if (comboBox1.SelectedIndex == 3)
                     quere += " like '" + maskedTextBox1.Text + "%'";
                else
                   quere += " = " + maskedTextBox1.Text;

                

                DataRow[] rows = table.Select(quere);
                if (rows.Length > 0)
                {
                    dataGridView1.DataSource = rows.CopyToDataTable();
                    
                }
                else
                {
                    dataGridView1.DataSource = table.Clone();
                    //LbnumOfRec.Text = "0";
                }




            }
            else
                fillform();

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
        
                DataTable t = clsUsers.getallUsers();

                DataRow[] rows = t.Select("IsActive = 1");


                if(rows.Length > 0)
                {
                    dataGridView1.DataSource = rows.CopyToDataTable();
                }
                else
                {
                    dataGridView1.DataSource = t.Clone();
                }


            }
            else
            {
                DataTable t = clsUsers.getallUsers();

                DataRow[] rows = t.Select("IsActive = 0");


                if (rows.Length > 0)
                {
                    dataGridView1.DataSource = rows.CopyToDataTable();
                }
                else
                {
                    dataGridView1.DataSource = t.Clone();
                }

            }

        }

        private void showtoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
            
            int perid =Convert.ToInt32(dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[1].Value);

            showuser frm = new showuser(perid);


            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            userFormInfo frm = new userFormInfo(Convert.ToInt32(dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[1].Value));
            frm.ShowDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            userFormInfo frm = new userFormInfo();
            frm.ShowDialog();


        }

        private void manage_users_Activated(object sender, EventArgs e)
        {
            fillform();
        }
    }
}
