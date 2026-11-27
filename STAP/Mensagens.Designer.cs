namespace STAP
{
    partial class Mensagens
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
            btnVoltar = new Controles.StapButton();
            pnlConversas = new Controles.StapCard();
            lblConversasTitulo = new Label();
            lblSemConversas = new Label();
            flpConversas = new FlowLayoutPanel();
            pnlChat = new Controles.StapCard();
            lblChatNome = new Label();
            lblChatAnuncio = new Label();
            btnAvaliar = new Controles.StapButton();
            btnVerAnuncio = new Controles.StapButton();
            pnlDivisorChat = new Panel();
            lblChatVazio = new Label();
            flpMensagens = new FlowLayoutPanel();
            frmMensagem = new Controles.StapInputFrame();
            txtMensagem = new TextBox();
            btnEnviar = new Controles.StapButton();
            pnlHeader.SuspendLayout();
            pnlSeparador.SuspendLayout();
            pnlConversas.SuspendLayout();
            flpConversas.SuspendLayout();
            pnlChat.SuspendLayout();
            pnlDivisorChat.SuspendLayout();
            flpMensagens.SuspendLayout();
            frmMensagem.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(ptbLogo);
            pnlHeader.Controls.Add(pnlSeparador);
            pnlHeader.Controls.Add(lblCabecalho);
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
            lblCabecalho.Text = "Mensagens";
            lblCabecalho.TextAlign = ContentAlignment.MiddleLeft;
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
            // pnlConversas
            // 
            pnlConversas.Controls.Add(lblConversasTitulo);
            pnlConversas.Controls.Add(lblSemConversas);
            pnlConversas.Controls.Add(flpConversas);
            pnlConversas.BackColor = Color.White;
            pnlConversas.Location = new Point(32, 112);
            pnlConversas.Name = "pnlConversas";
            pnlConversas.Size = new Size(340, 584);
            // 
            // lblConversasTitulo
            // 
            lblConversasTitulo.BackColor = Color.White;
            lblConversasTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConversasTitulo.ForeColor = Color.FromArgb(11, 16, 22);
            lblConversasTitulo.Location = new Point(20, 18);
            lblConversasTitulo.Name = "lblConversasTitulo";
            lblConversasTitulo.Size = new Size(300, 28);
            lblConversasTitulo.Text = "Conversas";
            lblConversasTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSemConversas
            // 
            lblSemConversas.BackColor = Color.White;
            lblSemConversas.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSemConversas.ForeColor = Color.FromArgb(100, 113, 128);
            lblSemConversas.Location = new Point(20, 200);
            lblSemConversas.Name = "lblSemConversas";
            lblSemConversas.Size = new Size(300, 80);
            lblSemConversas.Text = "Ainda não tens conversas.\r\nAbre um anúncio e carrega em “Enviar mensagem”.";
            lblSemConversas.TextAlign = ContentAlignment.MiddleCenter;
            lblSemConversas.Visible = false;
            // 
            // flpConversas
            // 
            flpConversas.AutoScroll = true;
            flpConversas.BackColor = Color.White;
            flpConversas.FlowDirection = FlowDirection.TopDown;
            flpConversas.Location = new Point(12, 56);
            flpConversas.Name = "flpConversas";
            flpConversas.Size = new Size(316, 512);
            flpConversas.WrapContents = false;
            // 
            // pnlChat
            // 
            pnlChat.Controls.Add(lblChatNome);
            pnlChat.Controls.Add(lblChatAnuncio);
            pnlChat.Controls.Add(btnAvaliar);
            pnlChat.Controls.Add(btnVerAnuncio);
            pnlChat.Controls.Add(pnlDivisorChat);
            pnlChat.Controls.Add(lblChatVazio);
            pnlChat.Controls.Add(flpMensagens);
            pnlChat.Controls.Add(frmMensagem);
            pnlChat.Controls.Add(btnEnviar);
            pnlChat.BackColor = Color.White;
            pnlChat.Location = new Point(392, 112);
            pnlChat.Name = "pnlChat";
            pnlChat.Size = new Size(676, 584);
            // 
            // lblChatNome
            // 
            lblChatNome.BackColor = Color.White;
            lblChatNome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChatNome.ForeColor = Color.FromArgb(11, 16, 22);
            lblChatNome.Location = new Point(24, 16);
            lblChatNome.Name = "lblChatNome";
            lblChatNome.Size = new Size(420, 28);
            lblChatNome.Text = "Escolhe uma conversa";
            lblChatNome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChatAnuncio
            // 
            lblChatAnuncio.BackColor = Color.White;
            lblChatAnuncio.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChatAnuncio.ForeColor = Color.FromArgb(174, 124, 34);
            lblChatAnuncio.Location = new Point(24, 44);
            lblChatAnuncio.Name = "lblChatAnuncio";
            lblChatAnuncio.Size = new Size(420, 22);
            lblChatAnuncio.Text = "";
            lblChatAnuncio.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAvaliar
            // 
            btnAvaliar.Cursor = Cursors.Hand;
            btnAvaliar.FlatStyle = FlatStyle.Flat;
            btnAvaliar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAvaliar.Icon = Controles.StapIcon.Star;
            btnAvaliar.Kind = Controles.StapButtonKind.Link;
            btnAvaliar.Location = new Point(448, 22);
            btnAvaliar.Name = "btnAvaliar";
            btnAvaliar.Size = new Size(96, 34);
            btnAvaliar.Text = "Avaliar";
            btnAvaliar.UseVisualStyleBackColor = false;
            btnAvaliar.Visible = false;
            btnAvaliar.Click += btnAvaliar_Click;
            // 
            // btnVerAnuncio
            // 
            btnVerAnuncio.Cursor = Cursors.Hand;
            btnVerAnuncio.FlatStyle = FlatStyle.Flat;
            btnVerAnuncio.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerAnuncio.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerAnuncio.Kind = Controles.StapButtonKind.Secondary;
            btnVerAnuncio.Location = new Point(552, 20);
            btnVerAnuncio.Name = "btnVerAnuncio";
            btnVerAnuncio.Size = new Size(100, 38);
            btnVerAnuncio.Text = "Ver anúncio";
            btnVerAnuncio.UseVisualStyleBackColor = false;
            btnVerAnuncio.Visible = false;
            btnVerAnuncio.Click += btnVerAnuncio_Click;
            // 
            // pnlDivisorChat
            // 
            pnlDivisorChat.BackColor = Color.FromArgb(232, 237, 242);
            pnlDivisorChat.Location = new Point(24, 78);
            pnlDivisorChat.Name = "pnlDivisorChat";
            pnlDivisorChat.Size = new Size(628, 1);
            // 
            // lblChatVazio
            // 
            lblChatVazio.BackColor = Color.White;
            lblChatVazio.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChatVazio.ForeColor = Color.FromArgb(100, 113, 128);
            lblChatVazio.Location = new Point(24, 240);
            lblChatVazio.Name = "lblChatVazio";
            lblChatVazio.Size = new Size(628, 60);
            lblChatVazio.Text = "As mensagens aparecem aqui.";
            lblChatVazio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpMensagens
            // 
            flpMensagens.AutoScroll = true;
            flpMensagens.BackColor = Color.White;
            flpMensagens.FlowDirection = FlowDirection.TopDown;
            flpMensagens.Location = new Point(16, 88);
            flpMensagens.Name = "flpMensagens";
            flpMensagens.Padding = new Padding(8, 4, 8, 4);
            flpMensagens.Size = new Size(644, 412);
            flpMensagens.WrapContents = false;
            // 
            // frmMensagem
            // 
            frmMensagem.Controls.Add(txtMensagem);
            frmMensagem.BackColor = Color.FromArgb(249, 251, 253);
            frmMensagem.Location = new Point(24, 516);
            frmMensagem.Name = "frmMensagem";
            frmMensagem.Size = new Size(520, 48);
            frmMensagem.TabIndex = 1;
            // 
            // txtMensagem
            // 
            txtMensagem.BackColor = Color.FromArgb(249, 251, 253);
            txtMensagem.BorderStyle = BorderStyle.None;
            txtMensagem.Enabled = false;
            txtMensagem.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMensagem.ForeColor = Color.FromArgb(11, 16, 22);
            txtMensagem.Location = new Point(14, 12);
            txtMensagem.MaxLength = 1000;
            txtMensagem.Name = "txtMensagem";
            txtMensagem.PlaceholderText = "Escreve uma mensagem…";
            txtMensagem.Size = new Size(492, 24);
            txtMensagem.TabIndex = 0;
            // 
            // btnEnviar
            // 
            btnEnviar.Cursor = Cursors.Hand;
            btnEnviar.Enabled = false;
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnviar.Icon = Controles.StapIcon.Send;
            btnEnviar.Kind = Controles.StapButtonKind.Primary;
            btnEnviar.Location = new Point(556, 516);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(96, 48);
            btnEnviar.TabIndex = 2;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // Mensagens
            // 
            AcceptButton = btnEnviar;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            CancelButton = btnVoltar;
            ClientSize = new Size(1100, 720);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Mensagens";
            Controls.Add(pnlHeader);
            Controls.Add(pnlConversas);
            Controls.Add(pnlChat);
            Name = "Mensagens";
            Load += Mensagens_Load;
            pnlHeader.ResumeLayout(false);
            pnlSeparador.ResumeLayout(false);
            pnlSeparador.PerformLayout();
            pnlConversas.ResumeLayout(false);
            pnlConversas.PerformLayout();
            flpConversas.ResumeLayout(false);
            flpConversas.PerformLayout();
            pnlChat.ResumeLayout(false);
            pnlChat.PerformLayout();
            pnlDivisorChat.ResumeLayout(false);
            pnlDivisorChat.PerformLayout();
            flpMensagens.ResumeLayout(false);
            flpMensagens.PerformLayout();
            frmMensagem.ResumeLayout(false);
            frmMensagem.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controles.StapHeader pnlHeader;
        private Controles.StapLogo ptbLogo;
        private Panel pnlSeparador;
        private Label lblCabecalho;
        private Controles.StapButton btnVoltar;
        private Controles.StapCard pnlConversas;
        private Label lblConversasTitulo;
        private Label lblSemConversas;
        private FlowLayoutPanel flpConversas;
        private Controles.StapCard pnlChat;
        private Label lblChatNome;
        private Label lblChatAnuncio;
        private Controles.StapButton btnAvaliar;
        private Controles.StapButton btnVerAnuncio;
        private Panel pnlDivisorChat;
        private Label lblChatVazio;
        private FlowLayoutPanel flpMensagens;
        private Controles.StapInputFrame frmMensagem;
        private TextBox txtMensagem;
        private Controles.StapButton btnEnviar;
    }
}
