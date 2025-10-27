using Login;

namespace Multi_Socket
{
    public partial class Main_Form : Form
    {
        private dynamic userData;
        public Main_Form()
        {
            InitializeComponent();
        }
        public Main_Form(dynamic data) : this()
        {
            userData = data;
        }
        private void Main_Form_Load(object sender, EventArgs e)
        {
            if (userData != null)
            {
                lblUsername.Text = $"Username: {userData.username}";
                lblEmail.Text = $"Email: {userData.email}";
                lblFullName.Text = $"FullName: {userData.fullname}";
                lblBirthday.Text = $"Birthday: {userData.birthday}";
            }
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Close();
        }
    }
}
