namespace STAP
{
	public partial class F : Form
	{
		public F()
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
	}
}
