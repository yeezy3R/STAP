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
			ptbLogo = new PictureBox();
			txtPesquisa = new TextBox();
			btnAnunciarVender = new Button();
			btnEntrarRegistro = new Button();
			btnPesquisar = new Button();
			label1 = new Label();
			((System.ComponentModel.ISupportInitialize)ptbLogo).BeginInit();
			SuspendLayout();
			// 
			// ptbLogo
			// 
			ptbLogo.Location = new Point(21, 12);
			ptbLogo.Name = "ptbLogo";
			ptbLogo.Size = new Size(125, 62);
			ptbLogo.TabIndex = 0;
			ptbLogo.TabStop = false;
			// 
			// txtPesquisa
			// 
			txtPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			txtPesquisa.Location = new Point(166, 29);
			txtPesquisa.Multiline = true;
			txtPesquisa.Name = "txtPesquisa";
			txtPesquisa.Size = new Size(503, 38);
			txtPesquisa.TabIndex = 1;
			txtPesquisa.Text = "O que procuras?";
			// 
			// btnAnunciarVender
			// 
			btnAnunciarVender.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnAnunciarVender.Location = new Point(939, 12);
			btnAnunciarVender.Name = "btnAnunciarVender";
			btnAnunciarVender.Size = new Size(295, 62);
			btnAnunciarVender.TabIndex = 3;
			btnAnunciarVender.Text = "Anunciar e Vender";
			btnAnunciarVender.UseVisualStyleBackColor = true;
			// 
			// btnEntrarRegistro
			// 
			btnEntrarRegistro.BackgroundImage = Properties.Resources.BONECOLOGIN;
			btnEntrarRegistro.BackgroundImageLayout = ImageLayout.Zoom;
			btnEntrarRegistro.Location = new Point(845, 12);
			btnEntrarRegistro.Name = "btnEntrarRegistro";
			btnEntrarRegistro.Size = new Size(67, 61);
			btnEntrarRegistro.TabIndex = 4;
			btnEntrarRegistro.UseVisualStyleBackColor = true;
			// 
			// btnPesquisar
			// 
			btnPesquisar.Location = new Point(675, 28);
			btnPesquisar.Name = "btnPesquisar";
			btnPesquisar.Size = new Size(164, 35);
			btnPesquisar.TabIndex = 5;
			btnPesquisar.Text = "Pesquisar";
			btnPesquisar.UseVisualStyleBackColor = true;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("MS Reference Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.Location = new Point(453, 136);
			label1.Name = "label1";
			label1.Size = new Size(336, 38);
			label1.TabIndex = 6;
			label1.Text = "Categorias Principais";
			// 
			// MainPage
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1247, 603);
			Controls.Add(label1);
			Controls.Add(btnPesquisar);
			Controls.Add(btnEntrarRegistro);
			Controls.Add(btnAnunciarVender);
			Controls.Add(txtPesquisa);
			Controls.Add(ptbLogo);
			Name = "MainPage";
			Text = "STAP - MainPage";
			((System.ComponentModel.ISupportInitialize)ptbLogo).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private PictureBox ptbLogo;
		private TextBox txtPesquisa;
		private Button btnAnunciarVender;
		private Button btnEntrarRegistro;
		private Button btnPesquisar;
		private Label label1;
	}
}