using STAP.Services;

namespace STAP
{
    public partial class Login : Form
    {
        private readonly UserService _userService = new UserService();
        public static string UserIdLogado = "";

        public Login()
        {
            InitializeComponent();
            AppTheme.ApplyLogin(
                this,
                ptbLogoApp,
                txtUserName,
                txtPassWord,
                lblUserName,
                lblPassWord,
                lblCriarConta,
                btnLogin,
                btnEntrarGoogle,
                btnCriarConta);
            btnCriarConta.Click += (_, _) => AbrirRegistro();
        }

        private void AbrirRegistro()
        {
            using Registro registro = new();
            Hide();
            registro.ShowDialog(this);
            Show();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void F_Load(object sender, EventArgs e)
        {

        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Escreve o nome de utilizador.");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Escreve a password.");
                return;
            }

            var user = await _userService.LoginAsync(username, password);

            if (user == null)
            {
                MessageBox.Show("Nome de utilizador ou password incorretos.");
                return;
            }
            UserIdLogado = user.Id;

            MessageBox.Show("Login efetuado com sucesso!");

            new MainPage().Show();
            this.Hide();
            ;
        }


    }
}