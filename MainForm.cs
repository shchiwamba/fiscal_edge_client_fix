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
            DateTime expiryDate = new DateTime(2027, 12, 31);
            if (DateTime.Now > expiryDate)
            {
                foreach (Control control in this.Controls)
                    control.Enabled = false;

                MessageBox.Show(
                    $"The application is no longer operational after {expiryDate:dd MMMM yyyy}.",
                    "Application Disabled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string filePath = @"C:\mta\appsettings.json";

            try
            {
                string jsonContent = File.ReadAllText(filePath);
                config = JsonConvert.DeserializeObject<RootConfig>(jsonContent);

                if (config?.PosConfigs != null && config.PosConfigs.Any())
                {
                    // Important: clear any manually added items
                    comboBoxConnectionStrings.DataSource = null;
                    comboBoxConnectionStrings.Items.Clear();

                    // 👇 Set these FIRST
                    comboBoxConnectionStrings.DisplayMember = nameof(PosConfig.Company);          // "Company"
                    comboBoxConnectionStrings.ValueMember = nameof(PosConfig.ConnectionString); // "ConnectionString"

                    // 👇 Then bind the data
                    comboBoxConnectionStrings.DataSource = config.PosConfigs.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error: {ex.Message}",
                    "Failed to Load Config",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void comboBoxConnectionStrings_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonNext.Enabled = false;

            var selectedPosConfig = comboBoxConnectionStrings.SelectedItem as PosConfig;

            if (selectedPosConfig != null)
            {
                string company = selectedPosConfig.Company;          // e.g. HABIB
                string connectionString = selectedPosConfig.ConnectionString; // e.g. DSN=HABIB;

                textBoxTerminalId.Text = selectedPosConfig.TerminalId;
                textBoxBranchId.Text = selectedPosConfig.BranchId;

                sdcid = selectedPosConfig.TerminalId;

                buttonNext.Enabled = selectedPosConfig.TerminalId == "SDC0030001661";
            }
        }


        private void buttonNext_Click(object sender, EventArgs e)
        {
            // Validate selection
            var selectedPosConfig = comboBoxConnectionStrings.SelectedItem as PosConfig;
            if (selectedPosConfig == null)
            {
                MessageBox.Show(
                    "Please select a company first!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // We already have the PosConfig from the ComboBox
            var fiscalForm = new FiscalForm(config != null ? config.AppConfigs : null, selectedPosConfig);

            this.Hide();            // Optionally hide MainForm
            fiscalForm.ShowDialog();
            this.Show();            // Show MainForm again after FiscalForm is closed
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
    

