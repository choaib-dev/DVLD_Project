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
    public partial class testsForm : Form
    {
        public int dlid,testNumber;
        bool emode;

        public testsForm(int id,int tes,bool take)
        {
            dlid = id;
            testNumber = tes;
            emode = take;


            InitializeComponent();
        }

        private void testsForm_Load(object sender, EventArgs e)
        {
            scheduleTests1.DLAID = clsApplicationTypes.getlicenseDApidbyAppid(dlid);
            if(emode)
            scheduleTests1.mode = scheduleTests.emode.take;
            else
                scheduleTests1.mode = scheduleTests.emode.app;

            scheduleTests1.testNumber = testNumber;
                

            scheduleTests1.refresh();


        }
    }
}
