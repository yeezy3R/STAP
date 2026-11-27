namespace STAP
{
    partial class MainPage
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
            pnlContent = new Panel();
            pnlHeader = new Controles.StapHeader();
            btnMensagens = new Controles.StapButton();
            btnTema = new Controles.StapButton();
            ptbLogo = new Controles.StapLogo();
            frmPesquisa = new Controles.StapInputFrame();
            txtPesquisa = new TextBox();
            btnPesquisar = new Controles.StapButton();
            btnEntrarRegistro = new Controles.StapButton();
            btnAnunciarVender = new Controles.StapButton();
            pnlHero = new Controles.StapHero();
            label1 = new Label();
            tblCategorias = new TableLayoutPanel();
            ctgTecnologia = new Controles.StapCategoryCard();
            ctgMateriais = new Controles.StapCategoryCard();
            ctgRoupa = new Controles.StapCategoryCard();
            ctgObjetos = new Controles.StapCategoryCard();
            lblResultados = new Label();
            btnLimparFiltros = new Controles.StapButton();
            frmOrdenar = new Controles.StapInputFrame();
            cmbOrdenar = new ComboBox();
            frmTipo = new Controles.StapInputFrame();
            cmbTipo = new ComboBox();
            frmPrecoMin = new Controles.StapInputFrame();
            txtPrecoMin = new TextBox();
            frmPrecoMax = new Controles.StapInputFrame();
            txtPrecoMax = new TextBox();
            frmLocalidadeFiltro = new Controles.StapInputFrame();
            txtLocalidadeFiltro = new TextBox();
            btnFavoritos = new Controles.StapButton();
            lblContagem = new Label();
            lblEstado = new Label();
            flpResultados = new FlowLayoutPanel();
            btnCarregarMais = new Controles.StapButton();
            pnlContent.SuspendLayout();
            pnlHeader.SuspendLayout();
            frmPesquisa.SuspendLayout();
            tblCategorias.SuspendLayout();
            frmOrdenar.SuspendLayout();
            frmTipo.SuspendLayout();
            frmPrecoMin.SuspendLayout();
            frmPrecoMax.SuspendLayout();
            frmLocalidadeFiltro.SuspendLayout();
            flpResultados.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlHero);
            pnlContent.Controls.Add(label1);
            pnlContent.Controls.Add(tblCategorias);
            pnlContent.Controls.Add(lblResultados);
            pnlContent.Controls.Add(btnLimparFiltros);
            pnlContent.Controls.Add(frmOrdenar);
            pnlContent.Controls.Add(frmTipo);
            pnlContent.Controls.Add(frmPrecoMin);
            pnlContent.Controls.Add(frmPrecoMax);
            pnlContent.Controls.Add(frmLocalidadeFiltro);
            pnlContent.Controls.Add(btnFavoritos);
            pnlContent.Controls.Add(lblContagem);
            pnlContent.Controls.Add(lblEstado);
            pnlContent.Controls.Add(flpResultados);
            pnlContent.Controls.Add(btnCarregarMais);
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = Color.White;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 88);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(0, 0, 0, 24);
            pnlContent.Size = new Size(1246, 672);
            pnlContent.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(btnMensagens);
            pnlHeader.Controls.Add(btnTema);
            pnlHeader.Controls.Add(ptbLogo);
            pnlHeader.Controls.Add(frmPesquisa);
            pnlHeader.Controls.Add(btnPesquisar);
            pnlHeader.Controls.Add(btnEntrarRegistro);
            pnlHeader.Controls.Add(btnAnunciarVender);
            pnlHeader.BackColor = Color.White;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1246, 88);
            // 
            // btnMensagens
            // 
            btnMensagens.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMensagens.Cursor = Cursors.Hand;
            btnMensagens.FlatStyle = FlatStyle.Flat;
            btnMensagens.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMensagens.Icon = Controles.StapIcon.Chat;
            btnMensagens.Kind = Controles.StapButtonKind.Ghost;
            btnMensagens.Location = new Point(896, 22);
            btnMensagens.Name = "btnMensagens";
            btnMensagens.Size = new Size(44, 44);
            btnMensagens.Text = "";
            btnMensagens.UseVisualStyleBackColor = false;
            btnMensagens.Click += btnMensagens_Click;
            // 
            // btnTema
            // 
            btnTema.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTema.Cursor = Cursors.Hand;
            btnTema.FlatStyle = FlatStyle.Flat;
            btnTema.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTema.Icon = Controles.StapIcon.Moon;
            btnTema.Kind = Controles.StapButtonKind.Ghost;
            btnTema.Location = new Point(844, 22);
            btnTema.Name = "btnTema";
            btnTema.Size = new Size(44, 44);
            btnTema.Text = "";
            btnTema.UseVisualStyleBackColor = false;
            btnTema.Click += btnTema_Click;
            // 
            // ptbLogo
            // 
            ptbLogo.BackColor = Color.White;
            ptbLogo.Location = new Point(32, 20);
            ptbLogo.Name = "ptbLogo";
            ptbLogo.Size = new Size(132, 48);
            // 
            // frmPesquisa
            // 
            frmPesquisa.Controls.Add(txtPesquisa);
            frmPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            frmPesquisa.BackColor = Color.FromArgb(249, 251, 253);
            frmPesquisa.Icon = Controles.StapIcon.Search;
            frmPesquisa.Location = new Point(196, 22);
            frmPesquisa.Name = "frmPesquisa";
            frmPesquisa.Size = new Size(490, 44);
            frmPesquisa.TabIndex = 1;
            // 
            // txtPesquisa
            // 
            txtPesquisa.BackColor = Color.FromArgb(249, 251, 253);
            txtPesquisa.BorderStyle = BorderStyle.None;
            txtPesquisa.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPesquisa.ForeColor = Color.FromArgb(11, 16, 22);
            txtPesquisa.Location = new Point(42, 10);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.PlaceholderText = "O que procuras?";
            txtPesquisa.Size = new Size(434, 24);
            txtPesquisa.TabIndex = 0;
            txtPesquisa.TextChanged += filtro_Changed;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPesquisar.Cursor = Cursors.Hand;
            btnPesquisar.FlatStyle = FlatStyle.Flat;
            btnPesquisar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPesquisar.Kind = Controles.StapButtonKind.Secondary;
            btnPesquisar.Location = new Point(696, 22);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(120, 44);
            btnPesquisar.TabIndex = 2;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = false;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // btnEntrarRegistro
            // 
            btnEntrarRegistro.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEntrarRegistro.Cursor = Cursors.Hand;
            btnEntrarRegistro.FlatStyle = FlatStyle.Flat;
            btnEntrarRegistro.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrarRegistro.Icon = Controles.StapIcon.User;
            btnEntrarRegistro.Kind = Controles.StapButtonKind.Avatar;
            btnEntrarRegistro.Location = new Point(948, 22);
            btnEntrarRegistro.Name = "btnEntrarRegistro";
            btnEntrarRegistro.Size = new Size(44, 44);
            btnEntrarRegistro.TabIndex = 3;
            btnEntrarRegistro.Text = "";
            btnEntrarRegistro.UseVisualStyleBackColor = false;
            btnEntrarRegistro.Click += btnEntrarRegistro_Click;
            // 
            // btnAnunciarVender
            // 
            btnAnunciarVender.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnunciarVender.Cursor = Cursors.Hand;
            btnAnunciarVender.FlatStyle = FlatStyle.Flat;
            btnAnunciarVender.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnunciarVender.Icon = Controles.StapIcon.Plus;
            btnAnunciarVender.Kind = Controles.StapButtonKind.Primary;
            btnAnunciarVender.Location = new Point(1004, 22);
            btnAnunciarVender.Name = "btnAnunciarVender";
            btnAnunciarVender.Size = new Size(210, 44);
            btnAnunciarVender.TabIndex = 4;
            btnAnunciarVender.Text = "Anunciar e Vender";
            btnAnunciarVender.UseVisualStyleBackColor = false;
            btnAnunciarVender.Click += btnAnunciarVender_Click;
            // 
            // pnlHero
            // 
            pnlHero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHero.BackColor = Color.White;
            pnlHero.Location = new Point(32, 24);
            pnlHero.Name = "pnlHero";
            pnlHero.Size = new Size(1182, 140);
            pnlHero.Text = "Dá uma nova vida ao que já não usas";
            // 
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(11, 16, 22);
            label1.Location = new Point(32, 184);
            label1.Name = "label1";
            label1.Size = new Size(420, 36);
            label1.Text = "Categorias";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblCategorias
            // 
            tblCategorias.ColumnCount = 4;
            tblCategorias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCategorias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCategorias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCategorias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCategorias.RowCount = 1;
            tblCategorias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCategorias.Controls.Add(ctgTecnologia, 0, 0);
            tblCategorias.Controls.Add(ctgMateriais, 1, 0);
            tblCategorias.Controls.Add(ctgRoupa, 2, 0);
            tblCategorias.Controls.Add(ctgObjetos, 3, 0);
            tblCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblCategorias.BackColor = Color.White;
            tblCategorias.Location = new Point(24, 226);
            tblCategorias.Name = "tblCategorias";
            tblCategorias.Size = new Size(1198, 166);
            // 
            // ctgTecnologia
            // 
            ctgTecnologia.Category = Controles.StapCategory.Technology;
            ctgTecnologia.CircleColor = Color.FromArgb(198, 242, 239);
            ctgTecnologia.Cursor = Cursors.Hand;
            ctgTecnologia.Dock = DockStyle.Fill;
            ctgTecnologia.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctgTecnologia.Margin = new Padding(8, 4, 8, 8);
            ctgTecnologia.Name = "ctgTecnologia";
            ctgTecnologia.Size = new Size(283, 154);
            ctgTecnologia.TabIndex = 0;
            ctgTecnologia.Text = "Tecnologia";
            ctgTecnologia.Click += categoria_Click;
            // 
            // ctgMateriais
            // 
            ctgMateriais.Category = Controles.StapCategory.School;
            ctgMateriais.CircleColor = Color.FromArgb(255, 242, 204);
            ctgMateriais.Cursor = Cursors.Hand;
            ctgMateriais.Dock = DockStyle.Fill;
            ctgMateriais.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctgMateriais.Margin = new Padding(8, 4, 8, 8);
            ctgMateriais.Name = "ctgMateriais";
            ctgMateriais.Size = new Size(283, 154);
            ctgMateriais.TabIndex = 1;
            ctgMateriais.Text = "Materiais Escolares";
            ctgMateriais.Click += categoria_Click;
            // 
            // ctgRoupa
            // 
            ctgRoupa.Category = Controles.StapCategory.Clothes;
            ctgRoupa.CircleColor = Color.FromArgb(255, 214, 204);
            ctgRoupa.Cursor = Cursors.Hand;
            ctgRoupa.Dock = DockStyle.Fill;
            ctgRoupa.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctgRoupa.Margin = new Padding(8, 4, 8, 8);
            ctgRoupa.Name = "ctgRoupa";
            ctgRoupa.Size = new Size(283, 154);
            ctgRoupa.TabIndex = 2;
            ctgRoupa.Text = "Roupa";
            ctgRoupa.Click += categoria_Click;
            // 
            // ctgObjetos
            // 
            ctgObjetos.Category = Controles.StapCategory.Mixed;
            ctgObjetos.CircleColor = Color.FromArgb(212, 225, 255);
            ctgObjetos.Cursor = Cursors.Hand;
            ctgObjetos.Dock = DockStyle.Fill;
            ctgObjetos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctgObjetos.Margin = new Padding(8, 4, 8, 8);
            ctgObjetos.Name = "ctgObjetos";
            ctgObjetos.Size = new Size(283, 154);
            ctgObjetos.TabIndex = 3;
            ctgObjetos.Text = "Objetos Diversificados";
            ctgObjetos.Click += categoria_Click;
            // 
            // lblResultados
            // 
            lblResultados.BackColor = Color.White;
            lblResultados.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultados.ForeColor = Color.FromArgb(11, 16, 22);
            lblResultados.Location = new Point(32, 412);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(700, 36);
            lblResultados.Text = "Anúncios recentes";
            lblResultados.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLimparFiltros
            // 
            btnLimparFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimparFiltros.Cursor = Cursors.Hand;
            btnLimparFiltros.FlatStyle = FlatStyle.Flat;
            btnLimparFiltros.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimparFiltros.Kind = Controles.StapButtonKind.Link;
            btnLimparFiltros.Location = new Point(1074, 414);
            btnLimparFiltros.Name = "btnLimparFiltros";
            btnLimparFiltros.Size = new Size(140, 32);
            btnLimparFiltros.Text = "Limpar filtros";
            btnLimparFiltros.UseVisualStyleBackColor = false;
            btnLimparFiltros.Visible = false;
            btnLimparFiltros.Click += btnLimparFiltros_Click;
            // 
            // frmOrdenar
            // 
            frmOrdenar.Controls.Add(cmbOrdenar);
            frmOrdenar.BackColor = Color.FromArgb(249, 251, 253);
            frmOrdenar.Cursor = Cursors.Default;
            frmOrdenar.Location = new Point(32, 456);
            frmOrdenar.Name = "frmOrdenar";
            frmOrdenar.Size = new Size(220, 44);
            frmOrdenar.TabIndex = 10;
            // 
            // cmbOrdenar
            // 
            cmbOrdenar.BackColor = Color.FromArgb(249, 251, 253);
            cmbOrdenar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrdenar.FlatStyle = FlatStyle.Flat;
            cmbOrdenar.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbOrdenar.ForeColor = Color.FromArgb(11, 16, 22);
            cmbOrdenar.FormattingEnabled = true;
            cmbOrdenar.Location = new Point(6, 8);
            cmbOrdenar.Name = "cmbOrdenar";
            cmbOrdenar.Size = new Size(214, 28);
            cmbOrdenar.TabIndex = 0;
            cmbOrdenar.Items.AddRange(new object[] { "Mais recentes", "Mais antigos", "Preço: mais baixo", "Preço: mais alto" });
            cmbOrdenar.SelectedIndexChanged += filtro_Changed;
            // 
            // frmTipo
            // 
            frmTipo.Controls.Add(cmbTipo);
            frmTipo.BackColor = Color.FromArgb(249, 251, 253);
            frmTipo.Cursor = Cursors.Default;
            frmTipo.Location = new Point(264, 456);
            frmTipo.Name = "frmTipo";
            frmTipo.Size = new Size(170, 44);
            frmTipo.TabIndex = 11;
            // 
            // cmbTipo
            // 
            cmbTipo.BackColor = Color.FromArgb(249, 251, 253);
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FlatStyle = FlatStyle.Flat;
            cmbTipo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipo.ForeColor = Color.FromArgb(11, 16, 22);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(6, 8);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(164, 28);
            cmbTipo.TabIndex = 0;
            cmbTipo.Items.AddRange(new object[] { "Venda e troca", "Só venda", "Só troca" });
            cmbTipo.SelectedIndexChanged += filtro_Changed;
            // 
            // frmPrecoMin
            // 
            frmPrecoMin.Controls.Add(txtPrecoMin);
            frmPrecoMin.BackColor = Color.FromArgb(249, 251, 253);
            frmPrecoMin.Icon = Controles.StapIcon.Tag;
            frmPrecoMin.Location = new Point(446, 456);
            frmPrecoMin.Name = "frmPrecoMin";
            frmPrecoMin.Size = new Size(130, 44);
            frmPrecoMin.TabIndex = 12;
            // 
            // txtPrecoMin
            // 
            txtPrecoMin.BackColor = Color.FromArgb(249, 251, 253);
            txtPrecoMin.BorderStyle = BorderStyle.None;
            txtPrecoMin.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecoMin.ForeColor = Color.FromArgb(11, 16, 22);
            txtPrecoMin.Location = new Point(42, 10);
            txtPrecoMin.MaxLength = 8;
            txtPrecoMin.Name = "txtPrecoMin";
            txtPrecoMin.PlaceholderText = "Preço mín.";
            txtPrecoMin.Size = new Size(74, 24);
            txtPrecoMin.TabIndex = 0;
            txtPrecoMin.TextChanged += filtro_Changed;
            // 
            // frmPrecoMax
            // 
            frmPrecoMax.Controls.Add(txtPrecoMax);
            frmPrecoMax.BackColor = Color.FromArgb(249, 251, 253);
            frmPrecoMax.Icon = Controles.StapIcon.Tag;
            frmPrecoMax.Location = new Point(588, 456);
            frmPrecoMax.Name = "frmPrecoMax";
            frmPrecoMax.Size = new Size(130, 44);
            frmPrecoMax.TabIndex = 13;
            // 
            // txtPrecoMax
            // 
            txtPrecoMax.BackColor = Color.FromArgb(249, 251, 253);
            txtPrecoMax.BorderStyle = BorderStyle.None;
            txtPrecoMax.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecoMax.ForeColor = Color.FromArgb(11, 16, 22);
            txtPrecoMax.Location = new Point(42, 10);
            txtPrecoMax.MaxLength = 8;
            txtPrecoMax.Name = "txtPrecoMax";
            txtPrecoMax.PlaceholderText = "Preço máx.";
            txtPrecoMax.Size = new Size(74, 24);
            txtPrecoMax.TabIndex = 0;
            txtPrecoMax.TextChanged += filtro_Changed;
            // 
            // frmLocalidadeFiltro
            // 
            frmLocalidadeFiltro.Controls.Add(txtLocalidadeFiltro);
            frmLocalidadeFiltro.BackColor = Color.FromArgb(249, 251, 253);
            frmLocalidadeFiltro.Icon = Controles.StapIcon.Pin;
            frmLocalidadeFiltro.Location = new Point(730, 456);
            frmLocalidadeFiltro.Name = "frmLocalidadeFiltro";
            frmLocalidadeFiltro.Size = new Size(230, 44);
            frmLocalidadeFiltro.TabIndex = 14;
            // 
            // txtLocalidadeFiltro
            // 
            txtLocalidadeFiltro.BackColor = Color.FromArgb(249, 251, 253);
            txtLocalidadeFiltro.BorderStyle = BorderStyle.None;
            txtLocalidadeFiltro.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLocalidadeFiltro.ForeColor = Color.FromArgb(11, 16, 22);
            txtLocalidadeFiltro.Location = new Point(42, 10);
            txtLocalidadeFiltro.MaxLength = 60;
            txtLocalidadeFiltro.Name = "txtLocalidadeFiltro";
            txtLocalidadeFiltro.PlaceholderText = "Localidade";
            txtLocalidadeFiltro.Size = new Size(174, 24);
            txtLocalidadeFiltro.TabIndex = 0;
            txtLocalidadeFiltro.TextChanged += filtro_Changed;
            // 
            // btnFavoritos
            // 
            btnFavoritos.Cursor = Cursors.Hand;
            btnFavoritos.FlatStyle = FlatStyle.Flat;
            btnFavoritos.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFavoritos.Icon = Controles.StapIcon.Heart;
            btnFavoritos.Kind = Controles.StapButtonKind.Secondary;
            btnFavoritos.Location = new Point(972, 456);
            btnFavoritos.Name = "btnFavoritos";
            btnFavoritos.Size = new Size(150, 44);
            btnFavoritos.TabIndex = 15;
            btnFavoritos.Text = "Favoritos";
            btnFavoritos.UseVisualStyleBackColor = false;
            btnFavoritos.Click += btnFavoritos_Click;
            // 
            // lblContagem
            // 
            lblContagem.BackColor = Color.White;
            lblContagem.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContagem.ForeColor = Color.FromArgb(100, 113, 128);
            lblContagem.Location = new Point(32, 510);
            lblContagem.Name = "lblContagem";
            lblContagem.Size = new Size(700, 24);
            lblContagem.Text = "";
            lblContagem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstado
            // 
            lblEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEstado.BackColor = Color.White;
            lblEstado.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.FromArgb(100, 113, 128);
            lblEstado.Location = new Point(32, 548);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(1182, 120);
            lblEstado.Text = "A carregar anúncios…";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            lblEstado.Visible = false;
            // 
            // flpResultados
            // 
            flpResultados.AutoSize = true;
            flpResultados.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpResultados.BackColor = Color.White;
            flpResultados.Location = new Point(24, 540);
            flpResultados.MaximumSize = new Size(1198, 0);
            flpResultados.MinimumSize = new Size(1198, 20);
            flpResultados.Name = "flpResultados";
            flpResultados.Size = new Size(1198, 20);
            // 
            // btnCarregarMais
            // 
            btnCarregarMais.Anchor = AnchorStyles.Top;
            btnCarregarMais.Cursor = Cursors.Hand;
            btnCarregarMais.FlatStyle = FlatStyle.Flat;
            btnCarregarMais.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCarregarMais.Icon = Controles.StapIcon.Refresh;
            btnCarregarMais.Kind = Controles.StapButtonKind.Secondary;
            btnCarregarMais.Location = new Point(513, 576);
            btnCarregarMais.Name = "btnCarregarMais";
            btnCarregarMais.Size = new Size(220, 44);
            btnCarregarMais.TabIndex = 30;
            btnCarregarMais.Text = "Carregar mais anúncios";
            btnCarregarMais.UseVisualStyleBackColor = false;
            btnCarregarMais.Visible = false;
            btnCarregarMais.Click += btnCarregarMais_Click;
            // 
            // MainPage
            // 
            AcceptButton = btnPesquisar;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1246, 760);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(980, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP";
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Name = "MainPage";
            Load += MainPage_Load;
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlHeader.ResumeLayout(false);
            frmPesquisa.ResumeLayout(false);
            frmPesquisa.PerformLayout();
            tblCategorias.ResumeLayout(false);
            frmOrdenar.ResumeLayout(false);
            frmOrdenar.PerformLayout();
            frmTipo.ResumeLayout(false);
            frmTipo.PerformLayout();
            frmPrecoMin.ResumeLayout(false);
            frmPrecoMin.PerformLayout();
            frmPrecoMax.ResumeLayout(false);
            frmPrecoMax.PerformLayout();
            frmLocalidadeFiltro.ResumeLayout(false);
            frmLocalidadeFiltro.PerformLayout();
            flpResultados.ResumeLayout(false);
            flpResultados.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlContent;
        private Controles.StapHeader pnlHeader;
        private Controles.StapButton btnMensagens;
        private Controles.StapButton btnTema;
        private Controles.StapLogo ptbLogo;
        private Controles.StapInputFrame frmPesquisa;
        private TextBox txtPesquisa;
        private Controles.StapButton btnPesquisar;
        private Controles.StapButton btnEntrarRegistro;
        private Controles.StapButton btnAnunciarVender;
        private Controles.StapHero pnlHero;
        private Label label1;
        private TableLayoutPanel tblCategorias;
        private Controles.StapCategoryCard ctgTecnologia;
        private Controles.StapCategoryCard ctgMateriais;
        private Controles.StapCategoryCard ctgRoupa;
        private Controles.StapCategoryCard ctgObjetos;
        private Label lblResultados;
        private Controles.StapButton btnLimparFiltros;
        private Controles.StapInputFrame frmOrdenar;
        private ComboBox cmbOrdenar;
        private Controles.StapInputFrame frmTipo;
        private ComboBox cmbTipo;
        private Controles.StapInputFrame frmPrecoMin;
        private TextBox txtPrecoMin;
        private Controles.StapInputFrame frmPrecoMax;
        private TextBox txtPrecoMax;
        private Controles.StapInputFrame frmLocalidadeFiltro;
        private TextBox txtLocalidadeFiltro;
        private Controles.StapButton btnFavoritos;
        private Label lblContagem;
        private Label lblEstado;
        private FlowLayoutPanel flpResultados;
        private Controles.StapButton btnCarregarMais;
    }
}
