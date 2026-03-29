using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InteractivePasswordField
{
    public partial class Form1 : Form
    {
        private Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }
        private void txtPassword_MouseEnter(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            lblStatus.Text = "Status: Password Visible";
        }

        private void txtPassword_MouseLeave(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            lblStatus.Text = "Status: Password Hidden";
        }

        private void txtPassword_MouseRightClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                txtPassword.Text = GeneratePassword(8);
                lblStatus.Text = "Status: Password Generated";
            }
        }

        private void txtPassword_MouseLeftClick(object sender, MouseEventArgs e)
        {
            if (txtPassword.Text != "")
            {
                Clipboard.SetText(txtPassword.Text);
                lblStatus.Text = "Status: Password Copied to Clipboard";
            }
            else
            {
                lblStatus.Text = "Status: No Password to Copy";
            }
        }

        private void txtPassword_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            txtPassword.Clear();
            lblStatus.Text = "Status: Password Cleared";
        }

        private string GeneratePassword(int length)
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
            string Password = "";

            for (int i = 0; i < length; i++)
            {
                Password += chars[rnd.Next(chars.Length)];
            }
            return Password;
        }
    }
}
