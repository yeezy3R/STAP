using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    public partial class Avaliar : Form
    {
        private static readonly string[] Descricoes = { "Toca nas estrelas para escolher", "Muito má", "Má", "Razoável", "Boa", "Excelente" };

        private readonly AvaliacoesService _servico = new AvaliacoesService();
        private readonly string _vendedorId;
        private readonly string _vendedorNome;

        // Construtor sem parâmetros para o designer do Visual Studio
        public Avaliar() : this("", "este utilizador") { }

        public Avaliar(string vendedorId, string vendedorNome)
        {
            InitializeComponent();
            _vendedorId = vendedorId;
            _vendedorNome = vendedorNome;
            strEstrelas.Value = 0;
        }

        private async void Avaliar_Load(object sender, EventArgs e)
        {
            lblPergunta.Text = $"Como foi negociar com {_vendedorNome}?";
            if (!Sessao.Autenticado)
            {
                Close();
                return;
            }

            try
            {
                Avaliacao? existente = await _servico.ObterAsync(_vendedorId, Sessao.UserId);
                if (existente != null && !IsDisposed)
                {
                    strEstrelas.Value = existente.Estrelas;
                    txtComentario.Text = existente.Comentario;
                    lblMsg.ForeColor = AppTheme.Muted;
                    lblMsg.Text = "Já avaliaste este utilizador. Podes mudar a avaliação.";
                }
            }
            catch
            {
                // Sem ligação: o erro aparece ao guardar
            }
        }

        private void strEstrelas_ValueChanged(object? sender, EventArgs e)
        {
            lblEstrelasTexto.Text = Descricoes[(int)Math.Round(strEstrelas.Value)];
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            int estrelas = (int)Math.Round(strEstrelas.Value);
            if (estrelas < 1)
            {
                lblMsg.ForeColor = AppTheme.Danger;
                lblMsg.Text = "Escolhe de 1 a 5 estrelas.";
                return;
            }

            btnGuardar.Enabled = false;
            try
            {
                await _servico.GuardarAsync(new Avaliacao
                {
                    VendedorId = _vendedorId,
                    AutorId = Sessao.UserId,
                    AutorNome = Sessao.Utilizador!.NomeVisivel,
                    Estrelas = estrelas,
                    Comentario = txtComentario.Text.Trim()
                });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch
            {
                lblMsg.ForeColor = AppTheme.Danger;
                lblMsg.Text = Navegacao.ErroLigacao;
                btnGuardar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
