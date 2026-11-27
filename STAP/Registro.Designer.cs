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
            pnlCard = new Controles.StapCard();
            ptbLogoApp = new Controles.StapLogo();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblUserName = new Label();
            frmUserName = new Controles.StapInputFrame();
            txtUserName = new TextBox();
            lblPassWord = new Label();
            btnMostrarPassword = new Controles.StapButton();
            frmPassWord = new Controles.StapInputFrame();
            txtPassWord = new TextBox();
            lblConfirmar = new Label();
            frmConfirmar = new Controles.StapInputFrame();
            txtConfirmar = new TextBox();
            lblErro = new Label();
            btnCriarConta = new Controles.StapButton();
            lblEntrarConta = new Label();
            btnLogin = new Controles.StapButton();
            pnlCard.SuspendLayout();
            frmUserName.SuspendLayout();
            frmPassWord.SuspendLayout();
            frmConfirmar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.Controls.Add(ptbLogoApp);
            pnlCard.Controls.Add(lblTitulo);
            pnlCard.Controls.Add(lblSubtitulo);
            pnlCard.Controls.Add(lblUserName);
            pnlCard.Controls.Add(frmUserName);
            pnlCard.Controls.Add(lblPassWord);
            pnlCard.Controls.Add(btnMostrarPassword);
            pnlCard.Controls.Add(frmPassWord);
            pnlCard.Controls.Add(lblConfirmar);
            pnlCard.Controls.Add(frmConfirmar);
            pnlCard.Controls.Add(lblErro);
            pnlCard.Controls.Add(btnCriarConta);
            pnlCard.Controls.Add(lblEntrarConta);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.BackColor = Color.White;
            pnlCard.Location = new Point(311, 18);
            pnlCard.Name = "pnlCard";
            pnlCard.Shadow = 10;
            pnlCard.Size = new Size(460, 608);
            // 
            // ptbLogoApp
            // 
            ptbLogoApp.BackColor = Color.White;
            ptbLogoApp.Centered = true;
            ptbLogoApp.Location = new Point(138, 40);
            ptbLogoApp.Name = "ptbLogoApp";
            ptbLogoApp.Size = new Size(184, 64);
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(11, 16, 22);
            lblTitulo.Location = new Point(58, 112);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(344, 40);
            lblTitulo.Text = "Criar conta";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.BackColor = Color.White;
            lblSubtitulo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 113, 128);
            lblSubtitulo.Location = new Point(58, 152);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(344, 24);
            lblSubtitulo.Text = "Junta-te à comunidade STAP.";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            lblUserName.BackColor = Color.White;
            lblUserName.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.FromArgb(48, 59, 72);
            lblUserName.Location = new Point(58, 196);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(344, 22);
            lblUserName.Text = "Utilizador";
            lblUserName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmUserName
            // 
            frmUserName.Controls.Add(txtUserName);
            frmUserName.BackColor = Color.FromArgb(249, 251, 253);
            frmUserName.Icon = Controles.StapIcon.User;
            frmUserName.Location = new Point(58, 222);
            frmUserName.Name = "frmUserName";
            frmUserName.Size = new Size(344, 44);
            frmUserName.TabIndex = 1;
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.FromArgb(249, 251, 253);
            txtUserName.BorderStyle = BorderStyle.None;
            txtUserName.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserName.ForeColor = Color.FromArgb(11, 16, 22);
            txtUserName.Location = new Point(42, 10);
            txtUserName.MaxLength = 120;
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "O teu nome de utilizador";
            txtUserName.Size = new Size(288, 24);
            txtUserName.TabIndex = 0;
            // 
            // lblPassWord
            // 
            lblPassWord.BackColor = Color.White;
            lblPassWord.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassWord.ForeColor = Color.FromArgb(48, 59, 72);
            lblPassWord.Location = new Point(58, 280);
            lblPassWord.Name = "lblPassWord";
            lblPassWord.Size = new Size(250, 22);
            lblPassWord.Text = "Palavra-passe";
            lblPassWord.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnMostrarPassword
            // 
            btnMostrarPassword.Cursor = Cursors.Hand;
            btnMostrarPassword.FlatStyle = FlatStyle.Flat;
            btnMostrarPassword.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMostrarPassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMostrarPassword.Kind = Controles.StapButtonKind.Link;
            btnMostrarPassword.Location = new Point(318, 277);
            btnMostrarPassword.Name = "btnMostrarPassword";
            btnMostrarPassword.Size = new Size(84, 26);
            btnMostrarPassword.TabStop = false;
            btnMostrarPassword.Text = "Mostrar";
            btnMostrarPassword.UseVisualStyleBackColor = false;
            btnMostrarPassword.Click += btnMostrarPassword_Click;
            // 
            // frmPassWord
            // 
            frmPassWord.Controls.Add(txtPassWord);
            frmPassWord.BackColor = Color.FromArgb(249, 251, 253);
            frmPassWord.Icon = Controles.StapIcon.Lock;
            frmPassWord.Location = new Point(58, 306);
            frmPassWord.Name = "frmPassWord";
            frmPassWord.Size = new Size(344, 44);
            frmPassWord.TabIndex = 2;
            // 
            // txtPassWord
            // 
            txtPassWord.BackColor = Color.FromArgb(249, 251, 253);
            txtPassWord.BorderStyle = BorderStyle.None;
            txtPassWord.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassWord.ForeColor = Color.FromArgb(11, 16, 22);
            txtPassWord.Location = new Point(42, 10);
            txtPassWord.MaxLength = 120;
            txtPassWord.Name = "txtPassWord";
            txtPassWord.PlaceholderText = "Mínimo de 6 caracteres";
            txtPassWord.Size = new Size(288, 24);
            txtPassWord.TabIndex = 0;
            txtPassWord.UseSystemPasswordChar = true;
            // 
            // lblConfirmar
            // 
            lblConfirmar.BackColor = Color.White;
            lblConfirmar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmar.ForeColor = Color.FromArgb(48, 59, 72);
            lblConfirmar.Location = new Point(58, 364);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(344, 22);
            lblConfirmar.Text = "Confirmar palavra-passe";
            lblConfirmar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmConfirmar
            // 
            frmConfirmar.Controls.Add(txtConfirmar);
            frmConfirmar.BackColor = Color.FromArgb(249, 251, 253);
            frmConfirmar.Icon = Controles.StapIcon.Lock;
            frmConfirmar.Location = new Point(58, 390);
            frmConfirmar.Name = "frmConfirmar";
            frmConfirmar.Size = new Size(344, 44);
            frmConfirmar.TabIndex = 3;
            // 
            // txtConfirmar
            // 
            txtConfirmar.BackColor = Color.FromArgb(249, 251, 253);
            txtConfirmar.BorderStyle = BorderStyle.None;
            txtConfirmar.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmar.ForeColor = Color.FromArgb(11, 16, 22);
            txtConfirmar.Location = new Point(42, 10);
            txtConfirmar.MaxLength = 120;
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.PlaceholderText = "Repete a palavra-passe";
            txtConfirmar.Size = new Size(288, 24);
            txtConfirmar.TabIndex = 0;
            txtConfirmar.UseSystemPasswordChar = true;
            // 
            // lblErro
            // 
            lblErro.BackColor = Color.White;
            lblErro.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblErro.ForeColor = Color.FromArgb(196, 54, 46);
            lblErro.Location = new Point(58, 440);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(344, 26);
            lblErro.Text = "";
            lblErro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCriarConta
            // 
            btnCriarConta.Cursor = Cursors.Hand;
            btnCriarConta.FlatStyle = FlatStyle.Flat;
            btnCriarConta.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCriarConta.Kind = Controles.StapButtonKind.Primary;
            btnCriarConta.Location = new Point(58, 468);
            btnCriarConta.Name = "btnCriarConta";
            btnCriarConta.Size = new Size(344, 46);
            btnCriarConta.TabIndex = 4;
            btnCriarConta.Text = "Criar conta";
            btnCriarConta.UseVisualStyleBackColor = false;
            btnCriarConta.Click += btnCriarConta_Click;
            // 
            // lblEntrarConta
            // 
            lblEntrarConta.BackColor = Color.White;
            lblEntrarConta.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEntrarConta.ForeColor = Color.FromArgb(100, 113, 128);
            lblEntrarConta.Location = new Point(103, 534);
            lblEntrarConta.Name = "lblEntrarConta";
            lblEntrarConta.Size = new Size(130, 34);
            lblEntrarConta.Text = "Já tens conta?";
            lblEntrarConta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnLogin
            // 
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Kind = Controles.StapButtonKind.Link;
            btnLogin.Location = new Point(233, 534);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(130, 34);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Iniciar sessão";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // Registro
            // 
            AcceptButton = btnCriarConta;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            CancelButton = btnLogin;
            ClientSize = new Size(1082, 644);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Criar conta";
            Controls.Add(pnlCard);
            Name = "Registro";
            Load += Registro_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            frmUserName.ResumeLayout(false);
            frmUserName.PerformLayout();
            frmPassWord.ResumeLayout(false);
            frmPassWord.PerformLayout();
            frmConfirmar.ResumeLayout(false);
            frmConfirmar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controles.StapCard pnlCard;
        private Controles.StapLogo ptbLogoApp;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblUserName;
        private Controles.StapInputFrame frmUserName;
        private TextBox txtUserName;
        private Label lblPassWord;
        private Controles.StapButton btnMostrarPassword;
        private Controles.StapInputFrame frmPassWord;
        private TextBox txtPassWord;
        private Label lblConfirmar;
        private Controles.StapInputFrame frmConfirmar;
        private TextBox txtConfirmar;
        private Label lblErro;
        private Controles.StapButton btnCriarConta;
        private Label lblEntrarConta;
        private Controles.StapButton btnLogin;
    }
}
