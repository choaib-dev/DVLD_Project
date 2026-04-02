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
    public partial class personDetail : UserControl
    {

        public int personID { get; set; }
        
        public personDetail(int ID)
        {
            personID = ID;
            InitializeComponent();
        }public personDetail()
        {
           
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        public  void filltheForm(int ID)
        {
            if (ID != -1)
            {

                

                clsPeople person = clsPeople.getPerson(ID);
                if (person != null)
                {
IDlab.Text = ID.ToString();
nationllab.Text =person.nationalityN;
            
            namelab.Text =person.FName+" "+person.SName+" "+person.ThName+" "+person.LName;
            if(person.gender==1)
            genderlab.Text ="female";
            else
                genderlab.Text = "male";
            phonelab.Text =person.Phone;
            emailLab.Text =person.Email;
            addresslab.Text =person.Address;
            birthlab.Text =person.Birth.ToShortDateString();
            countrylab.Text =  person.countryName;

            pictureBox1.ImageLocation = person.Image;
                }
                    



            }

            



        }




        private void personDetail_Load(object sender, EventArgs e)
        {
            filltheForm(personID);
            

        }

        private void IDlab_Click(object sender, EventArgs e)
        {

        }
    }
}
