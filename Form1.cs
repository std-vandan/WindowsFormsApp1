using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.Items.Add("Direct");
            comboBox1.Items.Add("Advertisement");
            comboBox1.Items.Add("Social Media");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string genderTitle = "";

            if (radioButton1.Checked)
                genderTitle = "Mr.";
            else if (radioButton2.Checked)
                genderTitle = "Miss";

           
            List<string> sources = new List<string>();
            if (checkBox1.Checked) sources.Add("News Paper");
            if (checkBox2.Checked) sources.Add("Friends");
            if (checkBox3.Checked) sources.Add("Website");
            
            if (!checkBox4.Checked && !string.IsNullOrWhiteSpace(comboBox1.Text))
                sources.Add(comboBox1.Text.Trim());

            string sourcesText = sources.Count > 0 ? string.Join(", ", sources) : "Unknown";

            label5.Text = $"Hello {genderTitle} {name}. You know about us from {sourcesText}";
        }
    }
}
  

