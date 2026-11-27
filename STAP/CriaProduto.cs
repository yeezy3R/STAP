using System.Globalization;
using System.Text.RegularExpressions;
using STAP.Controles;
using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    public partial class CriaProduto : Form
    {
        private const int MaxImagens = 4;
        private const int MinimoDescricao = 40;
        private static readonly string[] Extensoes = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" };

        /// <summary>Imagens em JPEG base64 (já reduzidas), pela ordem em que aparecem.</summary>
        private readonly List<string> imagensSelecionadas = new List<string>();
        private readonly MongoDBService _mongo = new MongoDBService();
        private readonly Ad? _editar;
        private string _tipo = Ad.TipoTroca;
        private bool _guardado;
        private bool _aGuardar;

        public CriaProduto()
        {
            InitializeComponent();
        }

        public CriaProduto(string ideia) : this()
        {
            txtIdeia.Text = ideia;
            // QoL: a ideia passa a ser o título sugerido
            txtTitulo.Text = ideia.Length > txtTitulo.MaxLength ? ideia[..txtTitulo.MaxLength] : ideia;
        }

        /// <summary>Modo edição de um anúncio existente.</summary>
        public CriaProduto(Ad existente) : this()
        {
            _editar = existente;
        }

        private StapPhotoSlot[] Caixas => new[] { ptbImagemProduto, ptbImagemProduto2, ptbImagemProduto3, ptbImagemProduto4 };

        private void CriaProduto_Load(object sender, EventArgs e)
        {
            if (!Sessao.Autenticado && !Navegacao.GarantirSessao(this))
            {
                _guardado = true; // nada para descartar
                Close();
                return;
            }

            AtivarArrastar(this);

            if (_editar != null)
            {
                PreencherParaEdicao(_editar);
            }
            else
            {
                User u = Sessao.Utilizador!;
                if (txtNomeAnunciante.TextLength == 0) txtNomeAnunciante.Text = u.NomeVisivel;
                if (txtEmail.TextLength == 0) txtEmail.Text = u.Email ?? "";
                if (txtNumeroTelefone.TextLength == 0) txtNumeroTelefone.Text = u.Telefone ?? "";
                if (txtLocalidade.TextLength == 0) txtLocalidade.Text = u.Localidade ?? "";
                DefinirTipo(Ad.TipoTroca);
            }

            AtualizarDescricao();
            ActiveControl = txtTitulo;
        }

        private void PreencherParaEdicao(Ad ad)
        {
            Text = "STAP - Editar anúncio";
            label1.Text = "Editar anúncio";
            btnPublicar.Text = "Guardar";
            txtIdeia.Text = ad.Titulo;
            txtTitulo.Text = ad.Titulo;
            cmbCategoria.SelectedItem = Categorias.Normalizar(ad.Categoria);
            txtDescricao.Text = ad.Descricao;
            txtLocalidade.Text = ad.Localidade;
            txtNomeAnunciante.Text = ad.NomeAnunciante;
            txtEmail.Text = ad.Email;
            txtNumeroTelefone.Text = ad.Telefone;
            txtPreco.Text = ad.Preco?.ToString("0.##", CultureInfo.CurrentCulture) ?? "";
            DefinirTipo(ad.EVenda ? Ad.TipoVenda : Ad.TipoTroca);

            foreach (string img in ad.Imagens.Take(MaxImagens))
            {
                using Image? imagem = ImageHelper.Carregar(img);
                if (imagem != null)
                {
                    // Imagens antigas (caminhos locais) são convertidas para base64
                    imagensSelecionadas.Add(img.Length < 400 ? ImageHelper.FicheiroParaBase64(img) : img);
                }
            }
            MostrarImagemNasCaixas();
        }

        // ---------- Tipo de anúncio ----------

        private void btnTrocar_Click(object sender, EventArgs e) => DefinirTipo(Ad.TipoTroca);

        private void btnVender_Click(object sender, EventArgs e) => DefinirTipo(Ad.TipoVenda);

        private void DefinirTipo(string tipo)
        {
            _tipo = tipo;
            bool venda = tipo == Ad.TipoVenda;
            btnTrocar.Kind = venda ? StapButtonKind.Secondary : StapButtonKind.Dark;
            btnVender.Kind = venda ? StapButtonKind.Dark : StapButtonKind.Secondary;
            // O preço é obrigatório na venda e opcional na troca (valor estimado)
            lblPreco.Text = venda ? "Preço (€)" : "Valor estimado (€, opcional)";
            txtPreco.PlaceholderText = venda ? "p. ex. 15" : "Ajuda a encontrar trocas justas";
            frmPreco.Invalid = false;
        }

        // ---------- Descrição ----------

        private void txtDescricao_TextChanged(object sender, EventArgs e) => AtualizarDescricao();

        private void AtualizarDescricao()
        {
            int n = txtDescricao.Text.Trim().Length;
            bool ok = n >= MinimoDescricao;
            lblDescricaoContador.Text = ok ? $"{n} caracteres" : $"{n}/{MinimoDescricao}";
            txtTexto3.ForeColor = ok ? AppTheme.Success : AppTheme.Muted;
            txtTexto3.Text = ok ? "✓ Descrição completa" : $"Introduz pelo menos {MinimoDescricao} caracteres";
        }

        // ---------- Imagens ----------

        private void btnAddImagem_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Imagens (*.jpg; *.jpeg; *.png; *.bmp; *.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Multiselect = true,
                Title = "Escolhe até 4 fotografias"
            };

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                _ = AdicionarImagensAsync(ofd.FileNames);
            }
        }

        private async Task AdicionarImagensAsync(IEnumerable<string> caminhos)
        {
            List<string> lista = caminhos.Where(c => Extensoes.Contains(Path.GetExtension(c).ToLowerInvariant())).ToList();
            if (lista.Count == 0)
            {
                return;
            }

            btnAddImagem.Enabled = false;
            btnAddImagem.Text = "A preparar imagens…";
            List<string> falhadas = new();
            try
            {
                foreach (string caminho in lista)
                {
                    if (imagensSelecionadas.Count >= MaxImagens)
                    {
                        Navegacao.Erro(this, $"Só podes adicionar até {MaxImagens} imagens.");
                        break;
                    }

                    try
                    {
                        string base64 = await Task.Run(() => ImageHelper.FicheiroParaBase64(caminho));
                        imagensSelecionadas.Add(base64);
                        MostrarImagemNasCaixas();
                    }
                    catch
                    {
                        falhadas.Add(Path.GetFileName(caminho));
                    }
                }
            }
            finally
            {
                btnAddImagem.Enabled = true;
                btnAddImagem.Text = "Adicionar imagem";
            }

            if (falhadas.Count > 0)
            {
                Navegacao.Erro(this, "Não foi possível abrir: " + string.Join(", ", falhadas));
            }
        }

        private void MostrarImagemNasCaixas()
        {
            StapPhotoSlot[] caixas = Caixas;
            for (int i = 0; i < caixas.Length; i++)
            {
                Image? antiga = caixas[i].Image;
                caixas[i].Image = i < imagensSelecionadas.Count ? ImageHelper.DeBase64(imagensSelecionadas[i]) : null;
                antiga?.Dispose();
            }

            btnLimparImagens.Enabled = imagensSelecionadas.Count > 0;
            btnAddImagem.Enabled = imagensSelecionadas.Count < MaxImagens;
        }

        private void ptb_Click(object? sender, EventArgs e)
        {
            if (sender is not PictureBox caixa)
            {
                return;
            }

            int index = Array.IndexOf(Caixas, caixa);
            if (caixa.Image == null)
            {
                btnAddImagem.PerformClick();
                return;
            }

            if (index >= 0 && index < imagensSelecionadas.Count)
            {
                imagensSelecionadas.RemoveAt(index);
                MostrarImagemNasCaixas();
            }
        }

        private void btnLimparImagens_Click(object sender, EventArgs e)
        {
            if (imagensSelecionadas.Count == 0)
            {
                return;
            }

            if (MessageBox.Show(this, "Remover todas as imagens?", "STAP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                imagensSelecionadas.Clear();
                MostrarImagemNasCaixas();
            }
        }

        // ---------- Arrastar e largar ----------

        private void AtivarArrastar(Control raiz)
        {
            foreach (Control c in raiz.Controls)
            {
                c.AllowDrop = true;
                c.DragEnter += CriaProduto_DragEnter;
                c.DragDrop += CriaProduto_DragDrop;
                AtivarArrastar(c);
            }
        }

        private void CriaProduto_DragEnter(object? sender, DragEventArgs e)
        {
            bool temImagens = e.Data?.GetData(DataFormats.FileDrop) is string[] ficheiros
                && ficheiros.Any(f => Extensoes.Contains(Path.GetExtension(f).ToLowerInvariant()));
            e.Effect = temImagens ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void CriaProduto_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] ficheiros)
            {
                _ = AdicionarImagensAsync(ficheiros);
            }
        }

        // ---------- Publicar ----------

        private async void btnPublicar_Click(object sender, EventArgs e)
        {
            await GuardarAnuncio(_tipo);
        }

        private async Task GuardarAnuncio(string tipo)
        {
            if (_aGuardar)
            {
                return;
            }

            List<string> erros = new();
            StapInputFrame? primeiro = null;
            void Falha(string msg, StapInputFrame? campo)
            {
                erros.Add("• " + msg);
                if (campo != null)
                {
                    campo.Invalid = true;
                    primeiro ??= campo;
                }
            }

            string titulo = txtTitulo.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefone = txtNumeroTelefone.Text.Trim();

            if (titulo.Length < 3) Falha("O título é demasiado curto (mínimo 3 caracteres).", frmTitulo);
            if (cmbCategoria.SelectedIndex < 0) Falha("Escolhe uma categoria.", frmCategoria);
            if (txtDescricao.Text.Trim().Length < MinimoDescricao) Falha($"A descrição deve ter pelo menos {MinimoDescricao} caracteres.", frmDescricao);
            if (imagensSelecionadas.Count == 0) Falha("Adiciona pelo menos 1 imagem.", null);
            if (email.Length == 0 && telefone.Length == 0) Falha("Indica pelo menos um contacto (e-mail ou telefone).", frmEmail);
            if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) Falha("O e-mail não parece válido.", frmEmail);
            if (telefone.Length > 0 && Regex.Replace(telefone, @"[\s\-\+\(\)]", "").Length < 9) Falha("O número de telefone deve ter pelo menos 9 dígitos.", frmTelefone);

            decimal? preco = null;
            string bruto = txtPreco.Text.Trim().Replace("€", "").Replace(" ", "").Replace(',', '.');
            if (bruto.Length == 0)
            {
                if (tipo == Ad.TipoVenda)
                {
                    Falha("Indica o preço de venda (p. ex. 15 ou 7,50).", frmPreco);
                }
            }
            else if (!decimal.TryParse(bruto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor) || valor < 0 || valor > 1_000_000)
            {
                Falha("Indica um preço válido (p. ex. 15 ou 7,50).", frmPreco);
            }
            else
            {
                preco = Math.Round(valor, 2);
            }

            if (erros.Count > 0)
            {
                Navegacao.Erro(this, "Falta corrigir:\n\n" + string.Join("\n", erros));
                primeiro?.Controls[0].Focus();
                return;
            }

            Ad anuncio = new Ad
            {
                Id = _editar?.Id ?? "",
                Titulo = titulo,
                Categoria = cmbCategoria.Text,
                Descricao = txtDescricao.Text.Trim(),
                Localidade = txtLocalidade.Text.Trim(),
                Imagens = imagensSelecionadas.ToList(),
                TipoAnuncio = tipo,
                Preco = preco,
                UserId = Sessao.UserId,
                NomeAnunciante = txtNomeAnunciante.Text.Trim(),
                Email = email,
                Telefone = telefone,
                CriadoEm = _editar?.CriadoEm ?? (_editar != null ? _editar.DataPublicacao : null)
            };

            _aGuardar = true;
            btnPublicar.Enabled = false;
            btnPublicar.Text = _editar != null ? "A guardar…" : "A publicar…";
            UseWaitCursor = true;
            try
            {
                anuncio.Miniatura = await Task.Run(() => ImageHelper.CriarMiniatura(anuncio.Imagens[0]));
                if (_editar != null)
                {
                    await _mongo.UpdateAdAsync(anuncio);
                }
                else
                {
                    anuncio.Id = null!; // o MongoDB gera o Id
                    await _mongo.CreateAdAsync(anuncio);
                }

                _guardado = true;
                MessageBox.Show(this, _editar != null ? "Alterações guardadas!" : "Anúncio publicado com sucesso!", "STAP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Navegacao.Erro(this, "Erro ao guardar: " + ex.Message);
            }
            finally
            {
                _aGuardar = false;
                if (!IsDisposed)
                {
                    btnPublicar.Enabled = true;
                    btnPublicar.Text = _editar != null ? "Guardar" : "Publicar";
                    UseWaitCursor = false;
                }
            }
        }

        private bool TemConteudo() =>
            imagensSelecionadas.Count > 0 || txtDescricao.TextLength > 0 || cmbCategoria.SelectedIndex >= 0;

        private void CriaProduto_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_aGuardar)
            {
                e.Cancel = true;
                return;
            }

            if (!_guardado && e.CloseReason == CloseReason.UserClosing && TemConteudo())
            {
                DialogResult r = MessageBox.Show(this, "Tens alterações por guardar. Queres sair na mesma?", "STAP", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            foreach (StapPhotoSlot caixa in Caixas)
            {
                caixa.Image?.Dispose();
                caixa.Image = null;
            }
        }
    }
}
