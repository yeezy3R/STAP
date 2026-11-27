using STAP.Controles;
using STAP.Services;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace STAP
{
	/// <summary>
	/// Tokens de design (cores, tipografia, medidas) e desenho vetorial partilhado
	/// pelos controlos da pasta Controles. Estes controlos são usados nos Designer.cs,
	/// por isso o aspeto final também aparece na pré-visualização do Visual Studio.
	/// </summary>
	internal static class AppTheme
	{
		// Cores (identidade STAP: tinta escura + dourado). Cada token tem versão clara e escura.
		// Os Designer.cs usam os valores claros; no modo escuro, Aplicar() converte-os.
		internal static Color Ink => Escuro ? Color.FromArgb(236, 240, 244) : Color.FromArgb(11, 16, 22);
		internal static Color InkHover => Escuro ? Color.FromArgb(214, 221, 228) : Color.FromArgb(30, 39, 51);
		internal static Color InkPressed => Escuro ? Color.FromArgb(190, 199, 208) : Color.FromArgb(4, 7, 10);
		internal static Color TextSecondary => Escuro ? Color.FromArgb(201, 209, 217) : Color.FromArgb(48, 59, 72);
		internal static Color Muted => Escuro ? Color.FromArgb(139, 148, 158) : Color.FromArgb(100, 113, 128);
		internal static Color Subtle => Escuro ? Color.FromArgb(111, 119, 129) : Color.FromArgb(146, 158, 171);
		internal static Color Gold => Escuro ? Color.FromArgb(212, 160, 56) : Color.FromArgb(212, 160, 56);
		internal static Color GoldDark => Escuro ? Color.FromArgb(231, 183, 91) : Color.FromArgb(174, 124, 34);
		internal static Color GoldSoft => Escuro ? Color.FromArgb(45, 37, 20) : Color.FromArgb(255, 248, 232);
		internal static Color GoldSoftPressed => Escuro ? Color.FromArgb(61, 49, 25) : Color.FromArgb(255, 239, 204);
		internal static Color GoldBorder => Escuro ? Color.FromArgb(82, 65, 33) : Color.FromArgb(246, 226, 186);
		internal static Color Surface => Escuro ? Color.FromArgb(22, 27, 34) : Color.FromArgb(255, 255, 255);
		internal static Color AppBackground => Escuro ? Color.FromArgb(13, 17, 23) : Color.FromArgb(244, 247, 250);
		internal static Color InputBackground => Escuro ? Color.FromArgb(28, 34, 42) : Color.FromArgb(249, 251, 253);
		internal static Color Pressed => Escuro ? Color.FromArgb(37, 43, 51) : Color.FromArgb(238, 242, 246);
		internal static Color HoverTint => Escuro ? Color.FromArgb(33, 39, 47) : Color.FromArgb(243, 246, 249);
		internal static Color Border => Escuro ? Color.FromArgb(49, 57, 67) : Color.FromArgb(216, 224, 232);
		internal static Color BorderHover => Escuro ? Color.FromArgb(72, 82, 94) : Color.FromArgb(190, 201, 212);
		internal static Color Divider => Escuro ? Color.FromArgb(39, 46, 55) : Color.FromArgb(232, 237, 242);
		internal static Color Success => Escuro ? Color.FromArgb(76, 190, 128) : Color.FromArgb(36, 128, 84);
		internal static Color Danger => Escuro ? Color.FromArgb(226, 84, 74) : Color.FromArgb(196, 54, 46);
		internal static Color DangerHover => Escuro ? Color.FromArgb(200, 62, 54) : Color.FromArgb(172, 42, 36);
		internal static Color DangerSoft => Escuro ? Color.FromArgb(58, 30, 30) : Color.FromArgb(253, 240, 239);
		internal static Color Disabled => Escuro ? Color.FromArgb(66, 74, 84) : Color.FromArgb(188, 197, 206);
		internal static Color PrimaryFill => Escuro ? Color.FromArgb(212, 160, 56) : Color.FromArgb(11, 16, 22);
		internal static Color PrimaryHover => Escuro ? Color.FromArgb(226, 178, 80) : Color.FromArgb(30, 39, 51);
		internal static Color PrimaryPressed => Escuro ? Color.FromArgb(186, 138, 44) : Color.FromArgb(4, 7, 10);
		internal static Color PrimaryText => Escuro ? Color.FromArgb(11, 16, 22) : Color.FromArgb(255, 255, 255);

		/// <summary>Tinta fixa (ícones das categorias, sobre fundos pastel).</summary>
		internal static readonly Color InkFixo = Color.FromArgb(11, 16, 22);

		// Pares (claro, escuro) usados para converter cores dos controlos normais
		private static readonly (Color Claro, Color Escuro)[] Mapa =
		{
			(Color.FromArgb(11, 16, 22), Color.FromArgb(236, 240, 244)), // Ink
			(Color.FromArgb(30, 39, 51), Color.FromArgb(214, 221, 228)), // InkHover
			(Color.FromArgb(4, 7, 10), Color.FromArgb(190, 199, 208)), // InkPressed
			(Color.FromArgb(48, 59, 72), Color.FromArgb(201, 209, 217)), // TextSecondary
			(Color.FromArgb(100, 113, 128), Color.FromArgb(139, 148, 158)), // Muted
			(Color.FromArgb(146, 158, 171), Color.FromArgb(111, 119, 129)), // Subtle
			(Color.FromArgb(174, 124, 34), Color.FromArgb(231, 183, 91)), // GoldDark
			(Color.FromArgb(255, 248, 232), Color.FromArgb(45, 37, 20)), // GoldSoft
			(Color.FromArgb(255, 239, 204), Color.FromArgb(61, 49, 25)), // GoldSoftPressed
			(Color.FromArgb(246, 226, 186), Color.FromArgb(82, 65, 33)), // GoldBorder
			(Color.FromArgb(255, 255, 255), Color.FromArgb(22, 27, 34)), // Surface
			(Color.FromArgb(244, 247, 250), Color.FromArgb(13, 17, 23)), // AppBackground
			(Color.FromArgb(249, 251, 253), Color.FromArgb(28, 34, 42)), // InputBackground
			(Color.FromArgb(238, 242, 246), Color.FromArgb(37, 43, 51)), // Pressed
			(Color.FromArgb(243, 246, 249), Color.FromArgb(33, 39, 47)), // HoverTint
			(Color.FromArgb(216, 224, 232), Color.FromArgb(49, 57, 67)), // Border
			(Color.FromArgb(190, 201, 212), Color.FromArgb(72, 82, 94)), // BorderHover
			(Color.FromArgb(232, 237, 242), Color.FromArgb(39, 46, 55)), // Divider
			(Color.FromArgb(36, 128, 84), Color.FromArgb(76, 190, 128)), // Success
			(Color.FromArgb(196, 54, 46), Color.FromArgb(226, 84, 74)), // Danger
			(Color.FromArgb(172, 42, 36), Color.FromArgb(200, 62, 54)), // DangerHover
			(Color.FromArgb(253, 240, 239), Color.FromArgb(58, 30, 30)), // DangerSoft
			(Color.FromArgb(188, 197, 206), Color.FromArgb(66, 74, 84)), // Disabled
		};

		// ---------- Modo escuro ----------

		/// <summary>Tema atual. No designer do Visual Studio fica sempre claro.</summary>
		internal static bool Escuro { get; private set; }

		internal static event Action? TemaAlterado;

		/// <summary>Chamado no arranque (Program.Main) para recuperar a escolha guardada.</summary>
		internal static void CarregarPreferencia()
		{
			Escuro = Configuracao.LerPreferencia("tema") == "escuro";
		}

		internal static void DefinirTema(bool escuro)
		{
			if (Escuro == escuro)
			{
				return;
			}

			Escuro = escuro;
			Configuracao.GuardarPreferencia("tema", escuro ? "escuro" : "claro");
			foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
			{
				Aplicar(f);
			}
			TemaAlterado?.Invoke();
		}

		/// <summary>Converte uma cor da paleta para o tema atual (as outras cores ficam iguais).</summary>
		internal static Color Converter(Color cor)
		{
			if (cor.IsEmpty || cor.A < 255)
			{
				return cor;
			}

			int argb = cor.ToArgb();
			foreach ((Color claro, Color escuro) in Mapa)
			{
				if (Escuro && claro.ToArgb() == argb)
				{
					return escuro;
				}
				if (!Escuro && escuro.ToArgb() == argb)
				{
					return claro;
				}
			}

			return cor;
		}

		/// <summary>Aplica o tema atual a um ecrã (ou controlo) e a todos os filhos.</summary>
		internal static void Aplicar(Control raiz)
		{
			raiz.SuspendLayout();
			AplicarCores(raiz);
			raiz.ResumeLayout(false);
			raiz.Invalidate(true);
		}

		private static void AplicarCores(Control c)
		{
			Color fundo = Converter(c.BackColor);
			if (fundo.ToArgb() != c.BackColor.ToArgb())
			{
				c.BackColor = fundo;
			}

			Color texto = Converter(c.ForeColor);
			if (texto.ToArgb() != c.ForeColor.ToArgb())
			{
				c.ForeColor = texto;
			}

			if (c is Form || c is TextBoxBase { Multiline: true } || c is ScrollableControl { AutoScroll: true })
			{
				AplicarJanela(c);
			}

			foreach (Control filho in c.Controls)
			{
				AplicarCores(filho);
			}
		}

		private static readonly ConditionalWeakTable<Control, object> Ligados = new();

		/// <summary>Barra de título e barras de deslocamento escuras (Windows 10/11).</summary>
		private static void AplicarJanela(Control c)
		{
			if (!Ligados.TryGetValue(c, out _))
			{
				Ligados.Add(c, new object());
				c.HandleCreated += (_, _) => AplicarJanelaAgora(c);
			}

			if (c.IsHandleCreated)
			{
				AplicarJanelaAgora(c);
			}
		}

		private static void AplicarJanelaAgora(Control c)
		{
			try
			{
				if (c is Form)
				{
					int valor = Escuro ? 1 : 0;
					_ = DwmSetWindowAttribute(c.Handle, 20, ref valor, sizeof(int));
				}
				else
				{
					_ = SetWindowTheme(c.Handle, Escuro ? "DarkMode_Explorer" : "Explorer", null);
				}
			}
			catch
			{
				// Versões antigas do Windows: ignora
			}
		}

		[DllImport("dwmapi.dll")]
		private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
		private static extern int SetWindowTheme(IntPtr hwnd, string? appName, string? idList);

		// Tipografia
		internal static readonly Font ButtonFont = new("Segoe UI Semibold", 10.5F, FontStyle.Bold);
		internal static readonly Font BodyFont = new("Segoe UI", 10.5F, FontStyle.Regular);
		internal static readonly Font SmallFont = new("Segoe UI", 9F, FontStyle.Regular);
		internal static readonly Font CardTitleFont = new("Segoe UI", 11F, FontStyle.Bold);
		internal static readonly Font CategoryFont = new("Segoe UI", 12F, FontStyle.Bold);
		internal static readonly Font HeroTitleFont = new("Segoe UI", 20F, FontStyle.Bold);
		internal static readonly Font HeroBodyFont = new("Segoe UI", 11.5F, FontStyle.Regular);
		internal static readonly Font BadgeFont = new("Segoe UI Semibold", 9.5F, FontStyle.Bold);

		internal const int ControlRadius = 12;

		internal static void PrepareGraphics(Graphics g)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.PixelOffsetMode = PixelOffsetMode.HighQuality;
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
		}

		/// <summary>Cor visível por trás de um controlo (para os cantos arredondados).</summary>
		internal static Color Backdrop(Control control)
		{
			Control? parent = control.Parent;
			while (parent != null && parent.BackColor.A < 255)
			{
				parent = parent.Parent;
			}

			return parent?.BackColor ?? Surface;
		}

		internal static GraphicsPath RoundedPath(Rectangle bounds, int radius)
		{
			GraphicsPath path = new();
			if (bounds.Width <= 0 || bounds.Height <= 0)
			{
				return path;
			}

			if (radius <= 0)
			{
				path.AddRectangle(bounds);
				return path;
			}

			int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
			Rectangle arc = new(bounds.Location, new Size(diameter, diameter));

			path.AddArc(arc, 180, 90);
			arc.X = bounds.Right - diameter;
			path.AddArc(arc, 270, 90);
			arc.Y = bounds.Bottom - diameter;
			path.AddArc(arc, 0, 90);
			arc.X = bounds.Left;
			path.AddArc(arc, 90, 90);
			path.CloseFigure();

			return path;
		}

		/// <summary>Logótipo STAP: palavra a negrito + sublinhado e ponto dourados.</summary>
		internal static void DrawWordmark(Graphics g, Rectangle bounds, bool centered)
		{
			const string word = "STAP";
			float fontSize = bounds.Height * 0.66F;
			string family = FontExists("Segoe UI Black") ? "Segoe UI Black" : "Segoe UI";
			Font font = new(family, fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
			while (fontSize > 8F && g.MeasureString(word, font).Width > bounds.Width - 4)
			{
				font.Dispose();
				fontSize -= 1F;
				font = new Font(family, fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
			}

			SizeF size = g.MeasureString(word, font);
			float x = centered ? bounds.X + (bounds.Width - size.Width) / 2F : bounds.X;
			float y = bounds.Y + (bounds.Height - size.Height) / 2F - bounds.Height * 0.06F;
			g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
			using (Brush ink = new SolidBrush(Ink))
			{
				g.DrawString(word, font, ink, x, y);
			}

			float lineHeight = Math.Max(3F, bounds.Height / 14F);
			float lineWidth = size.Width * 0.42F;
			float lineX = centered ? bounds.X + (bounds.Width - lineWidth) / 2F : x + size.Width * 0.06F;
			float lineY = y + size.Height * 0.88F;
			using (Brush gold = new SolidBrush(Gold))
			using (GraphicsPath line = RoundedPath(Rectangle.Round(new RectangleF(lineX, lineY, lineWidth, lineHeight)), (int)Math.Max(1, lineHeight / 2)))
			{
				g.FillPath(gold, line);
				g.FillEllipse(gold, lineX + lineWidth + lineHeight * 0.9F, lineY, lineHeight, lineHeight);
			}

			font.Dispose();
		}

		private static bool? _hasBlack;
		private static bool FontExists(string name)
		{
			if (_hasBlack.HasValue)
			{
				return _hasBlack.Value;
			}

			using Font test = new(name, 10F);
			_hasBlack = string.Equals(test.Name, name, StringComparison.OrdinalIgnoreCase);
			return _hasBlack.Value;
		}

		/// <summary>Ilustração (casa, candeeiro, cadeira) desenhada num retângulo 360x126 escalado.</summary>
		internal static void DrawIllustration(Graphics graphics, RectangleF bounds)
		{
			GraphicsState saved = graphics.Save();
			float scale = Math.Min(bounds.Width / 360F, bounds.Height / 126F);
			graphics.TranslateTransform(bounds.X + (bounds.Width - 360F * scale) / 2F, bounds.Y + (bounds.Height - 126F * scale) / 2F);
			graphics.ScaleTransform(scale, scale);
			const int w = 360;

			using (Brush shadowBrush = new SolidBrush(Color.FromArgb(22, 0, 0, 0)))
			{
				graphics.FillEllipse(shadowBrush, 70, 100, 220, 14);
			}

			using Pen inkPen = new(Color.FromArgb(42, 53, 66), 3F)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			};

			using (Brush wallBrush = new SolidBrush(Color.FromArgb(255, 247, 231)))
			using (Brush roofBrush = new SolidBrush(Color.FromArgb(226, 87, 70)))
			using (Brush doorBrush = new SolidBrush(Gold))
			using (Brush windowBrush = new SolidBrush(Color.FromArgb(198, 242, 239)))
			{
				Point[] roof = { new(w / 2 - 46, 54), new(w / 2, 18), new(w / 2 + 46, 54) };
				graphics.FillPolygon(roofBrush, roof);
				graphics.DrawPolygon(inkPen, roof);
				graphics.FillRectangle(wallBrush, w / 2 - 36, 54, 72, 50);
				graphics.DrawRectangle(inkPen, w / 2 - 36, 54, 72, 50);
				graphics.FillRectangle(doorBrush, w / 2 - 9, 74, 18, 30);
				graphics.DrawRectangle(inkPen, w / 2 - 9, 74, 18, 30);
				graphics.FillRectangle(windowBrush, w / 2 - 28, 62, 14, 12);
				graphics.DrawRectangle(inkPen, w / 2 - 28, 62, 14, 12);
				graphics.FillRectangle(windowBrush, w / 2 + 14, 62, 14, 12);
				graphics.DrawRectangle(inkPen, w / 2 + 14, 62, 14, 12);
			}

			using (Brush lampBrush = new SolidBrush(Color.FromArgb(255, 232, 160)))
			{
				graphics.DrawLine(inkPen, 84, 50, 84, 100);
				graphics.DrawLine(inkPen, 66, 100, 102, 100);
				Point[] shade = { new(68, 30), new(100, 30), new(108, 52), new(60, 52) };
				graphics.FillPolygon(lampBrush, shade);
				graphics.DrawPolygon(inkPen, shade);
			}

			using (Brush chairBrush = new SolidBrush(Color.FromArgb(108, 144, 214)))
			{
				graphics.FillRectangle(chairBrush, 256, 46, 36, 34);
				graphics.DrawRectangle(inkPen, 256, 46, 36, 34);
				graphics.FillRectangle(chairBrush, 248, 76, 52, 10);
				graphics.DrawRectangle(inkPen, 248, 76, 52, 10);
				graphics.DrawLine(inkPen, 254, 86, 250, 102);
				graphics.DrawLine(inkPen, 294, 86, 298, 102);
			}

			using (Brush plantBrush = new SolidBrush(Color.FromArgb(93, 139, 91)))
			{
				graphics.FillEllipse(plantBrush, w / 2 - 72, 80, 22, 22);
				graphics.FillEllipse(plantBrush, w / 2 + 50, 80, 22, 22);
			}

			using (Pen goldPen = new(Gold, 3F) { StartCap = LineCap.Round, EndCap = LineCap.Round })
			{
				DrawSparkle(graphics, goldPen, 40, 24, 6);
				DrawSparkle(graphics, goldPen, 318, 26, 7);
				DrawSparkle(graphics, goldPen, 226, 18, 5);
			}

			graphics.Restore(saved);
		}

		private static void DrawSparkle(Graphics g, Pen pen, float cx, float cy, float size)
		{
			g.DrawLine(pen, cx - size, cy, cx + size, cy);
			g.DrawLine(pen, cx, cy - size, cx, cy + size);
		}

		internal static void DrawIcon(Graphics g, StapIcon kind, RectangleF r, Color color)
		{
			if (kind == StapIcon.None)
			{
				return;
			}

			float s = r.Width / 18F;
			using Pen pen = new(color, 1.8F * s)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			};
			PointF P(float px, float py) => new(r.X + px * r.Width, r.Y + py * r.Height);

			switch (kind)
			{
				case StapIcon.Search:
					g.DrawEllipse(pen, r.X + r.Width * 0.08F, r.Y + r.Height * 0.08F, r.Width * 0.6F, r.Height * 0.6F);
					g.DrawLine(pen, P(0.6F, 0.6F), P(0.92F, 0.92F));
					break;
				case StapIcon.Plus:
					g.DrawLine(pen, P(0.5F, 0.16F), P(0.5F, 0.84F));
					g.DrawLine(pen, P(0.16F, 0.5F), P(0.84F, 0.5F));
					break;
				case StapIcon.ArrowRight:
					g.DrawLine(pen, P(0.14F, 0.5F), P(0.86F, 0.5F));
					g.DrawLines(pen, new[] { P(0.56F, 0.2F), P(0.86F, 0.5F), P(0.56F, 0.8F) });
					break;
				case StapIcon.ArrowLeft:
					g.DrawLine(pen, P(0.14F, 0.5F), P(0.86F, 0.5F));
					g.DrawLines(pen, new[] { P(0.44F, 0.2F), P(0.14F, 0.5F), P(0.44F, 0.8F) });
					break;
				case StapIcon.Copy:
					using (GraphicsPath back = RoundedPath(Rectangle.Round(new RectangleF(r.X + r.Width * 0.1F, r.Y + r.Height * 0.1F, r.Width * 0.54F, r.Height * 0.54F)), Math.Max(1, (int)(2 * s))))
					{
						g.DrawPath(pen, back);
					}
					using (GraphicsPath front = RoundedPath(Rectangle.Round(new RectangleF(r.X + r.Width * 0.36F, r.Y + r.Height * 0.36F, r.Width * 0.54F, r.Height * 0.54F)), Math.Max(1, (int)(2 * s))))
					{
						g.DrawPath(pen, front);
					}
					break;
				case StapIcon.Refresh:
					g.DrawArc(pen, r.X + r.Width * 0.14F, r.Y + r.Height * 0.14F, r.Width * 0.72F, r.Height * 0.72F, -60, 300);
					g.DrawLines(pen, new[] { P(0.62F, 0.12F), P(0.84F, 0.2F), P(0.78F, 0.42F) });
					break;
				case StapIcon.Check:
					g.DrawLines(pen, new[] { P(0.14F, 0.52F), P(0.4F, 0.78F), P(0.88F, 0.24F) });
					break;
				case StapIcon.User:
					g.DrawEllipse(pen, r.X + r.Width * 0.32F, r.Y + r.Height * 0.1F, r.Width * 0.36F, r.Height * 0.36F);
					g.DrawArc(pen, r.X + r.Width * 0.14F, r.Y + r.Height * 0.56F, r.Width * 0.72F, r.Height * 0.66F, 180, 180);
					break;
				case StapIcon.Lock:
					using (GraphicsPath body = RoundedPath(Rectangle.Round(new RectangleF(r.X + r.Width * 0.18F, r.Y + r.Height * 0.44F, r.Width * 0.64F, r.Height * 0.46F)), Math.Max(1, (int)(3 * s))))
					{
						g.DrawPath(pen, body);
					}
					g.DrawArc(pen, r.X + r.Width * 0.3F, r.Y + r.Height * 0.1F, r.Width * 0.4F, r.Height * 0.62F, 180, 180);
					break;
				case StapIcon.Mail:
					using (GraphicsPath envelope = RoundedPath(Rectangle.Round(new RectangleF(r.X + r.Width * 0.08F, r.Y + r.Height * 0.2F, r.Width * 0.84F, r.Height * 0.6F)), Math.Max(1, (int)(2 * s))))
					{
						g.DrawPath(pen, envelope);
					}
					g.DrawLines(pen, new[] { P(0.12F, 0.28F), P(0.5F, 0.56F), P(0.88F, 0.28F) });
					break;
				case StapIcon.Phone:
					using (GraphicsPath phone = RoundedPath(Rectangle.Round(new RectangleF(r.X + r.Width * 0.26F, r.Y + r.Height * 0.06F, r.Width * 0.48F, r.Height * 0.88F)), Math.Max(1, (int)(3 * s))))
					{
						g.DrawPath(pen, phone);
					}
					g.DrawLine(pen, P(0.44F, 0.8F), P(0.56F, 0.8F));
					break;
				case StapIcon.Pin:
					using (GraphicsPath pin = new())
					{
						pin.AddArc(r.X + r.Width * 0.2F, r.Y + r.Height * 0.06F, r.Width * 0.6F, r.Height * 0.6F, 150, 240);
						pin.AddLine(P(0.76F, 0.52F), P(0.5F, 0.92F));
						pin.AddLine(P(0.5F, 0.92F), P(0.24F, 0.52F));
						pin.CloseFigure();
						g.DrawPath(pen, pin);
					}
					g.DrawEllipse(pen, r.X + r.Width * 0.42F, r.Y + r.Height * 0.28F, r.Width * 0.16F, r.Height * 0.16F);
					break;
				case StapIcon.Image:
					using (GraphicsPath frame = RoundedPath(Rectangle.Round(new RectangleF(r.X + r.Width * 0.06F, r.Y + r.Height * 0.14F, r.Width * 0.88F, r.Height * 0.72F)), Math.Max(1, (int)(3 * s))))
					{
						g.DrawPath(pen, frame);
					}
					g.DrawEllipse(pen, r.X + r.Width * 0.26F, r.Y + r.Height * 0.3F, r.Width * 0.14F, r.Height * 0.14F);
					g.DrawLines(pen, new[] { P(0.14F, 0.76F), P(0.42F, 0.52F), P(0.6F, 0.68F), P(0.72F, 0.58F), P(0.88F, 0.72F) });
					break;
				case StapIcon.Trash:
					g.DrawLine(pen, P(0.12F, 0.26F), P(0.88F, 0.26F));
					g.DrawLines(pen, new[] { P(0.38F, 0.26F), P(0.4F, 0.12F), P(0.6F, 0.12F), P(0.62F, 0.26F) });
					g.DrawLines(pen, new[] { P(0.22F, 0.26F), P(0.28F, 0.88F), P(0.72F, 0.88F), P(0.78F, 0.26F) });
					g.DrawLine(pen, P(0.42F, 0.42F), P(0.42F, 0.72F));
					g.DrawLine(pen, P(0.58F, 0.42F), P(0.58F, 0.72F));
					break;
				case StapIcon.Tag:
					g.DrawLines(pen, new[] { P(0.12F, 0.14F), P(0.52F, 0.14F), P(0.9F, 0.52F), P(0.52F, 0.9F), P(0.12F, 0.5F), P(0.12F, 0.14F) });
					g.DrawEllipse(pen, r.X + r.Width * 0.26F, r.Y + r.Height * 0.28F, r.Width * 0.12F, r.Height * 0.12F);
					break;
				case StapIcon.Edit:
					g.DrawLines(pen, new[] { P(0.14F, 0.86F), P(0.18F, 0.66F), P(0.68F, 0.16F), P(0.86F, 0.34F), P(0.36F, 0.84F), P(0.14F, 0.86F) });
					g.DrawLine(pen, P(0.58F, 0.26F), P(0.76F, 0.44F));
					break;
				case StapIcon.Logout:
					g.DrawLines(pen, new[] { P(0.5F, 0.14F), P(0.16F, 0.14F), P(0.16F, 0.86F), P(0.5F, 0.86F) });
					g.DrawLine(pen, P(0.4F, 0.5F), P(0.9F, 0.5F));
					g.DrawLines(pen, new[] { P(0.72F, 0.32F), P(0.9F, 0.5F), P(0.72F, 0.68F) });
					break;
				case StapIcon.Eye:
					g.DrawArc(pen, r.X + r.Width * 0.06F, r.Y + r.Height * 0.24F, r.Width * 0.88F, r.Height * 0.76F, 200, 140);
					g.DrawArc(pen, r.X + r.Width * 0.06F, r.Y + r.Height * 0.0F, r.Width * 0.88F, r.Height * 0.76F, 20, 140);
					g.DrawEllipse(pen, r.X + r.Width * 0.38F, r.Y + r.Height * 0.38F, r.Width * 0.24F, r.Height * 0.24F);
					break;
				case StapIcon.Chat:
					using (GraphicsPath box = RoundedPath(Rectangle.Round(new RectangleF(r.X + r.Width * 0.08F, r.Y + r.Height * 0.12F, r.Width * 0.84F, r.Height * 0.6F)), Math.Max(2, (int)(4 * s))))
					{
						g.DrawPath(pen, box);
					}
					g.DrawLines(pen, new[] { P(0.3F, 0.72F), P(0.24F, 0.9F), P(0.48F, 0.72F) });
					break;
				case StapIcon.Heart:
				case StapIcon.HeartFilled:
					using (GraphicsPath heart = new())
					{
						heart.AddArc(r.X + r.Width * 0.08F, r.Y + r.Height * 0.16F, r.Width * 0.42F, r.Height * 0.42F, 135, 225);
						heart.AddArc(r.X + r.Width * 0.5F, r.Y + r.Height * 0.16F, r.Width * 0.42F, r.Height * 0.42F, 180, 225);
						heart.AddLine(P(0.858F, 0.518F), P(0.5F, 0.88F));
						heart.CloseFigure();
						if (kind == StapIcon.HeartFilled)
						{
							using Brush fill = new SolidBrush(color);
							g.FillPath(fill, heart);
						}
						g.DrawPath(pen, heart);
					}
					break;
				case StapIcon.Star:
				case StapIcon.StarFilled:
					using (GraphicsPath star = new())
					{
						star.AddPolygon(PontosEstrela(r));
						if (kind == StapIcon.StarFilled)
						{
							using Brush fill = new SolidBrush(color);
							g.FillPath(fill, star);
						}
						g.DrawPath(pen, star);
					}
					break;
				case StapIcon.Swap:
					g.DrawLine(pen, P(0.14F, 0.32F), P(0.86F, 0.32F));
					g.DrawLines(pen, new[] { P(0.66F, 0.14F), P(0.86F, 0.32F), P(0.66F, 0.5F) });
					g.DrawLine(pen, P(0.86F, 0.68F), P(0.14F, 0.68F));
					g.DrawLines(pen, new[] { P(0.34F, 0.5F), P(0.14F, 0.68F), P(0.34F, 0.86F) });
					break;
				case StapIcon.Moon:
					using (GraphicsPath moon = new())
					{
						moon.AddArc(r.X + r.Width * 0.14F, r.Y + r.Height * 0.14F, r.Width * 0.72F, r.Height * 0.72F, 14.1F, 248.5F);
						moon.AddArc(r.X + r.Width * 0.38F, r.Y + r.Height * 0.04F, r.Width * 0.6F, r.Height * 0.6F, 221.1F, -165.4F);
						moon.CloseFigure();
						g.DrawPath(pen, moon);
					}
					break;
				case StapIcon.Sun:
					g.DrawEllipse(pen, r.X + r.Width * 0.32F, r.Y + r.Height * 0.32F, r.Width * 0.36F, r.Height * 0.36F);
					for (int i = 0; i < 8; i++)
					{
						double a = i * Math.PI / 4;
						float cx = (float)Math.Cos(a), cy = (float)Math.Sin(a);
						g.DrawLine(pen, P(0.5F + cx * 0.3F, 0.5F + cy * 0.3F), P(0.5F + cx * 0.42F, 0.5F + cy * 0.42F));
					}
					break;
				case StapIcon.Send:
					g.DrawPolygon(pen, new[] { P(0.1F, 0.46F), P(0.9F, 0.12F), P(0.6F, 0.9F), P(0.46F, 0.56F) });
					g.DrawLine(pen, P(0.46F, 0.56F), P(0.9F, 0.12F));
					break;
				case StapIcon.Google:
					using (Font font = new("Segoe UI", r.Height * 0.95F, FontStyle.Bold, GraphicsUnit.Pixel))
					using (Brush blue = new SolidBrush(Color.FromArgb(66, 133, 244)))
					using (StringFormat format = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
					{
						g.DrawString("G", font, blue, new RectangleF(r.X - 2, r.Y - 1, r.Width + 4, r.Height + 2), format);
					}
					break;
			}
		}

		private static PointF[] PontosEstrela(RectangleF r)
		{
			PointF[] pts = new PointF[10];
			float cx = r.X + r.Width / 2F, cy = r.Y + r.Height * 0.54F;
			for (int i = 0; i < 10; i++)
			{
				double a = -Math.PI / 2 + i * Math.PI / 5;
				float raio = (i % 2 == 0 ? 0.46F : 0.2F) * r.Width;
				pts[i] = new PointF(cx + (float)Math.Cos(a) * raio, cy + (float)Math.Sin(a) * raio);
			}
			return pts;
		}

		/// <summary>Desenha 5 estrelas (preenchidas até ao valor, com meias estrelas).</summary>
		internal static void DrawStars(Graphics g, RectangleF area, double valor, Color cheia, Color vazia, float espaco = 4F)
		{
			float tamanho = Math.Min(area.Height, (area.Width - espaco * 4) / 5F);
			for (int i = 0; i < 5; i++)
			{
				RectangleF r = new(area.X + i * (tamanho + espaco), area.Y + (area.Height - tamanho) / 2F, tamanho, tamanho);
				double parte = Math.Clamp(valor - i, 0, 1);
				using GraphicsPath star = new();
				star.AddPolygon(PontosEstrela(r));
				using (Brush fundo = new SolidBrush(vazia))
				{
					g.FillPath(fundo, star);
				}
				if (parte > 0)
				{
					Region antes = g.Clip;
					g.SetClip(new RectangleF(r.X, r.Y, (float)(r.Width * (parte >= 0.75 ? 1 : parte >= 0.25 ? 0.5 : 0)), r.Height), CombineMode.Intersect);
					using (Brush fill = new SolidBrush(cheia))
					{
						g.FillPath(fill, star);
					}
					g.Clip = antes;
				}
			}
		}

		internal static void DrawCategoryIcon(Graphics graphics, Rectangle circle, Color circleColor, StapCategory kind)
		{
			using (Brush circleBrush = new SolidBrush(circleColor))
			{
				graphics.FillEllipse(circleBrush, circle);
			}

			GraphicsState saved = graphics.Save();
			graphics.TranslateTransform(circle.X, circle.Y);
			graphics.ScaleTransform(circle.Width / 112F, circle.Height / 112F);

			using Pen inkPen = new(InkFixo, 4)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			};
			using Brush whiteBrush = new SolidBrush(Color.White);
			using Brush goldBrush = new SolidBrush(Gold);

			switch (kind)
			{
				case StapCategory.Technology:
					using (GraphicsPath screen = RoundedPath(new Rectangle(26, 28, 60, 42), 5))
					{
						graphics.FillPath(whiteBrush, screen);
						graphics.DrawPath(inkPen, screen);
					}
					graphics.DrawLine(inkPen, 44, 84, 68, 84);
					graphics.DrawLine(inkPen, 56, 70, 56, 84);
					break;
				case StapCategory.School:
					using (GraphicsPath book = RoundedPath(new Rectangle(30, 28, 46, 58), 4))
					{
						graphics.FillPath(goldBrush, book);
						graphics.DrawPath(inkPen, book);
					}
					graphics.DrawLine(inkPen, 42, 40, 64, 40);
					graphics.DrawLine(inkPen, 42, 52, 64, 52);
					using (Pen pencil = new(Color.FromArgb(230, 91, 70), 6) { StartCap = LineCap.Round, EndCap = LineCap.Round })
					{
						graphics.DrawLine(pencil, 84, 30, 64, 88);
					}
					break;
				case StapCategory.Clothes:
					Point[] shirt =
					{
						new(34, 30), new(47, 22), new(56, 34), new(65, 22), new(78, 30),
						new(90, 52), new(76, 60), new(76, 88), new(36, 88), new(36, 60), new(22, 52)
					};
					graphics.FillPolygon(whiteBrush, shirt);
					graphics.DrawPolygon(inkPen, shirt);
					break;
				case StapCategory.Mixed:
					Point[] boxTop = { new(34, 40), new(56, 28), new(78, 40), new(56, 52) };
					Point[] boxLeft = { new(34, 40), new(56, 52), new(56, 84), new(34, 70) };
					Point[] boxRight = { new(78, 40), new(56, 52), new(56, 84), new(78, 70) };
					using (Brush sideBrush = new SolidBrush(Color.FromArgb(240, 244, 248)))
					{
						graphics.FillPolygon(goldBrush, boxTop);
						graphics.FillPolygon(whiteBrush, boxLeft);
						graphics.FillPolygon(sideBrush, boxRight);
					}
					graphics.DrawPolygon(inkPen, boxTop);
					graphics.DrawPolygon(inkPen, boxLeft);
					graphics.DrawPolygon(inkPen, boxRight);
					break;
			}

			graphics.Restore(saved);
		}

		internal static string TempoRelativo(DateTime utc)
		{
			DateTime local = utc.Kind == DateTimeKind.Utc ? utc.ToLocalTime() : utc;
			int dias = (DateTime.Now.Date - local.Date).Days;
			return dias switch
			{
				<= 0 => "Hoje, " + local.ToString("HH:mm"),
				1 => "Ontem",
				< 7 => $"Há {dias} dias",
				< 30 => $"Há {dias / 7} semana{(dias / 7 > 1 ? "s" : "")}",
				_ => local.ToString("dd/MM/yyyy")
			};
		}
	}
}
