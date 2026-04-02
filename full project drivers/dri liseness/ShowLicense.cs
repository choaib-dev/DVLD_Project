using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace full_project_drivers.dri_liseness
{
    public partial class ShowLicense : Form
    {
        public int LicID;
        public ShowLicense(int id)
        {
            LicID = id;
            InitializeComponent();
        }

        private void ShowLicense_Load(object sender, EventArgs e)
        {
            DriLicenseInfo cont = new DriLicenseInfo();

            cont.Location = new Point(0,0);

            this.Controls.Add(cont);

            cont.LicenseID = LicID;
            cont.refresh();



        }
    }
}
