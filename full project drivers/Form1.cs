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
using full_project_drivers.global;
using Microsoft.Win32;


namespace full_project_drivers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            if (Registry.GetValue(global.global.keyPath, "password", null) as string != "")
            {
                checkBox1.Checked = true;

                txtBxPassword.Text = Registry.GetValue(global.global.keyPath, "password", null) as string;
                txtBxUserName.Text = Registry.GetValue(global.global.keyPath, "userName", null) as string;

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (clsUsers.checkUser_Password(global.global.hash(txtBxPassword.Text), txtBxUserName.Text))
            {
                if (clsUsers.IsActive(txtBxUserName.Text))
                {
                    if (checkBox1.Checked)
                    {
                        Registry.SetValue(global.global.keyPath, "userName", txtBxUserName.Text, RegistryValueKind.String);

                        Registry.SetValue(global.global.keyPath, "password", txtBxPassword.Text, RegistryValueKind.String);

                    }
                    else
                    {
                        Registry.SetValue(global.global.keyPath, "userName", "", RegistryValueKind.String);

                        Registry.SetValue(global.global.keyPath, "password", "", RegistryValueKind.String);

                    }

                    full_project_drivers.global.global.personUserId =clsUsers.getPersonID(global.global.hash(txtBxPassword.Text), txtBxUserName.Text);
                    global.global.userID = clsUsers.getuseridBypid(global.global.personUserId);
                    
                    afterLogin frm = new afterLogin();
                    frm.ShowDialog();

                }
                else
                    MessageBox.Show("this user is not Active , please contact your admin");

            }
            else
                MessageBox.Show("user name or password is wrong ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void Form1_Enter(object sender, EventArgs e)
        {
            
        }

        private void Form1_MouseEnter(object sender, EventArgs e)
        {
            
        }
    }
}
