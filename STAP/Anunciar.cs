namespace STAP
{
    public partial class Anunciar : Form
    {
        private const int MinimoCaracteres = 16;

        public bool Publicado { get; private set; }

        /// <summary>Preenchido quando o utilizador pesquisa a partir do cabeçalho.</summary>
        public string? PesquisaPedida { get; private set; }

        public Anunciar()
        {
            InitializeComponent();
        }

        private void Anunciar_Load(object sender, EventArgs e)
        {
            Navegacao.LigarAvatar(this, btnAnunciarHeaderAccount);
            AtualizarContador();
            ActiveControl = txtBarraPesquisa;
        }

        private void txtBarraPesquisa_TextChanged(object sender, EventArgs e)
        {
            AtualizarContador();
        }

        private void AtualizarContador()
        {
            int tamanho = txtBarraPesquisa.Text.Trim().Length;
            lblContador.Text = $"{txtBarraPesquisa.TextLength}/150";
            bool ok = tamanho >= MinimoCaracteres;
            label1.ForeColor = ok ? AppTheme.Success : AppTheme.Muted;
            label1.Text = ok ? "✓ Ótimo, já podes continuar" : $"Introduz pelo menos {MinimoCaracteres} caracteres ({Math.Max(0, MinimoCaracteres - tamanho)} em falta)";
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string texto = txtBarraPesquisa.Text.Trim();

            if (texto.Length < MinimoCaracteres)
            {
                frmTitulo.Invalid = true;
                label1.ForeColor = AppTheme.Danger;
                txtBarraPesquisa.Focus();
                return;
            }

            using CriaProduto cria = new CriaProduto(texto);
            if (Navegacao.Mostrar(cria, this) == DialogResult.OK)
            {
                Publicado = true;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnAnunciarHeaderAccount_Click(object sender, EventArgs e)
        {
            Navegacao.AbrirConta(this);
        }

        private void btnAnunciarHeaderSearch_Click(object sender, EventArgs e)
        {
            PesquisaPedida = txtAnunciarHeaderSearch.Text.Trim();
            Close();
        }

        private void btnAnunciarHeaderSell_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
