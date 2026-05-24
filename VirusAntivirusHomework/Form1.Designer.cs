namespace VirusAntivirusHomework
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCreateVirus = new Button();
            btnScan = new Button();
            btnClean = new Button();
            lblStatus = new Label();
            txtLog = new TextBox();
            SuspendLayout();
            // 
            // btnCreateVirus
            // 
            btnCreateVirus.Location = new Point(55, 189);
            btnCreateVirus.Name = "btnCreateVirus";
            btnCreateVirus.Size = new Size(109, 29);
            btnCreateVirus.TabIndex = 0;
            btnCreateVirus.Text = "Create Virus";
            btnCreateVirus.UseVisualStyleBackColor = true;
            btnCreateVirus.Click += btnCreateVirus_Click;
            // 
            // btnScan
            // 
            btnScan.Location = new Point(203, 189);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(103, 29);
            btnScan.TabIndex = 1;
            btnScan.Text = "Scan";
            btnScan.UseVisualStyleBackColor = true;
            btnScan.Click += btnScan_Click;
            // 
            // btnClean
            // 
            btnClean.Location = new Point(356, 189);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(99, 29);
            btnClean.TabIndex = 2;
            btnClean.Text = "Clean";
            btnClean.UseVisualStyleBackColor = true;
            btnClean.Click += button1_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(55, 49);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(133, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status: No scan yet";
            lblStatus.Click += lblStatus_Click;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(55, 247);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(309, 157);
            txtLog.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtLog);
            Controls.Add(lblStatus);
            Controls.Add(btnClean);
            Controls.Add(btnScan);
            Controls.Add(btnCreateVirus);
            Name = "Form1";
            Text = "Virus Antivirus Application";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreateVirus;
        private Button btnScan;
        private Button btnClean;
        private Label lblStatus;
        private TextBox txtLog;
    }
}
