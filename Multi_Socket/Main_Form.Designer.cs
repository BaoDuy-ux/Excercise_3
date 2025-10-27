namespace Multi_Socket
{
    partial class Main_Form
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
            lblUsername = new Label();
            lblEmail = new Label();
            lblFullName = new Label();
            lblBirthday = new Label();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUsername.Location = new Point(40, 40);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(135, 32);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmail.Location = new Point(40, 80);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(83, 32);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFullName.Location = new Point(40, 120);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(129, 32);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "FullName:";
            // 
            // lblBirthday
            // 
            lblBirthday.AutoSize = true;
            lblBirthday.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBirthday.Location = new Point(40, 160);
            lblBirthday.Name = "lblBirthday";
            lblBirthday.Size = new Size(105, 32);
            lblBirthday.TabIndex = 4;
            lblBirthday.Text = "Birthday:";
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.Location = new Point(40, 220);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 40);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // Main_Form
            // 
            ClientSize = new Size(784, 457);
            Controls.Add(lblUsername);
            Controls.Add(lblEmail);
            Controls.Add(lblFullName);
            Controls.Add(lblBirthday);
            Controls.Add(btnLogout);
            Name = "Main_Form";
            Text = "Main Form";
            Load += Main_Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUsername;
        private Label lblEmail;
        private Label lblFullName;
        private Label lblBirthday;
        private Button btnLogout;


        #endregion
    }
}
