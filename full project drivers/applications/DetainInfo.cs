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

namespace full_project_drivers.applications
{
    public partial class DetainInfo : UserControl
    {
        public decimal Fees;
        public int LicID;

        public DetainInfo()
        {
            InitializeComponent();
        }

        public void afterIssue(int DeID)
        {
            label3.Text = DeID.ToString();

        }


        public void getFees()
        {
            try
            {

                Fees = Convert.ToDecimal(fuiTextBox1.FastText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Fees = 0;
                fuiTextBox1.FastText = "0";
            }


        }


        public void refresh()
        {
            label5.Text = LicID.ToString();

        }

        private void DetainInfo_Load(object sender, EventArgs e)
        {
            label7.Text = DateTime.Now.ToShortDateString();
            label9.Text = clsUsers.getusername(global.global.personUserId);


        }

        private void fuiTextBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
