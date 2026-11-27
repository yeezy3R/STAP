using System.ComponentModel;
using System.Drawing.Drawing2D;
using STAP.Modelos;

namespace STAP.Controles
{
	public enum StapButtonKind { Primary, Dark, Secondary, Link, Ghost, Avatar, Danger }

	public enum StapIcon { None, Search, Plus, ArrowRight, ArrowLeft, Check, User, Lock, Mail, Phone, Pin, Image, Trash, Google, Tag, Edit, Logout, Eye, Copy, Refresh, Chat, Heart, HeartFilled, Star, StarFilled, Swap, Moon, Sun, Send }

	public enum StapCategory { Technology, School, Clothes, Mixed }

	/// <summary>Botão com cantos arredondados, estados de hover/pressão e ícone opcional.</summary>
	[ToolboxItem(true)]
	public class StapButton : Button
	{
		private StapButtonKind _kind = StapButtonKind.Primary;
		private StapIcon _icon = StapIcon.None;
		private bool _iconAfterText;
		private string _avatarText = "";
		private int _badgeCount;
		private bool _hover;
		private bool _pressed;

		public StapButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
			FlatStyle = FlatStyle.Flat;
			FlatAppearance.BorderSize = 0;
			UseVisualStyleBackColor = false;
			Cursor = Cursors.Hand;
			Font = AppTheme.ButtonFont;
			Size = new Size(160, 44);
		}

		[Category("STAP"), DefaultValue(StapButtonKind.Primary)]
		public StapButtonKind Kind { get => _kind; set { _kind = value; Invalidate(); } }

		[Category("STAP"), DefaultValue(StapIcon.None)]
		public StapIcon Icon { get => _icon; set { _icon = value; Invalidate(); } }

		[Category("STAP"), DefaultValue(false)]
		public bool IconAfterText { get => _iconAfterText; set { _iconAfterText = value; Invalidate(); } }

		/// <summary>Iniciais mostradas no botão redondo (Kind = Avatar).</summary>
		[Category("STAP"), DefaultValue("")]
		public string AvatarText { get => _avatarText; set { _avatarText = value ?? ""; Invalidate(); } }

		/// <summary>Número mostrado num círculo dourado no canto (0 = escondido).</summary>
		[Category("STAP"), DefaultValue(0)]
		public int BadgeCount { get => _badgeCount; set { _badgeCount = Math.Max(0, value); Invalidate(); } }

		protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnMouseDown(MouseEventArgs mevent) { if (mevent.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(mevent); }
		protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }
		protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
		protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
		protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			AppTheme.PrepareGraphics(g);
			Color backdrop = AppTheme.Backdrop(this);
			g.Clear(backdrop);

			bool enabled = Enabled;
			bool hover = enabled && _hover;
			bool pressed = enabled && _pressed;
			Color fill;
			Color border = Color.Empty;
			Color fore;

			switch (_kind)
			{
				case StapButtonKind.Primary:
					fill = !enabled ? AppTheme.Disabled : pressed ? AppTheme.PrimaryPressed : hover ? AppTheme.PrimaryHover : AppTheme.PrimaryFill;
					fore = AppTheme.PrimaryText;
					break;
				case StapButtonKind.Dark:
					fill = !enabled ? AppTheme.Disabled : pressed ? AppTheme.InkPressed : hover ? AppTheme.InkHover : AppTheme.Ink;
					fore = AppTheme.Surface;
					break;
				case StapButtonKind.Danger:
					fill = !enabled ? AppTheme.Disabled : pressed || hover ? AppTheme.DangerHover : AppTheme.Danger;
					fore = Color.White;
					break;
				case StapButtonKind.Secondary:
					fill = pressed ? AppTheme.Pressed : hover ? AppTheme.Surface : AppTheme.InputBackground;
					border = hover ? AppTheme.BorderHover : AppTheme.Border;
					fore = enabled ? AppTheme.Ink : AppTheme.Subtle;
					break;
				case StapButtonKind.Link:
					fill = pressed ? AppTheme.GoldSoftPressed : hover ? AppTheme.GoldSoft : backdrop;
					fore = enabled ? AppTheme.GoldDark : AppTheme.Subtle;
					break;
				case StapButtonKind.Ghost:
					fill = pressed ? AppTheme.Pressed : hover ? AppTheme.HoverTint : backdrop;
					fore = enabled ? AppTheme.TextSecondary : AppTheme.Subtle;
					break;
				default:
					fill = pressed || hover ? AppTheme.GoldSoftPressed : AppTheme.GoldSoft;
					border = hover ? AppTheme.GoldDark : AppTheme.Gold;
					fore = AppTheme.Ink;
					break;
			}

			Rectangle r = new(0, 0, Width - 1, Height - 1);
			if (_kind == StapButtonKind.Avatar)
			{
				Rectangle circle = Rectangle.Inflate(r, -1, -1);
				using (Brush brush = new SolidBrush(fill))
				using (Pen pen = new(border, Math.Max(1.8F, Width / 40F)))
				{
					g.FillEllipse(brush, circle);
					g.DrawEllipse(pen, circle);
				}

				if (_avatarText.Length > 0)
				{
					using Font initials = new("Segoe UI Semibold", Math.Max(8F, Height * 0.26F), FontStyle.Bold, GraphicsUnit.Pixel);
					TextRenderer.DrawText(g, _avatarText, initials, r, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
				}
				else
				{
					float iconSize = Height * 0.5F;
					AppTheme.DrawIcon(g, _icon == StapIcon.None ? StapIcon.User : _icon, new RectangleF((Width - iconSize) / 2F, (Height - iconSize) / 2F, iconSize, iconSize), fore);
				}
				DrawBadge(g);
				return;
			}

			int radius = _kind == StapButtonKind.Link ? 8 : AppTheme.ControlRadius;
			using (GraphicsPath path = AppTheme.RoundedPath(r, radius))
			{
				using Brush brush = new SolidBrush(fill);
				g.FillPath(brush, path);
				if (border != Color.Empty)
				{
					using Pen pen = new(border);
					g.DrawPath(pen, path);
				}
			}

			if (Focused && ShowFocusCues && _kind != StapButtonKind.Link)
			{
				using GraphicsPath focusPath = AppTheme.RoundedPath(Rectangle.Inflate(r, -3, -3), Math.Max(2, radius - 3));
				using Pen focusPen = new(AppTheme.Gold, 1.5F);
				g.DrawPath(focusPen, focusPath);
			}

			string text = Text;
			bool hasIcon = _icon != StapIcon.None;
			const int iconPx = 18;
			int gap = hasIcon && text.Length > 0 ? 8 : 0;
			Size textSize = text.Length > 0 ? TextRenderer.MeasureText(g, text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine) : Size.Empty;
			int total = textSize.Width + (hasIcon ? iconPx + gap : 0);
			int startX = Math.Max(4, (Width - total) / 2);
			int iconX = _iconAfterText ? startX + textSize.Width + gap : startX;
			int textX = _iconAfterText || !hasIcon ? startX : startX + iconPx + gap;

			if (hasIcon)
			{
				AppTheme.DrawIcon(g, _icon, new RectangleF(iconX, (Height - iconPx) / 2F, iconPx, iconPx), fore);
			}

			if (text.Length > 0)
			{
				TextRenderer.DrawText(g, text, Font, new Rectangle(textX, 0, Math.Min(textSize.Width + 2, Width - textX), Height), fore, fill,
					TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
			}

			DrawBadge(g);
		}

		private void DrawBadge(Graphics g)
		{
			if (_badgeCount <= 0)
			{
				return;
			}

			string n = _badgeCount > 99 ? "99+" : _badgeCount.ToString();
			using Font font = new("Segoe UI", 7.5F, FontStyle.Bold);
			int w = Math.Max(18, TextRenderer.MeasureText(n, font).Width + 6);
			Rectangle badge = new(Width - w - 1, 1, w, 18);
			using (GraphicsPath pill = AppTheme.RoundedPath(badge, 9))
			using (Brush brush = new SolidBrush(AppTheme.Gold))
			using (Pen ring = new(AppTheme.Surface, 2F))
			{
				g.FillPath(brush, pill);
				g.DrawPath(ring, pill);
			}
			TextRenderer.DrawText(g, n, font, badge, AppTheme.InkFixo, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
		}
	}

	/// <summary>
	/// Moldura arredondada para uma TextBox ou ComboBox (coloca o campo dentro dela no designer).
	/// Fica dourada quando o campo está em foco.
	/// </summary>
	[ToolboxItem(true)]
	public class StapInputFrame : Panel
	{
		private StapIcon _icon = StapIcon.None;
		private bool _hover;
		private bool _invalid;

		public StapInputFrame()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
			BackColor = AppTheme.InputBackground;
			Size = new Size(300, 44);
			Cursor = Cursors.IBeam;
		}

		[Category("STAP"), DefaultValue(StapIcon.None)]
		public StapIcon Icon { get => _icon; set { _icon = value; PerformLayout(); Invalidate(); } }

		/// <summary>Contorno vermelho para indicar um erro de validação.</summary>
		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Invalid { get => _invalid; set { _invalid = value; Invalidate(); } }

		private Control? Field => Controls.Count > 0 ? Controls[0] : null;

		protected override void OnControlAdded(ControlEventArgs e)
		{
			base.OnControlAdded(e);
			Control c = e.Control!;
			c.Enter += (_, _) => { c.BackColor = AppTheme.Surface; Invalidate(); };
			c.Leave += (_, _) => { c.BackColor = AppTheme.InputBackground; Invalidate(); };
			c.MouseEnter += (_, _) => { _hover = true; Invalidate(); };
			c.MouseLeave += (_, _) => { _hover = ClientRectangle.Contains(PointToClient(Cursor.Position)); Invalidate(); };
			c.TextChanged += (_, _) => { if (_invalid) { Invalid = false; } };
			if (c is TextBox t)
			{
				t.BorderStyle = BorderStyle.None;
			}
			PerformLayout();
		}

		protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { _hover = ClientRectangle.Contains(PointToClient(Cursor.Position)); Invalidate(); base.OnMouseLeave(e); }
		protected override void OnClick(EventArgs e) { Field?.Focus(); base.OnClick(e); }

		protected override void OnLayout(LayoutEventArgs levent)
		{
			base.OnLayout(levent);
			Control? field = Field;
			if (field == null)
			{
				return;
			}

			int left = _icon == StapIcon.None ? 14 : 42;
			if (field is ComboBox)
			{
				field.Bounds = new Rectangle(left - 8, (Height - field.Height) / 2, Math.Max(20, Width - left), field.Height);
				return;
			}

			int width = Math.Max(10, Width - left - 14);
			if (field is TextBox { Multiline: true })
			{
				field.Bounds = new Rectangle(left, 11, width, Math.Max(10, Height - 22));
				return;
			}

			int height = TextRenderer.MeasureText("Ág", field.Font).Height + 2;
			field.Bounds = new Rectangle(left, (Height - height) / 2, width, height);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			AppTheme.PrepareGraphics(g);
			g.Clear(AppTheme.Backdrop(this));
			bool focused = ContainsFocus;
			Rectangle r = new(0, 0, Width - 1, Height - 1);

			if (focused || _invalid)
			{
				using GraphicsPath halo = AppTheme.RoundedPath(r, AppTheme.ControlRadius);
				using Pen haloPen = new(Color.FromArgb(60, _invalid ? AppTheme.Danger : AppTheme.Gold), 4F);
				g.DrawPath(haloPen, halo);
			}

			Rectangle inner = focused || _invalid ? Rectangle.Inflate(r, -1, -1) : r;
			Color borderColor = _invalid ? AppTheme.Danger : focused ? AppTheme.Gold : _hover ? AppTheme.BorderHover : AppTheme.Border;
			using (GraphicsPath path = AppTheme.RoundedPath(inner, AppTheme.ControlRadius))
			using (Brush fill = new SolidBrush(focused ? AppTheme.Surface : AppTheme.InputBackground))
			using (Pen border = new(borderColor, focused || _invalid ? 1.5F : 1F))
			{
				g.FillPath(fill, path);
				g.DrawPath(border, path);
			}

			if (_icon != StapIcon.None)
			{
				const float size = 18F;
				float y = Field is TextBox { Multiline: true } ? 13F : (Height - size) / 2F;
				AppTheme.DrawIcon(g, _icon, new RectangleF(14, y, size, size), focused ? AppTheme.GoldDark : AppTheme.Subtle);
			}
		}
	}

	/// <summary>Cartão branco com cantos arredondados e sombra opcional.</summary>
	[ToolboxItem(true)]
	public class StapCard : Panel
	{
		private int _radius = 18;
		private int _shadow;
		private Color _borderColor = Color.Empty;

		public StapCard()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
			BackColor = AppTheme.Surface;
		}

		[Category("STAP"), DefaultValue(18)]
		public int Radius { get => _radius; set { _radius = value; Invalidate(); } }

		/// <summary>Tamanho da sombra (px). A área branca fica recolhida por esta margem.</summary>
		[Category("STAP"), DefaultValue(0)]
		public int Shadow { get => _shadow; set { _shadow = Math.Max(0, value); Invalidate(); } }

		/// <summary>Cor do contorno (vazio = cor do tema).</summary>
		[Category("STAP")]
		public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

		private bool ShouldSerializeBorderColor() => !_borderColor.IsEmpty;
		private void ResetBorderColor() => BorderColor = Color.Empty;

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			AppTheme.PrepareGraphics(g);
			g.Clear(AppTheme.Backdrop(this));

			Rectangle surface = new(_shadow, _shadow, Width - _shadow * 2 - 1, Height - _shadow * 2 - 1);
			for (int i = _shadow; i >= 1; i--)
			{
				Rectangle s = Rectangle.Inflate(surface, i, i);
				s.Offset(0, Math.Min(4, _shadow / 2));
				using GraphicsPath path = AppTheme.RoundedPath(s, _radius + i);
				using Brush brush = new SolidBrush(Color.FromArgb(Math.Max(1, 9 - i * 9 / Math.Max(1, _shadow)), 11, 16, 22));
				g.FillPath(brush, path);
			}

			using (GraphicsPath path = AppTheme.RoundedPath(surface, _radius))
			using (Brush fill = new SolidBrush(BackColor))
			using (Pen border = new(_borderColor.IsEmpty ? AppTheme.Border : _borderColor))
			{
				g.FillPath(fill, path);
				g.DrawPath(border, path);
			}
		}
	}

	/// <summary>Barra superior branca com linha divisória por baixo.</summary>
	[ToolboxItem(true)]
	public class StapHeader : Panel
	{
		public StapHeader()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
			BackColor = AppTheme.Surface;
			Dock = DockStyle.Top;
			Height = 88;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.Clear(BackColor);
			using Pen pen = new(AppTheme.Divider);
			e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
		}
	}

	/// <summary>Logótipo STAP desenhado em vetor.</summary>
	[ToolboxItem(true)]
	public class StapLogo : Control
	{
		private bool _centered;

		public StapLogo()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
			Size = new Size(132, 48);
			TabStop = false;
		}

		[Category("STAP"), DefaultValue(false)]
		public bool Centered { get => _centered; set { _centered = value; Invalidate(); } }

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.Clear(AppTheme.Backdrop(this));
			AppTheme.PrepareGraphics(e.Graphics);
			AppTheme.DrawWordmark(e.Graphics, ClientRectangle, _centered);
		}
	}

	/// <summary>Ilustração decorativa (casa, candeeiro e cadeira).</summary>
	[ToolboxItem(true)]
	public class StapIllustration : Control
	{
		public StapIllustration()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
			Size = new Size(360, 126);
			TabStop = false;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.Clear(AppTheme.Backdrop(this));
			AppTheme.PrepareGraphics(e.Graphics);
			AppTheme.DrawIllustration(e.Graphics, ClientRectangle);
		}
	}

	/// <summary>Faixa de boas-vindas dourada. Text = título.</summary>
	[ToolboxItem(true)]
	public class StapHero : Control
	{
		private string _subtitle = "Compra, vende e troca com a tua comunidade escolar, de forma simples e segura.";

		public StapHero()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
			Size = new Size(900, 140);
			Text = "Dá uma nova vida ao que já não usas";
			TabStop = false;
		}

		[Category("STAP")]
		public string Subtitle { get => _subtitle; set { _subtitle = value ?? ""; Invalidate(); } }

		private bool ShouldSerializeSubtitle() => true;
		private void ResetSubtitle() => Subtitle = "";

		protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			AppTheme.PrepareGraphics(g);
			g.Clear(AppTheme.Backdrop(this));
			Rectangle bounds = new(0, 0, Width - 1, Height - 1);
			using (GraphicsPath path = AppTheme.RoundedPath(bounds, 20))
			using (Brush fill = new SolidBrush(AppTheme.GoldSoft))
			using (Pen border = new(AppTheme.GoldBorder))
			{
				g.FillPath(fill, path);
				g.DrawPath(border, path);
			}

			using (GraphicsPath accent = AppTheme.RoundedPath(new Rectangle(36, 32, 44, 6), 3))
			using (Brush gold = new SolidBrush(AppTheme.Gold))
			{
				g.FillPath(gold, accent);
			}

			const int artWidth = 300;
			bool showArt = Width > 760;
			int textRight = showArt ? Width - artWidth - 48 : Width - 36;
			TextRenderer.DrawText(g, Text, AppTheme.HeroTitleFont, new Rectangle(36, 46, textRight - 36, 44), AppTheme.Ink,
				TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
			TextRenderer.DrawText(g, _subtitle, AppTheme.HeroBodyFont, new Rectangle(36, 92, textRight - 36, 40), AppTheme.TextSecondary,
				TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

			if (showArt)
			{
				AppTheme.DrawIllustration(g, new RectangleF(Width - artWidth - 28, (Height - 110) / 2F, artWidth, 110));
			}
		}
	}

	/// <summary>Cartão de categoria clicável. Text = nome da categoria.</summary>
	[ToolboxItem(true)]
	[DefaultEvent("Click")]
	public class StapCategoryCard : Control
	{
		private Color _circleColor = Color.FromArgb(198, 242, 239);
		private StapCategory _category = StapCategory.Technology;
		private bool _selected;
		private bool _hover;

		public StapCategoryCard()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
			Size = new Size(260, 150);
			Cursor = Cursors.Hand;
			Font = AppTheme.CategoryFont;
		}

		[Category("STAP")]
		public Color CircleColor { get => _circleColor; set { _circleColor = value; Invalidate(); } }

		private bool ShouldSerializeCircleColor() => true;
		private void ResetCircleColor() => CircleColor = Color.FromArgb(198, 242, 239);

		[Category("STAP"), DefaultValue(StapCategory.Technology)]
		public StapCategory Category { get => _category; set { _category = value; Invalidate(); } }

		[Category("STAP"), DefaultValue(false)]
		public bool Selected { get => _selected; set { _selected = value; Invalidate(); } }

		protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
		protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
		protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode is Keys.Enter or Keys.Space)
			{
				OnClick(EventArgs.Empty);
				e.Handled = true;
			}
			base.OnKeyDown(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			AppTheme.PrepareGraphics(g);
			g.Clear(AppTheme.Backdrop(this));
			bool highlight = _selected || _hover || (Focused && ShowFocusCues);
			Rectangle bounds = new(0, 0, Width - 1, Height - 1);
			using (GraphicsPath path = AppTheme.RoundedPath(bounds, 18))
			using (Brush fill = new SolidBrush(_selected ? AppTheme.GoldSoft : _hover ? AppTheme.HoverTint : AppTheme.Surface))
			using (Pen border = new(highlight ? AppTheme.Gold : AppTheme.Border, _selected ? 2F : highlight ? 1.6F : 1F))
			{
				g.FillPath(fill, path);
				g.DrawPath(border, path);
			}

			int diameter = Math.Max(40, Math.Min(84, Height - 66));
			Rectangle circle = new((Width - diameter) / 2, 18, diameter, diameter);
			AppTheme.DrawCategoryIcon(g, circle, _circleColor, _category);

			TextRenderer.DrawText(g, Text, Font, new Rectangle(8, circle.Bottom + 10, Width - 16, 28), AppTheme.Ink,
				TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

			if (_selected)
			{
				const float size = 20F;
				RectangleF check = new(Width - size - 12, 12, size, size);
				using Brush gold = new SolidBrush(AppTheme.Gold);
				g.FillEllipse(gold, check);
				AppTheme.DrawIcon(g, StapIcon.Check, RectangleF.Inflate(check, -4, -4), AppTheme.InkFixo);
			}
		}
	}

	/// <summary>PictureBox para fotos: cantos arredondados e marcador quando está vazia.</summary>
	[ToolboxItem(true)]
	public class StapPhotoSlot : PictureBox
	{
		private string _placeholder = "Foto";
		private bool _hover;

		public StapPhotoSlot()
		{
			SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
			BackColor = AppTheme.InputBackground;
			SizeMode = PictureBoxSizeMode.Zoom;
		}

		[Category("STAP"), DefaultValue("Foto")]
		public string Placeholder { get => _placeholder; set { _placeholder = value ?? ""; Invalidate(); } }

		[Category("STAP"), DefaultValue(12)]
		public int Radius { get; set; } = 12;

		/// <summary>Mostra um "×" ao passar o rato (para remover a foto).</summary>
		[Category("STAP"), DefaultValue(false)]
		public bool ShowRemoveHint { get; set; }

		protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

		protected override void OnPaint(PaintEventArgs pe)
		{
			base.OnPaint(pe);
			Graphics g = pe.Graphics;
			AppTheme.PrepareGraphics(g);
			Rectangle r = new(0, 0, Width - 1, Height - 1);

			if (Image == null)
			{
				const float iconSize = 26;
				AppTheme.DrawIcon(g, StapIcon.Image, new RectangleF((Width - iconSize) / 2F, Height / 2F - iconSize - 2, iconSize, iconSize), AppTheme.Subtle);
				TextRenderer.DrawText(g, _placeholder, AppTheme.SmallFont, new Rectangle(0, Height / 2 + 4, Width, 22), AppTheme.Muted,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			}
			else if (ShowRemoveHint && _hover)
			{
				using Brush shade = new SolidBrush(Color.FromArgb(110, 11, 16, 22));
				g.FillRectangle(shade, r);
				AppTheme.DrawIcon(g, StapIcon.Trash, new RectangleF((Width - 24) / 2F, Height / 2F - 22, 24, 24), Color.White);
				TextRenderer.DrawText(g, "Remover", AppTheme.SmallFont, new Rectangle(0, Height / 2 + 6, Width, 20), Color.White,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			}

			using (GraphicsPath corners = new())
			using (GraphicsPath rounded = AppTheme.RoundedPath(r, Radius))
			using (Brush backdrop = new SolidBrush(AppTheme.Backdrop(this)))
			{
				corners.FillMode = FillMode.Alternate;
				corners.AddRectangle(new Rectangle(-1, -1, Width + 2, Height + 2));
				corners.AddPath(rounded, false);
				g.FillPath(backdrop, corners);
			}

			using GraphicsPath outline = AppTheme.RoundedPath(r, Radius);
			using Pen pen = new(Image == null ? AppTheme.BorderHover : AppTheme.Border, 1.2F);
			if (Image == null)
			{
				pen.DashPattern = new[] { 4F, 3F };
			}
			g.DrawPath(pen, outline);
		}
	}

	/// <summary>Cartão de anúncio para as listas (criado em código).</summary>
	[ToolboxItem(false)]
	public class StapAdCard : Control
	{
		public const int CardWidth = 264;
		public const int CardHeight = 300;
		private const int ImageHeight = 168;

		private readonly Image? _thumb;
		private bool _hover;
		private bool _favorito;
		private bool _mostrarFavorito;
		private bool _selected;

		/// <summary>Clique no coração do cartão (em vez de abrir o anúncio).</summary>
		public event EventHandler? FavoritoClick;

		public StapAdCard(Ad ad)
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
			Ad = ad;
			Size = new Size(CardWidth, CardHeight);
			Margin = new Padding(8);
			Cursor = Cursors.Hand;
			TabStop = true;

			using Image? original = Services.ImageHelper.Carregar(ad.Miniatura ?? ad.Imagens.FirstOrDefault());
			if (original != null)
			{
				_thumb = Services.ImageHelper.Recortar(original, CardWidth, ImageHeight);
			}
		}

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Ad Ad { get; }

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Favorito { get => _favorito; set { _favorito = value; Invalidate(); } }

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool MostrarFavorito { get => _mostrarFavorito; set { _mostrarFavorito = value; Invalidate(); } }

		/// <summary>Contorno dourado de "escolhido" (p. ex. ao escolher o anúncio para uma troca).</summary>
		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Selected { get => _selected; set { _selected = value; Invalidate(); } }

		private Rectangle CoracaoRect => new(Width - 46, 10, 36, 36);

		protected override void OnClick(EventArgs e)
		{
			if (_mostrarFavorito && CoracaoRect.Contains(PointToClient(MousePosition)) && FavoritoClick != null)
			{
				FavoritoClick(this, EventArgs.Empty);
				return;
			}
			base.OnClick(e);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_thumb?.Dispose();
			}
			base.Dispose(disposing);
		}

		protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
		protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode is Keys.Enter or Keys.Space)
			{
				OnClick(EventArgs.Empty);
				e.Handled = true;
			}
			base.OnKeyDown(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			AppTheme.PrepareGraphics(g);
			g.Clear(AppTheme.Backdrop(this));
			Rectangle r = new(0, 0, Width - 1, Height - 1);
			const int radius = 16;

			using GraphicsPath card = AppTheme.RoundedPath(r, radius);
			using (Brush fill = new SolidBrush(AppTheme.Surface))
			{
				g.FillPath(fill, card);
			}

			// Imagem (cortada aos cantos superiores)
			Region previous = g.Clip;
			g.SetClip(card);
			Rectangle imageRect = new(0, 0, Width, ImageHeight);
			if (_thumb != null)
			{
				g.DrawImage(_thumb, imageRect);
			}
			else
			{
				using Brush placeholder = new SolidBrush(AppTheme.InputBackground);
				g.FillRectangle(placeholder, imageRect);
				AppTheme.DrawIcon(g, StapIcon.Image, new RectangleF((Width - 34) / 2F, (ImageHeight - 34) / 2F, 34, 34), AppTheme.Subtle);
			}
			g.Clip = previous;

			using (Pen divider = new(AppTheme.Divider))
			{
				g.DrawLine(divider, 0, ImageHeight, Width, ImageHeight);
			}

			// Selo: preço / troca
			string selo = Ad.Selo;
			Size seloSize = TextRenderer.MeasureText(selo, AppTheme.BadgeFont);
			Rectangle badge = new(12, 12, seloSize.Width + 14, 26);
			bool venda = Ad.EVenda;
			using (GraphicsPath pill = AppTheme.RoundedPath(badge, 13))
			using (Brush pillBrush = new SolidBrush(venda ? AppTheme.Ink : AppTheme.Gold))
			{
				g.FillPath(pillBrush, pill);
			}
			TextRenderer.DrawText(g, selo, AppTheme.BadgeFont, badge, venda ? AppTheme.Surface : AppTheme.InkFixo,
				TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

			// Texto
			TextRenderer.DrawText(g, Ad.Titulo, AppTheme.CardTitleFont, new Rectangle(14, ImageHeight + 12, Width - 28, 46), AppTheme.Ink,
				TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

			string meta = Services.Categorias.Normalizar(Ad.Categoria);
			if (!string.IsNullOrWhiteSpace(Ad.Localidade))
			{
				meta += (meta.Length > 0 ? " · " : "") + Ad.Localidade;
			}
			TextRenderer.DrawText(g, meta, AppTheme.SmallFont, new Rectangle(14, ImageHeight + 62, Width - 28, 20), AppTheme.Muted,
				TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

			TextRenderer.DrawText(g, AppTheme.TempoRelativo(Ad.DataPublicacao), AppTheme.SmallFont, new Rectangle(14, Height - 34, Width - 28, 20), AppTheme.Subtle,
				TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

			if (_mostrarFavorito)
			{
				Rectangle heart = CoracaoRect;
				using (Brush circle = new SolidBrush(Color.FromArgb(235, AppTheme.Surface)))
				{
					g.FillEllipse(circle, heart);
				}
				AppTheme.DrawIcon(g, _favorito ? StapIcon.HeartFilled : StapIcon.Heart, RectangleF.Inflate(heart, -9, -9), _favorito ? AppTheme.Danger : AppTheme.TextSecondary);
			}

			bool highlight = _selected || _hover || (Focused && ShowFocusCues);
			using Pen border = new(highlight ? AppTheme.Gold : AppTheme.Border, _selected ? 3F : highlight ? 1.6F : 1F);
			g.DrawPath(border, card);
		}
	}

	/// <summary>Cinco estrelas (para mostrar uma média ou escolher uma avaliação).</summary>
	[ToolboxItem(true)]
	[DefaultEvent("ValueChanged")]
	public class StapStars : Control
	{
		private double _value;
		private bool _readOnly;
		private int _hoverValue;

		public event EventHandler? ValueChanged;

		public StapStars()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
			Size = new Size(120, 22);
			TabStop = false;
		}

		[Category("STAP"), DefaultValue(0D)]
		public double Value { get => _value; set { _value = Math.Clamp(value, 0, 5); Invalidate(); ValueChanged?.Invoke(this, EventArgs.Empty); } }

		/// <summary>Só mostra (não deixa escolher com o rato).</summary>
		[Category("STAP"), DefaultValue(false)]
		public bool ReadOnly { get => _readOnly; set { _readOnly = value; Cursor = value ? Cursors.Default : Cursors.Hand; Invalidate(); } }

		private int ValorNoPonto(int x)
		{
			float passo = Width / 5F;
			return Math.Clamp((int)(x / passo) + 1, 1, 5);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (!_readOnly)
			{
				int v = ValorNoPonto(e.X);
				if (v != _hoverValue)
				{
					_hoverValue = v;
					Invalidate();
				}
			}
			base.OnMouseMove(e);
		}

		protected override void OnMouseLeave(EventArgs e) { _hoverValue = 0; Invalidate(); base.OnMouseLeave(e); }

		protected override void OnMouseClick(MouseEventArgs e)
		{
			if (!_readOnly && e.Button == MouseButtons.Left)
			{
				Value = ValorNoPonto(e.X);
			}
			base.OnMouseClick(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.Clear(AppTheme.Backdrop(this));
			AppTheme.PrepareGraphics(g);
			double mostrar = _hoverValue > 0 ? _hoverValue : _value;
			AppTheme.DrawStars(g, new RectangleF(1, 1, Width - 2, Height - 2), mostrar, AppTheme.Gold, AppTheme.Divider, Math.Max(2F, Height / 6F));
		}
	}

	/// <summary>Balão de uma mensagem do chat (criado em código).</summary>
	[ToolboxItem(false)]
	public class StapBubble : Control
	{
		private const int PadX = 14;
		private const int PadY = 9;
		private const int HoraAltura = 16;

		public StapBubble(string texto, string hora, bool minha, bool sistema)
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
			Text = texto;
			Hora = hora;
			Minha = minha;
			Sistema = sistema;
			Font = AppTheme.BodyFont;
			Margin = new Padding(0, 3, 0, 3);
			TabStop = false;
		}

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Hora { get; }

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Minha { get; }

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Sistema { get; }

		private int MaxTexto => Math.Max(120, (int)(Width * (Sistema ? 0.86 : 0.68)) - PadX * 2);

		private Size MedirTexto() =>
			TextRenderer.MeasureText(Text, Font, new Size(MaxTexto, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding);

		/// <summary>Ajusta a altura à largura disponível.</summary>
		public void AjustarLargura(int largura)
		{
			Width = Math.Max(200, largura);
			Height = MedirTexto().Height + PadY * 2 + HoraAltura + 2;
		}

		private Rectangle Balao()
		{
			Size t = MedirTexto();
			int w = Math.Max(t.Width, TextRenderer.MeasureText(Hora, AppTheme.SmallFont).Width) + PadX * 2;
			int h = Height - 1;
			int x = Sistema ? (Width - w) / 2 : Minha ? Width - w - 1 : 0;
			return new Rectangle(x, 0, w, h);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.Clear(AppTheme.Backdrop(this));
			AppTheme.PrepareGraphics(g);
			Rectangle b = Balao();
			Color fill = Sistema ? AppTheme.GoldSoft : Minha ? AppTheme.PrimaryFill : AppTheme.InputBackground;
			Color border = Sistema ? AppTheme.GoldBorder : Minha ? AppTheme.PrimaryFill : AppTheme.Border;
			Color fore = Sistema ? AppTheme.TextSecondary : Minha ? AppTheme.PrimaryText : AppTheme.Ink;
			using (GraphicsPath path = AppTheme.RoundedPath(b, 14))
			using (Brush brush = new SolidBrush(fill))
			using (Pen pen = new(border))
			{
				g.FillPath(brush, path);
				g.DrawPath(pen, path);
			}

			Rectangle texto = new(b.X + PadX, b.Y + PadY, b.Width - PadX * 2, b.Height - PadY * 2 - HoraAltura);
			TextRenderer.DrawText(g, Text, Font, texto, fore, TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding | (Sistema ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left));
			Color horaCor = Minha && !Sistema ? Color.FromArgb(170, fore) : AppTheme.Subtle;
			TextRenderer.DrawText(g, Hora, AppTheme.SmallFont, new Rectangle(b.X + PadX, b.Bottom - PadY - HoraAltura + 2, b.Width - PadX * 2, HoraAltura), horaCor,
				(Minha || Sistema ? TextFormatFlags.Right : TextFormatFlags.Left) | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
		}
	}

	/// <summary>Linha da lista de conversas (criada em código).</summary>
	[ToolboxItem(false)]
	public class StapConversaItem : Control
	{
		private bool _hover;
		private bool _selected;
		private int _naoLidas;

		public StapConversaItem(string id, string nome, string anuncio, string preview, string hora, int naoLidas)
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
			ConversaId = id;
			Nome = nome;
			Anuncio = anuncio;
			Preview = preview;
			Hora = hora;
			_naoLidas = naoLidas;
			Size = new Size(300, 76);
			Margin = new Padding(0, 0, 0, 4);
			Cursor = Cursors.Hand;
		}

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ConversaId { get; }
		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Nome { get; }
		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Anuncio { get; }
		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Preview { get; set; }
		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Hora { get; set; }

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int NaoLidas { get => _naoLidas; set { _naoLidas = value; Invalidate(); } }

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Selected { get => _selected; set { _selected = value; Invalidate(); } }

		protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode is Keys.Enter or Keys.Space)
			{
				OnClick(EventArgs.Empty);
				e.Handled = true;
			}
			base.OnKeyDown(e);
		}

		private static string Iniciais(string nome)
		{
			string[] p = nome.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			return p.Length == 0 ? "?" : p.Length == 1 ? p[0][..Math.Min(2, p[0].Length)].ToUpperInvariant() : $"{p[0][0]}{p[^1][0]}".ToUpperInvariant();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.Clear(AppTheme.Backdrop(this));
			AppTheme.PrepareGraphics(g);
			Rectangle r = new(0, 0, Width - 1, Height - 1);
			if (_selected || _hover)
			{
				using GraphicsPath path = AppTheme.RoundedPath(r, 12);
				using Brush brush = new SolidBrush(_selected ? AppTheme.GoldSoft : AppTheme.HoverTint);
				g.FillPath(brush, path);
				if (_selected)
				{
					using Pen pen = new(AppTheme.GoldBorder);
					g.DrawPath(pen, path);
				}
			}

			Rectangle avatar = new(12, (Height - 44) / 2, 44, 44);
			using (Brush fill = new SolidBrush(AppTheme.GoldSoftPressed))
			using (Pen ring = new(AppTheme.Gold, 1.5F))
			{
				g.FillEllipse(fill, avatar);
				g.DrawEllipse(ring, avatar);
			}
			using (Font ini = new("Segoe UI Semibold", 10F, FontStyle.Bold))
			{
				TextRenderer.DrawText(g, Iniciais(Nome), ini, avatar, AppTheme.Ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
			}

			int x = avatar.Right + 12;
			int horaW = TextRenderer.MeasureText(Hora, AppTheme.SmallFont).Width + 4;
			bool naoLida = _naoLidas > 0;
			using Font nomeFont = new("Segoe UI", 10.5F, FontStyle.Bold);
			TextRenderer.DrawText(g, Nome, nomeFont, new Rectangle(x, 10, Width - x - horaW - 12, 22), AppTheme.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
			TextRenderer.DrawText(g, Hora, AppTheme.SmallFont, new Rectangle(Width - horaW - 10, 10, horaW, 22), naoLida ? AppTheme.GoldDark : AppTheme.Subtle, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
			TextRenderer.DrawText(g, Anuncio, AppTheme.SmallFont, new Rectangle(x, 31, Width - x - 12, 18), AppTheme.GoldDark, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
			int badgeW = naoLida ? 26 : 0;
			using Font previewFont = new("Segoe UI", 9F, naoLida ? FontStyle.Bold : FontStyle.Regular);
			TextRenderer.DrawText(g, string.IsNullOrEmpty(Preview) ? "Sem mensagens" : Preview, previewFont, new Rectangle(x, 49, Width - x - 12 - badgeW, 18), naoLida ? AppTheme.TextSecondary : AppTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
			if (naoLida)
			{
				Rectangle badge = new(Width - 32, 49, 20, 18);
				using GraphicsPath pill = AppTheme.RoundedPath(badge, 9);
				using Brush gold = new SolidBrush(AppTheme.Gold);
				g.FillPath(gold, pill);
				using Font f = new("Segoe UI", 7.5F, FontStyle.Bold);
				TextRenderer.DrawText(g, _naoLidas > 9 ? "9+" : _naoLidas.ToString(), f, badge, AppTheme.InkFixo, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
			}
		}
	}
}
