using Npgsql;
using System;
using System.Configuration; // Make sure System.Configuration.dll is referenced
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace try_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Optional: handle label click
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string username = textBox1.Text;
                string password = textBox2.Text;

                if (username == "" || password == "")
                {
                    MessageBox.Show("Please enter username and password");
                    return;
                }

                string apiUrl = ConfigurationManager.AppSettings["ApiUrl"];
                string apiKey = ConfigurationManager.AppSettings["ApiKey"];

                HttpClient client = new HttpClient();

                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                string json = "{\"username\":\"" + username + "\",\"password\":\"" + password + "\"}";

                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Registration Successful!");
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Registration Failed\n" + error);
                }

                client.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        
    }
}