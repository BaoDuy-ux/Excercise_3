namespace Multi_Socket
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnStartStop;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnStartStop = new Button();
            txtLog = new TextBox();
            lblStatus = new Label();
            lblClients = new Label();
            lblPort = new Label();
            txtPort = new TextBox();
            SuspendLayout();
            // 
            // btnStartStop
            // 
            btnStartStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            btnStartStop.Location = new System.Drawing.Point(620, 20);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new System.Drawing.Size(150, 40);
            btnStartStop.TabIndex = 0;
            btnStartStop.Text = "Start Server";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // txtLog
            // 
            txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            txtLog.Location = new System.Drawing.Point(20, 80);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new System.Drawing.Size(750, 500);
            txtLog.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            lblStatus.Location = new System.Drawing.Point(20, 30);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(100, 25);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status: ";
            // 
            // lblClients
            // 
            lblClients.AutoSize = true;
            lblClients.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblClients.Location = new System.Drawing.Point(400, 35);
            lblClients.Name = "lblClients";
            lblClients.Size = new System.Drawing.Size(150, 20);
            lblClients.TabIndex = 3;
            lblClients.Text = "Connected Clients: 0";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblPort.Location = new System.Drawing.Point(200, 35);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(43, 20);
            lblPort.TabIndex = 4;
            lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            txtPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            txtPort.Location = new System.Drawing.Point(250, 32);
            txtPort.Name = "txtPort";
            txtPort.Size = new System.Drawing.Size(80, 26);
            txtPort.TabIndex = 5;
            txtPort.Text = "9000";
            // 
            // ServerForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 600);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(lblClients);
            Controls.Add(lblStatus);
            Controls.Add(txtLog);
            Controls.Add(btnStartStop);
            Name = "ServerForm";
            Text = "TCP Server";
            Load += ServerForm_Load;
            FormClosing += ServerForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

