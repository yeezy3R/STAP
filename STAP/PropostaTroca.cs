using STAP.Controles;
using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    public partial class PropostaTroca : Form
    {
        private readonly Ad? _alvo;
        private StapAdCard? _escolhido;

        // Construtor sem parâmetros para o designer do Visual Studio
        public PropostaTroca() : this(null) { }

        public PropostaTroca(Ad? alvo)
        {
            InitializeComponent();
            _alvo = alvo;
        }

        private async void PropostaTroca_Load(object sender, EventArgs e)
        {
            if (_alvo == null || !Sessao.Autenticado)
            {
                Close();
                return;
            }

            lblAlvo.Text = $"Queres trocar por “{_alvo.Titulo}”";
            lblSemAnuncios.Text = "A carregar os teus anúncios…";
            lblSemAnuncios.Visible = true;
            lblSemAnuncios.BringToFront();

            try
            {
                List<Ad> meus = await new MongoDBService().GetAdsByUserAsync(Sessao.UserId);
                if (IsDisposed)
                {
                    return;
                }

                if (meus.Count == 0)
                {
                    lblSemAnuncios.Text = "Ainda não tens anúncios para oferecer.\r\nPublica primeiro o que queres trocar.";
                    return;
                }

                lblSemAnuncios.Visible = false;
                flpMeusAnuncios.SuspendLayout();
                foreach (Ad ad in meus)
                {
                    StapAdCard card = new(ad);
                    card.Click += (_, _) => Escolher(card);
                    flpMeusAnuncios.Controls.Add(card);
                }
                flpMeusAnuncios.ResumeLayout(true);
            }
            catch
            {
                if (!IsDisposed)
                {
                    lblSemAnuncios.Text = Navegacao.ErroLigacao;
                }
            }
        }

        private void Escolher(StapAdCard card)
        {
            if (_escolhido != null)
            {
                _escolhido.Selected = false;
            }

            _escolhido = card;
            card.Selected = true;
            lblEscolhido.ForeColor = AppTheme.TextSecondary;
            lblEscolhido.Text = $"Vais oferecer: {card.Ad.Titulo}";
            btnEnviar.Enabled = true;
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (_alvo == null || _escolhido == null)
            {
                return;
            }

            User eu = Sessao.Utilizador!;
            Ad oferecido = _escolhido.Ad;
            btnEnviar.Enabled = false;
            UseWaitCursor = true;
            try
            {
                PropostasService propostas = new();
                if (await propostas.ExistePendenteAsync(eu.Id, _alvo.Id, oferecido.Id))
                {
                    Navegacao.Erro(this, "Já enviaste esta proposta. Espera pela resposta.");
                    return;
                }

                string mensagem = txtMensagem.Text.Trim();
                await propostas.CriarAsync(new Proposta
                {
                    AdAlvoId = _alvo.Id,
                    AdAlvoTitulo = _alvo.Titulo,
                    AdOferecidoId = oferecido.Id,
                    AdOferecidoTitulo = oferecido.Titulo,
                    DeId = eu.Id,
                    DeNome = eu.NomeVisivel,
                    ParaId = _alvo.UserId,
                    ParaNome = _alvo.NomeAnunciante,
                    Mensagem = mensagem
                });

                // Também aparece na conversa, para poderem combinar os detalhes
                MensagensService mensagens = new();
                Conversa conversa = await mensagens.ObterOuCriarAsync(_alvo, eu);
                string texto = $"🔄 Proposta de troca: ofereço “{oferecido.Titulo}” por “{_alvo.Titulo}”."
                    + (mensagem.Length > 0 ? "\n" + mensagem : "");
                await mensagens.EnviarAsync(conversa, eu.Id, texto, Mensagem.TipoProposta);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch
            {
                Navegacao.Erro(this, Navegacao.ErroLigacao);
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnEnviar.Enabled = _escolhido != null;
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
