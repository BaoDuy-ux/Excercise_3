using Multi_Socket;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
     
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void bt_signup_Click(object sender, EventArgs e)
        {
            this.Hide();
            var f2 = new Form2();
            f2.Show();
        }

        private void bt_server_Click(object sender, EventArgs e)
        {
            try
            {
                ServerLauncher.LaunchServerInWindow();
                MessageBox.Show("Server đã được khởi động! Nhấn 'Start Server' trong cửa sổ server để bắt đầu.", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi động server: " + ex.Message);
            }
        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            string username = tb_username.Text.Trim();
            string password = tb_password.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đủ tên đăng nhập và mật khẩu!");
                return;
            }

            string hashed = HashHelper.ComputeSha256(password);
            var request = new
            {
                action = "login",
                payload = new
                {
                    username = username,
                    password = hashed
                }
            };

            try
            {
                using (var tcp = new TcpHelper("127.0.0.1", 9000))
                {
                    dynamic resp = tcp.SendRequest(request);
                    if (resp == null)
                    {
                        MessageBox.Show("Không nhận được phản hồi từ server!");
                        return;
                    }

                    if (resp.status == "ok")
                    {
                        MessageBox.Show("Đăng nhập thành công!");
                        var main = new Main_Form(resp.data);
                        main.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show((string)resp.message, "Lỗi đăng nhập");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }
    }

}



