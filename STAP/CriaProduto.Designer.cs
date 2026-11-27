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
            pnlHeader = new Controles.StapHeader();
            ptbLogo = new Controles.StapLogo();
            pnlSeparador = new Panel();
            label1 = new Label();
            btnTrocar = new Controles.StapButton();
            btnVender = new Controles.StapButton();
            btnPublicar = new Controles.StapButton();
            pnlDetalhes = new Controles.StapCard();
            lblDetalhesTitulo = new Label();
            lblDetalhesSub = new Label();
            lblIdeia = new Label();
            frmIdeia = new Controles.StapInputFrame();
            txtIdeia = new TextBox();
            txtTexto2 = new Label();
            frmTitulo = new Controles.StapInputFrame();
            txtTitulo = new TextBox();
            lblCategoria = new Label();
            frmCategoria = new Controles.StapInputFrame();
            cmbCategoria = new ComboBox();
            lblDescrição = new Label();
            frmDescricao = new Controles.StapInputFrame();
            txtDescricao = new TextBox();
            txtTexto3 = new Label();
            lblDescricaoContador = new Label();
            pnlContacto = new Controles.StapCard();
            lblContactoTitulo = new Label();
            lblContactoSub = new Label();
            lblLocalidade = new Label();
            lblLocalidadeAjuda = new Label();
            frmLocalidade = new Controles.StapInputFrame();
            txtLocalidade = new TextBox();
            pnlDivisorContacto = new Panel();
            lblDadosContacto = new Label();
            lblNomeAnunciante = new Label();
            frmNome = new Controles.StapInputFrame();
            txtNomeAnunciante = new TextBox();
            lblEmail = new Label();
            frmEmail = new Controles.StapInputFrame();
            txtEmail = new TextBox();
            lblNumeroTelefone = new Label();
            frmTelefone = new Controles.StapInputFrame();
            txtNumeroTelefone = new TextBox();
            lblContactoAjuda = new Label();
            pnlFotos = new Controles.StapCard();
            lblFotosTitulo = new Label();
            lblFotosSub = new Label();
            ptbImagemProduto = new Controles.StapPhotoSlot();
            ptbImagemProduto2 = new Controles.StapPhotoSlot();
            ptbImagemProduto3 = new Controles.StapPhotoSlot();
            ptbImagemProduto4 = new Controles.StapPhotoSlot();
            btnAddImagem = new Controles.StapButton();
            btnLimparImagens = new Controles.StapButton();
            lblFotosAjuda = new Label();
            lblPreco = new Label();
            frmPreco = new Controles.StapInputFrame();
            txtPreco = new TextBox();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto4).BeginInit();
            pnlHeader.SuspendLayout();
            pnlSeparador.SuspendLayout();
            pnlDetalhes.SuspendLayout();
            frmIdeia.SuspendLayout();
            frmTitulo.SuspendLayout();
            frmCategoria.SuspendLayout();
            frmDescricao.SuspendLayout();
            pnlContacto.SuspendLayout();
            frmLocalidade.SuspendLayout();
            pnlDivisorContacto.SuspendLayout();
            frmNome.SuspendLayout();
            frmEmail.SuspendLayout();
            frmTelefone.SuspendLayout();
            pnlFotos.SuspendLayout();
            frmPreco.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(ptbLogo);
            pnlHeader.Controls.Add(pnlSeparador);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnTrocar);
            pnlHeader.Controls.Add(btnVender);
            pnlHeader.Controls.Add(btnPublicar);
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
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(11, 16, 22);
            label1.Location = new Point(204, 22);
            label1.Name = "label1";
            label1.Size = new Size(380, 44);
            label1.Text = "Publicar anúncio";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTrocar
            // 
            btnTrocar.Cursor = Cursors.Hand;
            btnTrocar.FlatStyle = FlatStyle.Flat;
            btnTrocar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTrocar.Kind = Controles.StapButtonKind.Dark;
            btnTrocar.Location = new Point(786, 22);
            btnTrocar.Name = "btnTrocar";
            btnTrocar.Size = new Size(112, 44);
            btnTrocar.TabIndex = 20;
            btnTrocar.Text = "Trocar";
            btnTrocar.UseVisualStyleBackColor = false;
            btnTrocar.Click += btnTrocar_Click;
            // 
            // btnVender
            // 
            btnVender.Cursor = Cursors.Hand;
            btnVender.FlatStyle = FlatStyle.Flat;
            btnVender.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVender.Kind = Controles.StapButtonKind.Secondary;
            btnVender.Location = new Point(906, 22);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(112, 44);
            btnVender.TabIndex = 21;
            btnVender.Text = "Vender";
            btnVender.UseVisualStyleBackColor = false;
            btnVender.Click += btnVender_Click;
            // 
            // btnPublicar
            // 
            btnPublicar.Cursor = Cursors.Hand;
            btnPublicar.FlatStyle = FlatStyle.Flat;
            btnPublicar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPublicar.Icon = Controles.StapIcon.Check;
            btnPublicar.Kind = Controles.StapButtonKind.Primary;
            btnPublicar.Location = new Point(1034, 22);
            btnPublicar.Name = "btnPublicar";
            btnPublicar.Size = new Size(180, 44);
            btnPublicar.TabIndex = 22;
            btnPublicar.Text = "Publicar";
            btnPublicar.UseVisualStyleBackColor = false;
            btnPublicar.Click += btnPublicar_Click;
            // 
            // pnlDetalhes
            // 
            pnlDetalhes.Controls.Add(lblDetalhesTitulo);
            pnlDetalhes.Controls.Add(lblDetalhesSub);
            pnlDetalhes.Controls.Add(lblIdeia);
            pnlDetalhes.Controls.Add(frmIdeia);
            pnlDetalhes.Controls.Add(txtTexto2);
            pnlDetalhes.Controls.Add(frmTitulo);
            pnlDetalhes.Controls.Add(lblCategoria);
            pnlDetalhes.Controls.Add(frmCategoria);
            pnlDetalhes.Controls.Add(lblDescrição);
            pnlDetalhes.Controls.Add(frmDescricao);
            pnlDetalhes.Controls.Add(txtTexto3);
            pnlDetalhes.Controls.Add(lblDescricaoContador);
            pnlDetalhes.BackColor = Color.White;
            pnlDetalhes.Location = new Point(32, 112);
            pnlDetalhes.Name = "pnlDetalhes";
            pnlDetalhes.Size = new Size(380, 594);
            pnlDetalhes.TabIndex = 1;
            // 
            // lblDetalhesTitulo
            // 
            lblDetalhesTitulo.BackColor = Color.White;
            lblDetalhesTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetalhesTitulo.ForeColor = Color.FromArgb(11, 16, 22);
            lblDetalhesTitulo.Location = new Point(24, 20);
            lblDetalhesTitulo.Name = "lblDetalhesTitulo";
            lblDetalhesTitulo.Size = new Size(332, 26);
            lblDetalhesTitulo.Text = "Detalhes do anúncio";
            lblDetalhesTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetalhesSub
            // 
            lblDetalhesSub.BackColor = Color.White;
            lblDetalhesSub.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDetalhesSub.ForeColor = Color.FromArgb(100, 113, 128);
            lblDetalhesSub.Location = new Point(24, 46);
            lblDetalhesSub.Name = "lblDetalhesSub";
            lblDetalhesSub.Size = new Size(332, 20);
            lblDetalhesSub.Text = "Conta o essencial sobre o que vais anunciar.";
            lblDetalhesSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIdeia
            // 
            lblIdeia.BackColor = Color.White;
            lblIdeia.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIdeia.ForeColor = Color.FromArgb(48, 59, 72);
            lblIdeia.Location = new Point(24, 82);
            lblIdeia.Name = "lblIdeia";
            lblIdeia.Size = new Size(332, 22);
            lblIdeia.Text = "Ideia";
            lblIdeia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmIdeia
            // 
            frmIdeia.Controls.Add(txtIdeia);
            frmIdeia.BackColor = Color.FromArgb(249, 251, 253);
            frmIdeia.Location = new Point(24, 108);
            frmIdeia.Name = "frmIdeia";
            frmIdeia.Size = new Size(332, 64);
            frmIdeia.TabIndex = 1;
            // 
            // txtIdeia
            // 
            txtIdeia.BackColor = Color.FromArgb(249, 251, 253);
            txtIdeia.BorderStyle = BorderStyle.None;
            txtIdeia.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIdeia.ForeColor = Color.FromArgb(11, 16, 22);
            txtIdeia.Location = new Point(14, 11);
            txtIdeia.MaxLength = 150;
            txtIdeia.Multiline = true;
            txtIdeia.Name = "txtIdeia";
            txtIdeia.PlaceholderText = "Resumo rápido do que queres anunciar";
            txtIdeia.Size = new Size(304, 42);
            txtIdeia.TabIndex = 0;
            // 
            // txtTexto2
            // 
            txtTexto2.BackColor = Color.White;
            txtTexto2.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTexto2.ForeColor = Color.FromArgb(48, 59, 72);
            txtTexto2.Location = new Point(24, 186);
            txtTexto2.Name = "txtTexto2";
            txtTexto2.Size = new Size(332, 22);
            txtTexto2.Text = "Título";
            txtTexto2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmTitulo
            // 
            frmTitulo.Controls.Add(txtTitulo);
            frmTitulo.BackColor = Color.FromArgb(249, 251, 253);
            frmTitulo.Location = new Point(24, 212);
            frmTitulo.Name = "frmTitulo";
            frmTitulo.Size = new Size(332, 44);
            frmTitulo.TabIndex = 2;
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = Color.FromArgb(249, 251, 253);
            txtTitulo.BorderStyle = BorderStyle.None;
            txtTitulo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitulo.ForeColor = Color.FromArgb(11, 16, 22);
            txtTitulo.Location = new Point(14, 10);
            txtTitulo.MaxLength = 80;
            txtTitulo.Name = "txtTitulo";
            txtTitulo.PlaceholderText = "Primeiro, pensa num título apelativo";
            txtTitulo.Size = new Size(304, 24);
            txtTitulo.TabIndex = 0;
            // 
            // lblCategoria
            // 
            lblCategoria.BackColor = Color.White;
            lblCategoria.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoria.ForeColor = Color.FromArgb(48, 59, 72);
            lblCategoria.Location = new Point(24, 270);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(332, 22);
            lblCategoria.Text = "Categoria";
            lblCategoria.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmCategoria
            // 
            frmCategoria.Controls.Add(cmbCategoria);
            frmCategoria.BackColor = Color.FromArgb(249, 251, 253);
            frmCategoria.Cursor = Cursors.Default;
            frmCategoria.Location = new Point(24, 296);
            frmCategoria.Name = "frmCategoria";
            frmCategoria.Size = new Size(332, 44);
            frmCategoria.TabIndex = 3;
            // 
            // cmbCategoria
            // 
            cmbCategoria.BackColor = Color.FromArgb(249, 251, 253);
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FlatStyle = FlatStyle.Flat;
            cmbCategoria.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategoria.ForeColor = Color.FromArgb(11, 16, 22);
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(6, 8);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(326, 28);
            cmbCategoria.TabIndex = 0;
            cmbCategoria.Items.AddRange(new object[] { "Tecnologia", "Materiais Escolares", "Roupa", "Objetos Diversificados" });
            // 
            // lblDescrição
            // 
            lblDescrição.BackColor = Color.White;
            lblDescrição.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescrição.ForeColor = Color.FromArgb(48, 59, 72);
            lblDescrição.Location = new Point(24, 354);
            lblDescrição.Name = "lblDescrição";
            lblDescrição.Size = new Size(332, 22);
            lblDescrição.Text = "Descrição";
            lblDescrição.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmDescricao
            // 
            frmDescricao.Controls.Add(txtDescricao);
            frmDescricao.BackColor = Color.FromArgb(249, 251, 253);
            frmDescricao.Location = new Point(24, 380);
            frmDescricao.Name = "frmDescricao";
            frmDescricao.Size = new Size(332, 118);
            frmDescricao.TabIndex = 4;
            // 
            // txtDescricao
            // 
            txtDescricao.BackColor = Color.FromArgb(249, 251, 253);
            txtDescricao.BorderStyle = BorderStyle.None;
            txtDescricao.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescricao.ForeColor = Color.FromArgb(11, 16, 22);
            txtDescricao.Location = new Point(14, 11);
            txtDescricao.MaxLength = 2000;
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.PlaceholderText = "Escreve o que gostarias de ler se fosses tu a ver este anúncio.";
            txtDescricao.Size = new Size(304, 96);
            txtDescricao.TabIndex = 0;
            txtDescricao.TextChanged += txtDescricao_TextChanged;
            // 
            // txtTexto3
            // 
            txtTexto3.BackColor = Color.White;
            txtTexto3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTexto3.ForeColor = Color.FromArgb(100, 113, 128);
            txtTexto3.Location = new Point(26, 502);
            txtTexto3.Name = "txtTexto3";
            txtTexto3.Size = new Size(240, 20);
            txtTexto3.Text = "Introduz pelo menos 40 caracteres";
            txtTexto3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescricaoContador
            // 
            lblDescricaoContador.BackColor = Color.White;
            lblDescricaoContador.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescricaoContador.ForeColor = Color.FromArgb(100, 113, 128);
            lblDescricaoContador.Location = new Point(266, 502);
            lblDescricaoContador.Name = "lblDescricaoContador";
            lblDescricaoContador.Size = new Size(88, 20);
            lblDescricaoContador.Text = "0/40";
            lblDescricaoContador.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlContacto
            // 
            pnlContacto.Controls.Add(lblContactoTitulo);
            pnlContacto.Controls.Add(lblContactoSub);
            pnlContacto.Controls.Add(lblLocalidade);
            pnlContacto.Controls.Add(lblLocalidadeAjuda);
            pnlContacto.Controls.Add(frmLocalidade);
            pnlContacto.Controls.Add(pnlDivisorContacto);
            pnlContacto.Controls.Add(lblDadosContacto);
            pnlContacto.Controls.Add(lblNomeAnunciante);
            pnlContacto.Controls.Add(frmNome);
            pnlContacto.Controls.Add(lblEmail);
            pnlContacto.Controls.Add(frmEmail);
            pnlContacto.Controls.Add(lblNumeroTelefone);
            pnlContacto.Controls.Add(frmTelefone);
            pnlContacto.Controls.Add(lblContactoAjuda);
            pnlContacto.BackColor = Color.White;
            pnlContacto.Location = new Point(432, 112);
            pnlContacto.Name = "pnlContacto";
            pnlContacto.Size = new Size(380, 594);
            pnlContacto.TabIndex = 2;
            // 
            // lblContactoTitulo
            // 
            lblContactoTitulo.BackColor = Color.White;
            lblContactoTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContactoTitulo.ForeColor = Color.FromArgb(11, 16, 22);
            lblContactoTitulo.Location = new Point(24, 20);
            lblContactoTitulo.Name = "lblContactoTitulo";
            lblContactoTitulo.Size = new Size(332, 26);
            lblContactoTitulo.Text = "Contacto e localização";
            lblContactoTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblContactoSub
            // 
            lblContactoSub.BackColor = Color.White;
            lblContactoSub.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactoSub.ForeColor = Color.FromArgb(100, 113, 128);
            lblContactoSub.Location = new Point(24, 46);
            lblContactoSub.Name = "lblContactoSub";
            lblContactoSub.Size = new Size(332, 20);
            lblContactoSub.Text = "Como é que te podem encontrar.";
            lblContactoSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLocalidade
            // 
            lblLocalidade.BackColor = Color.White;
            lblLocalidade.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocalidade.ForeColor = Color.FromArgb(48, 59, 72);
            lblLocalidade.Location = new Point(24, 82);
            lblLocalidade.Name = "lblLocalidade";
            lblLocalidade.Size = new Size(332, 22);
            lblLocalidade.Text = "Localidade (opcional)";
            lblLocalidade.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLocalidadeAjuda
            // 
            lblLocalidadeAjuda.BackColor = Color.White;
            lblLocalidadeAjuda.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLocalidadeAjuda.ForeColor = Color.FromArgb(100, 113, 128);
            lblLocalidadeAjuda.Location = new Point(24, 104);
            lblLocalidadeAjuda.Name = "lblLocalidadeAjuda";
            lblLocalidadeAjuda.Size = new Size(332, 36);
            lblLocalidadeAjuda.Text = "Preenche só se não quiseres usar a escola como ponto de troca ou venda.";
            lblLocalidadeAjuda.TextAlign = ContentAlignment.TopLeft;
            // 
            // frmLocalidade
            // 
            frmLocalidade.Controls.Add(txtLocalidade);
            frmLocalidade.BackColor = Color.FromArgb(249, 251, 253);
            frmLocalidade.Icon = Controles.StapIcon.Pin;
            frmLocalidade.Location = new Point(24, 142);
            frmLocalidade.Name = "frmLocalidade";
            frmLocalidade.Size = new Size(332, 44);
            frmLocalidade.TabIndex = 1;
            // 
            // txtLocalidade
            // 
            txtLocalidade.BackColor = Color.FromArgb(249, 251, 253);
            txtLocalidade.BorderStyle = BorderStyle.None;
            txtLocalidade.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLocalidade.ForeColor = Color.FromArgb(11, 16, 22);
            txtLocalidade.Location = new Point(42, 10);
            txtLocalidade.MaxLength = 80;
            txtLocalidade.Name = "txtLocalidade";
            txtLocalidade.PlaceholderText = "p. ex. Lisboa, Anjos";
            txtLocalidade.Size = new Size(276, 24);
            txtLocalidade.TabIndex = 0;
            // 
            // pnlDivisorContacto
            // 
            pnlDivisorContacto.BackColor = Color.FromArgb(232, 237, 242);
            pnlDivisorContacto.Location = new Point(24, 208);
            pnlDivisorContacto.Name = "pnlDivisorContacto";
            pnlDivisorContacto.Size = new Size(332, 1);
            // 
            // lblDadosContacto
            // 
            lblDadosContacto.BackColor = Color.White;
            lblDadosContacto.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosContacto.ForeColor = Color.FromArgb(174, 124, 34);
            lblDadosContacto.Location = new Point(24, 222);
            lblDadosContacto.Name = "lblDadosContacto";
            lblDadosContacto.Size = new Size(332, 22);
            lblDadosContacto.Text = "Dados de contacto";
            lblDadosContacto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNomeAnunciante
            // 
            lblNomeAnunciante.BackColor = Color.White;
            lblNomeAnunciante.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeAnunciante.ForeColor = Color.FromArgb(48, 59, 72);
            lblNomeAnunciante.Location = new Point(24, 252);
            lblNomeAnunciante.Name = "lblNomeAnunciante";
            lblNomeAnunciante.Size = new Size(332, 22);
            lblNomeAnunciante.Text = "Nome do anunciante";
            lblNomeAnunciante.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmNome
            // 
            frmNome.Controls.Add(txtNomeAnunciante);
            frmNome.BackColor = Color.FromArgb(249, 251, 253);
            frmNome.Icon = Controles.StapIcon.User;
            frmNome.Location = new Point(24, 278);
            frmNome.Name = "frmNome";
            frmNome.Size = new Size(332, 44);
            frmNome.TabIndex = 2;
            // 
            // txtNomeAnunciante
            // 
            txtNomeAnunciante.BackColor = Color.FromArgb(249, 251, 253);
            txtNomeAnunciante.BorderStyle = BorderStyle.None;
            txtNomeAnunciante.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNomeAnunciante.ForeColor = Color.FromArgb(11, 16, 22);
            txtNomeAnunciante.Location = new Point(42, 10);
            txtNomeAnunciante.MaxLength = 80;
            txtNomeAnunciante.Name = "txtNomeAnunciante";
            txtNomeAnunciante.PlaceholderText = "O teu nome";
            txtNomeAnunciante.Size = new Size(276, 24);
            txtNomeAnunciante.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.White;
            lblEmail.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(48, 59, 72);
            lblEmail.Location = new Point(24, 336);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(332, 22);
            lblEmail.Text = "E-mail";
            lblEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmEmail
            // 
            frmEmail.Controls.Add(txtEmail);
            frmEmail.BackColor = Color.FromArgb(249, 251, 253);
            frmEmail.Icon = Controles.StapIcon.Mail;
            frmEmail.Location = new Point(24, 362);
            frmEmail.Name = "frmEmail";
            frmEmail.Size = new Size(332, 44);
            frmEmail.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(249, 251, 253);
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.FromArgb(11, 16, 22);
            txtEmail.Location = new Point(42, 10);
            txtEmail.MaxLength = 120;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "nome@exemplo.com";
            txtEmail.Size = new Size(276, 24);
            txtEmail.TabIndex = 0;
            // 
            // lblNumeroTelefone
            // 
            lblNumeroTelefone.BackColor = Color.White;
            lblNumeroTelefone.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroTelefone.ForeColor = Color.FromArgb(48, 59, 72);
            lblNumeroTelefone.Location = new Point(24, 420);
            lblNumeroTelefone.Name = "lblNumeroTelefone";
            lblNumeroTelefone.Size = new Size(332, 22);
            lblNumeroTelefone.Text = "Número de telefone";
            lblNumeroTelefone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmTelefone
            // 
            frmTelefone.Controls.Add(txtNumeroTelefone);
            frmTelefone.BackColor = Color.FromArgb(249, 251, 253);
            frmTelefone.Icon = Controles.StapIcon.Phone;
            frmTelefone.Location = new Point(24, 446);
            frmTelefone.Name = "frmTelefone";
            frmTelefone.Size = new Size(332, 44);
            frmTelefone.TabIndex = 4;
            // 
            // txtNumeroTelefone
            // 
            txtNumeroTelefone.BackColor = Color.FromArgb(249, 251, 253);
            txtNumeroTelefone.BorderStyle = BorderStyle.None;
            txtNumeroTelefone.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumeroTelefone.ForeColor = Color.FromArgb(11, 16, 22);
            txtNumeroTelefone.Location = new Point(42, 10);
            txtNumeroTelefone.MaxLength = 20;
            txtNumeroTelefone.Name = "txtNumeroTelefone";
            txtNumeroTelefone.PlaceholderText = "9XX XXX XXX";
            txtNumeroTelefone.Size = new Size(276, 24);
            txtNumeroTelefone.TabIndex = 0;
            // 
            // lblContactoAjuda
            // 
            lblContactoAjuda.BackColor = Color.White;
            lblContactoAjuda.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactoAjuda.ForeColor = Color.FromArgb(100, 113, 128);
            lblContactoAjuda.Location = new Point(24, 496);
            lblContactoAjuda.Name = "lblContactoAjuda";
            lblContactoAjuda.Size = new Size(332, 20);
            lblContactoAjuda.Text = "Indica pelo menos um contacto (e-mail ou telefone).";
            lblContactoAjuda.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFotos
            // 
            pnlFotos.Controls.Add(lblFotosTitulo);
            pnlFotos.Controls.Add(lblFotosSub);
            pnlFotos.Controls.Add(ptbImagemProduto);
            pnlFotos.Controls.Add(ptbImagemProduto2);
            pnlFotos.Controls.Add(ptbImagemProduto3);
            pnlFotos.Controls.Add(ptbImagemProduto4);
            pnlFotos.Controls.Add(btnAddImagem);
            pnlFotos.Controls.Add(btnLimparImagens);
            pnlFotos.Controls.Add(lblFotosAjuda);
            pnlFotos.Controls.Add(lblPreco);
            pnlFotos.Controls.Add(frmPreco);
            pnlFotos.BackColor = Color.White;
            pnlFotos.Location = new Point(832, 112);
            pnlFotos.Name = "pnlFotos";
            pnlFotos.Size = new Size(380, 594);
            pnlFotos.TabIndex = 3;
            // 
            // lblFotosTitulo
            // 
            lblFotosTitulo.BackColor = Color.White;
            lblFotosTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFotosTitulo.ForeColor = Color.FromArgb(11, 16, 22);
            lblFotosTitulo.Location = new Point(24, 20);
            lblFotosTitulo.Name = "lblFotosTitulo";
            lblFotosTitulo.Size = new Size(332, 26);
            lblFotosTitulo.Text = "Fotografias";
            lblFotosTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFotosSub
            // 
            lblFotosSub.BackColor = Color.White;
            lblFotosSub.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFotosSub.ForeColor = Color.FromArgb(100, 113, 128);
            lblFotosSub.Location = new Point(24, 46);
            lblFotosSub.Name = "lblFotosSub";
            lblFotosSub.Size = new Size(332, 20);
            lblFotosSub.Text = "Até 4 imagens. A primeira é a capa.";
            lblFotosSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ptbImagemProduto
            // 
            ptbImagemProduto.BackColor = Color.FromArgb(249, 251, 253);
            ptbImagemProduto.Cursor = Cursors.Hand;
            ptbImagemProduto.Location = new Point(24, 82);
            ptbImagemProduto.Name = "ptbImagemProduto";
            ptbImagemProduto.Placeholder = "Capa";
            ptbImagemProduto.ShowRemoveHint = true;
            ptbImagemProduto.Size = new Size(160, 124);
            ptbImagemProduto.SizeMode = PictureBoxSizeMode.Zoom;
            ptbImagemProduto.TabStop = false;
            ptbImagemProduto.Click += ptb_Click;
            // 
            // ptbImagemProduto2
            // 
            ptbImagemProduto2.BackColor = Color.FromArgb(249, 251, 253);
            ptbImagemProduto2.Cursor = Cursors.Hand;
            ptbImagemProduto2.Location = new Point(196, 82);
            ptbImagemProduto2.Name = "ptbImagemProduto2";
            ptbImagemProduto2.Placeholder = "Foto 2";
            ptbImagemProduto2.ShowRemoveHint = true;
            ptbImagemProduto2.Size = new Size(160, 124);
            ptbImagemProduto2.SizeMode = PictureBoxSizeMode.Zoom;
            ptbImagemProduto2.TabStop = false;
            ptbImagemProduto2.Click += ptb_Click;
            // 
            // ptbImagemProduto3
            // 
            ptbImagemProduto3.BackColor = Color.FromArgb(249, 251, 253);
            ptbImagemProduto3.Cursor = Cursors.Hand;
            ptbImagemProduto3.Location = new Point(24, 218);
            ptbImagemProduto3.Name = "ptbImagemProduto3";
            ptbImagemProduto3.Placeholder = "Foto 3";
            ptbImagemProduto3.ShowRemoveHint = true;
            ptbImagemProduto3.Size = new Size(160, 124);
            ptbImagemProduto3.SizeMode = PictureBoxSizeMode.Zoom;
            ptbImagemProduto3.TabStop = false;
            ptbImagemProduto3.Click += ptb_Click;
            // 
            // ptbImagemProduto4
            // 
            ptbImagemProduto4.BackColor = Color.FromArgb(249, 251, 253);
            ptbImagemProduto4.Cursor = Cursors.Hand;
            ptbImagemProduto4.Location = new Point(196, 218);
            ptbImagemProduto4.Name = "ptbImagemProduto4";
            ptbImagemProduto4.Placeholder = "Foto 4";
            ptbImagemProduto4.ShowRemoveHint = true;
            ptbImagemProduto4.Size = new Size(160, 124);
            ptbImagemProduto4.SizeMode = PictureBoxSizeMode.Zoom;
            ptbImagemProduto4.TabStop = false;
            ptbImagemProduto4.Click += ptb_Click;
            // 
            // btnAddImagem
            // 
            btnAddImagem.Cursor = Cursors.Hand;
            btnAddImagem.FlatStyle = FlatStyle.Flat;
            btnAddImagem.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddImagem.Icon = Controles.StapIcon.Image;
            btnAddImagem.Kind = Controles.StapButtonKind.Secondary;
            btnAddImagem.Location = new Point(24, 362);
            btnAddImagem.Name = "btnAddImagem";
            btnAddImagem.Size = new Size(332, 44);
            btnAddImagem.TabIndex = 1;
            btnAddImagem.Text = "Adicionar imagem";
            btnAddImagem.UseVisualStyleBackColor = false;
            btnAddImagem.Click += btnAddImagem_Click;
            // 
            // btnLimparImagens
            // 
            btnLimparImagens.Cursor = Cursors.Hand;
            btnLimparImagens.FlatStyle = FlatStyle.Flat;
            btnLimparImagens.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimparImagens.Icon = Controles.StapIcon.Trash;
            btnLimparImagens.Kind = Controles.StapButtonKind.Ghost;
            btnLimparImagens.Location = new Point(24, 412);
            btnLimparImagens.Name = "btnLimparImagens";
            btnLimparImagens.Size = new Size(332, 40);
            btnLimparImagens.TabIndex = 2;
            btnLimparImagens.Text = "Remover imagens";
            btnLimparImagens.UseVisualStyleBackColor = false;
            btnLimparImagens.Click += btnLimparImagens_Click;
            // 
            // lblFotosAjuda
            // 
            lblFotosAjuda.BackColor = Color.White;
            lblFotosAjuda.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFotosAjuda.ForeColor = Color.FromArgb(100, 113, 128);
            lblFotosAjuda.Location = new Point(24, 456);
            lblFotosAjuda.Name = "lblFotosAjuda";
            lblFotosAjuda.Size = new Size(332, 36);
            lblFotosAjuda.Text = "Dica: clica numa foto para a remover ou arrasta imagens para esta janela.";
            lblFotosAjuda.TextAlign = ContentAlignment.TopLeft;
            // 
            // lblPreco
            // 
            lblPreco.BackColor = Color.White;
            lblPreco.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.FromArgb(48, 59, 72);
            lblPreco.Location = new Point(24, 500);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(332, 22);
            lblPreco.Text = "Preço (€)";
            lblPreco.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmPreco
            // 
            frmPreco.Controls.Add(txtPreco);
            frmPreco.BackColor = Color.FromArgb(249, 251, 253);
            frmPreco.Icon = Controles.StapIcon.Tag;
            frmPreco.Location = new Point(24, 526);
            frmPreco.Name = "frmPreco";
            frmPreco.Size = new Size(332, 44);
            frmPreco.TabIndex = 3;
            // 
            // txtPreco
            // 
            txtPreco.BackColor = Color.FromArgb(249, 251, 253);
            txtPreco.BorderStyle = BorderStyle.None;
            txtPreco.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPreco.ForeColor = Color.FromArgb(11, 16, 22);
            txtPreco.Location = new Point(42, 10);
            txtPreco.MaxLength = 10;
            txtPreco.Name = "txtPreco";
            txtPreco.PlaceholderText = "p. ex. 15";
            txtPreco.Size = new Size(276, 24);
            txtPreco.TabIndex = 0;
            // 
            // CriaProduto
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(1246, 730);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Publicar anúncio";
            Controls.Add(pnlHeader);
            Controls.Add(pnlDetalhes);
            Controls.Add(pnlContacto);
            Controls.Add(pnlFotos);
            Name = "CriaProduto";
            Load += CriaProduto_Load;
            FormClosing += CriaProduto_FormClosing;
            DragEnter += CriaProduto_DragEnter;
            DragDrop += CriaProduto_DragDrop;
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto2).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto3).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagemProduto4).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlSeparador.ResumeLayout(false);
            pnlSeparador.PerformLayout();
            pnlDetalhes.ResumeLayout(false);
            pnlDetalhes.PerformLayout();
            frmIdeia.ResumeLayout(false);
            frmIdeia.PerformLayout();
            frmTitulo.ResumeLayout(false);
            frmTitulo.PerformLayout();
            frmCategoria.ResumeLayout(false);
            frmCategoria.PerformLayout();
            frmDescricao.ResumeLayout(false);
            frmDescricao.PerformLayout();
            pnlContacto.ResumeLayout(false);
            pnlContacto.PerformLayout();
            frmLocalidade.ResumeLayout(false);
            frmLocalidade.PerformLayout();
            pnlDivisorContacto.ResumeLayout(false);
            pnlDivisorContacto.PerformLayout();
            frmNome.ResumeLayout(false);
            frmNome.PerformLayout();
            frmEmail.ResumeLayout(false);
            frmEmail.PerformLayout();
            frmTelefone.ResumeLayout(false);
            frmTelefone.PerformLayout();
            pnlFotos.ResumeLayout(false);
            pnlFotos.PerformLayout();
            frmPreco.ResumeLayout(false);
            frmPreco.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controles.StapHeader pnlHeader;
        private Controles.StapLogo ptbLogo;
        private Panel pnlSeparador;
        private Label label1;
        private Controles.StapButton btnTrocar;
        private Controles.StapButton btnVender;
        private Controles.StapButton btnPublicar;
        private Controles.StapCard pnlDetalhes;
        private Label lblDetalhesTitulo;
        private Label lblDetalhesSub;
        private Label lblIdeia;
        private Controles.StapInputFrame frmIdeia;
        private TextBox txtIdeia;
        private Label txtTexto2;
        private Controles.StapInputFrame frmTitulo;
        private TextBox txtTitulo;
        private Label lblCategoria;
        private Controles.StapInputFrame frmCategoria;
        private ComboBox cmbCategoria;
        private Label lblDescrição;
        private Controles.StapInputFrame frmDescricao;
        private TextBox txtDescricao;
        private Label txtTexto3;
        private Label lblDescricaoContador;
        private Controles.StapCard pnlContacto;
        private Label lblContactoTitulo;
        private Label lblContactoSub;
        private Label lblLocalidade;
        private Label lblLocalidadeAjuda;
        private Controles.StapInputFrame frmLocalidade;
        private TextBox txtLocalidade;
        private Panel pnlDivisorContacto;
        private Label lblDadosContacto;
        private Label lblNomeAnunciante;
        private Controles.StapInputFrame frmNome;
        private TextBox txtNomeAnunciante;
        private Label lblEmail;
        private Controles.StapInputFrame frmEmail;
        private TextBox txtEmail;
        private Label lblNumeroTelefone;
        private Controles.StapInputFrame frmTelefone;
        private TextBox txtNumeroTelefone;
        private Label lblContactoAjuda;
        private Controles.StapCard pnlFotos;
        private Label lblFotosTitulo;
        private Label lblFotosSub;
        private Controles.StapPhotoSlot ptbImagemProduto;
        private Controles.StapPhotoSlot ptbImagemProduto2;
        private Controles.StapPhotoSlot ptbImagemProduto3;
        private Controles.StapPhotoSlot ptbImagemProduto4;
        private Controles.StapButton btnAddImagem;
        private Controles.StapButton btnLimparImagens;
        private Label lblFotosAjuda;
        private Label lblPreco;
        private Controles.StapInputFrame frmPreco;
        private TextBox txtPreco;
    }
}
