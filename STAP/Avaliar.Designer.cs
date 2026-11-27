namespace STAP
{
    partial class Avaliar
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
            lblPergunta = new Label();
            strEstrelas = new Controles.StapStars();
            lblEstrelasTexto = new Label();
            lblComentario = new Label();
            frmComentario = new Controles.StapInputFrame();
            txtComentario = new TextBox();
            lblMsg = new Label();
            btnCancelar = new Controles.StapButton();
            btnGuardar = new Controles.StapButton();
            pnlHeader.SuspendLayout();
            pnlSeparador.SuspendLayout();
            frmComentario.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(ptbLogo);
            pnlHeader.Controls.Add(pnlSeparador);
            pnlHeader.Controls.Add(lblCabecalho);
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
            lblCabecalho.Size = new Size(300, 44);
            lblCabecalho.Text = "Avaliar";
            lblCabecalho.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPergunta
            // 
            lblPergunta.BackColor = Color.White;
            lblPergunta.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPergunta.ForeColor = Color.FromArgb(11, 16, 22);
            lblPergunta.Location = new Point(32, 108);
            lblPergunta.Name = "lblPergunta";
            lblPergunta.Size = new Size(476, 30);
            lblPergunta.Text = "Como foi negociar com este utilizador?";
            lblPergunta.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // strEstrelas
            // 
            strEstrelas.BackColor = Color.White;
            strEstrelas.Location = new Point(32, 150);
            strEstrelas.Name = "strEstrelas";
            strEstrelas.Size = new Size(230, 40);
            strEstrelas.ValueChanged += strEstrelas_ValueChanged;
            // 
            // lblEstrelasTexto
            // 
            lblEstrelasTexto.BackColor = Color.White;
            lblEstrelasTexto.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEstrelasTexto.ForeColor = Color.FromArgb(100, 113, 128);
            lblEstrelasTexto.Location = new Point(276, 158);
            lblEstrelasTexto.Name = "lblEstrelasTexto";
            lblEstrelasTexto.Size = new Size(232, 24);
            lblEstrelasTexto.Text = "Toca nas estrelas para escolher";
            lblEstrelasTexto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblComentario
            // 
            lblComentario.BackColor = Color.White;
            lblComentario.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblComentario.ForeColor = Color.FromArgb(48, 59, 72);
            lblComentario.Location = new Point(32, 208);
            lblComentario.Name = "lblComentario";
            lblComentario.Size = new Size(476, 22);
            lblComentario.Text = "Comentário (opcional)";
            lblComentario.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmComentario
            // 
            frmComentario.Controls.Add(txtComentario);
            frmComentario.BackColor = Color.FromArgb(249, 251, 253);
            frmComentario.Location = new Point(32, 234);
            frmComentario.Name = "frmComentario";
            frmComentario.Size = new Size(476, 110);
            frmComentario.TabIndex = 1;
            // 
            // txtComentario
            // 
            txtComentario.BackColor = Color.FromArgb(249, 251, 253);
            txtComentario.BorderStyle = BorderStyle.None;
            txtComentario.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtComentario.ForeColor = Color.FromArgb(11, 16, 22);
            txtComentario.Location = new Point(14, 11);
            txtComentario.MaxLength = 400;
            txtComentario.Multiline = true;
            txtComentario.Name = "txtComentario";
            txtComentario.PlaceholderText = "Conta como correu a troca ou a venda.";
            txtComentario.Size = new Size(448, 88);
            txtComentario.TabIndex = 0;
            // 
            // lblMsg
            // 
            lblMsg.BackColor = Color.White;
            lblMsg.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMsg.ForeColor = Color.FromArgb(100, 113, 128);
            lblMsg.Location = new Point(32, 352);
            lblMsg.Name = "lblMsg";
            lblMsg.Size = new Size(476, 24);
            lblMsg.Text = "";
            lblMsg.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCancelar
            // 
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Kind = Controles.StapButtonKind.Secondary;
            btnCancelar.Location = new Point(208, 394);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 44);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Icon = Controles.StapIcon.Check;
            btnGuardar.Kind = Controles.StapButtonKind.Primary;
            btnGuardar.Location = new Point(328, 394);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(180, 44);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // Avaliar
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(540, 470);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STAP - Avaliar";
            Controls.Add(pnlHeader);
            Controls.Add(lblPergunta);
            Controls.Add(strEstrelas);
            Controls.Add(lblEstrelasTexto);
            Controls.Add(lblComentario);
            Controls.Add(frmComentario);
            Controls.Add(lblMsg);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Name = "Avaliar";
            Load += Avaliar_Load;
            pnlHeader.ResumeLayout(false);
            pnlSeparador.ResumeLayout(false);
            pnlSeparador.PerformLayout();
            frmComentario.ResumeLayout(false);
            frmComentario.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controles.StapHeader pnlHeader;
        private Controles.StapLogo ptbLogo;
        private Panel pnlSeparador;
        private Label lblCabecalho;
        private Label lblPergunta;
        private Controles.StapStars strEstrelas;
        private Label lblEstrelasTexto;
        private Label lblComentario;
        private Controles.StapInputFrame frmComentario;
        private TextBox txtComentario;
        private Label lblMsg;
        private Controles.StapButton btnCancelar;
        private Controles.StapButton btnGuardar;
    }
}
