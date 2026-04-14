using ayokonapuu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Drawing.Drawing2D;

namespace ayokonapuu
{
    public partial class Form1 : Form
    {
        public object ConfigurationManager { get; private set; }

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            //textBox1.Text = "Username";
            //textBox1.ForeColor = Color.Black;
            textBox1.PasswordChar = '●';
            textBox1.Text = "Password";
            UiHelpers.RoundedCourners(button1, 20);
            UiHelpers.RoundedCourners(textBox1, 15);
            UiHelpers.RoundedCourners(textBox2, 15);
            UiHelpers.RoundedCourners(textBox3, 15);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            flowLayoutPanel1.Width = 500;
            flowLayoutPanel1.Height = this.ClientSize.Height;
            flowLayoutPanel1.Left = this.ClientSize.Width - flowLayoutPanel1.Width;
            flowLayoutPanel1.Top = 0;

            //inputs sizes
            textBox1.Margin = new Padding(100,0,0,0);
            textBox1.Size = new Size(200, 200);
        }

        // Placeholder for Useraname
        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Username")
            {
                textBox2.Text = " ";
                textBox2.ForeColor = Color.Black;
            }
        }
        private void textBox3_Enter(object sender, EventArgs e)
        {
            if (textBox3.Text == "example@gmail.com")
            {
                textBox3.Text = " ";
                textBox3.ForeColor = Color.Black;
            }
        }

        private void textBox1_Enter_1(object sender, EventArgs e)
        {
            if (textBox1.PasswordChar == '●')
            {
                textBox1.Text = " ";
                textBox1.ForeColor = Color.Black;
            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox1.PasswordChar = '\0';

            }
            else
            {
                textBox1.PasswordChar = '●';
            }

        }








        //-----------Labels----------------

        //Username Label
        private void label1_Click_1(object sender, EventArgs e)
        {

        }
        // password Label
        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        //Email Label
        private void Label3_Click_1(object sender, EventArgs e)
        {

        }

 



        //Register Button   
        private void button1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Working");

            try
            {
                string username = textBox1.Text;
                string email = textBox3.Text;
                string password = textBox2.Text;

                if (username == "Username" || password == "Password" || email == "example@gmail.com")
                {
                    MessageBox.Show("Please Enter username and password");
                    return;
                }

                if (email != "@gmail.com") 
                {
                    MessageBox.Show("Please input a valid email address");
                    return;
                }


                HttpClient client = new HttpClient();

                string apiUrl = "https://jigtaeewtpiehtzmdjuw.supabase.co/rest/v1/users";
                string apiKey = "sb_publishable_kB9pe9RpyXd0bec_BwDqVA_oU2_ORlb";



                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                string jsonData = $"{{\"username\": \"{username}\",\"email\": \"{email}\", \"password\": \"{password}\"}}";
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("User registered successfully!");
                }
                else
                {
                    MessageBox.Show("Failed to register user. Status Code: " + response.StatusCode);
                }
                client.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

        }
 

        //left side panel (logo holder)
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        //-------------FLOW LAYOUT PANELS----------------

        //Side Panel (register input holder)
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }
        // username and image holder
        private void flowLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
        // email and image holder
        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
        // password and image holder
        private void flowLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        // -----------IMAGES----------------
        //email image
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        // username image
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
        // password image 
        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
}
