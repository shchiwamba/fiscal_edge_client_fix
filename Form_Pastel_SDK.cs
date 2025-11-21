using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MTAVSDC
{
    public partial class Form_Pastel_SDK : Form
    {
        public Form_Pastel_SDK()
        {
            InitializeComponent();
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            string pastelUserName = txtUsername.Text;
            string pastelPassword = txtPassword.Text;
            string pastelDatabase = txtDatabase.Text;
            string pastelServer = txtServer.Text;

            // Connection string for Sage Pastel Evolution
            string connectionString = $"Provider=SQLNCLI11;Server={pastelServer};Database={pastelDatabase};Uid={pastelUserName};Pwd={pastelPassword};";

            try
            {
                // Establish connection
                using (PastelConnection connection = new PastelConnection(connectionString))
                {
                    connection.Open();

                    // Perform operations
                    // Example: Retrieve customer list
                    var customers = connection.GetCustomers();
                    listBoxCustomers.Items.Clear();
                    foreach (var customer in customers)
                    {
                        listBoxCustomers.Items.Add($"Customer: {customer.Name}, Balance: {customer.Balance}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
