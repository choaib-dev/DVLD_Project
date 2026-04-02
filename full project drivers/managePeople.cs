using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using businessLayer;
using full_project_drivers.dri_liseness;
using full_project_drivers.test;

namespace full_project_drivers
{
    public partial class managePeople : Form
    {

       enum emode{people,app};

        emode mode;

        int perid=-1;

        private void costumisAppForm()
        {
            contextMenuStrip1.Items[3].Text = "cancel application";
            contextMenuStrip1.Items[4].Text = "take tests";


            ToolStripMenuItem testItem = new ToolStripMenuItem("sight test");
            ToolStripMenuItem testItems = new ToolStripMenuItem("paper test");
            ToolStripMenuItem testItemt = new ToolStripMenuItem("final test");
            
            
            ToolStripMenuItem issuLic = new ToolStripMenuItem("Issue driving license");
            ToolStripMenuItem showLic = new ToolStripMenuItem("show driving license");
            ToolStripMenuItem showhis = new ToolStripMenuItem("show driving license history");





            ToolStripMenuItem forthP =  (ToolStripMenuItem)contextMenuStrip1.Items[4];


            


            forthP.DropDownItems.Add(testItem);
            forthP.DropDownItems.Add(testItems);
            forthP.DropDownItems.Add(testItemt);
          

            contextMenuStrip1.Items.Add(issuLic);
            contextMenuStrip1.Items.Add(showLic);
            contextMenuStrip1.Items.Add(showhis);


            testItem.Click += testItem_Click;
            testItems.Click += testItems_Click;
            testItemt.Click += testItemt_Click;
            issuLic.Click += IssueLicense_Click;
            showLic.Click += ShowLicense_Click;
            showhis.Click += ShowLicenseHistory_Click;

        }





        private void testItem_Click(object sender, EventArgs e)
        {
            int tid = (int)peopleDataGrid.CurrentRow.Cells[0].Value;

            sightTest frm = new sightTest(tid);

            frm.ShowDialog();

        }
        private void testItems_Click(object sender, EventArgs e)
        {
            int tid = (int)peopleDataGrid.CurrentRow.Cells[0].Value;

            paperTest frm = new paperTest(tid);

            frm.ShowDialog();

        }
        private void testItemt_Click(object sender, EventArgs e)
        {
            int tid = (int)peopleDataGrid.CurrentRow.Cells[0].Value;

            StreetTest frm = new StreetTest(tid);

            frm.ShowDialog();

        }
        
        private void IssueLicense_Click(object sender, EventArgs e)
        {
            int tid = (int)peopleDataGrid.CurrentRow.Cells[0].Value;

            IssueLicense frm = new IssueLicense(tid);

            frm.ShowDialog();

        }
        private void ShowLicense_Click(object sender, EventArgs e)
        {
            int tid = (int)peopleDataGrid.CurrentRow.Cells[0].Value;
            

            ShowLicense frm = new ShowLicense(clsApplicationTypes.GetLicenseID(tid));

            frm.ShowDialog();

        }
        private void ShowLicenseHistory_Click(object sender, EventArgs e)
        {
            int tid = (int)peopleDataGrid.CurrentRow.Cells[1].Value;
            

            ShowLicHistory frm = new ShowLicHistory(tid);

            frm.ShowDialog();

        }







        public managePeople()
        {
            mode = emode.people;
            InitializeComponent();
        }
        public managePeople(int id)
        {
            
            perid = id;
            mode = emode.app;
            InitializeComponent();
costumisAppForm();

        }


        public void refreshPeople()
        {

            if (mode == emode.people)
            {

DataTable table = clsPeople.allPeople();

                peopleDataGrid.DataSource = table;

            }
            else
            {

                DataTable table = clsApplicationTypes.getAllApps();

                peopleDataGrid.DataSource = table;
            }
            



            LbnumOfRec.Text = peopleDataGrid.Rows.Count.ToString();
        }


        



        private void managePeople_Load(object sender, EventArgs e)
        {


            
            refreshPeople();
            DataTable table;
            
            comboBox1.Items.Add("none");

            if (mode == emode.people)
            {

 table = clsPeople.allPeople();
            
            
            foreach (DataColumn col in table.Columns)
            {
                if (col.ColumnName != "NationalityNo" && col.ColumnName != "Address" && col.ColumnName != "DateOfBirth")
                    comboBox1.Items.Add(col.ColumnName);
            }
            
            }

            else
            {
                pictureBox1.ImageLocation = "C:\\Users\\hp\\Downloads\\papers (1).png";
                table = clsApplicationTypes.getAllApps();

                label1.Text = "manage Applications";

                

                foreach(DataColumn col in table.Columns)
                {
                    if(!col.ColumnName.Contains("Date"))
                    comboBox1.Items.Add(col.ColumnName);

                }

                maskedTextBox1.Mask = "0999999";

            }


            comboBox1.SelectedItem = comboBox1.Items[0];




        }

     

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (mode == emode.people)
            {


if (comboBox1.SelectedIndex == 0)
            {
maskedTextBox1.Visible = false;
                maskedTextBox1.Text = "";
            }

            else
            {
                maskedTextBox1.Visible = true;
                maskedTextBox1.Text = "";
                
                if (comboBox1.SelectedIndex == 1 || comboBox1.SelectedIndex == 7)
                maskedTextBox1.Mask = "00000000000";
                else
                    maskedTextBox1.Mask = "";

            }
            }

            else if (mode == emode.app)
            {






            }

            
                
        }

        private void maskedTextBox1_TextChanged_1(object sender, EventArgs e)
        {

            if (mode == emode.people) {
            
            if (maskedTextBox1.Text != "")
            {
                string quere = comboBox1.Text ;
                if (comboBox1.SelectedIndex == 1 )
                    quere += " = " + maskedTextBox1.Text;
                else
                    quere += " like '" + maskedTextBox1.Text + "%'";

                DataTable table = clsPeople.allPeople();

                DataRow[] rows = table.Select(quere);
                if (rows.Length > 0)
                {
                    peopleDataGrid.DataSource = rows.CopyToDataTable();
                    LbnumOfRec.Text = peopleDataGrid.Rows.Count.ToString();
                }
                else
                {
                    peopleDataGrid.DataSource = table.Clone();
                    LbnumOfRec.Text = "0";
                }




            }
            else
                refreshPeople();
            }

                else if (mode == emode.app)
            {
                if (maskedTextBox1.Text != "")
                {
                    string quere = comboBox1.Text+" = " + maskedTextBox1.Text;

                   DataTable table = clsApplicationTypes.getAllApps();

                    DataRow[] rows = table.Select(quere);
                    if (rows.Length > 0)
                    {
                        peopleDataGrid.DataSource = rows.CopyToDataTable();
                        LbnumOfRec.Text = peopleDataGrid.Rows.Count.ToString();
                    }
                    else
                    {
                        peopleDataGrid.DataSource = table.Clone();
                        LbnumOfRec.Text = "0";
                    }




                }
                else
                    refreshPeople();

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {

            


               
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void showtoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (mode == emode.people)
            {
personInfo frm1 = new personInfo(Convert.ToInt32(peopleDataGrid.Rows[peopleDataGrid.SelectedCells[0].RowIndex].Cells[0].Value));
            frm1.ShowDialog();

            }
            else
            {


            }
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (mode == emode.people)
            {
personInfo frm2 = new personInfo(-1);
            frm2.ShowDialog();

            }
            else
            {
                userFormInfo frm = new userFormInfo(true, perid);



                frm.ShowDialog();


            }


        }

        private void managePeople_Activated(object sender, EventArgs e)
        {
            refreshPeople();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (mode == emode.people)
            {
int xr = Convert.ToInt32(peopleDataGrid.Rows[peopleDataGrid.SelectedCells[0].RowIndex].Cells[0].Value);



            DialogResult x = MessageBox.Show("are you sure you want to delete this person "+ xr.ToString(), "delete", MessageBoxButtons.YesNo);

            
            if (x == DialogResult.Yes)
            {

                if (clsPeople.deletePerson(xr))
                    MessageBox.Show("done");

                
            }


            }

            else
            {
int xr = Convert.ToInt32(peopleDataGrid.Rows[peopleDataGrid.SelectedCells[0].RowIndex].Cells[0].Value);
                DialogResult k = MessageBox.Show("are sure ?", "delete", MessageBoxButtons.YesNo);

                if (k == DialogResult.Yes)
                {
                    
                    MessageBox.Show(xr.ToString());
                    if (clsApplicationTypes.deleteApp(xr))
                        MessageBox.Show("done!");
                    refreshPeople();
                }




            }


        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (mode == emode.people)
            {
 personInfo frm = new personInfo(Convert.ToInt32(peopleDataGrid.Rows[peopleDataGrid.SelectedCells[0].RowIndex].Cells[0].Value), true);

            frm.ShowDialog();


            }
           


        }

        private void sendtoolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (mode == emode.people)
            {

            }
            else if (mode==emode.app)
            {
                if (Convert.ToInt32(peopleDataGrid.Rows[peopleDataGrid.SelectedCells[0].RowIndex].Cells[4].Value) != 1)
                {

                    if(clsApplicationTypes.changeStatus(Convert.ToInt32(peopleDataGrid.Rows[peopleDataGrid.SelectedCells[0].RowIndex].Cells[0].Value),1))
                    MessageBox.Show("done :)");

                }


            }

        }

        private void calltoolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (mode == emode.app)
            {



            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            
           

            ToolStripMenuItem forth = (ToolStripMenuItem)contextMenuStrip1.Items[4];

            if (mode == emode.app)
            {
                int appointmentID = clsApplicationTypes.getlicenseDApidbyAppid(Convert.ToInt32(peopleDataGrid.CurrentRow.Cells[0].Value));

                int pas = clsApplicationTypes.getPassedTests(appointmentID);

                if (pas==3||clsApplicationTypes.checkStatus(Convert.ToInt32(peopleDataGrid.CurrentRow.Cells[0].Value), 3))
                {
                    
                    forth.Enabled = false;

                    contextMenuStrip1.Items[0].Enabled = false;
                    contextMenuStrip1.Items[1].Enabled = false;
                    contextMenuStrip1.Items[2].Enabled = false;
                    contextMenuStrip1.Items[3].Enabled = false;


                    if (!clsApplicationTypes.checkIfHadLicenseByAppid(Convert.ToInt32(peopleDataGrid.CurrentRow.Cells[0].Value)))
                    {
                        

                        contextMenuStrip1.Items[5].Enabled = true;
                        contextMenuStrip1.Items[6].Enabled = false;

                    }
                       
                    else
                    {
                        contextMenuStrip1.Items[5].Enabled = false;
                        contextMenuStrip1.Items[6].Enabled = true;

                    }


                }
                else if (pas==2)
                {

                    forth.DropDownItems[0].Enabled = false;
                    forth.DropDownItems[1].Enabled = false;
                    forth.DropDownItems[2].Enabled = true;
                    forth.Enabled = true;


                    contextMenuStrip1.Items[5].Enabled = false;
                    contextMenuStrip1.Items[6].Enabled = false;
                }
                else if (pas==1)
                {
                    forth.DropDownItems[0].Enabled = false;
                    forth.DropDownItems[1].Enabled = true;
                    forth.DropDownItems[2].Enabled = false;
                    forth.Enabled = true;

                    contextMenuStrip1.Items[5].Enabled = false;
                    contextMenuStrip1.Items[6].Enabled = false;
                }
                    
                else
                {
                    forth.DropDownItems[1].Enabled = false;
                    forth.DropDownItems[2].Enabled = false;
                    
                    forth.DropDownItems[0].Enabled = true;
                    forth.Enabled = true;

                    contextMenuStrip1.Items[5].Enabled = false;
                    contextMenuStrip1.Items[6].Enabled = false;
                }
                   






            }
        }
    }
}
