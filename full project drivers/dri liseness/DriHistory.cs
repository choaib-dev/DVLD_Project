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
    public partial class DriHistory : UserControl
    {

        public int DriID;

        public DriHistory()
        {
            InitializeComponent();
        }

        public void refresh()
        {


            dataGridView1.DataSource = clsApplicationTypes.GetLocalLicenses(DriID);
           tabControl1.TabPages[0].Controls["label3"].Text = dataGridView2.Rows.Count.ToString();

            dataGridView2.DataSource = clsApplicationTypes.GetInterNationalLicenses(DriID);
            label4.Text = dataGridView2.Rows.Count.ToString();
        }


        private void dataGridView2_DataSourceChanged(object sender, EventArgs e)
        {
            label4.Text = dataGridView2.Rows.Count.ToString();
        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {
            label3.Text = dataGridView2.Rows.Count.ToString();
        }

        private void DriHistory_Load(object sender, EventArgs e)
        {

            

        }
    }
}
