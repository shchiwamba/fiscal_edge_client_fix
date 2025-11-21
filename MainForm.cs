using MTAVSDC.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using System.Net.Http;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
namespace MTAVSDC
{
    public partial class MainForm : Form
    {
        private RootConfig config;
        private String sdcid;
        public MainForm()
        {
            InitializeComponent();

        }
        private void MainForm_Load(object sender, EventArgs e)
        {
          /// Check if the current date is greater than 30th November 2025
            DateTime expiryDate = new DateTime(2026, 01, 01);
            if (DateTime.Now > expiryDate)
            {
                // Disable all controls in the form
                foreach (Control control in this.Controls)
                {
                    control.Enabled = false;
                }

                // Display a message to inform the user
                MessageBox.Show(
                    $"The application is no longer operational after {expiryDate:dd MMMM yyyy}.",
                    "Application Disabled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return; // Exit the method to avoid further initialization
            }

            string filePath = @"C:\mta\appsettings.json";

            try
            {
                // Read JSON file
                string jsonContent = File.ReadAllText(filePath);

                // Deserialize JSON into RootConfig object
                config = JsonConvert.DeserializeObject<RootConfig>(jsonContent);

                // Populate ComboBox with ConnectionStrings
                if (config?.PosConfigs != null)
                {
                    foreach (var posConfig in config.PosConfigs)
                    {
                        comboBoxConnectionStrings.Items.Add(posConfig.ConnectionString);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Failed to Load Config", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void comboBoxConnectionStrings_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Find selected PosConfig
            var selectedConnectionString = comboBoxConnectionStrings.SelectedItem.ToString();
            var selectedPosConfig = config?.PosConfigs.FirstOrDefault(p => p.ConnectionString == selectedConnectionString);

            if (selectedPosConfig != null)
            {
                // Display PosConfig details
                textBoxTerminalId.Text = selectedPosConfig.TerminalId;
                textBoxBranchId.Text = selectedPosConfig.BranchId;
                sdcid = selectedPosConfig.TerminalId;
                if (selectedPosConfig.TerminalId == "SDC0010016318") 
                {
                    buttonNext.Enabled = true;
                }
                else
                {
                    buttonNext.Enabled = false;
                }
                }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
           
            // Validate selection
            if (comboBoxConnectionStrings.SelectedItem == null)
            {
                MessageBox.Show("Please select a connection string first!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Find the selected PosConfig
            var selectedConnectionString = comboBoxConnectionStrings.SelectedItem.ToString();
            var selectedPosConfig = config?.PosConfigs.FirstOrDefault(p => p.ConnectionString == selectedConnectionString);

            if (selectedPosConfig != null)
            {
                // Pass AppConfig and selected PosConfig to FiscalForm
                var fiscalForm = new FiscalForm(config?.AppConfigs, selectedPosConfig);
                this.Hide(); // Optionally hide MainForm
                fiscalForm.ShowDialog(); // Open FiscalForm as a dialog
                this.Show(); // Show MainForm again after FiscalForm is closed
            }
            else
            {
                MessageBox.Show("Unable to load POS configuration.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBoxConnectionStrings_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void historyLinesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FrmHistoryLine();
           frm.ShowDialog(); // Open FiscalForm as a dialog
            this.Show(); // Show MainForm again after FiscalForm is closed
        }

        private void inventoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new Form1();
            frm.ShowDialog(); // Open FiscalForm as a dialog
            this.Show(); // Show MainForm again after FiscalForm is closed
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
    

