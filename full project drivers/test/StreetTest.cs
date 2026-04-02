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

namespace full_project_drivers.test
{
    public partial class StreetTest : Form
    {
        public int dlid;

        public StreetTest(int ldid)
        {
            dlid = ldid;
            InitializeComponent();
        }
        public StreetTest()
        {
            
            InitializeComponent();
        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {
            label3.Text = dataGridView1.RowCount.ToString();
        }

        private void StreetTest_Load(object sender, EventArgs e)
        {
            lisenessInfo1.ID = dlid;
            lisenessInfo1.refresh();
            dataGridView1.DataSource = clsApplicationTypes.getAppointment(clsApplicationTypes.getlicenseDApidbyAppid(dlid),3);

        }

        public virtual void whenClicked()
        {
            testsForm frm = new testsForm(dlid, 3, false);
            frm.ShowDialog();


        }
        
        public virtual void whenEdit()
        {
            testsForm frm = new testsForm(dlid, 3, true);
            frm.ShowDialog();


        }


        private void fuiButton1_Click(object sender, EventArgs e)
        {
            whenClicked();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            whenEdit();
        }

        private void StreetTest_Activated(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsApplicationTypes.getAppointment(clsApplicationTypes.getlicenseDApidbyAppid(dlid), 3);
        }
    }
}
