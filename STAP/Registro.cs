using STAP.Services;

namespace STAP
{
    public partial class Registro : Form
    {
        private readonly UserService _userService = new UserService();

        /// <summary>Nome da conta criada (para preencher o login).</summary>
        public string? NomeCriado { get; private set; }

        public Registro()
        {
            InitializeComponent();
        }

        private void Registro_Load(object sender, EventArgs e)
        {
            ActiveControl = txtUserName;
        }

        private void btnMostrarPassword_Click(object sender, EventArgs e)
        {
            bool esconder = !txtPassWord.UseSystemPasswordChar;
            txtPassWord.UseSystemPasswordChar = esconder;
            txtConfirmar.UseSystemPasswordChar = esconder;
            btnMostrarPassword.Text = esconder ? "Mostrar" : "Ocultar";
        }

        private async void btnCriarConta_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text;

            if (username.Length < 3)
            {
                Erro("O nome de utilizador deve ter pelo menos 3 caracteres.", frmUserName);
                return;
            }

            if (username.Contains(' '))
            {
                Erro("O nome de utilizador não pode ter espaços.", frmUserName);
                return;
            }

            if (password.Length < 6)
            {
                Erro("A palavra-passe deve ter pelo menos 6 caracteres.", frmPassWord);
                return;
            }

            if (password != txtConfirmar.Text)
            {
                Erro("As palavras-passe não coincidem.", frmConfirmar);
                return;
            }

            btnCriarConta.Enabled = false;
            btnCriarConta.Text = "A criar conta…";
            UseWaitCursor = true;
            lblErro.Text = "";
            try
            {
                bool ok = await _userService.RegisterAsync(username, password);
                if (ok)
                {
                    NomeCriado = username;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    Erro("Este nome de utilizador já está registado.", frmUserName);
                }
            }
            catch (Exception)
            {
                Erro(Navegacao.ErroLigacao, null);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnCriarConta.Enabled = true;
                    btnCriarConta.Text = "Criar conta";
                    UseWaitCursor = false;
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Erro(string texto, Controles.StapInputFrame? campo)
        {
            lblErro.Text = texto;
            if (campo != null)
            {
                campo.Invalid = true;
                campo.Controls[0].Focus();
            }
        }
    }
}
