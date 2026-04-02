using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace full_project_drivers
{
    public partial class personInfo : Form
    {
        public delegate void DataBackEventHandler( int PersonID);

        public event DataBackEventHandler DataBack;

        public int Id;
        public bool Add=false;

        public personInfo(int I)
        {
            Id = I;
            InitializeComponent();
        }

        public personInfo(int I,bool add)
        {
            Id = I;
            Add = true;
            InitializeComponent();
        }


        private void personInfo_Load(object sender, EventArgs e)
        {
            if (Id != -1)
            {
                if (Add)
                {
                    addPerson k = new addPerson(Id);
                    k.Location = new Point(0, 0);
                    k.AutoSize = true;

                    this.Controls.Add(k);
                }
                else
                {
personDetail k = new personDetail(Id);

            k.Location = new Point(0,0);
            k.AutoSize = true;

            this.Controls.Add(k);

                }




            }
            else if(Id == -1)
            {
                addPerson k = new addPerson();

                k.Location = new Point(0, 0);
                k.AutoSize = true;

                this.Controls.Add(k);
                

            }

        }

        private void personInfo_FormClosing(object sender, FormClosingEventArgs e)
        {

            if (Add)
            {
addPerson t = (addPerson)this.Controls[0];

            

            DataBack?.Invoke(t.ID);
            MessageBox.Show(t.ID.ToString());

            }
            


        }
    }
}
