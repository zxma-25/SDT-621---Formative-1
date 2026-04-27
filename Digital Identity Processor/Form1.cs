using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Digital_Identity_Processor
{
    public partial class Form1 : Form
    {
        string country;
       
        public Form1()
        {
            InitializeComponent();
            valOutput.Visible = false;
            //Single Column list view 
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns.Add("", listView1.Width - 5);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void valBtn_Click(object sender, EventArgs e)
        {
            string name = nameInput.Text;
         
            string id = idInput.Text;
            
            string citi = country;
            validateID(name, id, citi);


        }
        //Validation process
        void validateID(string Name, string ID, string citizenship)
        {
            if (Name == null)
            {
                MessageBox.Show("Invalid Name");

            }
            else
            {
                string identityNum = ID.ToString();
                if (identityNum.Length > 13)
                {
                    MessageBox.Show("Invalid ID");
                }
                else
                {
                   if (string.IsNullOrWhiteSpace(ID) || ID.Length < 6)
                    {
                        MessageBox.Show("Invalid ID");
                    }
                    else
                    {
                        //extract date from id
                        string year = ID.Substring(0,2);
                        string month = ID.Substring(2, 2);
                        string day = ID.Substring(4, 2);

                        int monthInt = Int32.Parse(month);
                        int yearInt = Int32.Parse(year);
                        int dayInt = Int32.Parse(day);

                        
                        DateTime bday = new DateTime(yearInt,dayInt,monthInt);
                        DateTime now = DateTime.Now;
                      
                        int age = now.Year - bday.Year - 2000;

                        if (age < 0)
                        {
                            age = age + 100; //20th century birthday calculation
                        }
                            valOutput.Visible = true;
                            valOutput.Text = $"Valid ID. Citizen is {age} years old";
                   }
                }
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            country = comboBox1.Text;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            //Summary details to list view
            DateTime now = DateTime.Now;
            var time = now.ToString("hh:mm:ss tt");
            var date = now.ToString("D");
            AddToListView("===Digital Summary==");
            AddToListView($"Name: {nameInput.Text}");
            AddToListView($"Country: {country}");
            AddToListView($"ID Number: {idInput.Text}");
            AddToListView($"Validation: {valOutput.Text}");
            AddToListView($"Processed At: Home Affairs Digital Desk");
            AddToListView($"Timestamp: {date} {time}");

        }

       private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
           



        }
        private void AddToListView(string name)
        {

            listView1.Items.Add(name);
        }
    }
}

