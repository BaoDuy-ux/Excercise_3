using System;
using System.Windows.Forms;

namespace Multi_Socket
{
    public partial class ServerForm : Form
    {
        private TcpServer server;
        private int port = 9000;

        public ServerForm()
        {
            InitializeComponent();
            server = new TcpServer();
            server.LogMessage += OnLogMessage;
            server.ClientCountChanged += OnClientCountChanged;
        }

        private void ServerForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Server not started";
            lblStatus.ForeColor = System.Drawing.Color.Red;
            btnStartStop.Text = "Start Server";
            txtLog.Text = "Server ready. Click 'Start Server' to begin.\r\n";
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (server != null && !string.IsNullOrEmpty(txtPort.Text))
            {
                try
                {
                    port = int.Parse(txtPort.Text);
                    server.Start(port);
                    lblStatus.Text = $"Server running on port {port}";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    btnStartStop.Text = "Stop Server";
                    txtPort.Enabled = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error starting server: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (btnStartStop.Text == "Stop Server")
            {
                server?.Stop();
                lblStatus.Text = "Server stopped";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                btnStartStop.Text = "Start Server";
                txtPort.Enabled = true;
            }
        }

        private void OnLogMessage(string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(OnLogMessage), message);
                return;
            }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
        }

        private void OnClientCountChanged(int count)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<int>(OnClientCountChanged), count);
                return;
            }
            lblClients.Text = $"Connected Clients: {count}";
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            server?.Stop();
        }
    }
}

