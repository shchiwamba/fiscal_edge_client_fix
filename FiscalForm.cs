using MTAVSDC.models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace MTAVSDC
{
    public partial class FiscalForm : Form
    {
        private AppConfig appConfig;
        private PosConfig posConfig;
        private FiscalInfo fiscalInfo;

        public FiscalForm()
        {
            InitializeComponent();
        }

        public FiscalForm(AppConfig appConfig, PosConfig posConfig)
        {
            InitializeComponent();
            this.appConfig = appConfig;
            this.posConfig = posConfig;


            // Display configuration details
            DisplayConfigDetails();
        }

        private void DisplayConfigDetails()
        {
            lblTerminalId.Text = $"Terminal ID: {posConfig?.TerminalId ?? "N/A"}";
            lblBranchId.Text = $"Branch ID: {posConfig?.BranchId ?? "N/A"}";
            this.Text = $"Company Name: {posConfig?.Company ?? "N/A"}";
            buttonDown.Enabled = false;
            buttonUpload.Enabled = false;
        }

        private async void buttonFetch_Click(object sender, EventArgs e)
        {
            // Disable buttons to prevent double-clicks during processing
            buttonFetch.Enabled = false;
            buttonDown.Enabled = false;
            buttonUpload.Enabled = false;

            try
            {
                // Clear previous UI data
                textBox1.Clear();
                listBoxItems.Items.Clear();

                // Invoice Number Input
                string invoiceNumber = textBoxInvoiceNumber.Text.Trim();
                if (string.IsNullOrEmpty(invoiceNumber))
                {
                    MessageBox.Show(
                        "Please enter a valid Invoice Number.",
                        "Input Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Try to fetch from database
                var invoiceFromDb = FetchInvoiceFromDatabase(invoiceNumber);

                if (invoiceFromDb != null)
                {
                    // Store and display invoice from DB
                    fiscalInfo = invoiceFromDb;
                    DisplayInvoiceDetails(invoiceFromDb);

                    // Optionally also fetch/update from API
                    await FetchInvoiceAsync();

                    return;
                }

                // Not found in DB: ask if we should fetch from API
                var result = MessageBox.Show(
                    "No Fiscal Information found for this invoice in the database. " +
                    "Would you like to fetch it from the API?",
                    "Fetch from API",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    await FetchInvoiceAsync();
                    return;
                }
                // If No, just exit silently
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // Always re-enable buttons
                buttonFetch.Enabled = true;
                buttonDown.Enabled = true;
                buttonUpload.Enabled = true;
            }
        }

        private async Task FetchInvoiceAsync()
        {
            // Ensure necessary configurations exist
            if (appConfig == null || posConfig == null)
            {
                MessageBox.Show("Application or POS configuration is missing.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Base URL and Endpoint
            string baseUrl = appConfig.AppUrl;
            string endpoint = "/Invoice/{invoiceNumber}";
            string invoiceNumber = textBoxInvoiceNumber.Text.Trim();

            if (string.IsNullOrEmpty(invoiceNumber))
            {
                MessageBox.Show("Please enter a valid Invoice Number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // API Key and Terminal ID from PosConfig
            string apiKey = posConfig.APIKey;
            string sdcId = posConfig.TerminalId;

            // Query Parameters
            string queryParams = $"?assigned=false&terminalid={sdcId}";
            string apiUrl = $"{baseUrl}{endpoint.Replace("{invoiceNumber}", invoiceNumber)}{queryParams}";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Add required headers
                    client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
                    client.DefaultRequestHeaders.Add("X-SdcId", sdcId);

                    // Send GET request
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = await response.Content.ReadAsStringAsync();

                        // Display the raw JSON response in a formatted manner
                       // string formattedJson = JsonConvert.SerializeObject(JsonConvert.DeserializeObject(jsonResponse), Formatting.Indented);
                       // MessageBox.Show(formattedJson, "API Response", MessageBoxButtons.OK, MessageBoxIcon.Information);


                        // Deserialize JSON
                        var result = JsonConvert.DeserializeObject<ApiResponse>(jsonResponse);
                     //   MessageBox.Show(result?.Success.ToString());
                        if (result?.Success == true)
                        {
                            // Display Invoice and Receipt Details
                            if (fiscalInfo.Message != "Success")
                            {
                                buttonDown.Enabled = true;
                            }
                            DisplayInvoiceDetails(result.Data.Invoice);
                            
                        }
                        else
                        {
                            buttonUpload.Enabled = true;
                            MessageBox.Show($"API Error: {StripHtmlTags(result?.Message) ?? "Unknown error"}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                   
                       }
                    }
                    else
                    {
                        buttonUpload.Enabled = true;
                        string errorDetails = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"HTTP Error: {response.StatusCode}\nDetails: {StripHtmlTags(errorDetails)}", "Request Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while fetching the invoice from the API: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }
        }

        private FiscalInfo FetchInvoiceFromDatabase(string invoiceNumber)
        {
            // Connection string from the configuration
            string connectionString = posConfig.ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to fetch the invoice
                    string query = "SELECT * FROM FiscalInfo WHERE InvoiceNumber = @InvoiceNumber";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Map the result to the FiscalInfo object
                                return new FiscalInfo
                                {
                                    InvoiceNumber = reader["InvoiceNumber"].ToString(),
                                    Message = reader["Message"].ToString()
                                };

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Return null if no invoice is found or an exception occurs
            return null;
        }
     
        private void DisplayInvoiceDetails(Invoice invoice)
        {
            if (invoice == null)
            {
                MessageBox.Show("No invoice data was returned.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update ListBox with details
            listBoxItems.Items.Clear();
            listBoxItems.Items.Add($"Customer Name: {invoice.CustNm}");
            listBoxItems.Items.Add($"Customer TIN: {invoice.Receipt?.CustTin ?? "N/A"}");
            listBoxItems.Items.Add($"Receipt Date: {invoice.Receipt?.RcptPbctDt ?? "N/A"}");
            listBoxItems.Items.Add($"Invoice Number: {invoice.CisInvcNo}");
            listBoxItems.Items.Add($"ZRA Invoice Number: {invoice.InvcNo}");
            listBoxItems.Items.Add($"Internal Data: {invoice.Receipt?.IntrlData ?? "N/A"}");
            listBoxItems.Items.Add($"Receipt Signature: {invoice.Receipt?.RcptSign ?? "N/A"}");
            listBoxItems.Items.Add($"Currency: {invoice.currencyTyCd}");
            listBoxItems.Items.Add($"Total Amount: {invoice.totTaxblAmt}");
            listBoxItems.Items.Add($"Tax: {invoice.totTaxAmt}");
            listBoxItems.Items.Add($"Total Amount: {invoice.totAmt}");
            MessageBox.Show("Invoice Fiscal information retrived successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void DisplayInvoiceDetails(FiscalInfo invoice)
        {
            if (invoice == null)
            {
                MessageBox.Show("No invoice data was returned.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Update TextBox with database details
            textBox1.Clear(); // Clear any existing text
            textBox1.Text = $"Invoice Number: {invoice.InvoiceNumber}\r\n";
            textBox1.AppendText( $"\r\n");
            textBox1.AppendText($"Message: {StripHtmlTags(invoice.Message)}\r\n");

        }
        public static string StripHtmlTags(string input)
        {
            return Regex.Replace(input, "<.*?>", string.Empty);
        }

        private void FiscalForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonUpload_Click(object sender, EventArgs e)
        {
            string invoiceNumber = textBoxInvoiceNumber.Text.Trim();
            DeleteAndFetchInvoice(invoiceNumber);
        }
        private bool DeleteInvoiceFromDatabase(string invoiceNumber)
        {
            // Connection string from the configuration
            string connectionString = posConfig.ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to delete the invoice
                    string query = "DELETE FROM FiscalInfo WHERE InvoiceNumber = @InvoiceNumber";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);

                        // Execute the DELETE query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        // Return true if at least one row was deleted
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Return false if an exception occurs or no rows are deleted
            return false;
        }

        private void DeleteAndFetchInvoice(string invoiceNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                MessageBox.Show("Please enter a valid Invoice Number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Attempt to delete the invoice
                bool isDeleted = DeleteInvoiceFromDatabase(invoiceNumber);

                if (isDeleted)
                {
                    MessageBox.Show($"Invoice {invoiceNumber} was successfully enabled for upload.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Invoice {invoiceNumber} could not be enable for upload or does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Fetch the invoice from the database after deletion
        /*       var invoiceFromDb = FetchInvoiceFromDatabase(invoiceNumber);

                if (invoiceFromDb != null)
                {
                    MessageBox.Show("Invoice still exists in the database.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DisplayInvoiceDetails(invoiceFromDb);
                }
                else
                {
                    MessageBox.Show("Invoice does not exist in the database after deletion.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }*/
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxInvoiceNumber_TextChanged(object sender, EventArgs e)
        {
            disableControls();
        }
        private void disableControls()
        {
            listBoxItems.Items.Clear();
            textBox1.Clear();
            buttonDown.Enabled = false;
            buttonUpload.Enabled = false;
        }

        private void textBoxInvoiceNumber_Leave(object sender, EventArgs e)
        {
            disableControls();
        }

        private void textBoxInvoiceNumber_Enter(object sender, EventArgs e)
        {
            disableControls();
        }
    }
}
