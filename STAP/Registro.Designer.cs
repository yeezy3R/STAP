namespace STAP
{
	partial class Registro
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
            lblUserName = new Label();
            lblEntrarConta = new Label();
            btnCriarGoogle = new Button();
            btnCriarConta = new Button();
            txtPassWord = new TextBox();
            ptbLogoApp = new PictureBox();
            lblPassWord = new Label();
            txtUserName = new TextBox();
            btnLogin = new Button();
            ((System.ComponentModel.ISupportInitialize)ptbLogoApp).BeginInit();
            SuspendLayout();
            // 
            // lblUserName
            // 
            lblUserName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.FromArgb(48, 59, 72);
            lblUserName.Location = new Point(380, 235);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(320, 24);
            lblUserName.TabIndex = 17;
            lblUserName.Text = "Utilizador";
            // 
            // lblEntrarConta
            // 
            lblEntrarConta.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEntrarConta.ForeColor = Color.FromArgb(100, 113, 128);
            lblEntrarConta.Location = new Point(430, 535);
            lblEntrarConta.Name = "lblEntrarConta";
            lblEntrarConta.Size = new Size(138, 30);
            lblEntrarConta.TabIndex = 16;
            lblEntrarConta.Text = "Já tens conta?";
            lblEntrarConta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCriarGoogle
            // 
            btnCriarGoogle.BackColor = Color.White;
            btnCriarGoogle.Cursor = Cursors.Hand;
            btnCriarGoogle.FlatAppearance.BorderColor = Color.FromArgb(216, 224, 232);
            btnCriarGoogle.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 243, 247);
            btnCriarGoogle.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 252, 253);
            btnCriarGoogle.FlatStyle = FlatStyle.Flat;
            btnCriarGoogle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCriarGoogle.ForeColor = Color.FromArgb(11, 16, 22);
            btnCriarGoogle.Location = new Point(380, 413);
            btnCriarGoogle.Name = "btnCriarGoogle";
            btnCriarGoogle.Size = new Size(322, 44);
            btnCriarGoogle.TabIndex = 15;
            btnCriarGoogle.Text = "Criar com Google";
            btnCriarGoogle.UseVisualStyleBackColor = false;
            // 
            // btnCriarConta
            // 
            btnCriarConta.BackColor = Color.FromArgb(11, 16, 22);
            btnCriarConta.Cursor = Cursors.Hand;
            btnCriarConta.FlatAppearance.BorderSize = 0;
            btnCriarConta.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 8, 12);
            btnCriarConta.FlatAppearance.MouseOverBackColor = Color.FromArgb(23, 31, 41);
            btnCriarConta.FlatStyle = FlatStyle.Flat;
            btnCriarConta.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCriarConta.ForeColor = Color.White;
            btnCriarConta.Location = new Point(380, 467);
            btnCriarConta.Name = "btnCriarConta";
            btnCriarConta.Size = new Size(322, 46);
            btnCriarConta.TabIndex = 14;
            btnCriarConta.Text = "Criar conta";
            btnCriarConta.UseVisualStyleBackColor = false;
            btnCriarConta.Click += btnCriarConta_Click;
            // 
            // txtPassWord
            // 
            txtPassWord.BackColor = Color.FromArgb(249, 251, 253);
            txtPassWord.BorderStyle = BorderStyle.FixedSingle;
            txtPassWord.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassWord.ForeColor = Color.FromArgb(11, 16, 22);
            txtPassWord.Location = new Point(380, 353);
            txtPassWord.MaxLength = 120;
            txtPassWord.Name = "txtPassWord";
            txtPassWord.PlaceholderText = "Crie uma palavra-passe";
            txtPassWord.Size = new Size(322, 26);
            txtPassWord.TabIndex = 13;
            txtPassWord.UseSystemPasswordChar = true;
            // 
            // ptbLogoApp
            // 
            ptbLogoApp.Location = new Point(365, 46);
            ptbLogoApp.Name = "ptbLogoApp";
            ptbLogoApp.Size = new Size(359, 210);
            ptbLogoApp.TabIndex = 12;
            ptbLogoApp.TabStop = false;
            ptbLogoApp.Visible = false;
            // 
            // lblPassWord
            // 
            lblPassWord.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassWord.ForeColor = Color.FromArgb(48, 59, 72);
            lblPassWord.Location = new Point(380, 325);
            lblPassWord.Name = "lblPassWord";
            lblPassWord.Size = new Size(320, 24);
            lblPassWord.TabIndex = 11;
            lblPassWord.Text = "Palavra-passe";
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.FromArgb(249, 251, 253);
            txtUserName.BorderStyle = BorderStyle.FixedSingle;
            txtUserName.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserName.ForeColor = Color.FromArgb(11, 16, 22);
            txtUserName.Location = new Point(380, 263);
            txtUserName.MaxLength = 120;
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "Email ou utilizador";
            txtUserName.Size = new Size(322, 26);
            txtUserName.TabIndex = 10;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 239, 204);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 248, 232);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.FromArgb(174, 124, 34);
            btnLogin.Location = new Point(562, 528);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(130, 36);
            btnLogin.TabIndex = 18;
            btnLogin.Text = "Ir para login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // Registro
            // 
            AcceptButton = btnCriarConta;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(1082, 620);
            Controls.Add(btnLogin);
            Controls.Add(lblUserName);
            Controls.Add(lblEntrarConta);
            Controls.Add(btnCriarGoogle);
            Controls.Add(btnCriarConta);
            Controls.Add(txtPassWord);
            Controls.Add(ptbLogoApp);
            Controls.Add(lblPassWord);
            Controls.Add(txtUserName);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(900, 650);
            Name = "Registro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Criar conta";
            Load += Registro_Load;
            ((System.ComponentModel.ISupportInitialize)ptbLogoApp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUserName;
		private Label lblEntrarConta;
		private Button btnCriarGoogle;
		private Button btnCriarConta;
		private TextBox txtPassWord;
		private PictureBox ptbLogoApp;
		private Label lblPassWord;
		private TextBox txtUserName;
		private Button btnLogin;
	}
}
