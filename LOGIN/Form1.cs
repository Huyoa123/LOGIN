using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;

namespace LOGIN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (username == "admin" && password == "1234")
            {
                MessageBox.Show("Login Successful!");
              
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }
    }
    }


    public class User
    {
        public string user_id;
       
        protected string user_password;

        public User(string id, string pass)
        {
            this.user_id = id;
            this.user_password = pass;
        }

        public bool verifyLogin(string id, string pass)
        {
            // Requirement: Use Equals() to compare strings
            return this.user_id.Equals(id) && this.user_password.Equals(pass);
        }

        public virtual void updatePassword(string newPassword)
        {
            this.user_password = newPassword;
        }
    }