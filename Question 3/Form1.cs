using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Question_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            langInput.Text = "Enter Programming Language";

            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns.Add("Output", listView1.Width - 5);

        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            string itemName = langInput.Text;
            AddToListView(itemName);
            langInput.Clear();
        }
        private void AddToListView(string name)
        {
          
            listView1.Items.Add(name);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
               
                foreach (ListViewItem item in listView1.SelectedItems)
                {
                    listView1.Items.Remove(item);
                }
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }
    }
}
