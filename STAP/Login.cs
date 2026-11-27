using STAP.Services;

namespace STAP
{
    public partial class Login : Form
    {
        private readonly UserService _userService = new UserService();

        /// <summary>Mantido por compatibilidade: usa Sessao.UserId.</summary>
        public static string UserIdLogado => Sessao.UserId;

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            string ultimo = Sessao.UltimoUtilizador();
            if (ultimo.Length > 0)
            {
                txtUserName.Text = ultimo;
                ActiveControl = txtPassWord;
            }
            else
            {
                ActiveControl = txtUserName;
            }
        }

        private void btnMostrarPassword_Click(object sender, EventArgs e)
        {
            txtPassWord.UseSystemPasswordChar = !txtPassWord.UseSystemPasswordChar;
            btnMostrarPassword.Text = txtPassWord.UseSystemPasswordChar ? "Mostrar" : "Ocultar";
        }

        private void btnCriarConta_Click(object sender, EventArgs e)
        {
            using Registro registro = new();
            if (Navegacao.Mostrar(registro, this) == DialogResult.OK && registro.NomeCriado != null)
            {
                txtUserName.Text = registro.NomeCriado;
                txtPassWord.Clear();
                MostrarMensagem("Conta criada! Já podes entrar.", sucesso: true);
                txtPassWord.Focus();
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MostrarMensagem("Escreve o nome de utilizador.");
                frmUserName.Invalid = true;
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MostrarMensagem("Escreve a palavra-passe.");
                frmPassWord.Invalid = true;
                txtPassWord.Focus();
                return;
            }

            Ocupado(true);
            try
            {
                var user = await _userService.LoginAsync(username, password);

                if (user == null)
                {
                    MostrarMensagem("Nome de utilizador ou palavra-passe incorretos.");
                    frmPassWord.Invalid = true;
                    txtPassWord.SelectAll();
                    txtPassWord.Focus();
                    return;
                }

                Sessao.Iniciar(user);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                MostrarMensagem(Navegacao.ErroLigacao);
            }
            finally
            {
                if (!IsDisposed)
                {
                    Ocupado(false);
                }
            }
        }

        private void Ocupado(bool ocupado)
        {
            btnLogin.Enabled = !ocupado;
            btnLogin.Text = ocupado ? "A entrar…" : "Entrar";
            UseWaitCursor = ocupado;
            if (ocupado)
            {
                lblErro.Text = "";
            }
        }

        private void MostrarMensagem(string texto, bool sucesso = false)
        {
            lblErro.ForeColor = sucesso ? AppTheme.Success : AppTheme.Danger;
            lblErro.Text = texto;
        }
    }
}
