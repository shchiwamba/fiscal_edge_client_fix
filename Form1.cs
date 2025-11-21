using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MTAVSDC
{
    public partial class Form1 : Form
    {
        private string connectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            // Using DSN
            connectionString = "DSN=" + textBoxDb.Text + ";";

            // Or without DSN
            // connectionString = "Driver={Pervasive ODBC Client Interface};ServerName=your_server_name;dbq=your_database_name;uid=your_username;pwd=your_password;";

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Connection successful!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            connectionString = "DSN=" + textBoxDb.Text + ";";

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Connection successful!");
                    loadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
            }
        }

        private async void btnUpdateInventory_Click(object sender, EventArgs e)
        {
            connectionString = "DSN=" + textBoxDb.Text + ";";
            await ProcessInventoryAsync();
            loadData();
        }

        private void loadData()
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                MessageBox.Show("Database connection not established. Please connect first.");
                return;
            }

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                    SELECT
                        I.ItemCode AS ItemCode, 
                        I.Description AS Description,
                        COALESCE(NULLIF(I.UserdefText02, ''), '10101504') AS ItemClassificationCode,
                        COALESCE(NULLIF(I.UnitSize, ''), 'EA') AS PackagingUnitCode,
                        COALESCE(NULLIF(I.UserdefText01, ''), 'NO') AS QuantityUnitCode,
                        St.OnHand AS Quantity,
                        'A' AS TaxLabel,
                        COALESCE(NULLIF(I.CommodityCode, ''), 'ZM') AS OriginNationCode,
                        CASE
                            WHEN I.Physical = 0 THEN '3'
                            ELSE '2'
                        END AS ItemTypeCode
                    FROM Inventory I
                    LEFT JOIN vwStockOnHand St ON I.ItemCode = St.ItemCode
                    WHERE I.Blocked = 0 AND St.StoreCode = ''";

                    using (OdbcDataAdapter dataAdapter = new OdbcDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);
                        dataGridView.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
            }
        }

        private string ProcessDescription(string description)
        {
            description = description.Trim();

            if (description.Length > 31)
            {
                description = description.Substring(0, 31);
            }

            if (!string.IsNullOrWhiteSpace(textBoxUNSPSCCode.Text) && textBoxUNSPSCCode.Text.Length >= 8)
            {
                string UNSPSC = textBoxUNSPSCCode.Text.Substring(0, 8);
                description += "-" + UNSPSC;
            }

            return description;
        }

        private async Task ProcessInventoryAsync()
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                MessageBox.Show("Database connection not established. Please connect first.");
                return;
            }

            using (OdbcConnection conn = new OdbcConnection(connectionString))
            {
                try
                {
                    await conn.OpenAsync();
                    string query = "SELECT ItemCode, Description FROM Inventory";
                    var updates = new List<(string ItemCode, string ProcessedDescription)>();

                    using (OdbcCommand command = new OdbcCommand(query, conn))
                    using (DbDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string itemCode = reader["ItemCode"].ToString();
                            string description = reader["Description"].ToString().Trim();
                            string processedDescription = ProcessDescription(description);

                            if (string.IsNullOrWhiteSpace(processedDescription) || processedDescription == description)
                            {
                                continue; // Skip if description is unchanged
                            }

                            labelProcessingStatus.Invoke((Action)(() =>
                                labelProcessingStatus.Text = $"Processing Item: {itemCode} - {processedDescription}"));

                            Application.DoEvents();

                            updates.Add((itemCode, processedDescription));
                        }

                        reader.Close();
                    }

                    // Ensure there are updates before proceeding
                    if (updates.Count == 0)
                    {
                        MessageBox.Show("No items found for update.");
                        return;
                    }

                    // Perform batch updates using a transaction
                    using (OdbcTransaction transaction = conn.BeginTransaction())
                    {
                        foreach (var update in updates)
                        {
                            string updateQuery = "UPDATE Inventory SET Description = ? WHERE ItemCode = ?";

                            using (OdbcCommand updateCommand = new OdbcCommand(updateQuery, conn, transaction))
                            {
                                updateCommand.Parameters.AddWithValue("?", update.ProcessedDescription);
                                updateCommand.Parameters.AddWithValue("?", update.ItemCode);
                                int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

                                if (rowsAffected == 0)
                                {
                                    Console.WriteLine($"Update failed for ItemCode: {update.ItemCode}");
                                }
                            }
                        }

                        transaction.Commit();
                    }

                    labelProcessingStatus.Invoke((Action)(() => labelProcessingStatus.Text = "Processing Complete"));
                    MessageBox.Show("Inventory descriptions updated successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating inventory: " + ex.Message);
                }
            }
        }

        public async Task UpdateInventoryDescriptionsAsync(string filterText, Label labelProcessingStatus)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                MessageBox.Show("Database connection not established. Please connect first.");
                return;
            }

            using (OdbcConnection conn = new OdbcConnection(connectionString))
            {
                try
                {
                    await conn.OpenAsync();
                    string query = "SELECT ItemCode, Description FROM Inventory WHERE Description NOT LIKE ?";
                    using (OdbcCommand command = new OdbcCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("?", "%" + filterText.Trim() + "%");

                        using (DbDataReader reader = await command.ExecuteReaderAsync())
                        {
                            var updates = new List<(string ItemCode, string ProcessedDescription)>();

                            while (await reader.ReadAsync())
                            {
                                string itemCode = reader["ItemCode"].ToString();
                                string description = reader["Description"].ToString().Trim();
                                string processedDescription = ProcessDescription(description);

                                if (string.IsNullOrWhiteSpace(processedDescription) || processedDescription == description)
                                {
                                    continue; // Skip if description is unchanged
                                }

                                labelProcessingStatus.Invoke((Action)(() =>
                                {
                                    labelProcessingStatus.Text = $"Processing Item: {itemCode} - {processedDescription}";
                                    Console.WriteLine($"Updating {itemCode}: {processedDescription}");
                                }));

                                Application.DoEvents();
                                updates.Add((itemCode, processedDescription));
                            }

                            reader.Close();

                            if (updates.Count == 0)
                            {
                                MessageBox.Show("No items found for update.");
                                return;
                            }

                            using (OdbcTransaction transaction = conn.BeginTransaction())
                            {
                                foreach (var update in updates)
                                {
                                    string updateQuery = "UPDATE Inventory SET Description = @desc WHERE ItemCode = @itemCode";
                                    using (OdbcCommand updateCommand = new OdbcCommand(updateQuery, conn, transaction))
                                    {
                                        updateCommand.Parameters.AddWithValue("@desc", update.ProcessedDescription);
                                        updateCommand.Parameters.AddWithValue("@itemCode", update.ItemCode);
                                        int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

                                        if (rowsAffected == 0)
                                        {
                                            Console.WriteLine($"Update failed for ItemCode: {update.ItemCode}");
                                        }
                                    }
                                }

                                transaction.Commit();
                            }

                            labelProcessingStatus.Invoke((Action)(() => labelProcessingStatus.Text = "Processing Complete"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialization logic can go here
        }
    }
}
