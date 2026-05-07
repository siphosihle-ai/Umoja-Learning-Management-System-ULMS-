using ULMSWinFormsApp.Forms;
using ULMSWinFormsApp.Services;

namespace ULMSWinFormsApp
{
    public partial class FrmLogin : Form
    {
        // BUG FIX: Extracted logic into LoginService for testability and correctness
        private readonly LoginService _loginService = new LoginService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // BUG FIX 1: Added empty field validation before attempting login
            // BUG FIX 2: LoginService uses AND (&&) instead of OR (||)
            //            Original faulty code: if (username == "admin" || password == "1234")
            //            Corrected code:       if (username == "admin" && password == "1234")
            LoginResult result = _loginService.Authenticate(username, password);

            if (result.IsSuccess)
            {
                MessageBox.Show("Login Successful!", "ULMS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FrmDashboard dashboard = new FrmDashboard();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(result.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }
    }
}
