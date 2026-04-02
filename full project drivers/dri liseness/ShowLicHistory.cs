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
    public partial class ShowLicHistory : Form
    {
        public int personID;
        public ShowLicHistory(int personid)
        {
            personID = personid;
            InitializeComponent();
        }

        private void ShowLicHistory_Load(object sender, EventArgs e)
        {
            driHistory1.DriID =clsApplicationTypes.getDriID(personID);

            driHistory1.refresh();

            personDetail1.personID = personID;
            personDetail1.filltheForm(personID);

        }
    }
}
