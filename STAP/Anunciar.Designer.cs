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
			label1 = new Label();
			textBox1 = new TextBox();
			((System.ComponentModel.ISupportInitialize)ptbLogo).BeginInit();
			((System.ComponentModel.ISupportInitialize)ptbImagem).BeginInit();
			SuspendLayout();
			// 
			// ptbLogo
			// 
			ptbLogo.Location = new Point(12, 12);
			ptbLogo.Name = "ptbLogo";
			ptbLogo.Size = new Size(125, 62);
			ptbLogo.TabIndex = 1;
			ptbLogo.TabStop = false;
			// 
			// ptbImagem
			// 
			ptbImagem.ImageLocation = "";
			ptbImagem.Location = new Point(375, 85);
			ptbImagem.Name = "ptbImagem";
			ptbImagem.Size = new Size(389, 141);
			ptbImagem.TabIndex = 2;
			ptbImagem.TabStop = false;
			ptbImagem.UseWaitCursor = true;
			// 
			// lblTexto
			// 
			lblTexto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
			lblTexto.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTexto.Location = new Point(365, 229);
			lblTexto.Name = "lblTexto";
			lblTexto.Size = new Size(399, 50);
			lblTexto.TabIndex = 3;
			lblTexto.Text = "O que queres anunciar?";
			lblTexto.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
			label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.Location = new Point(275, 290);
			label1.Name = "label1";
			label1.Size = new Size(597, 96);
			label1.TabIndex = 4;
			label1.Text = resources.GetString("label1.Text");
			label1.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// textBox1
			// 
			textBox1.Location = new Point(350, 449);
			textBox1.Name = "textBox1";
			textBox1.Size = new Size(125, 27);
			textBox1.TabIndex = 5;
			// 
			// Anunciar
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1247, 603);
			Controls.Add(textBox1);
			Controls.Add(label1);
			Controls.Add(lblTexto);
			Controls.Add(ptbImagem);
			Controls.Add(ptbLogo);
			Name = "Anunciar";
			Text = "Anunciar";
			((System.ComponentModel.ISupportInitialize)ptbLogo).EndInit();
			((System.ComponentModel.ISupportInitialize)ptbImagem).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private PictureBox ptbLogo;
		private PictureBox ptbImagem;
		private Label lblTexto;
		private Label label1;
		private TextBox textBox1;
	}
}