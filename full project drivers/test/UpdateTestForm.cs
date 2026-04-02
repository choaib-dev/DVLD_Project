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
    public partial class UpdateTestForm : Form
    {
        private int _testTypeID;
        public int TestTypeID {get { return _testTypeID; } set
            {

                if (value > 0)
                {
                    _testTypeID = value;
                    refresh();
                }

            } }


        public UpdateTestForm()
        {
            InitializeComponent();
        }
        
        public UpdateTestForm(int id)
        {
            

            InitializeComponent();
            
            TestTypeID = id;
        }


        public void refresh()
        {
            label6.Text = TestTypeID.ToString();

            clsApplicationTypes k =new clsApplicationTypes();

            k.t.id = TestTypeID;

            if (k.getTestType())
            {
                fuiTextBox1.FastText = k.t.title;
                richTextBox1.Text = k.t.description;
                fuiTextBox3.FastText = k.t.fees.ToString();


            }



        }


        private void UpdateTestForm_Load(object sender, EventArgs e)
        {

        }

        private void fuiButton2_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void fuiButton1_Click(object sender, EventArgs e)
        {
            decimal fees =Convert.ToDecimal( fuiTextBox3.FastText);

            string title = fuiTextBox1.FastText,desc = richTextBox1.Text;

            if (clsApplicationTypes.updateTestType(TestTypeID, fees, title, desc))
                MessageBox.Show("done!");


        }

        
    }
}
