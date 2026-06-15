namespace STAP
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtUserName = new TextBox();
            lblPassWord = new Label();
            ptbLogoApp = new PictureBox();
            txtPassWord = new TextBox();
            btnCriarConta = new Button();
            btnEntrarGoogle = new Button();
            lblCriarConta = new Label();
            lblUserName = new Label();
            btnLogin = new Button();
            ((System.ComponentModel.ISupportInitialize)ptbLogoApp).BeginInit();
            SuspendLayout();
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
            txtUserName.TabIndex = 1;
            // 
            // lblPassWord
            // 
            lblPassWord.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassWord.ForeColor = Color.FromArgb(48, 59, 72);
            lblPassWord.Location = new Point(380, 325);
            lblPassWord.Name = "lblPassWord";
            lblPassWord.Size = new Size(320, 24);
            lblPassWord.TabIndex = 3;
            lblPassWord.Text = "Palavra-passe";
            // 
            // ptbLogoApp
            // 
            ptbLogoApp.Location = new Point(360, 12);
            ptbLogoApp.Name = "ptbLogoApp";
            ptbLogoApp.Size = new Size(359, 210);
            ptbLogoApp.TabIndex = 4;
            ptbLogoApp.TabStop = false;
            ptbLogoApp.Visible = false;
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
            txtPassWord.PlaceholderText = "A sua palavra-passe";
            txtPassWord.Size = new Size(322, 26);
            txtPassWord.TabIndex = 5;
            txtPassWord.UseSystemPasswordChar = true;
            // 
            // btnCriarConta
            // 
            btnCriarConta.BackColor = Color.White;
            btnCriarConta.Cursor = Cursors.Hand;
            btnCriarConta.FlatAppearance.BorderSize = 0;
            btnCriarConta.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 239, 204);
            btnCriarConta.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 248, 232);
            btnCriarConta.FlatStyle = FlatStyle.Flat;
            btnCriarConta.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCriarConta.ForeColor = Color.FromArgb(174, 124, 34);
            btnCriarConta.Location = new Point(570, 528);
            btnCriarConta.Name = "btnCriarConta";
            btnCriarConta.Size = new Size(120, 36);
            btnCriarConta.TabIndex = 6;
            btnCriarConta.Text = "Criar conta";
            btnCriarConta.UseVisualStyleBackColor = false;
            // 
            // btnEntrarGoogle
            // 
            btnEntrarGoogle.BackColor = Color.White;
            btnEntrarGoogle.Cursor = Cursors.Hand;
            btnEntrarGoogle.FlatAppearance.BorderColor = Color.FromArgb(216, 224, 232);
            btnEntrarGoogle.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 243, 247);
            btnEntrarGoogle.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 252, 253);
            btnEntrarGoogle.FlatStyle = FlatStyle.Flat;
            btnEntrarGoogle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrarGoogle.ForeColor = Color.FromArgb(11, 16, 22);
            btnEntrarGoogle.Location = new Point(380, 413);
            btnEntrarGoogle.Name = "btnEntrarGoogle";
            btnEntrarGoogle.Size = new Size(322, 44);
            btnEntrarGoogle.TabIndex = 7;
            btnEntrarGoogle.Text = "Continuar com Google";
            btnEntrarGoogle.UseVisualStyleBackColor = false;
            // 
            // lblCriarConta
            // 
            lblCriarConta.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCriarConta.ForeColor = Color.FromArgb(100, 113, 128);
            lblCriarConta.Location = new Point(398, 535);
            lblCriarConta.Name = "lblCriarConta";
            lblCriarConta.Size = new Size(176, 30);
            lblCriarConta.TabIndex = 8;
            lblCriarConta.Text = "Ainda não tens conta?";
            lblCriarConta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblUserName
            // 
            lblUserName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.FromArgb(48, 59, 72);
            lblUserName.Location = new Point(380, 235);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(320, 24);
            lblUserName.TabIndex = 9;
            lblUserName.Text = "Utilizador";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(11, 16, 22);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 8, 12);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(23, 31, 41);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(380, 467);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(322, 46);
            btnLogin.TabIndex = 10;
            btnLogin.Text = "Entrar";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // Login
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(1082, 620);
            Controls.Add(btnLogin);
            Controls.Add(lblUserName);
            Controls.Add(lblCriarConta);
            Controls.Add(btnEntrarGoogle);
            Controls.Add(btnCriarConta);
            Controls.Add(txtPassWord);
            Controls.Add(ptbLogoApp);
            Controls.Add(lblPassWord);
            Controls.Add(txtUserName);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(900, 650);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Login";
            Load += F_Load;
            ((System.ComponentModel.ISupportInitialize)ptbLogoApp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUserName;
		private Label lblPassWord;
		private PictureBox ptbLogoApp;
		private TextBox txtPassWord;
		private Button btnCriarConta;
		private Button btnEntrarGoogle;
		private Label lblCriarConta;
		private Label lblUserName;
		private Button btnLogin;
	}
}
