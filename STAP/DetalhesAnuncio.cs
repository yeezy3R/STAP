using STAP.Controles;
using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    public partial class DetalhesAnuncio : Form
    {
        private readonly MongoDBService _mongo = new MongoDBService();
        private readonly string _adId;
        private readonly List<Image> _imagens = new();
        private Ad? _ad;

        /// <summary>True se o anúncio foi editado ou eliminado (para atualizar listas).</summary>
        public bool Alterado { get; private set; }

        // Construtor sem parâmetros só para o designer do Visual Studio
        public DetalhesAnuncio() : this("") { }

        public DetalhesAnuncio(string adId)
        {
            InitializeComponent();
            _adId = adId;
            FormClosed += (_, _) => LimparImagens();
        }

        private StapPhotoSlot[] Miniaturas => new[] { ptbMini1, ptbMini2, ptbMini3, ptbMini4 };

        private async void DetalhesAnuncio_Load(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async Task CarregarAsync()
        {
            lblTituloAnuncio.Text = "A carregar…";
            lblPreco.Text = "";
            btnEditar.Visible = btnEliminar.Visible = false;
            btnMensagem.Visible = btnFavorito.Visible = btnProporTroca.Visible = btnAvaliar.Visible = false;
            strVendedor.Value = 0;
            lblAvaliacao.Text = "";
            try
            {
                _ad = await _mongo.GetAdAsync(_adId);
            }
            catch (Exception)
            {
                Navegacao.Erro(this, Navegacao.ErroLigacao);
                Close();
                return;
            }

            if (IsDisposed)
            {
                return;
            }

            if (_ad == null)
            {
                Navegacao.Erro(this, "Este anúncio já não existe.");
                Alterado = true;
                Close();
                return;
            }

            Mostrar(_ad);
        }

        private void Mostrar(Ad ad)
        {
            Text = "STAP - " + ad.Titulo;
            lblPreco.Text = ad.EVenda ? ad.Selo
                : ad.ETroca ? (ad.Preco.HasValue ? "Troca · ~" + ad.PrecoTexto : "Para troca")
                : ad.Selo;
            lblTituloAnuncio.Text = ad.Titulo;

            List<string> meta = new() { Categorias.Normalizar(ad.Categoria) };
            if (!string.IsNullOrWhiteSpace(ad.Localidade)) meta.Add(ad.Localidade);
            meta.Add(AppTheme.TempoRelativo(ad.DataPublicacao));
            lblMeta.Text = string.Join(" · ", meta.Where(m => m.Length > 0));

            txtDescricao.Text = ad.Descricao;
            lblNomeAnunciante.Text = string.IsNullOrWhiteSpace(ad.NomeAnunciante) ? "Anunciante" : ad.NomeAnunciante;
            MostrarContacto(lblEmailValor, btnCopiarEmail, ad.Email);
            MostrarContacto(lblTelefoneValor, btnCopiarTelefone, ad.Telefone);

            bool dono = Sessao.Autenticado && !string.IsNullOrEmpty(ad.UserId) && ad.UserId == Sessao.UserId;
            btnEditar.Visible = btnEliminar.Visible = dono;
            bool temDono = !string.IsNullOrEmpty(ad.UserId);
            btnMensagem.Visible = !dono && temDono;
            btnFavorito.Visible = !dono;
            btnProporTroca.Visible = !dono && temDono && ad.ETroca;
            if (!btnMensagem.Visible)
            {
                btnFavorito.Left = btnMensagem.Left;
                btnFavorito.Width = btnProporTroca.Right - btnMensagem.Left;
            }
            AtualizarFavorito();
            _ = CarregarAvaliacaoAsync(ad);

            LimparImagens();
            foreach (string valor in ad.Imagens)
            {
                Image? img = ImageHelper.Carregar(valor);
                if (img != null)
                {
                    _imagens.Add(img);
                }
            }

            ptbPrincipal.Image = _imagens.FirstOrDefault();
            StapPhotoSlot[] minis = Miniaturas;
            for (int i = 0; i < minis.Length; i++)
            {
                minis[i].Image = i < _imagens.Count ? _imagens[i] : null;
                minis[i].Visible = _imagens.Count > 1 && i < _imagens.Count;
            }
        }

        // ---------- Avaliação do vendedor ----------

        private async Task CarregarAvaliacaoAsync(Ad ad)
        {
            if (string.IsNullOrEmpty(ad.UserId))
            {
                strVendedor.Visible = false;
                lblAvaliacao.Text = "";
                return;
            }

            try
            {
                ResumoAvaliacoes resumo = await new AvaliacoesService().ResumoAsync(ad.UserId);
                bool pode = Sessao.Autenticado && await AvaliacoesService.PodeAvaliarAsync(Sessao.UserId, ad.UserId);
                if (IsDisposed)
                {
                    return;
                }

                strVendedor.Value = resumo.Media;
                lblAvaliacao.Text = resumo.Texto;
                btnAvaliar.Visible = pode;
            }
            catch
            {
                // Não é essencial
            }
        }

        private async void btnAvaliar_Click(object sender, EventArgs e)
        {
            if (_ad == null)
            {
                return;
            }

            using Avaliar avaliar = new(_ad.UserId, lblNomeAnunciante.Text);
            if (Navegacao.Mostrar(avaliar, this) == DialogResult.OK)
            {
                await CarregarAvaliacaoAsync(_ad);
            }
        }

        // ---------- Favoritos, mensagens e trocas ----------

        private void AtualizarFavorito()
        {
            bool fav = _ad != null && Sessao.Utilizador?.Favoritos.Contains(_ad.Id) == true;
            btnFavorito.Text = fav ? "Guardado" : "Guardar";
            btnFavorito.Icon = fav ? StapIcon.HeartFilled : StapIcon.Heart;
            btnFavorito.Kind = fav ? StapButtonKind.Dark : StapButtonKind.Secondary;
        }

        private async void btnFavorito_Click(object sender, EventArgs e)
        {
            if (_ad == null)
            {
                return;
            }

            btnFavorito.Enabled = false;
            await Navegacao.AlternarFavoritoAsync(this, _ad.Id);
            if (!IsDisposed)
            {
                btnFavorito.Enabled = true;
                AtualizarFavorito();
                if (_ad.UserId == Sessao.UserId)
                {
                    await CarregarAsync(); // entrou com a conta do dono
                }
            }
        }

        private async void btnMensagem_Click(object sender, EventArgs e)
        {
            if (_ad == null || !Navegacao.GarantirSessao(this))
            {
                return;
            }

            if (_ad.UserId == Sessao.UserId)
            {
                await CarregarAsync();
                return;
            }

            btnMensagem.Enabled = false;
            try
            {
                Conversa conversa = await new MensagensService().ObterOuCriarAsync(_ad, Sessao.Utilizador!);
                Navegacao.AbrirMensagens(this, conversa.Id);
                await CarregarAvaliacaoAsync(_ad);
            }
            catch
            {
                Navegacao.Erro(this, Navegacao.ErroLigacao);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnMensagem.Enabled = true;
                }
            }
        }

        private void btnProporTroca_Click(object sender, EventArgs e)
        {
            if (_ad == null || !Navegacao.GarantirSessao(this))
            {
                return;
            }

            if (_ad.UserId == Sessao.UserId)
            {
                Navegacao.Erro(this, "Este anúncio é teu.");
                return;
            }

            using PropostaTroca proposta = new(_ad);
            if (Navegacao.Mostrar(proposta, this) == DialogResult.OK)
            {
                MessageBox.Show(this, "Proposta enviada! Vais ver a resposta em Perfil › Propostas e nas mensagens.", "STAP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void MostrarContacto(Label label, Control copiar, string? valor)
        {
            bool tem = !string.IsNullOrWhiteSpace(valor);
            label.Text = tem ? valor : "—";
            copiar.Visible = tem;
        }

        private void LimparImagens()
        {
            ptbPrincipal.Image = null;
            foreach (StapPhotoSlot m in Miniaturas)
            {
                m.Image = null;
            }
            foreach (Image img in _imagens)
            {
                img.Dispose();
            }
            _imagens.Clear();
        }

        private void miniatura_Click(object? sender, EventArgs e)
        {
            if (sender is PictureBox { Image: not null } mini)
            {
                ptbPrincipal.Image = mini.Image;
            }
        }

        private void btnCopiarEmail_Click(object sender, EventArgs e) => Copiar(lblEmailValor.Text, btnCopiarEmail);

        private void btnCopiarTelefone_Click(object sender, EventArgs e) => Copiar(lblTelefoneValor.Text, btnCopiarTelefone);

        private static void Copiar(string texto, StapButton botao)
        {
            try
            {
                Clipboard.SetText(texto);
            }
            catch
            {
                return;
            }

            botao.Text = "Copiado";
            botao.Icon = StapIcon.Check;
            System.Windows.Forms.Timer timer = new() { Interval = 1500 };
            timer.Tick += (_, _) =>
            {
                timer.Dispose();
                if (!botao.IsDisposed)
                {
                    botao.Text = "Copiar";
                    botao.Icon = StapIcon.Copy;
                }
            };
            timer.Start();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (_ad == null)
            {
                return;
            }

            using CriaProduto editar = new CriaProduto(_ad);
            if (Navegacao.Mostrar(editar, this) == DialogResult.OK)
            {
                Alterado = true;
                await CarregarAsync();
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_ad == null)
            {
                return;
            }

            DialogResult r = MessageBox.Show(this, $"Eliminar o anúncio “{_ad.Titulo}”?\nEsta ação não pode ser desfeita.", "STAP", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (r != DialogResult.Yes)
            {
                return;
            }

            btnEliminar.Enabled = false;
            try
            {
                await _mongo.DeleteAdAsync(_ad.Id, Sessao.UserId);
                Alterado = true;
                Close();
            }
            catch (Exception)
            {
                Navegacao.Erro(this, Navegacao.ErroLigacao);
                btnEliminar.Enabled = true;
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
