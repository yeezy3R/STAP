using System.Globalization;
using STAP.Controles;
using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    public partial class MainPage : Form
    {
        private const int TamanhoPagina = 24;

        private readonly MongoDBService _ads = new MongoDBService();
        private readonly System.Windows.Forms.Timer _atraso = new() { Interval = 350 };
        private readonly System.Windows.Forms.Timer _notificacoes = new() { Interval = 20000 };
        private readonly ToolTip _dicas = new();
        private string? _categoria;
        private bool _soFavoritos;
        private int _pedidoAtual;
        private int _carregados;
        private long _total;
        private bool _aIniciar = true;

        public MainPage()
        {
            InitializeComponent();
            pnlContent.Resize += (_, _) => AjustarResultados();
            flpResultados.SizeChanged += (_, _) => PosicionarCarregarMais();
            cmbOrdenar.SelectedIndex = 0;
            cmbTipo.SelectedIndex = 0;
            _atraso.Tick += (_, _) =>
            {
                _atraso.Stop();
                _ = CarregarAnunciosAsync();
            };
            _notificacoes.Tick += async (_, _) => await AtualizarNotificacoesAsync();
            FormClosed += (_, _) =>
            {
                _atraso.Dispose();
                _notificacoes.Dispose();
                _dicas.Dispose();
            };
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            AppTheme.Aplicar(this);
            Navegacao.LigarAvatar(this, btnEntrarRegistro);
            Sessao.Alterada += SessaoAlterada;
            FormClosed += (_, _) => Sessao.Alterada -= SessaoAlterada;
            _dicas.SetToolTip(btnMensagens, "Mensagens (Ctrl+M)");
            _dicas.SetToolTip(btnPesquisar, "Pesquisar (Enter) · Ctrl+F para escrever");
            _dicas.SetToolTip(btnAnunciarVender, "Novo anúncio (Ctrl+N)");
            _dicas.SetToolTip(btnFavoritos, "Mostrar só os anúncios que guardaste");
            AtualizarBotaoTema();
            SessaoAlterada();
            AjustarResultados();
            _aIniciar = false;
            _notificacoes.Start();
            _ = CarregarAnunciosAsync();
        }

        private void SessaoAlterada()
        {
            if (IsDisposed)
            {
                return;
            }

            pnlHero.Text = Sessao.Autenticado
                ? $"Olá, {Sessao.Utilizador!.NomeVisivel.Split(' ')[0]}! O que vais trocar hoje?"
                : "Dá uma nova vida ao que já não usas";
            btnMensagens.Visible = Sessao.Autenticado;
            if (!Sessao.Autenticado)
            {
                btnMensagens.BadgeCount = 0;
                if (_soFavoritos)
                {
                    _soFavoritos = false;
                    AtualizarBotaoFavoritos();
                }
            }
            _ = AtualizarNotificacoesAsync();
        }

        private async Task AtualizarNotificacoesAsync()
        {
            if (!Sessao.Autenticado || IsDisposed)
            {
                return;
            }

            try
            {
                int n = await new MensagensService().ContarNaoLidasAsync(Sessao.UserId);
                if (!IsDisposed)
                {
                    btnMensagens.BadgeCount = n;
                }
            }
            catch
            {
                // Sem ligação: tenta outra vez mais tarde
            }
        }

        private void AjustarResultados()
        {
            int largura = Math.Max(300, pnlContent.ClientSize.Width - flpResultados.Left * 2);
            flpResultados.MinimumSize = new Size(largura, 20);
            flpResultados.MaximumSize = new Size(largura, 0);
            PosicionarCarregarMais();
        }

        private void PosicionarCarregarMais()
        {
            btnCarregarMais.Location = new Point(
                flpResultados.Left + (flpResultados.Width - btnCarregarMais.Width) / 2,
                flpResultados.Bottom + 12);
        }

        // ---------- Atalhos de teclado ----------

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.F:
                    txtPesquisa.Focus();
                    txtPesquisa.SelectAll();
                    return true;
                case Keys.Control | Keys.N:
                    btnAnunciarVender.PerformClick();
                    return true;
                case Keys.Control | Keys.M:
                    btnMensagens_Click(this, EventArgs.Empty);
                    return true;
                case Keys.F5:
                    _ = CarregarAnunciosAsync();
                    return true;
                case Keys.Escape when txtPesquisa.Focused && txtPesquisa.TextLength > 0:
                    txtPesquisa.Clear();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---------- Filtros (a página atualiza sozinha) ----------

        private void filtro_Changed(object? sender, EventArgs e)
        {
            if (_aIniciar)
            {
                return;
            }

            // Espera um pouco enquanto a pessoa escreve, para não pesquisar a cada letra
            _atraso.Stop();
            _atraso.Start();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            _atraso.Stop();
            _ = CarregarAnunciosAsync();
        }

        private void categoria_Click(object? sender, EventArgs e)
        {
            if (sender is not StapCategoryCard card)
            {
                return;
            }

            _categoria = card.Selected ? null : card.Text;
            foreach (StapCategoryCard c in new[] { ctgTecnologia, ctgMateriais, ctgRoupa, ctgObjetos })
            {
                c.Selected = c.Text == _categoria;
            }

            _ = CarregarAnunciosAsync();
        }

        private void btnFavoritos_Click(object sender, EventArgs e)
        {
            if (!_soFavoritos && !Navegacao.GarantirSessao(this))
            {
                return;
            }

            _soFavoritos = !_soFavoritos;
            AtualizarBotaoFavoritos();
            _ = CarregarAnunciosAsync();
        }

        private void AtualizarBotaoFavoritos()
        {
            btnFavoritos.Kind = _soFavoritos ? StapButtonKind.Dark : StapButtonKind.Secondary;
            btnFavoritos.Icon = _soFavoritos ? StapIcon.HeartFilled : StapIcon.Heart;
        }

        private void btnLimparFiltros_Click(object sender, EventArgs e)
        {
            _aIniciar = true;
            txtPesquisa.Clear();
            txtPrecoMin.Clear();
            txtPrecoMax.Clear();
            txtLocalidadeFiltro.Clear();
            cmbTipo.SelectedIndex = 0;
            cmbOrdenar.SelectedIndex = 0;
            _aIniciar = false;
            _categoria = null;
            _soFavoritos = false;
            AtualizarBotaoFavoritos();
            foreach (StapCategoryCard c in new[] { ctgTecnologia, ctgMateriais, ctgRoupa, ctgObjetos })
            {
                c.Selected = false;
            }

            _atraso.Stop();
            _ = CarregarAnunciosAsync();
        }

        private static decimal? LerPreco(TextBox caixa, StapInputFrame moldura)
        {
            string bruto = caixa.Text.Trim().Replace("€", "").Replace(',', '.');
            if (bruto.Length == 0)
            {
                moldura.Invalid = false;
                return null;
            }

            bool ok = decimal.TryParse(bruto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal v) && v >= 0;
            moldura.Invalid = !ok;
            return ok ? v : null;
        }

        private FiltroAnuncios FiltroAtual()
        {
            decimal? min = LerPreco(txtPrecoMin, frmPrecoMin);
            decimal? max = LerPreco(txtPrecoMax, frmPrecoMax);
            if (min.HasValue && max.HasValue && min > max)
            {
                (min, max) = (max, min);
            }

            return new FiltroAnuncios
            {
                Texto = txtPesquisa.Text.Trim(),
                Categoria = _categoria,
                Tipo = cmbTipo.SelectedIndex switch { 1 => Ad.TipoVenda, 2 => Ad.TipoTroca, _ => null },
                PrecoMin = min,
                PrecoMax = max,
                Localidade = txtLocalidadeFiltro.Text.Trim(),
                SoIds = _soFavoritos ? (Sessao.Utilizador?.Favoritos ?? new List<string>()) : null,
                Ordem = cmbOrdenar.SelectedIndex switch
                {
                    1 => OrdemAnuncios.MaisAntigos,
                    2 => OrdemAnuncios.PrecoAsc,
                    3 => OrdemAnuncios.PrecoDesc,
                    _ => OrdemAnuncios.MaisRecentes
                }
            };
        }

        private string TituloResultados(FiltroAnuncios f)
        {
            if (_soFavoritos) return "Os teus favoritos";
            if (!string.IsNullOrWhiteSpace(f.Texto)) return $"Resultados para “{f.Texto}”";
            if (_categoria != null) return _categoria;
            return f.TemFiltros ? "Anúncios filtrados" : f.Ordem == OrdemAnuncios.MaisRecentes ? "Anúncios recentes" : "Anúncios";
        }

        /// <summary>Recarrega desde o início (mais = false) ou acrescenta a página seguinte.</summary>
        private async Task CarregarAnunciosAsync(bool mais = false)
        {
            int pedido = ++_pedidoAtual;
            FiltroAnuncios filtro = FiltroAtual();
            bool temFiltros = filtro.TemFiltros || filtro.Ordem != OrdemAnuncios.MaisRecentes;

            btnLimparFiltros.Visible = temFiltros;
            lblResultados.Text = TituloResultados(filtro);
            if (!mais)
            {
                _carregados = 0;
                Navegacao.LimparCartoes(flpResultados);
                btnCarregarMais.Visible = false;
                lblContagem.Text = "";
                MostrarEstado("A carregar anúncios…");
            }
            else
            {
                btnCarregarMais.Enabled = false;
                btnCarregarMais.Text = "A carregar…";
            }

            try
            {
                var (anuncios, total) = await _ads.PesquisarAsync(filtro, _carregados, TamanhoPagina);
                if (pedido != _pedidoAtual || IsDisposed)
                {
                    return; // chegou um pedido mais recente entretanto
                }

                _total = total;
                if (!mais && anuncios.Count == 0)
                {
                    MostrarEstado(_soFavoritos
                        ? "Ainda não guardaste nenhum anúncio.\nCarrega no coração de um anúncio para o guardar."
                        : temFiltros
                            ? "Não encontrámos anúncios com estes filtros.\nExperimenta outra pesquisa ou limpa os filtros."
                            : "Ainda não há anúncios publicados.\nSê o primeiro: carrega em “Anunciar e Vender”.");
                    return;
                }

                lblEstado.Visible = false;
                flpResultados.SuspendLayout();
                HashSet<string> favoritos = new(Sessao.Utilizador?.Favoritos ?? new List<string>());
                foreach (Ad ad in anuncios)
                {
                    flpResultados.Controls.Add(CriarCartao(ad, favoritos.Contains(ad.Id)));
                }
                flpResultados.ResumeLayout(true);
                _carregados += anuncios.Count;

                lblContagem.Text = _total == 1 ? "1 anúncio" : $"A mostrar {_carregados} de {_total} anúncios";
                btnCarregarMais.Visible = _carregados < _total;
                PosicionarCarregarMais();
            }
            catch (Exception)
            {
                if (pedido == _pedidoAtual && !IsDisposed)
                {
                    if (mais)
                    {
                        Navegacao.Erro(this, Navegacao.ErroLigacao);
                    }
                    else
                    {
                        MostrarEstado("Não foi possível carregar os anúncios.\nVerifica a ligação à internet e carrega em F5 para tentar outra vez.");
                    }
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnCarregarMais.Enabled = true;
                    btnCarregarMais.Text = "Carregar mais anúncios";
                }
            }
        }

        private StapAdCard CriarCartao(Ad ad, bool favorito)
        {
            StapAdCard card = new(ad) { MostrarFavorito = true, Favorito = favorito };
            card.Click += (_, _) => AbrirAnuncio(ad.Id);
            card.FavoritoClick += async (_, _) =>
            {
                bool? novo = await Navegacao.AlternarFavoritoAsync(this, ad.Id);
                if (novo.HasValue && !card.IsDisposed)
                {
                    card.Favorito = novo.Value;
                    if (_soFavoritos && !novo.Value)
                    {
                        _ = CarregarAnunciosAsync();
                    }
                }
            };
            return card;
        }

        private void AtualizarFavoritosNosCartoes()
        {
            HashSet<string> favoritos = new(Sessao.Utilizador?.Favoritos ?? new List<string>());
            foreach (StapAdCard card in flpResultados.Controls.OfType<StapAdCard>())
            {
                card.Favorito = favoritos.Contains(card.Ad.Id);
            }
        }

        private void btnCarregarMais_Click(object sender, EventArgs e)
        {
            _ = CarregarAnunciosAsync(mais: true);
        }

        private void MostrarEstado(string texto)
        {
            lblEstado.Text = texto;
            lblEstado.Visible = true;
            lblEstado.BringToFront();
        }

        private void AbrirAnuncio(string id)
        {
            if (Navegacao.AbrirAnuncio(this, id))
            {
                _ = CarregarAnunciosAsync(); // editado ou eliminado
            }
            else
            {
                AtualizarFavoritosNosCartoes();
            }
            _ = AtualizarNotificacoesAsync();
        }

        private void btnEntrarRegistro_Click(object sender, EventArgs e)
        {
            Navegacao.AbrirConta(this);
            AtualizarFavoritosNosCartoes();
            _ = AtualizarNotificacoesAsync();
        }

        private void btnMensagens_Click(object sender, EventArgs e)
        {
            if (!Navegacao.GarantirSessao(this))
            {
                return;
            }

            Navegacao.AbrirMensagens(this);
            _ = AtualizarNotificacoesAsync();
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            AppTheme.DefinirTema(!AppTheme.Escuro);
            AtualizarBotaoTema();
        }

        private void AtualizarBotaoTema()
        {
            btnTema.Icon = AppTheme.Escuro ? StapIcon.Sun : StapIcon.Moon;
            _dicas.SetToolTip(btnTema, AppTheme.Escuro ? "Mudar para o modo claro" : "Mudar para o modo escuro");
        }

        private void btnAnunciarVender_Click(object sender, EventArgs e)
        {
            var (publicado, pesquisa) = Navegacao.AbrirAnunciar(this);
            if (pesquisa != null)
            {
                _aIniciar = true;
                txtPesquisa.Text = pesquisa;
                _aIniciar = false;
            }

            if (publicado || pesquisa != null)
            {
                _ = CarregarAnunciosAsync();
            }
        }
    }
}
