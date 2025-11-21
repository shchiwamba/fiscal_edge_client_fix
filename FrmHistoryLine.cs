using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Odbc;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MTAVSDC
{
    public partial class FrmHistoryLine : Form
    {
        string UNSPSC;
        public FrmHistoryLine()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            // Using DSN
            string connectionString = "DSN=" + textBoxDb.Text + ";";

            // Or without DSN
            // string connectionString = "Driver={Pervasive ODBC Client Interface};ServerName=your_server_name;dbq=your_database_name;uid=your_username;pwd=your_password;";

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Connection successful!");
                    // loadData(connectionString);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Using DSN
            string connectionString = "DSN=" + textBoxDb.Text + ";";

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Connection successful!");

                    loadData(connectionString);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
            }
        }

        private void btnUpdateInventory_Click(object sender, EventArgs e)
        {
            // Using DSN
            string connectionString = "DSN=" + textBoxDb.Text + ";";

            ProcessInventory(connectionString);
            loadData(connectionString);

        }
        private void loadData(string connectionString)
        {
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Get the PPeriod value from the textbox
                    string period = txtPeriod.Text.Trim();
                    UNSPSC = textBoxUNSPSCCode.Text.Trim();

                    // Validate the period input
                    if (!int.TryParse(period, out int periodValue))
                    {
                        MessageBox.Show("Please enter a valid period.");
                        return;
                    }

                    // Ensure UNSPSC is not null or empty
                    if (string.IsNullOrEmpty(UNSPSC))
                    {
                        MessageBox.Show("UNSPSC value is not defined.");
                        return;
                    }

                    // Use parameterized query for dynamic period
                    string query = @"
                SELECT ItemCode, Description
                FROM HistoryLines
                WHERE PPeriod = ? AND DocumentType IN (3,4) AND Description NOT LIKE ?";

                    using (OdbcCommand command = new OdbcCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("?", periodValue);
                        command.Parameters.AddWithValue("?", "%" + UNSPSC + "%");

                        using (OdbcDataAdapter dataAdapter = new OdbcDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            dataAdapter.Fill(dataTable);

                            // Bind the data to the DataGridView
                            dataGridView.DataSource = dataTable;

                           
                        }
                    }
                }
                catch (OdbcException ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}\n{ex.StackTrace}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Data load error: {ex.Message}\n{ex.StackTrace}");
                }
            }
        }


        private string ProcessDescription(string description)
        {
            // Trim whitespace from the description
            description = description.Trim();

            if (description.Length > 31)
            {
                // Trim the description to 31 characters from left to right
                description = description.Substring(0, 31);
            }

            // Append "-110000" to the description
            UNSPSC = textBoxUNSPSCCode.Text.Substring(0, 8);
            description += "-" + UNSPSC;

            return description;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ProcessInventory(string connectionString)
        {
            using (OdbcConnection conn = new OdbcConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Get the PPeriod value from the textbox
                    string period = txtPeriod.Text.Trim();

                    // Validate the period input
                    if (!int.TryParse(period, out int periodValue))
                    {
                        MessageBox.Show("Please enter a valid period.");
                        return;
                    }

                    // Ensure UNSPSC is not null or empty
                    if (string.IsNullOrEmpty(UNSPSC))
                    {
                        MessageBox.Show("UNSPSC value is not defined.");
                        return;
                    }

                    string query = @"
                SELECT ItemCode, Description
                FROM HistoryLines
                WHERE PPeriod = ? AND DocumentType IN (3,4) AND Description NOT LIKE ?";
                    
                    using (OdbcCommand command = new OdbcCommand(query, conn))
                    {
                        // Add parameters
                        command.Parameters.AddWithValue("?", periodValue);
                        command.Parameters.AddWithValue("?", "%" + UNSPSC + "%");

                        using (OdbcDataReader reader = command.ExecuteReader())
                        {
                            var updates = new List<(string ItemCode, string ProcessedDescription)>();

                            while (reader.Read())
                            {
                                string itemCode = reader["ItemCode"].ToString();
                                string description = reader["Description"].ToString().Trim();
                                string processedDescription = ProcessDescription(description);

                                // Update UI with current processing status
                                labelProcessingStatus.Text = $"Processing Item: {itemCode} - {processedDescription}";
                                Application.DoEvents(); // Avoid if long operations are expected

                                updates.Add((itemCode, processedDescription));
                            }

                            foreach (var update in updates)
                            {
                                string updateQuery = @"
                            UPDATE HistoryLines 
                            SET Description = ? 
                            WHERE ItemCode = ? AND PPeriod = ? AND DocumentType IN (3, 4)";

                                using (OdbcCommand updateCommand = new OdbcCommand(updateQuery, conn))
                                {
                                    updateCommand.Parameters.AddWithValue("?", update.ProcessedDescription);
                                    updateCommand.Parameters.AddWithValue("?", update.ItemCode);
                                    updateCommand.Parameters.AddWithValue("?", periodValue);

                                    updateCommand.ExecuteNonQuery();
                                }
                            }
                        }

                        labelProcessingStatus.Text = "Processing Complete";
                    }
                }
                catch (OdbcException ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}\n{ex.StackTrace}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Inventory processing error: {ex.Message}\n{ex.StackTrace}");
                }
            }
        }

        private void FrmHistoryLine_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
