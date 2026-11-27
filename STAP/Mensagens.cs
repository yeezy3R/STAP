using STAP.Controles;
using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    public partial class Mensagens : Form
    {
        private readonly MensagensService _servico = new MensagensService();
        private readonly System.Windows.Forms.Timer _atualizar = new() { Interval = 4000 };
        private readonly string? _abrirConversa;
        private Conversa? _atual;
        private DateTime? _ultimaData;
        private bool _aAtualizar;
        private bool _aEnviar;

        // Construtor sem parâmetros para o designer do Visual Studio
        public Mensagens() : this(null) { }

        public Mensagens(string? conversaId)
        {
            InitializeComponent();
            _abrirConversa = conversaId;
            _atualizar.Tick += async (_, _) => await AtualizarAsync();
            flpMensagens.Resize += (_, _) => AjustarBaloes();
            FormClosed += (_, _) => _atualizar.Dispose();
        }

        private async void Mensagens_Load(object sender, EventArgs e)
        {
            if (!Sessao.Autenticado)
            {
                Close();
                return;
            }

            await CarregarConversasAsync();
            if (_abrirConversa != null)
            {
                await AbrirConversaAsync(_abrirConversa);
            }
            _atualizar.Start();
        }

        // ---------- Lista de conversas ----------

        private async Task CarregarConversasAsync()
        {
            List<Conversa> conversas;
            try
            {
                conversas = await _servico.ListarConversasAsync(Sessao.UserId);
            }
            catch
            {
                if (!IsDisposed && flpConversas.Controls.Count == 0)
                {
                    lblSemConversas.Text = Navegacao.ErroLigacao;
                    lblSemConversas.Visible = true;
                }
                return;
            }

            if (IsDisposed)
            {
                return;
            }

            // Esconde conversas vazias criadas por outra pessoa (só aparecem depois da 1.ª mensagem)
            conversas = conversas.Where(c => c.UltimaMensagem.Length > 0 || c.CompradorId == Sessao.UserId || c.Id == _atual?.Id || c.Id == _abrirConversa).ToList();
            string eu = Sessao.UserId;
            lblSemConversas.Visible = conversas.Count == 0;

            flpConversas.SuspendLayout();
            Navegacao.LimparCartoes(flpConversas);
            foreach (Conversa c in conversas)
            {
                StapConversaItem item = new(c.Id, c.OutroNome(eu), c.AdTitulo, c.UltimaMensagem, HoraCurta(c.UltimaData), c.Id == _atual?.Id ? 0 : c.NaoLidasPara(eu))
                {
                    Width = flpConversas.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2,
                    Selected = c.Id == _atual?.Id
                };
                item.Click += async (_, _) => await AbrirConversaAsync(c.Id);
                flpConversas.Controls.Add(item);
            }
            flpConversas.ResumeLayout(true);
        }

        private static string HoraCurta(DateTime utc)
        {
            DateTime local = utc.ToLocalTime();
            int dias = (DateTime.Now.Date - local.Date).Days;
            return dias <= 0 ? local.ToString("HH:mm") : dias == 1 ? "Ontem" : dias < 7 ? local.ToString("ddd", new System.Globalization.CultureInfo("pt-PT")) : local.ToString("dd/MM");
        }

        // ---------- Conversa aberta ----------

        private async Task AbrirConversaAsync(string id)
        {
            Conversa? c;
            try
            {
                c = await _servico.ObterAsync(id);
            }
            catch
            {
                Navegacao.Erro(this, Navegacao.ErroLigacao);
                return;
            }

            if (c == null || IsDisposed)
            {
                return;
            }

            _atual = c;
            _ultimaData = null;
            string eu = Sessao.UserId;
            lblChatNome.Text = c.OutroNome(eu);
            lblChatAnuncio.Text = (eu == c.CompradorId ? "Interessado em: " : "O teu anúncio: ") + c.AdTitulo;
            btnVerAnuncio.Visible = true;
            btnAvaliar.Visible = false;
            txtMensagem.Enabled = btnEnviar.Enabled = true;
            foreach (StapConversaItem item in flpConversas.Controls.OfType<StapConversaItem>())
            {
                item.Selected = item.ConversaId == id;
                if (item.Selected)
                {
                    item.NaoLidas = 0;
                }
            }

            Navegacao.LimparCartoes(flpMensagens);
            lblChatVazio.Text = "A carregar mensagens…";
            lblChatVazio.Visible = true;
            lblChatVazio.BringToFront();
            await CarregarMensagensAsync();
            txtMensagem.Focus();

            try
            {
                await _servico.MarcarLidaAsync(c, eu);
                btnAvaliar.Visible = await AvaliacoesService.PodeAvaliarAsync(eu, c.OutroId(eu));
            }
            catch
            {
                // Tenta outra vez na próxima atualização
            }
        }

        private async Task CarregarMensagensAsync()
        {
            Conversa? c = _atual;
            if (c == null)
            {
                return;
            }

            List<Mensagem> novas;
            try
            {
                novas = await _servico.ListarMensagensAsync(c.Id, _ultimaData);
            }
            catch
            {
                return;
            }

            if (IsDisposed || _atual?.Id != c.Id)
            {
                return;
            }

            if (novas.Count == 0)
            {
                if (flpMensagens.Controls.Count == 0)
                {
                    lblChatVazio.Text = "Ainda não há mensagens.\nDiz olá e pergunta o que quiseres sobre o anúncio.";
                    lblChatVazio.Visible = true;
                    lblChatVazio.BringToFront();
                }
                return;
            }

            lblChatVazio.Visible = false;
            flpMensagens.SuspendLayout();
            foreach (Mensagem m in novas)
            {
                AdicionarBalao(m);
            }
            flpMensagens.ResumeLayout(true);
            _ultimaData = novas[^1].Data;
            RolarParaFim();
        }

        private void AdicionarBalao(Mensagem m)
        {
            bool sistema = m.Tipo != Mensagem.TipoTexto;
            StapBubble b = new(m.Texto, HoraCurta(m.Data) + (m.Data.ToLocalTime().Date == DateTime.Today ? "" : " · " + m.Data.ToLocalTime().ToString("HH:mm")), m.AutorId == Sessao.UserId, sistema);
            b.AjustarLargura(LarguraBalao);
            flpMensagens.Controls.Add(b);
        }

        private int LarguraBalao => flpMensagens.ClientSize.Width - flpMensagens.Padding.Horizontal - 2;

        private void AjustarBaloes()
        {
            foreach (StapBubble b in flpMensagens.Controls.OfType<StapBubble>())
            {
                b.AjustarLargura(LarguraBalao);
            }
        }

        private void RolarParaFim()
        {
            if (flpMensagens.Controls.Count > 0)
            {
                flpMensagens.ScrollControlIntoView(flpMensagens.Controls[^1]);
            }
        }

        private async Task AtualizarAsync()
        {
            if (_aAtualizar || IsDisposed)
            {
                return;
            }

            _aAtualizar = true;
            try
            {
                int antes = flpMensagens.Controls.Count;
                await CarregarMensagensAsync();
                if (_atual != null && flpMensagens.Controls.Count > antes)
                {
                    await _servico.MarcarLidaAsync(_atual, Sessao.UserId);
                }
                await CarregarConversasAsync();
            }
            catch
            {
                // Sem ligação: tenta outra vez
            }
            finally
            {
                _aAtualizar = false;
            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            string texto = txtMensagem.Text.Trim();
            if (_atual == null || texto.Length == 0 || _aEnviar)
            {
                return;
            }

            _aEnviar = true;
            btnEnviar.Enabled = false;
            try
            {
                await _servico.EnviarAsync(_atual, Sessao.UserId, texto);
                txtMensagem.Clear();
                await CarregarMensagensAsync();
                await CarregarConversasAsync();
            }
            catch
            {
                Navegacao.Erro(this, "Não foi possível enviar a mensagem. Verifica a ligação à internet.");
            }
            finally
            {
                _aEnviar = false;
                if (!IsDisposed)
                {
                    btnEnviar.Enabled = true;
                    txtMensagem.Focus();
                }
            }
        }

        private void btnVerAnuncio_Click(object sender, EventArgs e)
        {
            if (_atual != null)
            {
                _atualizar.Stop();
                Navegacao.AbrirAnuncio(this, _atual.AdId);
                _atualizar.Start();
            }
        }

        private void btnAvaliar_Click(object sender, EventArgs e)
        {
            if (_atual == null)
            {
                return;
            }

            string eu = Sessao.UserId;
            using Avaliar avaliar = new(_atual.OutroId(eu), _atual.OutroNome(eu));
            Navegacao.Mostrar(avaliar, this);
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
