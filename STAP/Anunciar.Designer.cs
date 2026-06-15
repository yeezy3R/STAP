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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Anunciar));
            ptbLogo = new PictureBox();
            ptbImagem = new PictureBox();
            lblTexto = new Label();
            btnTexto2 = new Label();
            txtBarraPesquisa = new TextBox();
            btnPesquisar = new Button();
            lblAnunciarDesignerLogo = new Label();
            txtAnunciarHeaderSearch = new TextBox();
            btnAnunciarHeaderSearch = new Button();
            btnAnunciarHeaderAccount = new Button();
            btnAnunciarHeaderSell = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)ptbLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagem).BeginInit();
            SuspendLayout();
            // 
            // ptbLogo
            // 
            ptbLogo.BackColor = Color.White;
            ptbLogo.Location = new Point(24, 18);
            ptbLogo.Margin = new Padding(3, 2, 3, 2);
            ptbLogo.Name = "ptbLogo";
            ptbLogo.Size = new Size(150, 74);
            ptbLogo.TabIndex = 1;
            ptbLogo.TabStop = false;
            // 
            // ptbImagem
            // 
            ptbImagem.ImageLocation = "";
            ptbImagem.Location = new Point(443, 124);
            ptbImagem.Margin = new Padding(3, 2, 3, 2);
            ptbImagem.Name = "ptbImagem";
            ptbImagem.Size = new Size(360, 126);
            ptbImagem.TabIndex = 2;
            ptbImagem.TabStop = false;
            ptbImagem.UseWaitCursor = true;
            // 
            // lblTexto
            // 
            lblTexto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblTexto.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTexto.ForeColor = Color.FromArgb(11, 16, 22);
            lblTexto.Location = new Point(240, 262);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(769, 48);
            lblTexto.TabIndex = 3;
            lblTexto.Text = "O que queres anunciar?";
            lblTexto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTexto2
            // 
            btnTexto2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnTexto2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTexto2.ForeColor = Color.FromArgb(48, 59, 72);
            btnTexto2.Location = new Point(137, 310);
            btnTexto2.Name = "btnTexto2";
            btnTexto2.Size = new Size(986, 87);
            btnTexto2.TabIndex = 4;
            btnTexto2.Text = resources.GetString("btnTexto2.Text");
            btnTexto2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtBarraPesquisa
            // 
            txtBarraPesquisa.BackColor = Color.FromArgb(249, 251, 253);
            txtBarraPesquisa.BorderStyle = BorderStyle.FixedSingle;
            txtBarraPesquisa.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBarraPesquisa.ForeColor = Color.FromArgb(11, 16, 22);
            txtBarraPesquisa.Location = new Point(64, 428);
            txtBarraPesquisa.Margin = new Padding(3, 2, 3, 2);
            txtBarraPesquisa.Multiline = true;
            txtBarraPesquisa.Name = "txtBarraPesquisa";
            txtBarraPesquisa.PlaceholderText = "p. ex. \"Quarto para arrendar nos Anjos\"";
            txtBarraPesquisa.Size = new Size(970, 54);
            txtBarraPesquisa.TabIndex = 5;
            // 
            // btnPesquisar
            // 
            btnPesquisar.BackColor = Color.FromArgb(11, 16, 22);
            btnPesquisar.FlatAppearance.BorderSize = 0;
            btnPesquisar.FlatStyle = FlatStyle.Flat;
            btnPesquisar.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPesquisar.ForeColor = Color.White;
            btnPesquisar.Location = new Point(1054, 428);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(135, 54);
            btnPesquisar.TabIndex = 6;
            btnPesquisar.Text = "Continuar";
            btnPesquisar.UseVisualStyleBackColor = false;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // lblAnunciarDesignerLogo
            // 
            lblAnunciarDesignerLogo.BackColor = Color.White;
            lblAnunciarDesignerLogo.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnunciarDesignerLogo.ForeColor = Color.FromArgb(11, 16, 22);
            lblAnunciarDesignerLogo.Location = new Point(24, 18);
            lblAnunciarDesignerLogo.Name = "lblAnunciarDesignerLogo";
            lblAnunciarDesignerLogo.Size = new Size(150, 74);
            lblAnunciarDesignerLogo.TabIndex = 7;
            lblAnunciarDesignerLogo.Text = "STAP";
            lblAnunciarDesignerLogo.TextAlign = ContentAlignment.MiddleLeft;
            lblAnunciarDesignerLogo.Click += lblAnunciarDesignerLogo_Click;
            // 
            // txtAnunciarHeaderSearch
            // 
            txtAnunciarHeaderSearch.BackColor = Color.FromArgb(249, 251, 253);
            txtAnunciarHeaderSearch.BorderStyle = BorderStyle.FixedSingle;
            txtAnunciarHeaderSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAnunciarHeaderSearch.ForeColor = Color.FromArgb(11, 16, 22);
            txtAnunciarHeaderSearch.Location = new Point(215, 34);
            txtAnunciarHeaderSearch.Name = "txtAnunciarHeaderSearch";
            txtAnunciarHeaderSearch.PlaceholderText = "O que procuras?";
            txtAnunciarHeaderSearch.Size = new Size(420, 26);
            txtAnunciarHeaderSearch.TabIndex = 8;
            // 
            // btnAnunciarHeaderSearch
            // 
            btnAnunciarHeaderSearch.BackColor = Color.FromArgb(249, 251, 253);
            btnAnunciarHeaderSearch.FlatAppearance.BorderColor = Color.FromArgb(216, 224, 232);
            btnAnunciarHeaderSearch.FlatStyle = FlatStyle.Flat;
            btnAnunciarHeaderSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnunciarHeaderSearch.ForeColor = Color.FromArgb(11, 16, 22);
            btnAnunciarHeaderSearch.Location = new Point(648, 34);
            btnAnunciarHeaderSearch.Name = "btnAnunciarHeaderSearch";
            btnAnunciarHeaderSearch.Size = new Size(128, 38);
            btnAnunciarHeaderSearch.TabIndex = 9;
            btnAnunciarHeaderSearch.Text = "Pesquisar";
            btnAnunciarHeaderSearch.UseVisualStyleBackColor = false;
            // 
            // btnAnunciarHeaderAccount
            // 
            btnAnunciarHeaderAccount.BackColor = Color.FromArgb(249, 251, 253);
            btnAnunciarHeaderAccount.FlatAppearance.BorderColor = Color.FromArgb(216, 224, 232);
            btnAnunciarHeaderAccount.FlatStyle = FlatStyle.Flat;
            btnAnunciarHeaderAccount.Location = new Point(802, 27);
            btnAnunciarHeaderAccount.Name = "btnAnunciarHeaderAccount";
            btnAnunciarHeaderAccount.Size = new Size(54, 52);
            btnAnunciarHeaderAccount.TabIndex = 10;
            btnAnunciarHeaderAccount.Text = "👤";
            btnAnunciarHeaderAccount.UseVisualStyleBackColor = false;
            btnAnunciarHeaderAccount.Click += btnAnunciarHeaderAccount_Click;
            // 
            // btnAnunciarHeaderSell
            // 
            btnAnunciarHeaderSell.BackColor = Color.FromArgb(11, 16, 22);
            btnAnunciarHeaderSell.FlatAppearance.BorderSize = 0;
            btnAnunciarHeaderSell.FlatStyle = FlatStyle.Flat;
            btnAnunciarHeaderSell.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnunciarHeaderSell.ForeColor = Color.White;
            btnAnunciarHeaderSell.Location = new Point(884, 27);
            btnAnunciarHeaderSell.Name = "btnAnunciarHeaderSell";
            btnAnunciarHeaderSell.Size = new Size(260, 52);
            btnAnunciarHeaderSell.TabIndex = 11;
            btnAnunciarHeaderSell.Text = "Anunciar e Vender";
            btnAnunciarHeaderSell.UseVisualStyleBackColor = false;
            btnAnunciarHeaderSell.Click += btnAnunciarHeaderSell_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(64, 484);
            label1.Name = "label1";
            label1.Size = new Size(189, 15);
            label1.TabIndex = 18;
            label1.Text = "Introduz pelo menos 16 caracteres";
            // 
            // Anunciar
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1249, 621);
            Controls.Add(label1);
            Controls.Add(btnAnunciarHeaderSell);
            Controls.Add(btnAnunciarHeaderAccount);
            Controls.Add(btnAnunciarHeaderSearch);
            Controls.Add(txtAnunciarHeaderSearch);
            Controls.Add(lblAnunciarDesignerLogo);
            Controls.Add(btnPesquisar);
            Controls.Add(txtBarraPesquisa);
            Controls.Add(btnTexto2);
            Controls.Add(lblTexto);
            Controls.Add(ptbImagem);
            Controls.Add(ptbLogo);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(980, 620);
            Name = "Anunciar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Anunciar";
            ((System.ComponentModel.ISupportInitialize)ptbLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbImagem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox ptbLogo;
		private PictureBox ptbImagem;
		private Label lblTexto;
		private Label btnTexto2;
		private TextBox txtBarraPesquisa;
        private Button btnPesquisar;
        private Label lblAnunciarDesignerLogo;
        private TextBox txtAnunciarHeaderSearch;
        private Button btnAnunciarHeaderSearch;
        private Button btnAnunciarHeaderAccount;
        private Button btnAnunciarHeaderSell;
        private Label label1;
    }
}
