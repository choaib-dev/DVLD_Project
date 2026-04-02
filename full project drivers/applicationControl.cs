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
    public partial class applicationControl : UserControl
    {

        public int choic;

        public applicationControl()
        {
            InitializeComponent();
        }

        
        public int getIndx()
        {

            return choic;
        }

        public void filltheForm()
        {
            foreach( DataRow row in clsApplicationTypes.getLicenseClasses().Rows)
            {

                co.Items.Add(row[0]);
            }
            co.SelectedIndex = 2;

            label8.Text = DateTime.Now.ToShortDateString();

        }
        private void applicationControl_Load(object sender, EventArgs e)
        {

        }

        private void sabutton_Click(object sender, EventArgs e)
        {
        }

        private void co_SelectedIndexChanged(object sender, EventArgs e)
        {
            choic = co.SelectedIndex;
        }
    }
}
