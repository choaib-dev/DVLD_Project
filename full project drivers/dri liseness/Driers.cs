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
    public partial class Driers : Form
    {
        public Driers()
        {
            InitializeComponent();
        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {
            label3.Text = dataGridView1.Rows.Count.ToString();
        }


        public void refresh()
        {
            dataGridView1.DataSource = clsApplicationTypes.getAllDriers();

            dataGridView1.Columns[1].MinimumWidth = 200;

        }


        private void Driers_Load(object sender, EventArgs e)
        {
            refresh();

        }
    }
}
