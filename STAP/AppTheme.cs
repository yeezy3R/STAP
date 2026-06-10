using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace STAP
{
	internal static class AppTheme
	{
		private static readonly Color Ink = Color.FromArgb(11, 16, 22);
		private static readonly Color Muted = Color.FromArgb(100, 113, 128);
		private static readonly Color Gold = Color.FromArgb(212, 160, 56);
		private static readonly Color GoldDark = Color.FromArgb(174, 124, 34);
		private static readonly Color Surface = Color.FromArgb(255, 255, 255);
		private static readonly Color AppBackground = Color.FromArgb(244, 247, 250);
		private static readonly Color InputBackground = Color.FromArgb(249, 251, 253);
		private static readonly Color Border = Color.FromArgb(216, 224, 232);

		private static readonly Font BrandFont = new("Segoe UI", 42F, FontStyle.Bold);
		private static readonly Font TitleFont = new("Segoe UI", 22F, FontStyle.Bold);
		private static readonly Font BodyFont = new("Segoe UI", 10.5F, FontStyle.Regular);
		private static readonly Font LabelFont = new("Segoe UI", 10.5F, FontStyle.Bold);
		private static readonly Font ButtonFont = new("Segoe UI", 10.5F, FontStyle.Bold);
		private static readonly Font MainTitleFont = new("Segoe UI", 24F, FontStyle.Bold);
		private static readonly Size FormSize = new(1082, 620);
		private static readonly Rectangle CardBounds = new(326, 34, 430, 548);
		private const int ContentLeft = 380;
		private const int ContentWidth = 322;

		public static void ApplyLogin(
			Form form,
			PictureBox logo,
			TextBox userName,
			TextBox password,
			Label userNameLabel,
			Label passwordLabel,
			Label footerLabel,
			Button loginButton,
			Button googleButton,
			Button createAccountButton)
		{
			form.SuspendLayout();
			ApplyAuthShell(form, logo, "STAP - Login", "Bem-vindo de volta", "Entre na sua conta STAP.");

			StyleLabel(userNameLabel, "Utilizador", ContentLeft, 235, ContentWidth, 24);
			StyleInput(userName, "Email ou utilizador", false, ContentLeft, 263);

			StyleLabel(passwordLabel, "Palavra-passe", ContentLeft, 325, ContentWidth, 24);
			StyleInput(password, "A sua palavra-passe", true, ContentLeft, 353);

			StyleButton(googleButton, "Continuar com Google", ButtonKind.Secondary, ContentLeft, 413, ContentWidth, 44);
			StyleButton(loginButton, "Entrar", ButtonKind.Primary, ContentLeft, 467, ContentWidth, 46);

			StyleFooterLabel(footerLabel, "Ainda não tens conta?", 360, 535, 206, 30);
			StyleButton(createAccountButton, "Criar conta", ButtonKind.Link, 570, 528, 126, 36);

			form.AcceptButton = loginButton;
			form.ResumeLayout(false);
		}

		public static void ApplyRegister(
			Form form,
			PictureBox logo,
			TextBox userName,
			TextBox password,
			Label userNameLabel,
			Label passwordLabel,
			Label footerLabel,
			Button createAccountButton,
			Button googleButton,
			Button loginButton)
		{
			form.SuspendLayout();
			ApplyAuthShell(form, logo, "STAP - Criar conta", "Criar conta", "Comece a usar o STAP.");

			StyleLabel(userNameLabel, "Utilizador", ContentLeft, 235, ContentWidth, 24);
			StyleInput(userName, "Email ou utilizador", false, ContentLeft, 263);

			StyleLabel(passwordLabel, "Palavra-passe", ContentLeft, 325, ContentWidth, 24);
			StyleInput(password, "Crie uma palavra-passe", true, ContentLeft, 353);

			StyleButton(googleButton, "Criar com Google", ButtonKind.Secondary, ContentLeft, 413, ContentWidth, 44);
			StyleButton(createAccountButton, "Criar conta", ButtonKind.Primary, ContentLeft, 467, ContentWidth, 46);

			StyleFooterLabel(footerLabel, "Já tens conta?", 418, 535, 142, 30);
			StyleButton(loginButton, "Ir para login", ButtonKind.Link, 560, 528, 136, 36);

			form.AcceptButton = createAccountButton;
			form.ResumeLayout(false);
		}

		public static void ApplyMainPage(
			Form form,
			PictureBox logo,
			TextBox searchBox,
			Button sellButton,
			Button accountButton,
			Button searchButton,
			Label placeholderLabel)
		{
			form.SuspendLayout();
			form.Text = "STAP";
			form.ClientSize = new Size(1246, 700);
			form.MinimumSize = new Size(980, 650);
			form.StartPosition = FormStartPosition.CenterScreen;
			form.BackColor = Surface;
			form.Font = BodyFont;

			StyleLogo(logo, 24, 18, 150, 74);
			logo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
			HideIfExists(form, "lblMainDesignerLogo");

			searchBox.AutoSize = false;
			searchBox.BorderStyle = BorderStyle.FixedSingle;
			searchBox.BackColor = InputBackground;
			searchBox.ForeColor = Ink;
			searchBox.Font = BodyFont;
			searchBox.PlaceholderText = "O que procuras?";
			searchBox.Text = "";
			searchBox.Bounds = new Rectangle(215, 34, 420, 38);
			searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;

			StyleButton(searchButton, "Pesquisar", ButtonKind.Secondary, 648, 34, 128, 38);
			StyleButton(accountButton, "", ButtonKind.Secondary, 802, 27, 54, 52);
			accountButton.BackgroundImage = CreateAccountIcon(54, 52);
			accountButton.BackgroundImageLayout = ImageLayout.Zoom;
			accountButton.Text = "";

			StyleButton(sellButton, "Anunciar e Vender", ButtonKind.Primary, 884, 27, 260, 52);

			placeholderLabel.Text = "Categorias principais";
			placeholderLabel.Font = MainTitleFont;
			placeholderLabel.ForeColor = Ink;
			placeholderLabel.BackColor = Surface;
			placeholderLabel.AutoSize = false;
			placeholderLabel.Bounds = new Rectangle(24, 132, 360, 46);

			FlowLayoutPanel categoriesPanel = EnsureFlowPanel(form, "pnlCategories");
			categoriesPanel.Bounds = new Rectangle(24, 190, 1120, 210);
			categoriesPanel.BackColor = Surface;
			categoriesPanel.Padding = new Padding(0);
			categoriesPanel.WrapContents = false;
			categoriesPanel.AutoScroll = false;
			categoriesPanel.BringToFront();
			categoriesPanel.Controls.Clear();

			AddCategory(categoriesPanel, "Tecnologia", Color.FromArgb(198, 242, 239), CategoryKind.Technology);
			AddCategory(categoriesPanel, "Materiais\nEscolares", Color.FromArgb(255, 242, 204), CategoryKind.School);
			AddCategory(categoriesPanel, "Roupa", Color.FromArgb(255, 209, 198), CategoryKind.Clothes);
			AddCategory(categoriesPanel, "Objetos\nDiversificados", Color.FromArgb(207, 222, 255), CategoryKind.Mixed);

			form.ResumeLayout(false);
		}

		public static void ApplyAnunciar(
			Form form,
			PictureBox logo,
			PictureBox heroImage,
			Label titleLabel,
			Label subtitleLabel,
			TextBox adTitleBox,
			Button continueButton)
		{
			form.SuspendLayout();
			form.Text = "STAP - Anunciar";
			form.ClientSize = new Size(1246, 620);
			form.MinimumSize = new Size(980, 620);
			form.StartPosition = FormStartPosition.CenterScreen;
			form.BackColor = Surface;
			form.Font = BodyFont;

			StyleLogo(logo, 24, 18, 150, 74);
			logo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
			HideIfExists(form, "lblAnunciarDesignerLogo");

			TextBox headerSearchBox = EnsureTextBox(form, "txtAnunciarHeaderSearch");
			headerSearchBox.AutoSize = false;
			headerSearchBox.Multiline = false;
			headerSearchBox.BorderStyle = BorderStyle.FixedSingle;
			headerSearchBox.BackColor = InputBackground;
			headerSearchBox.ForeColor = Ink;
			headerSearchBox.Font = BodyFont;
			headerSearchBox.PlaceholderText = "O que procuras?";
			headerSearchBox.Bounds = new Rectangle(215, 34, 420, 38);
			headerSearchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;

			Button headerSearchButton = EnsureButton(form, "btnAnunciarHeaderSearch");
			StyleButton(headerSearchButton, "Pesquisar", ButtonKind.Secondary, 648, 34, 128, 38);

			Button headerAccountButton = EnsureButton(form, "btnAnunciarHeaderAccount");
			StyleButton(headerAccountButton, "", ButtonKind.Secondary, 802, 27, 54, 52);
			headerAccountButton.BackgroundImage = CreateAccountIcon(54, 52);
			headerAccountButton.BackgroundImageLayout = ImageLayout.Zoom;
			headerAccountButton.Text = "";

			Button headerSellButton = EnsureButton(form, "btnAnunciarHeaderSell");
			StyleButton(headerSellButton, "Anunciar e Vender", ButtonKind.Primary, 884, 27, 260, 52);

			heroImage.BackColor = Surface;
			heroImage.SizeMode = PictureBoxSizeMode.Zoom;
			heroImage.Image?.Dispose();
			heroImage.Image = CreateAnunciarHero(360, 126);
			heroImage.Bounds = new Rectangle(443, 124, 360, 126);
			heroImage.UseWaitCursor = false;

			titleLabel.AutoSize = false;
			titleLabel.Text = "O que queres anunciar?";
			titleLabel.Font = MainTitleFont;
			titleLabel.ForeColor = Ink;
			titleLabel.BackColor = Surface;
			titleLabel.TextAlign = ContentAlignment.MiddleCenter;
			titleLabel.Bounds = new Rectangle(240, 262, 766, 48);

			subtitleLabel.AutoSize = false;
			subtitleLabel.Text = "Temos espaço para tudo e todos, de bicicletas a baristas, de carros\r\nelétricos a eletricistas e até casas para novas famílias.";
			subtitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
			subtitleLabel.ForeColor = Color.FromArgb(48, 59, 72);
			subtitleLabel.BackColor = Surface;
			subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
			subtitleLabel.Bounds = new Rectangle(250, 324, 746, 62);

			adTitleBox.AutoSize = false;
			adTitleBox.Multiline = true;
			adTitleBox.BorderStyle = BorderStyle.FixedSingle;
			adTitleBox.BackColor = InputBackground;
			adTitleBox.ForeColor = Ink;
			adTitleBox.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
			adTitleBox.PlaceholderText = "p. ex. \"Quarto para arrendar nos Anjos\"";
			adTitleBox.MaxLength = 150;
			adTitleBox.Bounds = new Rectangle(64, 428, 970, 54);

			StyleButton(continueButton, "Continuar", ButtonKind.Primary, 1054, 428, 135, 54);

			Label hintLabel = EnsureLabel(form, "lblAnunciarHint");
			hintLabel.Text = "Introduz pelo menos 16 caracteres";
			hintLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
			hintLabel.ForeColor = Muted;
			hintLabel.BackColor = Surface;
			hintLabel.TextAlign = ContentAlignment.MiddleLeft;
			hintLabel.Bounds = new Rectangle(64, 486, 360, 24);

			Label counterLabel = EnsureLabel(form, "lblAnunciarCounter");
			counterLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
			counterLabel.ForeColor = Muted;
			counterLabel.BackColor = Surface;
			counterLabel.TextAlign = ContentAlignment.MiddleRight;
			counterLabel.Bounds = new Rectangle(934, 486, 100, 24);

			adTitleBox.TextChanged += (_, _) => counterLabel.Text = $"{adTitleBox.TextLength}/150";
			counterLabel.Text = $"{adTitleBox.TextLength}/150";

			form.AcceptButton = continueButton;
			form.ResumeLayout(false);
		}

		private static void ApplyAuthShell(Form form, PictureBox logo, string title, string pageTitle, string subtitle)
		{
			form.Text = title;
			form.ClientSize = FormSize;
			form.MinimumSize = new Size(900, 650);
			form.StartPosition = FormStartPosition.CenterScreen;
			form.BackColor = AppBackground;
			form.Font = BodyFont;
			form.FormBorderStyle = FormBorderStyle.FixedSingle;
			form.MaximizeBox = false;
			form.BackgroundImage = null;

			Panel card = EnsurePanel(form, "pnlAuthCard");
			card.Bounds = CardBounds;
			card.BackColor = Surface;
			SetRoundedRegion(card, 24);
			card.SendToBack();

			HideIfExists(form, "lblBrandTitle");
			StyleLogo(logo, CardBounds.Left + 106, 54, 218, 84);

			HideIfExists(form, "lblBrandAccent");

			Label heading = EnsureLabel(form, "lblPageTitle");
			heading.Text = pageTitle;
			heading.Font = TitleFont;
			heading.ForeColor = Ink;
			heading.TextAlign = ContentAlignment.MiddleCenter;
			heading.Bounds = new Rectangle(356, 153, 370, 42);
			heading.BackColor = Surface;

			Label description = EnsureLabel(form, "lblPageSubtitle");
			description.Text = subtitle;
			description.Font = BodyFont;
			description.ForeColor = Muted;
			description.TextAlign = ContentAlignment.MiddleCenter;
			description.Bounds = new Rectangle(356, 195, 370, 28);
			description.BackColor = Surface;
		}

		private static void StyleLogo(PictureBox logo, int x, int y, int width, int height)
		{
			logo.Visible = true;
			logo.BackColor = Surface;
			logo.SizeMode = PictureBoxSizeMode.Zoom;
			logo.Bounds = new Rectangle(x, y, width, height);
			logo.Image?.Dispose();
			logo.Image = CreateStapLogo(width, height);
			logo.BringToFront();
		}

		private static Bitmap CreateStapLogo(int width, int height)
		{
			Bitmap bitmap = new(width, height);
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
			graphics.Clear(Surface);

			using Brush inkBrush = new SolidBrush(Ink);
			using Brush goldBrush = new SolidBrush(Gold);
			using StringFormat format = new()
			{
				Alignment = StringAlignment.Center,
				LineAlignment = StringAlignment.Center
			};

			float fontSize = Math.Max(18F, height * 0.56F);
			Font font = new("Segoe UI", fontSize, FontStyle.Bold);
			while (fontSize > 18F && graphics.MeasureString("STAP", font).Width > width - 14)
			{
				font.Dispose();
				fontSize -= 1.5F;
				font = new Font("Segoe UI", fontSize, FontStyle.Bold);
			}

			RectangleF textBounds = new(0, 0, width, height - 8);
			graphics.DrawString("STAP", font, inkBrush, textBounds, format);
			font.Dispose();

			int lineWidth = Math.Max(48, width / 3);
			int lineHeight = Math.Max(3, height / 18);
			int lineX = (width - lineWidth) / 2;
			int lineY = height - 12;
			using GraphicsPath line = RoundedPath(new Rectangle(lineX, lineY, lineWidth, lineHeight), Math.Max(1, lineHeight / 2));
			graphics.FillPath(goldBrush, line);

			return bitmap;
		}

		private static Panel EnsurePanel(Form form, string name)
		{
			Panel? panel = form.Controls.Find(name, false).OfType<Panel>().FirstOrDefault();
			if (panel != null)
			{
				return panel;
			}

			panel = new Panel
			{
				Name = name
			};
			panel.Paint += (_, e) =>
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using Pen borderPen = new(Border);
				using GraphicsPath path = RoundedPath(panel.ClientRectangle, 24);
				e.Graphics.DrawPath(borderPen, path);
			};
			form.Controls.Add(panel);
			return panel;
		}

		private static Label EnsureLabel(Form form, string name)
		{
			Label? label = form.Controls.Find(name, false).OfType<Label>().FirstOrDefault();
			if (label != null)
			{
				return label;
			}

			label = new Label
			{
				Name = name,
				AutoSize = false
			};
			form.Controls.Add(label);
			label.BringToFront();
			return label;
		}

		private static FlowLayoutPanel EnsureFlowPanel(Form form, string name)
		{
			FlowLayoutPanel? panel = form.Controls.Find(name, false).OfType<FlowLayoutPanel>().FirstOrDefault();
			if (panel != null)
			{
				return panel;
			}

			panel = new FlowLayoutPanel
			{
				Name = name
			};
			form.Controls.Add(panel);
			return panel;
		}

		private static TextBox EnsureTextBox(Form form, string name)
		{
			TextBox? textBox = form.Controls.Find(name, false).OfType<TextBox>().FirstOrDefault();
			if (textBox != null)
			{
				return textBox;
			}

			textBox = new TextBox
			{
				Name = name
			};
			form.Controls.Add(textBox);
			textBox.BringToFront();
			return textBox;
		}

		private static Button EnsureButton(Form form, string name)
		{
			Button? button = form.Controls.Find(name, false).OfType<Button>().FirstOrDefault();
			if (button != null)
			{
				return button;
			}

			button = new Button
			{
				Name = name
			};
			form.Controls.Add(button);
			button.BringToFront();
			return button;
		}

		private static void HideIfExists(Form form, string name)
		{
			Control? control = form.Controls.Find(name, false).FirstOrDefault();
			if (control != null)
			{
				control.Visible = false;
			}
		}

		private static void AddCategory(FlowLayoutPanel panel, string title, Color circleColor, CategoryKind kind)
		{
			Panel item = new()
			{
				Width = 210,
				Height = 190,
				BackColor = Surface,
				Margin = new Padding(0, 0, 36, 0)
			};

			Button iconButton = new()
			{
				Width = 112,
				Height = 112,
				Location = new Point((item.Width - 112) / 2, 0),
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				BackColor = Surface,
				BackgroundImage = CreateCategoryIcon(circleColor, kind),
				BackgroundImageLayout = ImageLayout.Zoom,
				TabStop = false,
				Text = ""
			};
			iconButton.FlatAppearance.BorderSize = 0;
			iconButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
			iconButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 243, 247);
			SetRoundedRegion(iconButton, 56);

			Label label = new()
			{
				AutoSize = false,
				Text = title,
				Font = new Font("Segoe UI", 12F, FontStyle.Bold),
				ForeColor = Ink,
				BackColor = Surface,
				TextAlign = ContentAlignment.TopCenter,
				Bounds = new Rectangle(0, 122, item.Width, 62)
			};

			item.Controls.Add(iconButton);
			item.Controls.Add(label);
			panel.Controls.Add(item);
		}

		private static Bitmap CreateAccountIcon(int width, int height)
		{
			Bitmap bitmap = new(width, height);
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.Clear(Color.Transparent);

			Rectangle circle = new(4, 3, width - 8, height - 7);
			using Brush backgroundBrush = new SolidBrush(Color.FromArgb(255, 248, 232));
			using Pen borderPen = new(Gold, 2.5F);
			graphics.FillEllipse(backgroundBrush, circle);
			graphics.DrawEllipse(borderPen, circle);

			using Brush headBrush = new SolidBrush(Ink);
			using Brush bodyBrush = new SolidBrush(Color.FromArgb(32, 43, 56));
			graphics.FillEllipse(headBrush, width / 2 - 8, 12, 16, 16);
			graphics.FillPie(bodyBrush, width / 2 - 18, 29, 36, 28, 180, 180);

			using Pen smilePen = new(Color.White, 2F)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			graphics.DrawArc(smilePen, width / 2 - 5, 18, 10, 8, 25, 130);

			return bitmap;
		}

		private static Bitmap CreateAnunciarHero(int width, int height)
		{
			Bitmap bitmap = new(width, height);
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.Clear(Surface);

			using Brush shadowBrush = new SolidBrush(Color.FromArgb(24, 0, 0, 0));
			graphics.FillEllipse(shadowBrush, 96, 94, 164, 16);

			using Brush wallBrush = new SolidBrush(Color.FromArgb(255, 247, 231));
			using Brush roofBrush = new SolidBrush(Color.FromArgb(226, 87, 70));
			using Pen inkPen = new(Color.FromArgb(42, 53, 66), 3F)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			};

			Point[] roof =
			{
				new(width / 2 - 44, 54),
				new(width / 2, 20),
				new(width / 2 + 44, 54)
			};
			graphics.FillPolygon(roofBrush, roof);
			graphics.DrawPolygon(inkPen, roof);
			graphics.FillRectangle(wallBrush, width / 2 - 34, 54, 68, 48);
			graphics.DrawRectangle(inkPen, width / 2 - 34, 54, 68, 48);
			using Brush doorBrush = new SolidBrush(Gold);
			graphics.FillRectangle(doorBrush, width / 2 - 8, 72, 16, 30);
			graphics.DrawRectangle(inkPen, width / 2 - 8, 72, 16, 30);

			using Pen lampPen = new(Color.FromArgb(198, 142, 43), 5F)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			graphics.DrawLine(lampPen, 76, 38, 116, 50);
			graphics.DrawLine(inkPen, 88, 47, 88, 88);
			graphics.DrawLine(inkPen, 68, 88, 110, 88);
			using Brush lampBrush = new SolidBrush(Color.FromArgb(255, 232, 160));
			Point[] shade = { new(66, 30), new(102, 40), new(94, 56), new(58, 46) };
			graphics.FillPolygon(lampBrush, shade);
			graphics.DrawPolygon(inkPen, shade);

			using Brush chairBrush = new SolidBrush(Color.FromArgb(108, 144, 214));
			graphics.FillRectangle(chairBrush, 252, 48, 36, 46);
			graphics.DrawRectangle(inkPen, 252, 48, 36, 46);
			graphics.DrawLine(inkPen, 252, 72, 226, 92);
			graphics.DrawLine(inkPen, 288, 72, 314, 92);
			graphics.DrawLine(inkPen, 238, 100, 306, 100);
			using Pen goldPen = new(Gold, 4F)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			graphics.DrawLine(goldPen, 236, 42, 302, 24);

			using Brush plantBrush = new SolidBrush(Color.FromArgb(93, 139, 91));
			graphics.FillEllipse(plantBrush, width / 2 - 70, 78, 22, 22);
			graphics.FillEllipse(plantBrush, width / 2 + 50, 78, 22, 22);

			return bitmap;
		}

		private static Bitmap CreateCategoryIcon(Color circleColor, CategoryKind kind)
		{
			Bitmap bitmap = new(112, 112);
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.Clear(Surface);
			using Brush circleBrush = new SolidBrush(circleColor);
			graphics.FillEllipse(circleBrush, 2, 2, 108, 108);

			using Pen inkPen = new(Ink, 4)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			};
			using Brush inkBrush = new SolidBrush(Ink);
			using Brush whiteBrush = new SolidBrush(Color.White);
			using Brush goldBrush = new SolidBrush(Gold);

			switch (kind)
			{
				case CategoryKind.Technology:
					graphics.FillRectangle(whiteBrush, 26, 28, 60, 42);
					graphics.DrawRectangle(inkPen, 26, 28, 60, 42);
					graphics.DrawLine(inkPen, 44, 82, 68, 82);
					graphics.DrawLine(inkPen, 56, 70, 56, 82);
					break;
				case CategoryKind.School:
					graphics.FillRectangle(goldBrush, 30, 28, 46, 58);
					graphics.DrawRectangle(inkPen, 30, 28, 46, 58);
					graphics.DrawLine(inkPen, 42, 39, 66, 39);
					graphics.DrawLine(inkPen, 42, 51, 66, 51);
					graphics.DrawLine(new Pen(Color.FromArgb(230, 91, 70), 6), 78, 26, 48, 88);
					break;
				case CategoryKind.Clothes:
					Point[] shirt =
					{
						new(34, 30), new(47, 22), new(56, 34), new(65, 22), new(78, 30),
						new(90, 52), new(76, 60), new(76, 88), new(36, 88), new(36, 60), new(22, 52)
					};
					graphics.FillPolygon(whiteBrush, shirt);
					graphics.DrawPolygon(inkPen, shirt);
					break;
				case CategoryKind.Mixed:
					Point[] boxTop = { new(34, 40), new(56, 28), new(78, 40), new(56, 52) };
					Point[] boxLeft = { new(34, 40), new(56, 52), new(56, 84), new(34, 70) };
					Point[] boxRight = { new(78, 40), new(56, 52), new(56, 84), new(78, 70) };
					graphics.FillPolygon(goldBrush, boxTop);
					graphics.FillPolygon(whiteBrush, boxLeft);
					graphics.FillPolygon(new SolidBrush(Color.FromArgb(240, 244, 248)), boxRight);
					graphics.DrawPolygon(inkPen, boxTop);
					graphics.DrawPolygon(inkPen, boxLeft);
					graphics.DrawPolygon(inkPen, boxRight);
					break;
			}

			return bitmap;
		}

		private static void StyleLabel(Label label, string text, int x, int y, int width, int height)
		{
			label.AutoSize = false;
			label.Text = text;
			label.Font = LabelFont;
			label.ForeColor = Color.FromArgb(48, 59, 72);
			label.BackColor = Surface;
			label.TextAlign = ContentAlignment.MiddleLeft;
			label.Bounds = new Rectangle(x, y, width, height);
			label.BringToFront();
		}

		private static void StyleFooterLabel(Label label, string text, int x, int y, int width, int height)
		{
			label.AutoSize = false;
			label.Text = text;
			label.Font = BodyFont;
			label.ForeColor = Muted;
			label.BackColor = Surface;
			label.TextAlign = ContentAlignment.MiddleRight;
			label.Bounds = new Rectangle(x, y, width, height);
			label.BringToFront();
		}

		private static void StyleInput(TextBox input, string placeholder, bool isPassword, int x, int y)
		{
			input.AutoSize = false;
			input.Multiline = false;
			input.BorderStyle = BorderStyle.FixedSingle;
			input.BackColor = InputBackground;
			input.ForeColor = Ink;
			input.Font = BodyFont;
			input.PlaceholderText = placeholder;
			input.UseSystemPasswordChar = isPassword;
			input.MaxLength = 120;
			input.Bounds = new Rectangle(x, y, 322, 38);
			input.BringToFront();
		}

		private static void StyleButton(Button button, string text, ButtonKind kind, int x, int y, int width, int height)
		{
			button.Text = text;
			button.Font = ButtonFont;
			button.Cursor = Cursors.Hand;
			button.FlatStyle = FlatStyle.Flat;
			button.UseVisualStyleBackColor = false;
			button.TextAlign = ContentAlignment.MiddleCenter;
			button.Bounds = new Rectangle(x, y, width, height);

			switch (kind)
			{
				case ButtonKind.Primary:
					button.BackColor = Ink;
					button.ForeColor = Color.White;
					button.FlatAppearance.BorderSize = 0;
					button.FlatAppearance.MouseOverBackColor = Color.FromArgb(23, 31, 41);
					button.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 8, 12);
					break;
				case ButtonKind.Secondary:
					button.BackColor = InputBackground;
					button.ForeColor = Ink;
					button.FlatAppearance.BorderColor = Border;
					button.FlatAppearance.BorderSize = 1;
					button.FlatAppearance.MouseOverBackColor = Color.White;
					button.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 243, 247);
					break;
				case ButtonKind.Link:
					button.BackColor = Color.White;
					button.ForeColor = GoldDark;
					button.FlatAppearance.BorderColor = Color.White;
					button.FlatAppearance.BorderSize = 0;
					button.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 248, 232);
					button.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 239, 204);
					break;
			}

			SetRoundedRegion(button, kind == ButtonKind.Link ? 10 : 14);
			button.BringToFront();
		}

		private static void SetRoundedRegion(Control control, int radius)
		{
			if (control.Width <= 0 || control.Height <= 0)
			{
				return;
			}

			control.Region = new Region(RoundedPath(control.ClientRectangle, radius));
			control.Resize += (_, _) =>
			{
				if (control.Width > 0 && control.Height > 0)
				{
					control.Region = new Region(RoundedPath(control.ClientRectangle, radius));
				}
			};
		}

		private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
		{
			int diameter = radius * 2;
			Rectangle arc = new(bounds.Location, new Size(diameter, diameter));
			GraphicsPath path = new();

			path.AddArc(arc, 180, 90);
			arc.X = bounds.Right - diameter - 1;
			path.AddArc(arc, 270, 90);
			arc.Y = bounds.Bottom - diameter - 1;
			path.AddArc(arc, 0, 90);
			arc.X = bounds.Left;
			path.AddArc(arc, 90, 90);
			path.CloseFigure();

			return path;
		}

		private enum ButtonKind
		{
			Primary,
			Secondary,
			Link
		}

		private enum CategoryKind
		{
			Technology,
			School,
			Clothes,
			Mixed
		}
	}
}
