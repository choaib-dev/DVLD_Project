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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace full_project_drivers
{
    public partial class addPerson : UserControl
    {

        public int ID=-1;

        public addPerson()
        {
            InitializeComponent();
        }

        public addPerson(int id)
        {
            ID = id;
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void fillForm(int id)
        {

            if(id == -1)
            {

            countriesComb.SelectedIndex = 2;

            }
            else
            {
IDlabel.Text = id.ToString();
                clsPeople person =clsPeople.getPerson(id);
                
                countriesComb.SelectedIndex = person.Country-1;
                txtbxFName.Text = person.FName;
                txtbxSName.Text = person.SName;
                txtbxtName.Text = person.ThName;
                txtbxlName.Text = person.LName;
                txtAddress.Text = person.Address;
                txtEmail.Text = person.Email;
                txtPhone.Text = person.Phone;
                nationaltxtbx.Text = person.nationalityN;
                
                pictureBox1.ImageLocation = person.Image;

                if (person.gender!=0)
                    radfemale.Checked = true;

                dateTimePicker1.Value = person.Birth;




            }
            

        }


        private void addPerson_Load(object sender, EventArgs e)
        {


TimeSpan time = new TimeSpan(365*18,0,0,0);
            
            dateTimePicker1.MaxDate = DateTime.Now - time;

 DataTable table = clsCountries.getAllcountries();
foreach(DataRow row in table.Rows)
            {
                countriesComb.Items.Add(row["CountryName"]);


            }


            fillForm(ID);



        }

        private void button1_Click(object sender, EventArgs e)
        {

            


int gender = 0;

            if (radfemale.Checked)
                gender = 1;


            
            
            if (ID == -1)
            {
clsPeople person = new clsPeople(nationaltxtbx.Text, txtbxFName.Text, txtbxSName.Text, txtbxtName.Text, txtbxlName.Text, dateTimePicker1.Value, gender, txtAddress.Text,txtEmail.Text, txtPhone.Text, countriesComb.SelectedIndex + 1, pictureBox1.ImageLocation.ToString());
            if (person.addPerson())
            {
                MessageBox.Show(person.ID.ToString());
                    ID = person.ID;
                    fillForm(person.ID);
            }


            }
            else
            {
                
                clsPeople person1 = new clsPeople(ID,nationaltxtbx.Text, txtbxFName.Text, txtbxSName.Text, txtbxtName.Text, txtbxlName.Text, dateTimePicker1.Value, gender, txtAddress.Text, txtEmail.Text, txtPhone.Text, countriesComb.SelectedIndex + 1, pictureBox1.ImageLocation.ToString());
                if (person1.updatePerson())
                {
                    MessageBox.Show("this person was updated ");

                }



            }

            



        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.ShowDialog();


        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {


            pictureBox1.ImageLocation = openFileDialog1.FileName;


        }

        private void nationaltxtbx_Validating(object sender, CancelEventArgs e)
        {
            if (nationaltxtbx.Text == "" || clsPeople.personExist(nationaltxtbx.Text))
            {
                errorProvider1.SetError(nationaltxtbx, "هذا الرقم تم إستعماله من قبل");
                e.Cancel = true;

            }
        }
    }
}
