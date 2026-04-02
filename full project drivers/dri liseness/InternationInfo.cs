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

namespace full_project_drivers.dri_liseness
{
    public partial class InternationInfo : UserControl
    {
        public InternationInfo()
        {
            InitializeComponent();
        }

        private void InternationInfo_Load(object sender, EventArgs e)
        {
            label9.Text = clsUsers.getusername(global.global.personUserId);
            label10.Text = DateTime.Now.AddYears(1).ToShortDateString();
            label7.Text = DateTime.Now.ToShortDateString();
            label6.Text = DateTime.Now.ToShortDateString();
            label5.Text = clsApplicationTypes.GetAppFees(6).ToString();


        }
    }
}
