using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bai2_ss2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to exit?", 
                "Confirm", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if(txtName.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter both username and password.", 
                    "Input Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Login successful!", 
                    "Success", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);
            }
        }

        private void cbDisplay_CheckedChanged(object sender, EventArgs e)
        {
            if (cbDisplay.Checked)
                txtPassword.PasswordChar = '\0'; 
            else
                txtPassword.PasswordChar = '*'; 
        }

        private void txtPassword_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(txtPassword, "Just enter number from 0-9");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*'; 
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
