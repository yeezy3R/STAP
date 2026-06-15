using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using STAP.Modelos;
using STAP.Services;
namespace STAP
{
    public partial class CriaProduto : Form
    {
        private List<string> imagensSelecionadas = new List<string>();
        private readonly MongoDBService _mongo = new MongoDBService();
        public CriaProduto()
        {
            InitializeComponent();
        }
        private async Task GuardarAnuncio(string tipo)
        {
            if (txtTitulo.Text.Length < 3)
            {
                MessageBox.Show("O título é demasiado curto.");
                return;
            }

            if (txtDescricao.Text.Length < 40)
            {
                MessageBox.Show("A descrição deve ter pelo menos 40 caracteres.");
                return;
            }

            if (imagensSelecionadas.Count == 0)
            {
                MessageBox.Show("Adiciona pelo menos 1 imagem.");
                return;
            }

            Ad anuncio = new Ad
            {
                Titulo = txtTitulo.Text,
                Categoria = cmbCategoria.Text,
                Descricao = txtDescricao.Text,
                Localidade = txtLocalidade.Text,
                Imagens = imagensSelecionadas.ToList(),
                TipoAnuncio = tipo,
                UserId = Login.UserIdLogado,
                NomeAnunciante = txtNomeAnunciante.Text,
                Email = txtEmail.Text,
                Telefone = txtNumeroTelefone.Text,
            };

            try
            {
                await _mongo.CreateAdAsync(anuncio);
                MessageBox.Show("Anúncio publicado com sucesso!");
                LimparCampos();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao guardar: " + ex.Message);
            }
        }

        private void MostrarImagemNasCaixas(string caminho)
        {
            PictureBox[] caixas =
            {
                ptbImagemProduto,
                ptbImagemProduto2,
                ptbImagemProduto3,
                ptbImagemProduto4
            };

            foreach (var caixa in caixas)
            {
                if (caixa.Image == null)
                {
                    caixa.Image = Image.FromFile(caminho);
                    caixa.SizeMode = PictureBoxSizeMode.Zoom;
                    return;
                }
            }

            MessageBox.Show("Já adicionaste o máximo de 4 imagens.");
        }
        private void MostrarImagemNasCaixas()
        {
            PictureBox[] caixas =
            {
                ptbImagemProduto,
                ptbImagemProduto2,
                ptbImagemProduto3,
                ptbImagemProduto4
            };
            foreach (var caixa in caixas)
                caixa.Image = null;
            for (int nengue = 0; nengue < imagensSelecionadas.Count; nengue++)
            {
                caixas[nengue].Image = Image.FromFile(imagensSelecionadas[nengue]);
                caixas[nengue].SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        private void ptb_Click(object sender, EventArgs e)
        {
            PictureBox caixa = sender as PictureBox;

            if (caixa.Image == null)
                return;

            PictureBox[] caixas =
            {
                ptbImagemProduto,
                ptbImagemProduto2,
                ptbImagemProduto3,
                ptbImagemProduto4
            };

            int index = Array.IndexOf(caixas, caixa);

            if (index >= 0 && index < imagensSelecionadas.Count)
            {
                imagensSelecionadas.RemoveAt(index);
                MostrarImagemNasCaixas();
            }
        }
        private void btnAddImagem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (var caminho in ofd.FileNames)
                    {
                        if (imagensSelecionadas.Count >= 4)
                        {
                            MessageBox.Show("Máximo de 4 imagens.");
                            break;
                        }

                        imagensSelecionadas.Add(caminho);
                        MostrarImagemNasCaixas(caminho);
                    }
                }
            }
        }
        private void btnLimparImagens_Click(object sender, EventArgs e)
        {
            imagensSelecionadas.Clear();
            MostrarImagemNasCaixas();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public CriaProduto(string ideia)
        {
            InitializeComponent();

            txtIdeia.Text = ideia;
        }
        private void CriaProduto_Load(object sender, EventArgs e)
        {

        }
        private void LimparCampos()
        {
            txtTitulo.Clear();
            cmbCategoria.SelectedIndex = -1;
            txtDescricao.Clear();
            txtLocalidade.Clear();
            txtNomeAnunciante.Clear();
            txtEmail.Clear();
            txtNumeroTelefone.Clear();

            imagensSelecionadas.Clear();

            ptbImagemProduto.Image = null;
            ptbImagemProduto2.Image = null;
            ptbImagemProduto3.Image = null;
            ptbImagemProduto4.Image = null;
        }

        private async void btnPublicar_Click(object sender, EventArgs e)
        {
            await GuardarAnuncio("Vender/Troca");
        }
    }
}
