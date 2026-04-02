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
    public partial class updateappTypes : Form
    {

        private int _appTypeID;
        public int appTypeID
        {
            get { return _appTypeID; }
            set
            {

                if (value > 0)
                {
                    _appTypeID = value;
                    refresh();
                }

            }
        }


        public updateappTypes()
        {
            InitializeComponent();
        }
        public updateappTypes(int apid)
        {
            InitializeComponent();
            appTypeID = apid;

        }



        private void refresh()
        {
            int fees = 0;
            string desc = "";

            label3.Text = appTypeID.ToString();

            if(clsApplicationTypes.getappTypeInfo(appTypeID,ref fees,ref desc))
            {

                fuiTextBox1.FastText = desc;
                fuiTextBox2.FastText = fees.ToString();

            }



        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {

            if (clsApplicationTypes.UpdateAppTypes(appTypeID,Convert.ToDecimal(fuiTextBox2.FastText),fuiTextBox1.FastText))
            {

                MessageBox.Show("done!");
            }


        }
    }
}
