namespace STAP
{
    partial class DetalhesAnuncio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Controles.StapHeader();
            ptbLogo = new Controles.StapLogo();
            pnlSeparador = new Panel();
            lblCabecalho = new Label();
            btnEditar = new Controles.StapButton();
            btnEliminar = new Controles.StapButton();
            btnVoltar = new Controles.StapButton();
            pnlGaleria = new Controles.StapCard();
            ptbPrincipal = new Controles.StapPhotoSlot();
            ptbMini1 = new Controles.StapPhotoSlot();
            ptbMini2 = new Controles.StapPhotoSlot();
            ptbMini3 = new Controles.StapPhotoSlot();
            ptbMini4 = new Controles.StapPhotoSlot();
            pnlInfo = new Controles.StapCard();
            lblPreco = new Label();
            lblTituloAnuncio = new Label();
            lblMeta = new Label();
            pnlDivisor1 = new Panel();
            lblDescricaoTitulo = new Label();
            txtDescricao = new TextBox();
            pnlDivisor2 = new Panel();
            lblContacto = new Label();
            lblNomeAnunciante = new Label();
            strVendedor = new Controles.StapStars();
            lblAvaliacao = new Label();
            btnAvaliar = new Controles.StapButton();
            lblEmailValor = new Label();
            btnCopiarEmail = new Controles.StapButton();
            lblTelefoneValor = new Label();
            btnCopiarTelefone = new Controles.StapButton();
            btnMensagem = new Controles.StapButton();
            btnFavorito = new Controles.StapButton();
            btnProporTroca = new Controles.StapButton();
            ((System.ComponentModel.ISupportInitialize)ptbPrincipal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini4).BeginInit();
            pnlHeader.SuspendLayout();
            pnlSeparador.SuspendLayout();
            pnlGaleria.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlDivisor1.SuspendLayout();
            pnlDivisor2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(ptbLogo);
            pnlHeader.Controls.Add(pnlSeparador);
            pnlHeader.Controls.Add(lblCabecalho);
            pnlHeader.Controls.Add(btnEditar);
            pnlHeader.Controls.Add(btnEliminar);
            pnlHeader.Controls.Add(btnVoltar);
            pnlHeader.BackColor = Color.White;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1246, 88);
            // 
            // ptbLogo
            // 
            ptbLogo.BackColor = Color.White;
            ptbLogo.Location = new Point(32, 20);
            ptbLogo.Name = "ptbLogo";
            ptbLogo.Size = new Size(132, 48);
            // 
            // pnlSeparador
            // 
            pnlSeparador.BackColor = Color.FromArgb(216, 224, 232);
            pnlSeparador.Location = new Point(184, 30);
            pnlSeparador.Name = "pnlSeparador";
            pnlSeparador.Size = new Size(1, 28);
            // 
            // lblCabecalho
            // 
            lblCabecalho.BackColor = Color.White;
            lblCabecalho.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCabecalho.ForeColor = Color.FromArgb(11, 16, 22);
            lblCabecalho.Location = new Point(204, 22);
            lblCabecalho.Name = "lblCabecalho";
            lblCabecalho.Size = new Size(380, 44);
            lblCabecalho.Text = "Detalhes do anúncio";
            lblCabecalho.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnEditar
            // 
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Icon = Controles.StapIcon.Edit;
            btnEditar.Kind = Controles.StapButtonKind.Secondary;
            btnEditar.Location = new Point(688, 22);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(120, 44);
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Icon = Controles.StapIcon.Trash;
            btnEliminar.Kind = Controles.StapButtonKind.Danger;
            btnEliminar.Location = new Point(816, 22);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(124, 44);
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltar.Icon = Controles.StapIcon.ArrowLeft;
            btnVoltar.Kind = Controles.StapButtonKind.Secondary;
            btnVoltar.Location = new Point(948, 22);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(120, 44);
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = false;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // pnlGaleria
            // 
            pnlGaleria.Controls.Add(ptbPrincipal);
            pnlGaleria.Controls.Add(ptbMini1);
            pnlGaleria.Controls.Add(ptbMini2);
            pnlGaleria.Controls.Add(ptbMini3);
            pnlGaleria.Controls.Add(ptbMini4);
            pnlGaleria.BackColor = Color.White;
            pnlGaleria.Location = new Point(32, 112);
            pnlGaleria.Name = "pnlGaleria";
            pnlGaleria.Size = new Size(620, 604);
            // 
            // ptbPrincipal
            // 
            ptbPrincipal.BackColor = Color.FromArgb(249, 251, 253);
            ptbPrincipal.Location = new Point(24, 24);
            ptbPrincipal.Name = "ptbPrincipal";
            ptbPrincipal.Placeholder = "Sem fotografias";
            ptbPrincipal.Radius = 14;
            ptbPrincipal.Size = new Size(572, 440);
            ptbPrincipal.SizeMode = PictureBoxSizeMode.Zoom;
            ptbPrincipal.TabStop = false;
            // 
            // ptbMini1
            // 
            ptbMini1.BackColor = Color.FromArgb(249, 251, 253);
            ptbMini1.Cursor = Cursors.Hand;
            ptbMini1.Location = new Point(24, 480);
            ptbMini1.Name = "ptbMini1";
            ptbMini1.Placeholder = "";
            ptbMini1.Size = new Size(134, 100);
            ptbMini1.SizeMode = PictureBoxSizeMode.Zoom;
            ptbMini1.TabStop = false;
            ptbMini1.Click += miniatura_Click;
            // 
            // ptbMini2
            // 
            ptbMini2.BackColor = Color.FromArgb(249, 251, 253);
            ptbMini2.Cursor = Cursors.Hand;
            ptbMini2.Location = new Point(170, 480);
            ptbMini2.Name = "ptbMini2";
            ptbMini2.Placeholder = "";
            ptbMini2.Size = new Size(134, 100);
            ptbMini2.SizeMode = PictureBoxSizeMode.Zoom;
            ptbMini2.TabStop = false;
            ptbMini2.Click += miniatura_Click;
            // 
            // ptbMini3
            // 
            ptbMini3.BackColor = Color.FromArgb(249, 251, 253);
            ptbMini3.Cursor = Cursors.Hand;
            ptbMini3.Location = new Point(316, 480);
            ptbMini3.Name = "ptbMini3";
            ptbMini3.Placeholder = "";
            ptbMini3.Size = new Size(134, 100);
            ptbMini3.SizeMode = PictureBoxSizeMode.Zoom;
            ptbMini3.TabStop = false;
            ptbMini3.Click += miniatura_Click;
            // 
            // ptbMini4
            // 
            ptbMini4.BackColor = Color.FromArgb(249, 251, 253);
            ptbMini4.Cursor = Cursors.Hand;
            ptbMini4.Location = new Point(462, 480);
            ptbMini4.Name = "ptbMini4";
            ptbMini4.Placeholder = "";
            ptbMini4.Size = new Size(134, 100);
            ptbMini4.SizeMode = PictureBoxSizeMode.Zoom;
            ptbMini4.TabStop = false;
            ptbMini4.Click += miniatura_Click;
            // 
            // pnlInfo
            // 
            pnlInfo.Controls.Add(lblPreco);
            pnlInfo.Controls.Add(lblTituloAnuncio);
            pnlInfo.Controls.Add(lblMeta);
            pnlInfo.Controls.Add(pnlDivisor1);
            pnlInfo.Controls.Add(lblDescricaoTitulo);
            pnlInfo.Controls.Add(txtDescricao);
            pnlInfo.Controls.Add(pnlDivisor2);
            pnlInfo.Controls.Add(lblContacto);
            pnlInfo.Controls.Add(lblNomeAnunciante);
            pnlInfo.Controls.Add(strVendedor);
            pnlInfo.Controls.Add(lblAvaliacao);
            pnlInfo.Controls.Add(btnAvaliar);
            pnlInfo.Controls.Add(lblEmailValor);
            pnlInfo.Controls.Add(btnCopiarEmail);
            pnlInfo.Controls.Add(lblTelefoneValor);
            pnlInfo.Controls.Add(btnCopiarTelefone);
            pnlInfo.Controls.Add(btnMensagem);
            pnlInfo.Controls.Add(btnFavorito);
            pnlInfo.Controls.Add(btnProporTroca);
            pnlInfo.BackColor = Color.White;
            pnlInfo.Location = new Point(672, 112);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(396, 604);
            // 
            // lblPreco
            // 
            lblPreco.BackColor = Color.White;
            lblPreco.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.FromArgb(11, 16, 22);
            lblPreco.Location = new Point(24, 20);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(348, 42);
            lblPreco.Text = "25 €";
            lblPreco.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTituloAnuncio
            // 
            lblTituloAnuncio.BackColor = Color.White;
            lblTituloAnuncio.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloAnuncio.ForeColor = Color.FromArgb(11, 16, 22);
            lblTituloAnuncio.Location = new Point(24, 64);
            lblTituloAnuncio.Name = "lblTituloAnuncio";
            lblTituloAnuncio.Size = new Size(348, 56);
            lblTituloAnuncio.Text = "Título do anúncio";
            lblTituloAnuncio.TextAlign = ContentAlignment.TopLeft;
            // 
            // lblMeta
            // 
            lblMeta.BackColor = Color.White;
            lblMeta.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMeta.ForeColor = Color.FromArgb(100, 113, 128);
            lblMeta.Location = new Point(24, 122);
            lblMeta.Name = "lblMeta";
            lblMeta.Size = new Size(348, 22);
            lblMeta.Text = "Categoria · Localidade · Hoje";
            lblMeta.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlDivisor1
            // 
            pnlDivisor1.BackColor = Color.FromArgb(232, 237, 242);
            pnlDivisor1.Location = new Point(24, 156);
            pnlDivisor1.Name = "pnlDivisor1";
            pnlDivisor1.Size = new Size(348, 1);
            // 
            // lblDescricaoTitulo
            // 
            lblDescricaoTitulo.BackColor = Color.White;
            lblDescricaoTitulo.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescricaoTitulo.ForeColor = Color.FromArgb(48, 59, 72);
            lblDescricaoTitulo.Location = new Point(24, 170);
            lblDescricaoTitulo.Name = "lblDescricaoTitulo";
            lblDescricaoTitulo.Size = new Size(348, 22);
            lblDescricaoTitulo.Text = "Descrição";
            lblDescricaoTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDescricao
            // 
            txtDescricao.BackColor = Color.White;
            txtDescricao.BorderStyle = BorderStyle.None;
            txtDescricao.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescricao.ForeColor = Color.FromArgb(48, 59, 72);
            txtDescricao.Location = new Point(24, 198);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.ReadOnly = true;
            txtDescricao.ScrollBars = ScrollBars.Vertical;
            txtDescricao.Size = new Size(348, 110);
            txtDescricao.TabStop = false;
            // 
            // pnlDivisor2
            // 
            pnlDivisor2.BackColor = Color.FromArgb(232, 237, 242);
            pnlDivisor2.Location = new Point(24, 322);
            pnlDivisor2.Name = "pnlDivisor2";
            pnlDivisor2.Size = new Size(348, 1);
            // 
            // lblContacto
            // 
            lblContacto.BackColor = Color.White;
            lblContacto.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContacto.ForeColor = Color.FromArgb(174, 124, 34);
            lblContacto.Location = new Point(24, 336);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new Size(348, 22);
            lblContacto.Text = "Anunciante";
            lblContacto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNomeAnunciante
            // 
            lblNomeAnunciante.BackColor = Color.White;
            lblNomeAnunciante.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeAnunciante.ForeColor = Color.FromArgb(11, 16, 22);
            lblNomeAnunciante.Location = new Point(24, 360);
            lblNomeAnunciante.Name = "lblNomeAnunciante";
            lblNomeAnunciante.Size = new Size(348, 24);
            lblNomeAnunciante.Text = "Nome";
            lblNomeAnunciante.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // strVendedor
            // 
            strVendedor.BackColor = Color.White;
            strVendedor.Location = new Point(24, 391);
            strVendedor.Name = "strVendedor";
            strVendedor.ReadOnly = true;
            strVendedor.Size = new Size(96, 18);
            strVendedor.Value = 4D;
            // 
            // lblAvaliacao
            // 
            lblAvaliacao.BackColor = Color.White;
            lblAvaliacao.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvaliacao.ForeColor = Color.FromArgb(100, 113, 128);
            lblAvaliacao.Location = new Point(126, 386);
            lblAvaliacao.Name = "lblAvaliacao";
            lblAvaliacao.Size = new Size(170, 28);
            lblAvaliacao.Text = "Sem avaliações";
            lblAvaliacao.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAvaliar
            // 
            btnAvaliar.Cursor = Cursors.Hand;
            btnAvaliar.FlatStyle = FlatStyle.Flat;
            btnAvaliar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAvaliar.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAvaliar.Icon = Controles.StapIcon.Star;
            btnAvaliar.Kind = Controles.StapButtonKind.Link;
            btnAvaliar.Location = new Point(296, 386);
            btnAvaliar.Name = "btnAvaliar";
            btnAvaliar.Size = new Size(76, 28);
            btnAvaliar.Text = "Avaliar";
            btnAvaliar.UseVisualStyleBackColor = false;
            btnAvaliar.Visible = false;
            btnAvaliar.Click += btnAvaliar_Click;
            // 
            // lblEmailValor
            // 
            lblEmailValor.BackColor = Color.White;
            lblEmailValor.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmailValor.ForeColor = Color.FromArgb(48, 59, 72);
            lblEmailValor.Location = new Point(24, 418);
            lblEmailValor.Name = "lblEmailValor";
            lblEmailValor.Size = new Size(262, 26);
            lblEmailValor.Text = "—";
            lblEmailValor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCopiarEmail
            // 
            btnCopiarEmail.Cursor = Cursors.Hand;
            btnCopiarEmail.FlatStyle = FlatStyle.Flat;
            btnCopiarEmail.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCopiarEmail.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCopiarEmail.Icon = Controles.StapIcon.Copy;
            btnCopiarEmail.Kind = Controles.StapButtonKind.Link;
            btnCopiarEmail.Location = new Point(290, 417);
            btnCopiarEmail.Name = "btnCopiarEmail";
            btnCopiarEmail.Size = new Size(82, 28);
            btnCopiarEmail.Text = "Copiar";
            btnCopiarEmail.UseVisualStyleBackColor = false;
            btnCopiarEmail.Click += btnCopiarEmail_Click;
            // 
            // lblTelefoneValor
            // 
            lblTelefoneValor.BackColor = Color.White;
            lblTelefoneValor.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTelefoneValor.ForeColor = Color.FromArgb(48, 59, 72);
            lblTelefoneValor.Location = new Point(24, 448);
            lblTelefoneValor.Name = "lblTelefoneValor";
            lblTelefoneValor.Size = new Size(262, 26);
            lblTelefoneValor.Text = "—";
            lblTelefoneValor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCopiarTelefone
            // 
            btnCopiarTelefone.Cursor = Cursors.Hand;
            btnCopiarTelefone.FlatStyle = FlatStyle.Flat;
            btnCopiarTelefone.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCopiarTelefone.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCopiarTelefone.Icon = Controles.StapIcon.Copy;
            btnCopiarTelefone.Kind = Controles.StapButtonKind.Link;
            btnCopiarTelefone.Location = new Point(290, 447);
            btnCopiarTelefone.Name = "btnCopiarTelefone";
            btnCopiarTelefone.Size = new Size(82, 28);
            btnCopiarTelefone.Text = "Copiar";
            btnCopiarTelefone.UseVisualStyleBackColor = false;
            btnCopiarTelefone.Click += btnCopiarTelefone_Click;
            // 
            // btnMensagem
            // 
            btnMensagem.Cursor = Cursors.Hand;
            btnMensagem.FlatStyle = FlatStyle.Flat;
            btnMensagem.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMensagem.Icon = Controles.StapIcon.Chat;
            btnMensagem.Kind = Controles.StapButtonKind.Primary;
            btnMensagem.Location = new Point(24, 492);
            btnMensagem.Name = "btnMensagem";
            btnMensagem.Size = new Size(228, 44);
            btnMensagem.Text = "Enviar mensagem";
            btnMensagem.UseVisualStyleBackColor = false;
            btnMensagem.Click += btnMensagem_Click;
            // 
            // btnFavorito
            // 
            btnFavorito.Cursor = Cursors.Hand;
            btnFavorito.FlatStyle = FlatStyle.Flat;
            btnFavorito.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFavorito.Icon = Controles.StapIcon.Heart;
            btnFavorito.Kind = Controles.StapButtonKind.Secondary;
            btnFavorito.Location = new Point(260, 492);
            btnFavorito.Name = "btnFavorito";
            btnFavorito.Size = new Size(112, 44);
            btnFavorito.Text = "Guardar";
            btnFavorito.UseVisualStyleBackColor = false;
            btnFavorito.Click += btnFavorito_Click;
            // 
            // btnProporTroca
            // 
            btnProporTroca.Cursor = Cursors.Hand;
            btnProporTroca.FlatStyle = FlatStyle.Flat;
            btnProporTroca.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProporTroca.Icon = Controles.StapIcon.Swap;
            btnProporTroca.Kind = Controles.StapButtonKind.Secondary;
            btnProporTroca.Location = new Point(24, 544);
            btnProporTroca.Name = "btnProporTroca";
            btnProporTroca.Size = new Size(348, 44);
            btnProporTroca.Text = "Propor troca";
            btnProporTroca.UseVisualStyleBackColor = false;
            btnProporTroca.Click += btnProporTroca_Click;
            // 
            // DetalhesAnuncio
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            CancelButton = btnVoltar;
            ClientSize = new Size(1100, 740);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Anúncio";
            Controls.Add(pnlHeader);
            Controls.Add(pnlGaleria);
            Controls.Add(pnlInfo);
            Name = "DetalhesAnuncio";
            Load += DetalhesAnuncio_Load;
            ((System.ComponentModel.ISupportInitialize)ptbPrincipal).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini2).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini3).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbMini4).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlSeparador.ResumeLayout(false);
            pnlSeparador.PerformLayout();
            pnlGaleria.ResumeLayout(false);
            pnlGaleria.PerformLayout();
            pnlInfo.ResumeLayout(false);
            pnlInfo.PerformLayout();
            pnlDivisor1.ResumeLayout(false);
            pnlDivisor1.PerformLayout();
            pnlDivisor2.ResumeLayout(false);
            pnlDivisor2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controles.StapHeader pnlHeader;
        private Controles.StapLogo ptbLogo;
        private Panel pnlSeparador;
        private Label lblCabecalho;
        private Controles.StapButton btnEditar;
        private Controles.StapButton btnEliminar;
        private Controles.StapButton btnVoltar;
        private Controles.StapCard pnlGaleria;
        private Controles.StapPhotoSlot ptbPrincipal;
        private Controles.StapPhotoSlot ptbMini1;
        private Controles.StapPhotoSlot ptbMini2;
        private Controles.StapPhotoSlot ptbMini3;
        private Controles.StapPhotoSlot ptbMini4;
        private Controles.StapCard pnlInfo;
        private Label lblPreco;
        private Label lblTituloAnuncio;
        private Label lblMeta;
        private Panel pnlDivisor1;
        private Label lblDescricaoTitulo;
        private TextBox txtDescricao;
        private Panel pnlDivisor2;
        private Label lblContacto;
        private Label lblNomeAnunciante;
        private Controles.StapStars strVendedor;
        private Label lblAvaliacao;
        private Controles.StapButton btnAvaliar;
        private Label lblEmailValor;
        private Controles.StapButton btnCopiarEmail;
        private Label lblTelefoneValor;
        private Controles.StapButton btnCopiarTelefone;
        private Controles.StapButton btnMensagem;
        private Controles.StapButton btnFavorito;
        private Controles.StapButton btnProporTroca;
    }
}
