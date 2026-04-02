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
using full_project_drivers.dri_liseness;

namespace full_project_drivers.test
{
    public partial class paperTest : StreetTest
    {
        public paperTest(int id):base(id)
        {

            InitializeComponent();
        }


       public override void whenClicked()
        {

        testsForm frm = new testsForm(dlid, 2, false);
            frm.ShowDialog();

        }
       public override void whenEdit()
        {

        testsForm frm = new testsForm(dlid, 2, true);
            frm.ShowDialog();

        }

       


        private void paperTest_Load(object sender, EventArgs e)
        {
            this.Size = new Size(770, 788);
            label1.Text = "Paper test";
            pictureBox1.ImageLocation = "C:\\Users\\hp\\Desktop\\programming\\programming advice c++\\cours19\\full project drivers\\Resources\\Written Test 512.png";
            lisenessInfo1.ID = dlid;
            lisenessInfo1.refresh();
            dataGridView1.DataSource = clsApplicationTypes.getAppointment(clsApplicationTypes.getlicenseDApidbyAppid(dlid), 2);
        }

        private void paperTest_Activated(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsApplicationTypes.getAppointment(clsApplicationTypes.getlicenseDApidbyAppid(dlid), 2);
        }
    }
}
