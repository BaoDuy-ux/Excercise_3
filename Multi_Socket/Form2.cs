using Multi_Socket;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void bt_signup_Click(object sender, EventArgs e)
        {
            string username = tb_username.Text.Trim();
            string password = tb_password.Text.Trim();
            string confirm = tb_confirmpassword.Text.Trim();
            string email = tb_email.Text.Trim();
            string fullname = tb_fullname.Text.Trim();
            DateTime? birthday = dtp_birthday.Value;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Hãy nhập đủ thông tin (Username, Password, Email)!");
                return;
            }
            
            if (password != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }
            
            // Email validation
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không đúng định dạng!");
                return;
            }

            string hashed = HashHelper.ComputeSha256(password);
            var req = new
            {
                action = "signup",
                payload = new
                {
                    username = username,
                    password = hashed,
                    email = email,
                    fullname = fullname,
                    birthday = birthday
                }
            };

            try
            {
                using (var tcp = new TcpHelper("127.0.0.1", 9000))
                {
                    dynamic resp = tcp.SendRequest(req);
                    if (resp == null)
                    {
                        MessageBox.Show("Không nhận được phản hồi từ server!");
                        return;
                    }
                    
                    if (resp.status == "ok")
                    {
                        MessageBox.Show("Đăng ký thành công!");
                        new Form1().Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show((string)resp.message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }
    }
}
