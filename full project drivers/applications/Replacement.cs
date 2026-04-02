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
    public partial class Replacement : UserControl
    {

        public int licID;
        public decimal Fees;

        public Replacement()
        {
            InitializeComponent();
        }

        public void AfterIsuue(int LRID,int Rlid)
        {

            label3.Text = LRID.ToString();
            
            label5.Text = Rlid.ToString();




        }


        public void ChangeFees(int AppType)
        {
            Fees = clsApplicationTypes.GetAppFees(AppType);

            label6.Text = Fees.ToString();

        }



        public void refresh()
        {
            if (clsApplicationTypes.checkIfHadLicense(licID))
            {
                label10.Text = licID.ToString();



            }



        }


        private void Replacement_Load(object sender, EventArgs e)
        {
            label7.Text = DateTime.Now.ToShortDateString();
            label9.Text = clsUsers.getusername(global.global.personUserId);
            Fees = clsApplicationTypes.GetAppFees(4);
            label6.Text =Fees.ToString();
        }
    }
}
