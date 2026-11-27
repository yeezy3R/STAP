namespace STAP
{
    partial class Anunciar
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
            frmHeaderSearch = new Controles.StapInputFrame();
            txtAnunciarHeaderSearch = new TextBox();
            btnAnunciarHeaderSearch = new Controles.StapButton();
            btnAnunciarHeaderAccount = new Controles.StapButton();
            btnAnunciarHeaderSell = new Controles.StapButton();
            ptbImagem = new Controles.StapIllustration();
            lblTexto = new Label();
            btnTexto2 = new Label();
            frmTitulo = new Controles.StapInputFrame();
            txtBarraPesquisa = new TextBox();
            btnPesquisar = new Controles.StapButton();
            label1 = new Label();
            lblContador = new Label();
            pnlHeader.SuspendLayout();
            frmHeaderSearch.SuspendLayout();
            frmTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(ptbLogo);
            pnlHeader.Controls.Add(frmHeaderSearch);
            pnlHeader.Controls.Add(btnAnunciarHeaderSearch);
            pnlHeader.Controls.Add(btnAnunciarHeaderAccount);
            pnlHeader.Controls.Add(btnAnunciarHeaderSell);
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
            // frmHeaderSearch
            // 
            frmHeaderSearch.Controls.Add(txtAnunciarHeaderSearch);
            frmHeaderSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            frmHeaderSearch.BackColor = Color.FromArgb(249, 251, 253);
            frmHeaderSearch.Icon = Controles.StapIcon.Search;
            frmHeaderSearch.Location = new Point(196, 22);
            frmHeaderSearch.Name = "frmHeaderSearch";
            frmHeaderSearch.Size = new Size(684, 44);
            frmHeaderSearch.TabIndex = 1;
            // 
            // txtAnunciarHeaderSearch
            // 
            txtAnunciarHeaderSearch.BackColor = Color.FromArgb(249, 251, 253);
            txtAnunciarHeaderSearch.BorderStyle = BorderStyle.None;
            txtAnunciarHeaderSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAnunciarHeaderSearch.ForeColor = Color.FromArgb(11, 16, 22);
            txtAnunciarHeaderSearch.Location = new Point(42, 10);
            txtAnunciarHeaderSearch.Name = "txtAnunciarHeaderSearch";
            txtAnunciarHeaderSearch.PlaceholderText = "O que procuras?";
            txtAnunciarHeaderSearch.Size = new Size(628, 24);
            txtAnunciarHeaderSearch.TabIndex = 0;
            // 
            // btnAnunciarHeaderSearch
            // 
            btnAnunciarHeaderSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnunciarHeaderSearch.Cursor = Cursors.Hand;
            btnAnunciarHeaderSearch.FlatStyle = FlatStyle.Flat;
            btnAnunciarHeaderSearch.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnunciarHeaderSearch.Kind = Controles.StapButtonKind.Secondary;
            btnAnunciarHeaderSearch.Location = new Point(890, 22);
            btnAnunciarHeaderSearch.Name = "btnAnunciarHeaderSearch";
            btnAnunciarHeaderSearch.Size = new Size(120, 44);
            btnAnunciarHeaderSearch.TabIndex = 2;
            btnAnunciarHeaderSearch.Text = "Pesquisar";
            btnAnunciarHeaderSearch.UseVisualStyleBackColor = false;
            btnAnunciarHeaderSearch.Click += btnAnunciarHeaderSearch_Click;
            // 
            // btnAnunciarHeaderAccount
            // 
            btnAnunciarHeaderAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnunciarHeaderAccount.Cursor = Cursors.Hand;
            btnAnunciarHeaderAccount.FlatStyle = FlatStyle.Flat;
            btnAnunciarHeaderAccount.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnunciarHeaderAccount.Icon = Controles.StapIcon.User;
            btnAnunciarHeaderAccount.Kind = Controles.StapButtonKind.Avatar;
            btnAnunciarHeaderAccount.Location = new Point(1038, 22);
            btnAnunciarHeaderAccount.Name = "btnAnunciarHeaderAccount";
            btnAnunciarHeaderAccount.Size = new Size(44, 44);
            btnAnunciarHeaderAccount.TabIndex = 3;
            btnAnunciarHeaderAccount.Text = "";
            btnAnunciarHeaderAccount.UseVisualStyleBackColor = false;
            btnAnunciarHeaderAccount.Click += btnAnunciarHeaderAccount_Click;
            // 
            // btnAnunciarHeaderSell
            // 
            btnAnunciarHeaderSell.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnunciarHeaderSell.Cursor = Cursors.Hand;
            btnAnunciarHeaderSell.FlatStyle = FlatStyle.Flat;
            btnAnunciarHeaderSell.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnunciarHeaderSell.Icon = Controles.StapIcon.ArrowLeft;
            btnAnunciarHeaderSell.Kind = Controles.StapButtonKind.Secondary;
            btnAnunciarHeaderSell.Location = new Point(1094, 22);
            btnAnunciarHeaderSell.Name = "btnAnunciarHeaderSell";
            btnAnunciarHeaderSell.Size = new Size(120, 44);
            btnAnunciarHeaderSell.TabIndex = 4;
            btnAnunciarHeaderSell.Text = "Voltar";
            btnAnunciarHeaderSell.UseVisualStyleBackColor = false;
            btnAnunciarHeaderSell.Click += btnAnunciarHeaderSell_Click;
            // 
            // ptbImagem
            // 
            ptbImagem.Anchor = AnchorStyles.None;
            ptbImagem.BackColor = Color.White;
            ptbImagem.Location = new Point(443, 116);
            ptbImagem.Name = "ptbImagem";
            ptbImagem.Size = new Size(360, 126);
            // 
            // lblTexto
            // 
            lblTexto.Anchor = AnchorStyles.None;
            lblTexto.BackColor = Color.White;
            lblTexto.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTexto.ForeColor = Color.FromArgb(11, 16, 22);
            lblTexto.Location = new Point(173, 256);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(900, 48);
            lblTexto.Text = "O que queres anunciar?";
            lblTexto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTexto2
            // 
            btnTexto2.Anchor = AnchorStyles.None;
            btnTexto2.BackColor = Color.White;
            btnTexto2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTexto2.ForeColor = Color.FromArgb(48, 59, 72);
            btnTexto2.Location = new Point(173, 310);
            btnTexto2.Name = "btnTexto2";
            btnTexto2.Size = new Size(900, 56);
            btnTexto2.Text = "Temos espaço para tudo e todos, de bicicletas a baristas, de carros\r\nelétricos a eletricistas e até casas para novas famílias.";
            btnTexto2.TextAlign = ContentAlignment.TopCenter;
            // 
            // frmTitulo
            // 
            frmTitulo.Controls.Add(txtBarraPesquisa);
            frmTitulo.Anchor = AnchorStyles.None;
            frmTitulo.BackColor = Color.FromArgb(249, 251, 253);
            frmTitulo.Location = new Point(173, 392);
            frmTitulo.Name = "frmTitulo";
            frmTitulo.Size = new Size(724, 56);
            frmTitulo.TabIndex = 5;
            // 
            // txtBarraPesquisa
            // 
            txtBarraPesquisa.BackColor = Color.FromArgb(249, 251, 253);
            txtBarraPesquisa.BorderStyle = BorderStyle.None;
            txtBarraPesquisa.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBarraPesquisa.ForeColor = Color.FromArgb(11, 16, 22);
            txtBarraPesquisa.Location = new Point(14, 13);
            txtBarraPesquisa.MaxLength = 150;
            txtBarraPesquisa.Name = "txtBarraPesquisa";
            txtBarraPesquisa.PlaceholderText = "p. ex. \"Calculadora gráfica quase nova\"";
            txtBarraPesquisa.Size = new Size(696, 30);
            txtBarraPesquisa.TabIndex = 0;
            txtBarraPesquisa.TextChanged += txtBarraPesquisa_TextChanged;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = AnchorStyles.None;
            btnPesquisar.Cursor = Cursors.Hand;
            btnPesquisar.FlatStyle = FlatStyle.Flat;
            btnPesquisar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPesquisar.Icon = Controles.StapIcon.ArrowRight;
            btnPesquisar.IconAfterText = true;
            btnPesquisar.Kind = Controles.StapButtonKind.Primary;
            btnPesquisar.Location = new Point(909, 392);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(164, 56);
            btnPesquisar.TabIndex = 6;
            btnPesquisar.Text = "Continuar";
            btnPesquisar.UseVisualStyleBackColor = false;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(100, 113, 128);
            label1.Location = new Point(177, 454);
            label1.Name = "label1";
            label1.Size = new Size(420, 24);
            label1.Text = "Introduz pelo menos 16 caracteres";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblContador
            // 
            lblContador.Anchor = AnchorStyles.None;
            lblContador.BackColor = Color.White;
            lblContador.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContador.ForeColor = Color.FromArgb(100, 113, 128);
            lblContador.Location = new Point(777, 454);
            lblContador.Name = "lblContador";
            lblContador.Size = new Size(116, 24);
            lblContador.Text = "0/150";
            lblContador.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Anunciar
            // 
            AcceptButton = btnPesquisar;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnAnunciarHeaderSell;
            ClientSize = new Size(1246, 620);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Anunciar";
            Controls.Add(pnlHeader);
            Controls.Add(ptbImagem);
            Controls.Add(lblTexto);
            Controls.Add(btnTexto2);
            Controls.Add(frmTitulo);
            Controls.Add(btnPesquisar);
            Controls.Add(label1);
            Controls.Add(lblContador);
            Name = "Anunciar";
            Load += Anunciar_Load;
            pnlHeader.ResumeLayout(false);
            frmHeaderSearch.ResumeLayout(false);
            frmHeaderSearch.PerformLayout();
            frmTitulo.ResumeLayout(false);
            frmTitulo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controles.StapHeader pnlHeader;
        private Controles.StapLogo ptbLogo;
        private Controles.StapInputFrame frmHeaderSearch;
        private TextBox txtAnunciarHeaderSearch;
        private Controles.StapButton btnAnunciarHeaderSearch;
        private Controles.StapButton btnAnunciarHeaderAccount;
        private Controles.StapButton btnAnunciarHeaderSell;
        private Controles.StapIllustration ptbImagem;
        private Label lblTexto;
        private Label btnTexto2;
        private Controles.StapInputFrame frmTitulo;
        private TextBox txtBarraPesquisa;
        private Controles.StapButton btnPesquisar;
        private Label label1;
        private Label lblContador;
    }
}
