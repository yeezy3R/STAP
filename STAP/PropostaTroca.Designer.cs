namespace STAP
{
    partial class PropostaTroca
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
            btnCancelar = new Controles.StapButton();
            lblAlvo = new Label();
            lblInstrucoes = new Label();
            lblSemAnuncios = new Label();
            flpMeusAnuncios = new FlowLayoutPanel();
            lblMensagem = new Label();
            frmMensagem = new Controles.StapInputFrame();
            txtMensagem = new TextBox();
            lblEscolhido = new Label();
            btnEnviar = new Controles.StapButton();
            pnlHeader.SuspendLayout();
            pnlSeparador.SuspendLayout();
            flpMeusAnuncios.SuspendLayout();
            frmMensagem.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(ptbLogo);
            pnlHeader.Controls.Add(pnlSeparador);
            pnlHeader.Controls.Add(lblCabecalho);
            pnlHeader.Controls.Add(btnCancelar);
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
            lblCabecalho.Text = "Propor troca";
            lblCabecalho.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCancelar
            // 
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Icon = Controles.StapIcon.ArrowLeft;
            btnCancelar.Kind = Controles.StapButtonKind.Secondary;
            btnCancelar.Location = new Point(788, 22);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(120, 44);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblAlvo
            // 
            lblAlvo.BackColor = Color.White;
            lblAlvo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlvo.ForeColor = Color.FromArgb(11, 16, 22);
            lblAlvo.Location = new Point(32, 104);
            lblAlvo.Name = "lblAlvo";
            lblAlvo.Size = new Size(876, 32);
            lblAlvo.Text = "Queres trocar por “Título do anúncio”";
            lblAlvo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInstrucoes
            // 
            lblInstrucoes.BackColor = Color.White;
            lblInstrucoes.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstrucoes.ForeColor = Color.FromArgb(100, 113, 128);
            lblInstrucoes.Location = new Point(32, 138);
            lblInstrucoes.Name = "lblInstrucoes";
            lblInstrucoes.Size = new Size(876, 24);
            lblInstrucoes.Text = "Escolhe um dos teus anúncios para oferecer em troca:";
            lblInstrucoes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSemAnuncios
            // 
            lblSemAnuncios.BackColor = Color.White;
            lblSemAnuncios.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSemAnuncios.ForeColor = Color.FromArgb(100, 113, 128);
            lblSemAnuncios.Location = new Point(32, 250);
            lblSemAnuncios.Name = "lblSemAnuncios";
            lblSemAnuncios.Size = new Size(876, 80);
            lblSemAnuncios.Text = "Ainda não tens anúncios para oferecer.\r\nPublica primeiro o que queres trocar.";
            lblSemAnuncios.TextAlign = ContentAlignment.MiddleCenter;
            lblSemAnuncios.Visible = false;
            // 
            // flpMeusAnuncios
            // 
            flpMeusAnuncios.AutoScroll = true;
            flpMeusAnuncios.BackColor = Color.White;
            flpMeusAnuncios.Location = new Point(24, 170);
            flpMeusAnuncios.Name = "flpMeusAnuncios";
            flpMeusAnuncios.Size = new Size(892, 330);
            // 
            // lblMensagem
            // 
            lblMensagem.BackColor = Color.White;
            lblMensagem.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensagem.ForeColor = Color.FromArgb(48, 59, 72);
            lblMensagem.Location = new Point(32, 512);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(876, 22);
            lblMensagem.Text = "Mensagem (opcional)";
            lblMensagem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmMensagem
            // 
            frmMensagem.Controls.Add(txtMensagem);
            frmMensagem.BackColor = Color.FromArgb(249, 251, 253);
            frmMensagem.Location = new Point(32, 538);
            frmMensagem.Name = "frmMensagem";
            frmMensagem.Size = new Size(876, 60);
            frmMensagem.TabIndex = 2;
            // 
            // txtMensagem
            // 
            txtMensagem.BackColor = Color.FromArgb(249, 251, 253);
            txtMensagem.BorderStyle = BorderStyle.None;
            txtMensagem.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMensagem.ForeColor = Color.FromArgb(11, 16, 22);
            txtMensagem.Location = new Point(14, 11);
            txtMensagem.MaxLength = 500;
            txtMensagem.Multiline = true;
            txtMensagem.Name = "txtMensagem";
            txtMensagem.PlaceholderText = "p. ex. Está como nova, posso entregar na escola.";
            txtMensagem.Size = new Size(848, 38);
            txtMensagem.TabIndex = 0;
            // 
            // lblEscolhido
            // 
            lblEscolhido.BackColor = Color.White;
            lblEscolhido.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEscolhido.ForeColor = Color.FromArgb(100, 113, 128);
            lblEscolhido.Location = new Point(32, 616);
            lblEscolhido.Name = "lblEscolhido";
            lblEscolhido.Size = new Size(600, 44);
            lblEscolhido.Text = "Nenhum anúncio escolhido";
            lblEscolhido.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnEnviar
            // 
            btnEnviar.Cursor = Cursors.Hand;
            btnEnviar.Enabled = false;
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnviar.Icon = Controles.StapIcon.Swap;
            btnEnviar.Kind = Controles.StapButtonKind.Primary;
            btnEnviar.Location = new Point(708, 616);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(200, 44);
            btnEnviar.TabIndex = 3;
            btnEnviar.Text = "Enviar proposta";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // PropostaTroca
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(940, 684);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Propor troca";
            Controls.Add(pnlHeader);
            Controls.Add(lblAlvo);
            Controls.Add(lblInstrucoes);
            Controls.Add(lblSemAnuncios);
            Controls.Add(flpMeusAnuncios);
            Controls.Add(lblMensagem);
            Controls.Add(frmMensagem);
            Controls.Add(lblEscolhido);
            Controls.Add(btnEnviar);
            Name = "PropostaTroca";
            Load += PropostaTroca_Load;
            pnlHeader.ResumeLayout(false);
            pnlSeparador.ResumeLayout(false);
            pnlSeparador.PerformLayout();
            flpMeusAnuncios.ResumeLayout(false);
            flpMeusAnuncios.PerformLayout();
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
        private Controles.StapButton btnCancelar;
        private Label lblAlvo;
        private Label lblInstrucoes;
        private Label lblSemAnuncios;
        private FlowLayoutPanel flpMeusAnuncios;
        private Label lblMensagem;
        private Controles.StapInputFrame frmMensagem;
        private TextBox txtMensagem;
        private Label lblEscolhido;
        private Controles.StapButton btnEnviar;
    }
}
