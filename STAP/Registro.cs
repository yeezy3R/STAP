using STAP.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STAP
{
    public partial class Registro : Form
    {
        private readonly UserService _userService = new UserService();
        public static string UserIdLogado = "";
        public Registro()
        {
            InitializeComponent();
            AppTheme.ApplyRegister(
                this,
                ptbLogoApp,
                txtUserName,
                txtPassWord,
                lblUserName,
                lblPassWord,
                lblEntrarConta,
                btnCriarConta,
                btnCriarGoogle,
                btnLogin);
            btnLogin.Click += (_, _) => Close();
        }

        private void Registro_Load(object sender, EventArgs e)
        {

        }

        private async void btnCriarConta_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("O nome de utilizador não pode estar vazio.");
                return;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("O nome de utilizador deve ter pelo menos 3 caracteres.");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("A password não pode estar vazia.");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("A password deve ter pelo menos 6 caracteres.");
                return;
            }

            bool ok = await _userService.RegisterAsync(username, password);

            if (ok)
            {
                MessageBox.Show("Conta criada com sucesso!");
                Close();
            }
            else
            {
                MessageBox.Show("Este nome de utilizador já está registado.");
            }


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Hide();
            login.ShowDialog();
            this.Close();
        }
    }
}

