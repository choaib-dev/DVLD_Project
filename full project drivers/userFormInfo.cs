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

namespace full_project_drivers
{
    public partial class userFormInfo : Form
    {

        private personDetail cont= new personDetail() ;

        public int X,userid;


        public enum emode { show,add,app};
        public emode mode;

        public userFormInfo(int id)
        {

            X = id;
            
            mode = emode.show;
            InitializeComponent();
        }
        
        public userFormInfo()
        {
            
            mode = emode.add;
            InitializeComponent();
        }
        
        public userFormInfo(bool f,int perid)
        {
            userid = perid;
            if(f)
            mode = emode.app;

            InitializeComponent();
        }



        private void personalInfo_Click(object sender, EventArgs e)
        {

        }

        private void fillInfo()
        {


            cont.Location = new Point(5, 100);
            cont.AutoSize = true;

            personalInfo.Controls.Add(cont);

            if (mode == emode.show)
            {
                cont.filltheForm(X);
                clsUsers user = new clsUsers(X,"","",false);

                groupBox1.Enabled = false;

                labnewPass.Visible = true;
                txtbxnewPass.Visible = true;
                if (user.getUserByPerId())
                {

                    textBox2.Text = user.UserName;
                    label5.Text = user.UserID.ToString();


                }


            }
            else if (mode == emode.app)
            {


                

                tabControl1.TabPages[1].Text = "application info";

                tabControl1.TabPages[1].Controls["groupBox2"].Controls.Clear();
                tabControl1.TabPages[1].Controls["groupBox2"].Visible = false;



                applicationControl inf = new applicationControl();
                inf.Name = "inf";
                inf.filltheForm();


                inf.Controls["label6"].Text = clsUsers.getusername(userid);



                tabControl1.TabPages[1].Controls.Add(inf);








            }


        }


        private void userFormInfo_Load(object sender, EventArgs e)
        {


            fillInfo();

            comboBox1.SelectedIndex = 0;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if ( textBox1.Text != "") 
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    int id = Convert.ToInt32(textBox1.Text);
                    if (clsPeople.personExist(id))
                    {
                        cont.filltheForm(id);
                        X = id;
                    }
                    

                    

                }
                if (comboBox1.SelectedIndex == 1)
                {
                    if(clsPeople.personExist(textBox1.Text))
                    {

clsPeople person = clsPeople.getPerson(textBox1.Text) ;
                    X = person.ID;
                    cont.filltheForm(person.ID);
                    }


                }
                    

            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            int num = -1;


            if (mode==emode.show)
            {
if (clsUsers.checkUser_Password(textBox3.Text,textBox2.Text)&&txtbxnewPass.Text!="")
            {
                clsUsers user1 = new clsUsers(X,textBox2.Text,txtbxnewPass.Text,checkBox1.Checked);
user1.Mode = clsUsers.EMode.Update;
                    
                if(user1.save())
                        MessageBox.Show("تم");

                }


                else
                {

                    MessageBox.Show("there  must be something you forget to fill");
                }



            }

            else if(mode == emode.add)
            {
                if (textBox2.Text != "" && textBox3.Text != "")
                {

clsUsers user = new clsUsers(X, textBox2.Text, global.global.hash(textBox3.Text), checkBox1.Checked);
           

            user.save();
 label5.Text = user.UserID.ToString();
                }
                else
                {
                    MessageBox.Show("there  must be something you forget to fill");

                }
           
            }
            
           
            else if (mode == emode.app)
            {
                 applicationControl t = (applicationControl)tabControl1.TabPages[1].Controls["inf"];
                ComboBox k = (ComboBox)t.Controls["co"];
                
                num = t.getIndx();

                if (clsApplicationTypes.checkPersonApp(X, 1,num + 1))
                {



                    

MessageBox.Show("this person already did this ");

                }
                else
                {
                    int LDlid=-1;

                    MessageBox.Show(X.ToString() + " "+( k.SelectedIndex + 1).ToString() + " " + userid);
                    num = clsApplicationTypes.addApp(X, DateTime.Now, 1, 1, DateTime.Now, 20,clsUsers.getuseridBypid( userid), k.SelectedIndex + 1,ref LDlid);
                    if (num != -1)
                    {

                       Label l =(Label)t.Controls["label9"];

                      l.Text = num.ToString();
                    }
                        


                    

                }




            }
            

        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {

            if (tabControl1.SelectedTab == loginInfo&&((mode==emode.add)||mode==emode.app))
            {

                errorProvider1.Clear();

                

                if (X == -1||X==0)
                {
                    
                    errorProvider1.SetError(textBox1, "الرجاء ملء هذا الحقل قبل المتابعة");
                    e.Cancel = true;

                }

                else if (clsUsers.findByPersonID(X)&&mode!=emode.app)
                {

                    MessageBox.Show("this person already has a user account ");

                    e.Cancel = true;
                }


                


            }



        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                button3.Enabled = false;
            }
            else
                button3.Enabled = true;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
           
        }


        public void doit(int k)
        {

            cont.filltheForm(k);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            personInfo frm = new personInfo(-1,true);
            frm.DataBack += doit;

            frm.ShowDialog();

            
        }
    }
}
