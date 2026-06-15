namespace STAP
{
    partial class CriaProduto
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
            lblAnunciarDesignerLogo = new Label();
            lblTexto = new Label();
            ptbImagemProduto = new PictureBox();
            txtTitulo = new TextBox();
            txtDescricao = new TextBox();
            txtNomeAnunciante = new TextBox();
            cmbCategoria = new ComboBox();
            txtTexto2 = new Label();
            lblCategoria = new Label();
            btnAddImagem = new Button();
            lblDescrição = new Label();
            txtTexto3 = new Label();
            btnTrocar = new Button();
            btnVender = new Button();
            lblDadosContacto = new Label();
            lblNomeAnunciante = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblNumeroTelefone = new Label();
            txtNumeroTelefone = new TextBox();
            ptbImagemProduto2 = new PictureBox();
            ptbImagemProduto3 = new PictureBox();
            ptbImagemProduto4 = new PictureBox();
            txtLocalidade = new TextBox();
            lblLocalidade = new Label();
            btnLimparImagens = new Button();
            label1 = new Label();
            btnPublicar = new Button();
            lblIdeia = new Label();
            txtIdeia = new TextBox();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto4).BeginInit();
            SuspendLayout();
            // 
            // lblAnunciarDesignerLogo
            // 
            lblAnunciarDesignerLogo.BackColor = Color.FromArgb(11, 16, 22);
            lblAnunciarDesignerLogo.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnunciarDesignerLogo.ForeColor = Color.White;
            lblAnunciarDesignerLogo.Location = new Point(8, 9);
            lblAnunciarDesignerLogo.Name = "lblAnunciarDesignerLogo";
            lblAnunciarDesignerLogo.Size = new Size(1225, 59);
            lblAnunciarDesignerLogo.TabIndex = 8;
            lblAnunciarDesignerLogo.Text = "STAP";
            lblAnunciarDesignerLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTexto
            // 
            lblTexto.Location = new Point(443, 195);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(100, 23);
            lblTexto.TabIndex = 39;
            // 
            // ptbImagemProduto
            // 
            ptbImagemProduto.BackColor = SystemColors.ButtonHighlight;
            ptbImagemProduto.BackgroundImageLayout = ImageLayout.Zoom;
            ptbImagemProduto.Location = new Point(824, 223);
            ptbImagemProduto.Name = "ptbImagemProduto";
            ptbImagemProduto.Size = new Size(191, 131);
            ptbImagemProduto.TabIndex = 10;
            ptbImagemProduto.TabStop = false;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(15, 102);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(332, 23);
            txtTitulo.TabIndex = 38;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(12, 192);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.PlaceholderText = "Escreve o que gostarias de ler se fosses tu a ver este anúncio.";
            txtDescricao.Size = new Size(335, 106);
            txtDescricao.TabIndex = 12;
            // 
            // txtNomeAnunciante
            // 
            txtNomeAnunciante.Location = new Point(12, 421);
            txtNomeAnunciante.Name = "txtNomeAnunciante";
            txtNomeAnunciante.Size = new Size(335, 23);
            txtNomeAnunciante.TabIndex = 14;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Items.AddRange(new object[] { "Tecnologia", "Materias Escolares", "Roupa", "Objetos Diversificados" });
            cmbCategoria.Location = new Point(12, 146);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(335, 23);
            cmbCategoria.TabIndex = 16;
            // 
            // txtTexto2
            // 
            txtTexto2.AutoSize = true;
            txtTexto2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTexto2.Location = new Point(12, 84);
            txtTexto2.Name = "txtTexto2";
            txtTexto2.Size = new Size(199, 15);
            txtTexto2.TabIndex = 17;
            txtTexto2.Text = "Primeiro, pensa num título apelativo";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoria.Location = new Point(12, 126);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(67, 17);
            lblCategoria.TabIndex = 18;
            lblCategoria.Text = "Categoria";
            // 
            // btnAddImagem
            // 
            btnAddImagem.BackColor = Color.FromArgb(11, 16, 22);
            btnAddImagem.FlatAppearance.BorderSize = 0;
            btnAddImagem.FlatStyle = FlatStyle.Flat;
            btnAddImagem.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddImagem.ForeColor = Color.White;
            btnAddImagem.Location = new Point(824, 496);
            btnAddImagem.Name = "btnAddImagem";
            btnAddImagem.Size = new Size(385, 55);
            btnAddImagem.TabIndex = 19;
            btnAddImagem.Text = "Adicionar Imagem";
            btnAddImagem.UseVisualStyleBackColor = false;
            btnAddImagem.Click += btnAddImagem_Click;
            // 
            // lblDescrição
            // 
            lblDescrição.AutoSize = true;
            lblDescrição.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescrição.Location = new Point(12, 172);
            lblDescrição.Name = "lblDescrição";
            lblDescrição.Size = new Size(67, 17);
            lblDescrição.TabIndex = 20;
            lblDescrição.Text = "Descrição";
            // 
            // txtTexto3
            // 
            txtTexto3.AutoSize = true;
            txtTexto3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTexto3.Location = new Point(12, 304);
            txtTexto3.Name = "txtTexto3";
            txtTexto3.Size = new Size(187, 15);
            txtTexto3.TabIndex = 21;
            txtTexto3.Text = "Introduz pelo menos 40 caracteres";
            // 
            // btnTrocar
            // 
            btnTrocar.BackColor = Color.FromArgb(11, 16, 22);
            btnTrocar.FlatAppearance.BorderSize = 0;
            btnTrocar.FlatStyle = FlatStyle.Flat;
            btnTrocar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTrocar.ForeColor = Color.White;
            btnTrocar.Location = new Point(8, 554);
            btnTrocar.Name = "btnTrocar";
            btnTrocar.Size = new Size(163, 45);
            btnTrocar.TabIndex = 22;
            btnTrocar.Text = "Trocar";
            btnTrocar.UseVisualStyleBackColor = false;
            // 
            // btnVender
            // 
            btnVender.BackColor = Color.WhiteSmoke;
            btnVender.FlatAppearance.BorderSize = 0;
            btnVender.FlatStyle = FlatStyle.Flat;
            btnVender.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVender.ForeColor = Color.Black;
            btnVender.Location = new Point(177, 554);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(163, 45);
            btnVender.TabIndex = 23;
            btnVender.Text = "Vender";
            btnVender.UseVisualStyleBackColor = false;
            // 
            // lblDadosContacto
            // 
            lblDadosContacto.AutoSize = true;
            lblDadosContacto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosContacto.Location = new Point(8, 381);
            lblDadosContacto.Name = "lblDadosContacto";
            lblDadosContacto.Size = new Size(123, 17);
            lblDadosContacto.TabIndex = 25;
            lblDadosContacto.Text = "Dados de contacto";
            // 
            // lblNomeAnunciante
            // 
            lblNomeAnunciante.AutoSize = true;
            lblNomeAnunciante.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeAnunciante.Location = new Point(12, 403);
            lblNomeAnunciante.Name = "lblNomeAnunciante";
            lblNomeAnunciante.Size = new Size(119, 15);
            lblNomeAnunciante.TabIndex = 26;
            lblNomeAnunciante.Text = "Nome do anunciante";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 467);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(335, 23);
            txtEmail.TabIndex = 27;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(12, 449);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 15);
            lblEmail.TabIndex = 28;
            lblEmail.Text = "E-mail";
            // 
            // lblNumeroTelefone
            // 
            lblNumeroTelefone.AutoSize = true;
            lblNumeroTelefone.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumeroTelefone.Location = new Point(12, 493);
            lblNumeroTelefone.Name = "lblNumeroTelefone";
            lblNumeroTelefone.Size = new Size(113, 15);
            lblNumeroTelefone.TabIndex = 29;
            lblNumeroTelefone.Text = "Número de telefone";
            // 
            // txtNumeroTelefone
            // 
            txtNumeroTelefone.Location = new Point(12, 511);
            txtNumeroTelefone.Name = "txtNumeroTelefone";
            txtNumeroTelefone.Size = new Size(187, 23);
            txtNumeroTelefone.TabIndex = 30;
            // 
            // ptbImagemProduto2
            // 
            ptbImagemProduto2.BackColor = SystemColors.ButtonHighlight;
            ptbImagemProduto2.BackgroundImageLayout = ImageLayout.Zoom;
            ptbImagemProduto2.Location = new Point(1018, 223);
            ptbImagemProduto2.Name = "ptbImagemProduto2";
            ptbImagemProduto2.Size = new Size(191, 131);
            ptbImagemProduto2.TabIndex = 31;
            ptbImagemProduto2.TabStop = false;
            // 
            // ptbImagemProduto3
            // 
            ptbImagemProduto3.Location = new Point(824, 359);
            ptbImagemProduto3.Name = "ptbImagemProduto3";
            ptbImagemProduto3.Size = new Size(191, 131);
            ptbImagemProduto3.TabIndex = 37;
            ptbImagemProduto3.TabStop = false;
            // 
            // ptbImagemProduto4
            // 
            ptbImagemProduto4.BackColor = SystemColors.ButtonHighlight;
            ptbImagemProduto4.BackgroundImageLayout = ImageLayout.Zoom;
            ptbImagemProduto4.Location = new Point(1018, 359);
            ptbImagemProduto4.Name = "ptbImagemProduto4";
            ptbImagemProduto4.Size = new Size(191, 131);
            ptbImagemProduto4.TabIndex = 33;
            ptbImagemProduto4.TabStop = false;
            // 
            // txtLocalidade
            // 
            txtLocalidade.Location = new Point(12, 355);
            txtLocalidade.Name = "txtLocalidade";
            txtLocalidade.Size = new Size(335, 23);
            txtLocalidade.TabIndex = 13;
            // 
            // lblLocalidade
            // 
            lblLocalidade.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocalidade.Location = new Point(12, 319);
            lblLocalidade.Name = "lblLocalidade";
            lblLocalidade.Size = new Size(348, 40);
            lblLocalidade.TabIndex = 24;
            lblLocalidade.Text = "Localidade - Caso não queira utilizar a escola com meio de troca/venda";
            // 
            // btnLimparImagens
            // 
            btnLimparImagens.BackColor = Color.FromArgb(11, 16, 22);
            btnLimparImagens.FlatAppearance.BorderSize = 0;
            btnLimparImagens.FlatStyle = FlatStyle.Flat;
            btnLimparImagens.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimparImagens.ForeColor = Color.White;
            btnLimparImagens.Location = new Point(824, 553);
            btnLimparImagens.Name = "btnLimparImagens";
            btnLimparImagens.Size = new Size(385, 46);
            btnLimparImagens.TabIndex = 36;
            btnLimparImagens.Text = "Remover Imagens";
            btnLimparImagens.UseVisualStyleBackColor = false;
            btnLimparImagens.Click += btnLimparImagens_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(11, 16, 22);
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(517, 17);
            label1.Name = "label1";
            label1.Size = new Size(269, 45);
            label1.TabIndex = 40;
            label1.Text = "Publicar anuncio";
            label1.Click += label1_Click;
            // 
            // btnPublicar
            // 
            btnPublicar.BackColor = Color.FromArgb(11, 16, 22);
            btnPublicar.FlatAppearance.BorderSize = 0;
            btnPublicar.FlatStyle = FlatStyle.Flat;
            btnPublicar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPublicar.ForeColor = Color.White;
            btnPublicar.Location = new Point(824, 88);
            btnPublicar.Name = "btnPublicar";
            btnPublicar.Size = new Size(385, 101);
            btnPublicar.TabIndex = 41;
            btnPublicar.Text = "Publicar";
            btnPublicar.UseVisualStyleBackColor = false;
            btnPublicar.Click += btnPublicar_Click;
            // 
            // lblIdeia
            // 
            lblIdeia.AutoSize = true;
            lblIdeia.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIdeia.Location = new Point(395, 79);
            lblIdeia.Name = "lblIdeia";
            lblIdeia.Size = new Size(48, 21);
            lblIdeia.TabIndex = 42;
            lblIdeia.Text = "Ideia";
            // 
            // txtIdeia
            // 
            txtIdeia.Location = new Point(395, 108);
            txtIdeia.Multiline = true;
            txtIdeia.Name = "txtIdeia";
            txtIdeia.Size = new Size(381, 81);
            txtIdeia.TabIndex = 43;
            // 
            // CriaProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1249, 621);
            Controls.Add(txtIdeia);
            Controls.Add(lblIdeia);
            Controls.Add(btnPublicar);
            Controls.Add(label1);
            Controls.Add(btnLimparImagens);
            Controls.Add(ptbImagemProduto4);
            Controls.Add(ptbImagemProduto3);
            Controls.Add(ptbImagemProduto2);
            Controls.Add(txtNumeroTelefone);
            Controls.Add(lblNumeroTelefone);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblNomeAnunciante);
            Controls.Add(lblDadosContacto);
            Controls.Add(lblLocalidade);
            Controls.Add(btnVender);
            Controls.Add(btnTrocar);
            Controls.Add(txtTexto3);
            Controls.Add(lblDescrição);
            Controls.Add(btnAddImagem);
            Controls.Add(lblCategoria);
            Controls.Add(txtTexto2);
            Controls.Add(cmbCategoria);
            Controls.Add(txtNomeAnunciante);
            Controls.Add(txtLocalidade);
            Controls.Add(txtDescricao);
            Controls.Add(txtTitulo);
            Controls.Add(ptbImagemProduto);
            Controls.Add(lblTexto);
            Controls.Add(lblAnunciarDesignerLogo);
            Name = "CriaProduto";
            Text = "-";
            Load += CriaProduto_Load;
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto2).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto3).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAnunciarDesignerLogo;
        private Label lblTexto;
        private PictureBox ptbImagemProduto;
        private TextBox txtTitulo;
        private TextBox txtDescricao;
        private TextBox txtNomeAnunciante;
        private ComboBox cmbCategoria;
        private Label txtTexto2;
        private Label lblCategoria;
        private Button btnAddImagem;
        private Label lblDescrição;
        private Label txtTexto3;
        private Button btnTrocar;
        private Button btnVender;
        private Label lblDadosContacto;
        private Label lblNomeAnunciante;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblNumeroTelefone;
        private TextBox txtNumeroTelefone;
        private PictureBox ptbImagemProduto2;
        private PictureBox ptbImagemProduto3;
        private PictureBox ptbImagemProduto4;
        private TextBox txtLocalidade;
        private Label lblLocalidade;
        private Button btnLimparImagens;
        private Label label1;
        private Button btnPublicar;
        private Label lblIdeia;
        private TextBox txtIdeia;
    }
}