using System.Text.RegularExpressions;
using STAP.Controles;
using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    public partial class Perfil : Form
    {
        private readonly UserService _users = new UserService();
        private readonly MongoDBService _ads = new MongoDBService();

        public Perfil()
        {
            InitializeComponent();
        }

        private async void Perfil_Load(object sender, EventArgs e)
        {
            if (!Sessao.Autenticado)
            {
                Close();
                return;
            }

            MostrarTab(0);
            MostrarResumo(Sessao.Utilizador!);
            PreencherDados(Sessao.Utilizador!);

            try
            {
                // Garante dados atualizados (podem ter sido mudados noutro computador)
                User? atual = await _users.GetByIdAsync(Sessao.UserId);
                if (atual != null && !IsDisposed)
                {
                    Sessao.Atualizar(atual);
                    MostrarResumo(atual);
                    PreencherDados(atual);
                }
            }
            catch
            {
                // Sem ligação: fica com os dados da sessão
            }

            await CarregarMeusAnunciosAsync();
            _ = CarregarResumoSocialAsync();
        }

        /// <summary>Avaliação média, mensagens por ler e propostas pendentes.</summary>
        private async Task CarregarResumoSocialAsync()
        {
            try
            {
                Task<ResumoAvaliacoes> avaliacoes = new AvaliacoesService().ResumoAsync(Sessao.UserId);
                Task<int> naoLidas = new MensagensService().ContarNaoLidasAsync(Sessao.UserId);
                Task<long> pendentes = new PropostasService().ContarPendentesRecebidasAsync(Sessao.UserId);
                await Task.WhenAll(avaliacoes, naoLidas, pendentes);
                if (IsDisposed)
                {
                    return;
                }

                strPerfil.Value = avaliacoes.Result.Media;
                lblAvaliacaoPerfil.Text = avaliacoes.Result.Texto;
                btnMensagens.BadgeCount = naoLidas.Result;
                btnTabPropostas.BadgeCount = (int)pendentes.Result;
            }
            catch
            {
                // Não é essencial
            }
        }

        private void MostrarResumo(User u)
        {
            btnAvatar.AvatarText = u.Iniciais;
            lblNomePerfil.Text = u.NomeVisivel;
            lblUtilizador.Text = "@" + u.Nome;
            lblMembroDesde.Text = "Membro desde " + u.MembroDesde.ToString("MMMM 'de' yyyy", new System.Globalization.CultureInfo("pt-PT"));
            lblBio.Text = string.IsNullOrWhiteSpace(u.Bio) ? "Ainda não escreveste nada sobre ti. Podes fazê-lo em “Dados pessoais”." : u.Bio;
            lblBio.ForeColor = string.IsNullOrWhiteSpace(u.Bio) ? AppTheme.Subtle : AppTheme.TextSecondary;
        }

        private void PreencherDados(User u)
        {
            txtNomeCompleto.Text = u.NomeCompleto ?? "";
            txtEmailPerfil.Text = u.Email ?? "";
            txtTelefonePerfil.Text = u.Telefone ?? "";
            txtLocalidadePerfil.Text = u.Localidade ?? "";
            txtBioPerfil.Text = u.Bio ?? "";
        }

        private async Task CarregarMeusAnunciosAsync()
        {
            Navegacao.LimparCartoes(flpMeusAnuncios);
            lblSemAnuncios.Text = "A carregar os teus anúncios…";
            lblSemAnuncios.Visible = true;
            lblSemAnuncios.BringToFront();

            try
            {
                List<Ad> meus = await _ads.GetAdsByUserAsync(Sessao.UserId);
                if (IsDisposed)
                {
                    return;
                }

                lblNumAnuncios.Text = meus.Count.ToString();
                lblNumAnunciosTexto.Text = meus.Count == 1 ? "anúncio publicado" : "anúncios publicados";

                if (meus.Count == 0)
                {
                    lblSemAnuncios.Text = "Ainda não publicaste nenhum anúncio.\r\nCarrega em “Novo anúncio” para começar.";
                    return;
                }

                lblSemAnuncios.Visible = false;
                flpMeusAnuncios.SuspendLayout();
                foreach (Ad ad in meus)
                {
                    StapAdCard card = new(ad);
                    card.Click += async (_, _) =>
                    {
                        if (Navegacao.AbrirAnuncio(this, ad.Id))
                        {
                            await CarregarMeusAnunciosAsync();
                        }
                    };
                    flpMeusAnuncios.Controls.Add(card);
                }
                flpMeusAnuncios.ResumeLayout(true);
            }
            catch
            {
                if (!IsDisposed)
                {
                    lblSemAnuncios.Text = "Não foi possível carregar os teus anúncios.\r\nVerifica a ligação à internet.";
                }
            }
        }

        // ---------- Separadores ----------

        private const int TabAnuncios = 0, TabFavoritos = 1, TabPropostas = 2, TabDados = 3, TabSeguranca = 4;

        private void btnTabAnuncios_Click(object sender, EventArgs e) => MostrarTab(TabAnuncios);
        private void btnTabFavoritos_Click(object sender, EventArgs e) => MostrarTab(TabFavoritos);
        private void btnTabPropostas_Click(object sender, EventArgs e) => MostrarTab(TabPropostas);
        private void btnTabDados_Click(object sender, EventArgs e) => MostrarTab(TabDados);
        private void btnTabSeguranca_Click(object sender, EventArgs e) => MostrarTab(TabSeguranca);

        private void MostrarTab(int indice)
        {
            StapButton[] tabs = { btnTabAnuncios, btnTabFavoritos, btnTabPropostas, btnTabDados, btnTabSeguranca };
            Panel[] paineis = { pnlTabAnuncios, pnlTabFavoritos, pnlTabPropostas, pnlTabDados, pnlTabSeguranca };
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].Kind = i == indice ? StapButtonKind.Dark : StapButtonKind.Secondary;
                paineis[i].Visible = i == indice;
            }
            lblMsgDados.Text = "";
            lblMsgSeguranca.Text = "";
            AcceptButton = indice switch { TabDados => btnGuardarPerfil, TabSeguranca => btnMudarPassword, _ => null };

            if (indice == TabFavoritos)
            {
                _ = CarregarFavoritosAsync();
            }
            else if (indice == TabPropostas)
            {
                _ = CarregarPropostasAsync();
            }
        }

        // ---------- Favoritos ----------

        private async Task CarregarFavoritosAsync()
        {
            Navegacao.LimparCartoes(flpFavoritos);
            List<string> ids = Sessao.Utilizador?.Favoritos.ToList() ?? new();
            lblSemFavoritos.Text = ids.Count == 0
                ? "Ainda não guardaste nenhum anúncio.\r\nCarrega no coração de um anúncio para o guardar aqui."
                : "A carregar os teus favoritos…";
            lblSemFavoritos.Visible = true;
            lblSemFavoritos.BringToFront();
            if (ids.Count == 0)
            {
                return;
            }

            try
            {
                List<Ad> ads = await _ads.GetAdsByIdsAsync(ids);
                if (IsDisposed)
                {
                    return;
                }

                if (ads.Count == 0)
                {
                    lblSemFavoritos.Text = "Os anúncios que guardaste já não existem.";
                    return;
                }

                lblSemFavoritos.Visible = false;
                flpFavoritos.SuspendLayout();
                foreach (Ad ad in ads)
                {
                    StapAdCard card = new(ad) { MostrarFavorito = true, Favorito = true };
                    card.Click += async (_, _) =>
                    {
                        Navegacao.AbrirAnuncio(this, ad.Id);
                        await CarregarFavoritosAsync();
                    };
                    card.FavoritoClick += async (_, _) =>
                    {
                        await Navegacao.AlternarFavoritoAsync(this, ad.Id);
                        await CarregarFavoritosAsync();
                    };
                    flpFavoritos.Controls.Add(card);
                }
                flpFavoritos.ResumeLayout(true);
            }
            catch
            {
                if (!IsDisposed)
                {
                    lblSemFavoritos.Text = Navegacao.ErroLigacao;
                }
            }
        }

        // ---------- Propostas de troca ----------

        private async Task CarregarPropostasAsync()
        {
            Navegacao.LimparCartoes(flpPropostas);
            lblSemPropostas.Text = "A carregar propostas…";
            lblSemPropostas.Visible = true;
            lblSemPropostas.BringToFront();

            try
            {
                List<Proposta> propostas = await new PropostasService().ListarAsync(Sessao.UserId);
                if (IsDisposed)
                {
                    return;
                }

                btnTabPropostas.BadgeCount = propostas.Count(p => p.ParaId == Sessao.UserId && p.Estado == Proposta.Pendente);
                if (propostas.Count == 0)
                {
                    lblSemPropostas.Text = "Ainda não há propostas de troca.\r\nAbre um anúncio de troca e carrega em “Propor troca”.";
                    return;
                }

                lblSemPropostas.Visible = false;
                flpPropostas.SuspendLayout();
                foreach (Proposta p in propostas)
                {
                    flpPropostas.Controls.Add(CriarLinhaProposta(p));
                }
                flpPropostas.ResumeLayout(true);
            }
            catch
            {
                if (!IsDisposed)
                {
                    lblSemPropostas.Text = Navegacao.ErroLigacao;
                }
            }
        }

        private Control CriarLinhaProposta(Proposta p)
        {
            bool recebida = p.ParaId == Sessao.UserId;
            bool pendente = p.Estado == Proposta.Pendente;
            int largura = flpPropostas.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6;

            StapCard linha = new() { Size = new Size(largura, 118), Margin = new Padding(0, 0, 0, 10), BackColor = AppTheme.Surface };
            Label titulo = new()
            {
                AutoSize = false,
                Location = new Point(18, 14),
                Size = new Size(largura - 36, 44),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = AppTheme.Ink,
                BackColor = AppTheme.Surface,
                Text = recebida
                    ? $"{p.DeNome} oferece “{p.AdOferecidoTitulo}” pelo teu “{p.AdAlvoTitulo}”"
                    : $"Ofereceste “{p.AdOferecidoTitulo}” por “{p.AdAlvoTitulo}” ({p.ParaNome})"
            };
            Label detalhe = new()
            {
                AutoSize = false,
                Location = new Point(18, 58),
                Size = new Size(largura - 36, 20),
                Font = AppTheme.SmallFont,
                ForeColor = AppTheme.Muted,
                BackColor = AppTheme.Surface,
                AutoEllipsis = true,
                Text = AppTheme.TempoRelativo(p.Data) + (p.Mensagem.Length > 0 ? " · “" + p.Mensagem.Replace("\n", " ") + "”" : "")
            };
            Label estado = new()
            {
                AutoSize = false,
                Location = new Point(18, 82),
                Size = new Size(200, 24),
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                BackColor = AppTheme.Surface,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = p.Estado switch
                {
                    Proposta.Aceite => AppTheme.Success,
                    Proposta.Recusada or Proposta.Cancelada => AppTheme.Danger,
                    _ => AppTheme.GoldDark
                },
                Text = p.Estado switch
                {
                    Proposta.Aceite => "✓ Aceite",
                    Proposta.Recusada => "Recusada",
                    Proposta.Cancelada => "Cancelada",
                    _ => recebida ? "● À espera da tua resposta" : "● À espera de resposta"
                }
            };
            linha.Controls.AddRange(new Control[] { titulo, detalhe, estado });

            int x = largura - 18;
            StapButton Botao(string texto, StapButtonKind kind, int w, Func<Task> acao)
            {
                x -= w;
                StapButton b = new() { Text = texto, Kind = kind, Size = new Size(w, 34), Location = new Point(x, 76), Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold) };
                x -= 8;
                b.Click += async (_, _) =>
                {
                    b.Enabled = false;
                    await acao();
                    if (!b.IsDisposed)
                    {
                        b.Enabled = true;
                    }
                };
                linha.Controls.Add(b);
                return b;
            }

            if (pendente && recebida)
            {
                Botao("Aceitar", StapButtonKind.Primary, 96, () => ResponderAsync(p, Proposta.Aceite));
                Botao("Recusar", StapButtonKind.Secondary, 96, () => ResponderAsync(p, Proposta.Recusada));
            }
            else if (pendente)
            {
                Botao("Cancelar", StapButtonKind.Ghost, 96, () => ResponderAsync(p, Proposta.Cancelada));
            }

            StapButton conversa = Botao("Conversa", StapButtonKind.Link, 104, () =>
            {
                Navegacao.AbrirMensagens(this, Conversa.CriarId(p.AdAlvoId, p.DeId));
                _ = CarregarResumoSocialAsync();
                return Task.CompletedTask;
            });
            conversa.Icon = StapIcon.Chat;
            return linha;
        }

        private async Task ResponderAsync(Proposta p, string estado)
        {
            if (estado != Proposta.Aceite)
            {
                string pergunta = estado == Proposta.Cancelada ? "Cancelar esta proposta?" : "Recusar esta proposta?";
                if (MessageBox.Show(this, pergunta, "STAP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                if (!await new PropostasService().DefinirEstadoAsync(p.Id, Sessao.UserId, estado))
                {
                    Navegacao.Erro(this, "Esta proposta já foi respondida.");
                }
                else
                {
                    MensagensService mensagens = new();
                    Conversa? conversa = await mensagens.ObterAsync(Conversa.CriarId(p.AdAlvoId, p.DeId));
                    if (conversa != null)
                    {
                        string texto = estado switch
                        {
                            Proposta.Aceite => $"✅ Proposta aceite! “{p.AdOferecidoTitulo}” ↔ “{p.AdAlvoTitulo}”. Combinem aqui onde e quando fazer a troca.",
                            Proposta.Recusada => $"Proposta recusada: “{p.AdOferecidoTitulo}” ↔ “{p.AdAlvoTitulo}”.",
                            _ => $"Proposta cancelada: “{p.AdOferecidoTitulo}” ↔ “{p.AdAlvoTitulo}”."
                        };
                        await mensagens.EnviarAsync(conversa, Sessao.UserId, texto, Modelos.Mensagem.TipoSistema);
                    }

                    if (estado == Proposta.Aceite)
                    {
                        MessageBox.Show(this, "Proposta aceite! Já podes combinar a troca nas mensagens e, depois, avaliar a outra pessoa.", "STAP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch
            {
                Navegacao.Erro(this, Navegacao.ErroLigacao);
            }

            if (!IsDisposed)
            {
                await CarregarPropostasAsync();
            }
        }

        private void btnMensagens_Click(object sender, EventArgs e)
        {
            Navegacao.AbrirMensagens(this);
            _ = CarregarResumoSocialAsync();
        }

        // ---------- Dados pessoais ----------

        private async void btnGuardarPerfil_Click(object sender, EventArgs e)
        {
            string email = txtEmailPerfil.Text.Trim();
            if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                frmEmailPerfil.Invalid = true;
                Mensagem(lblMsgDados, "O e-mail não parece válido.", false);
                return;
            }

            User u = Sessao.Utilizador!;
            User novo = new()
            {
                Id = u.Id,
                Nome = u.Nome,
                PasswordHash = u.PasswordHash,
                NomeCompleto = txtNomeCompleto.Text.Trim(),
                Email = email,
                Telefone = txtTelefonePerfil.Text.Trim(),
                Localidade = txtLocalidadePerfil.Text.Trim(),
                Bio = txtBioPerfil.Text.Trim()
            };

            btnGuardarPerfil.Enabled = false;
            try
            {
                await _users.AtualizarPerfilAsync(novo);
                User? atual = await _users.GetByIdAsync(u.Id) ?? novo;
                Sessao.Atualizar(atual);
                MostrarResumo(atual);
                Mensagem(lblMsgDados, "✓ Alterações guardadas.", true);
            }
            catch
            {
                Mensagem(lblMsgDados, Navegacao.ErroLigacao, false);
            }
            finally
            {
                btnGuardarPerfil.Enabled = true;
            }
        }

        // ---------- Segurança ----------

        private async void btnMudarPassword_Click(object sender, EventArgs e)
        {
            if (txtPassAtual.TextLength == 0)
            {
                frmPassAtual.Invalid = true;
                Mensagem(lblMsgSeguranca, "Escreve a palavra-passe atual.", false);
                return;
            }

            if (txtPassNova.TextLength < 6)
            {
                frmPassNova.Invalid = true;
                Mensagem(lblMsgSeguranca, "A nova palavra-passe deve ter pelo menos 6 caracteres.", false);
                return;
            }

            if (txtPassNova.Text != txtPassConfirmar.Text)
            {
                frmPassConfirmar.Invalid = true;
                Mensagem(lblMsgSeguranca, "As palavras-passe não coincidem.", false);
                return;
            }

            btnMudarPassword.Enabled = false;
            try
            {
                bool ok = await _users.MudarPasswordAsync(Sessao.UserId, txtPassAtual.Text, txtPassNova.Text);
                if (ok)
                {
                    txtPassAtual.Clear();
                    txtPassNova.Clear();
                    txtPassConfirmar.Clear();
                    Mensagem(lblMsgSeguranca, "✓ Palavra-passe alterada.", true);
                }
                else
                {
                    frmPassAtual.Invalid = true;
                    Mensagem(lblMsgSeguranca, "A palavra-passe atual está incorreta.", false);
                }
            }
            catch
            {
                Mensagem(lblMsgSeguranca, Navegacao.ErroLigacao, false);
            }
            finally
            {
                btnMudarPassword.Enabled = true;
            }
        }

        private static void Mensagem(Label label, string texto, bool sucesso)
        {
            label.ForeColor = sucesso ? AppTheme.Success : AppTheme.Danger;
            label.Text = texto;
        }

        // ---------- Ações ----------

        private async void btnNovoAnuncio_Click(object sender, EventArgs e)
        {
            var (publicado, _) = Navegacao.AbrirAnunciar(this);
            if (publicado)
            {
                await CarregarMeusAnunciosAsync();
            }
        }

        private void btnTerminarSessao_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Terminar sessão?", "STAP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Sessao.Terminar();
                Close();
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
