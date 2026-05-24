using System;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Drawing;

namespace VirusAntivirusHomework
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyUIFormat();

        }

        private void ApplyUIFormat()
        {
            // Form design
            this.Text = "Virus Antivirus Application";
            this.Size = new Size(650, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10);

            // Title Label
            Label lblTitle = new Label();
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Virus Antivirus Application";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(30, 20);
            lblTitle.Size = new Size(550, 40);
            this.Controls.Add(lblTitle);

            // Status Label
            lblStatus.Text = "Status: No scan yet";
            lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblStatus.ForeColor = Color.DarkBlue;
            lblStatus.Location = new Point(30, 75);
            lblStatus.Size = new Size(550, 30);

            // Create Virus Button
            btnCreateVirus.Text = "Create Virus";
            btnCreateVirus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCreateVirus.BackColor = Color.LightCoral;
            btnCreateVirus.Location = new Point(30, 125);
            btnCreateVirus.Size = new Size(160, 45);

            // Scan Button
            btnScan.Text = "Scan System";
            btnScan.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnScan.BackColor = Color.LightSkyBlue;
            btnScan.Location = new Point(235, 125);
            btnScan.Size = new Size(160, 45);

            // Clean Button
            btnClean.Text = "Clean Virus";
            btnClean.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClean.BackColor = Color.LightGreen;
            btnClean.Location = new Point(440, 125);
            btnClean.Size = new Size(160, 45);

            // Log Label
            Label lblLog = new Label();
            lblLog.Name = "lblLog";
            lblLog.Text = "Activity Log";
            lblLog.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblLog.Location = new Point(30, 180);
            lblLog.Size = new Size(200, 25);
            this.Controls.Add(lblLog);

            // TextBox Log
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Font = new Font("Consolas", 10);
            txtLog.BackColor = Color.White;
            txtLog.Location = new Point(30, 210);
            txtLog.Size = new Size(570, 130);
        }



        private void btnCreateVirus_Click(object sender, EventArgs e)
        {
            RegistryKey key = Registry.CurrentUser.CreateSubKey(
       @"Software\VirusAntivirusHomework\FakeVirus"
   );

            key.SetValue("VirusName", "FakeRegistryVirus");
            key.SetValue("IsInfected", "true");
            key.Close();

            lblStatus.Text = "Status: Fake virus created";
            txtLog.AppendText("Fake virus was created in Registry." + Environment.NewLine);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                RegistryKey mainKey = Registry.CurrentUser.OpenSubKey(
                    @"Software\VirusAntivirusHomework",
                    true
                );

                if (mainKey == null)
                {
                    lblStatus.Text = "Status: Nothing to clean";
                    Log("There is no virus to delete.");
                    return;
                }

                RegistryKey fakeVirusKey = mainKey.OpenSubKey("FakeVirus");

                if (fakeVirusKey == null)
                {
                    mainKey.Close();

                    lblStatus.Text = "Status: Nothing to clean";
                    Log("There is no virus to delete.");
                    return;
                }

                fakeVirusKey.Close();

                mainKey.DeleteSubKeyTree("FakeVirus");
                mainKey.Close();

                lblStatus.Text = "Status: Virus cleaned";
                Log("Fake virus was deleted from Registry.");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Status: Error";
                Log("Error: " + ex.Message);
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"Software\VirusAntivirusHomework\FakeVirus"
            );

            if (key != null)
            {
                lblStatus.Text = "Status: Virus found!";
                txtLog.AppendText("Scan result: Fake virus found." + Environment.NewLine);

                key.Close();
            }
            else
            {
                lblStatus.Text = "Status: System clean";
                txtLog.AppendText("Scan result: No virus found." + Environment.NewLine);
            }
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
        private void Log(string message)
        {
            txtLog.AppendText(DateTime.Now.ToString("HH:mm:ss") + " - " + message + Environment.NewLine);
        }
    }
}
