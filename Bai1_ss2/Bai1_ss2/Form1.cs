using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai1_ss2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lvDisplay.OwnerDraw = true;
            lvDisplay.View = View.List;
            lvDisplay.DrawItem += lvDisplay_DrawItem;

        }
        private void lvDisplay_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawBackground();
            string[] lines = e.Item.Text.Split(new[] { '\n' }, StringSplitOptions.None);

            float y = e.Bounds.Top + 2;
            foreach (var line in lines)
            {
                e.Graphics.DrawString(line, e.Item.ListView.Font, System.Drawing.Brushes.Black, e.Bounds.Left + 2, y);
                y += e.Item.ListView.Font.Height + 2;
            }

            e.DrawFocusRectangle();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            if (name != "")
            {
                ListViewItem item = new ListViewItem(name);
                lvDisplay.Items.Add(item);
                txtName.Clear();
                txtName.Focus();
                UpdateNumber();
            }
            else
            {
                MessageBox.Show("Please enter a name.", 
                    "Input Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
        }
        private void UpdateNumber()
        {
            txtDisplaySum.Text = lvDisplay.Items.Count.ToString();
        }

        private void btnDeleteChose_Click(object sender, EventArgs e)
        {
            if(lvDisplay.SelectedItems.Count>0)
            {
                foreach (ListViewItem item in lvDisplay.SelectedItems)
                {
                    lvDisplay.Items.Remove(item);
                }
                UpdateNumber();
            }
            else
            {
                MessageBox.Show("Please select an item to delete.", 
                    "Selection Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteFirst_Click(object sender, EventArgs e)
        {
            if(lvDisplay.SelectedItems.Count>0)
            {
                lvDisplay.SelectedItems[0].Remove();
                UpdateNumber();
            }
            else
            {
                MessageBox.Show("The list just have one name!", 
                    "Selection Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (lvDisplay.Items.Count > 0)
            {
                lvDisplay.Items.Clear();
                UpdateNumber();
            }
            else
            {
                MessageBox.Show("The list is null!",
                    "Selection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteEnd_Click(object sender, EventArgs e)
        {
            if(lvDisplay.Items.Count>1)
            {
                lvDisplay.Items[lvDisplay.Items.Count - 1].Remove();
                UpdateNumber();
            }
            else
            {
                MessageBox.Show("The list just have one name!",
                    "Selection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
