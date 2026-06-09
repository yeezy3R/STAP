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
	}
}
