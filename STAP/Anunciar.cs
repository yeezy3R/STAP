using System;
using System.Collections;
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
    public partial class Anunciar : Form
    {
        public Anunciar()
        {
            InitializeComponent();
            AppTheme.ApplyAnunciar(
                this,
                ptbLogo,
                ptbImagem,
                lblTexto,
                btnTexto2,
                txtBarraPesquisa,
                btnPesquisar);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblAnunciarDesignerLogo_Click(object sender, EventArgs e)
        {

        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string texto = txtBarraPesquisa.Text.Trim();

            if (texto.Length < 16)
            {
                MessageBox.Show("Introduz pelo menos 16 caracteres.");
                return;
            }

            CriaProduto cria = new CriaProduto();
            cria.Show();
            this.Hide();
        }

        private void btnAnunciarHeaderAccount_Click(object sender, EventArgs e)
        {
            
        }

        private void btnAnunciarHeaderSell_Click(object sender, EventArgs e)
        {
            Anunciar anunciar = new Anunciar();
            this.Hide();
            anunciar.ShowDialog();
            this.Close();
        }
    }
}
