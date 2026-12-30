using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VidFlow
{
    internal class RoundedPanel : Panel
    {
        public float Radius { get; set; }
        public Color FillColor { get; set; }
        public Color BorderColor { get; set; }
        public int BorderWidth { get; set; }

        public RoundedPanel()
        {
            Radius = 12f;
            FillColor = Theme.Card;
            BorderColor = Theme.Border;
            BorderWidth = 1;
            BackColor = Theme.Background;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (SolidBrush brush = new SolidBrush(FillColor))
                Theme.FillRounded(g, brush, rect, Radius);
            if (BorderWidth > 0 && BorderColor.A > 0)
            {
                using (Pen pen = new Pen(BorderColor, BorderWidth))
                    Theme.DrawRounded(g, pen, rect, Radius);
            }
        }
    }

    internal enum UiButtonStyle
    {
        Primary,
        Secondary,
        Ghost,
        Soft,
        Danger
    }

    internal class UiButton : Control
    {
        private bool _hover;
        private bool _pressed;

        public UiButtonStyle Style { get; set; }
        public float Radius { get; set; }

        public UiButton()
        {
            Style = UiButtonStyle.Secondary;
            Radius = 8f;
            Height = 38;
            Cursor = Cursors.Hand;
            Font = Theme.ButtonFont;
            ForeColor = Theme.Text;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            Color text;
            if (Enabled)
            {
                GetColors(out float strength, out text);
                Theme.FillFlow(g, rect, Radius, strength, Style == UiButtonStyle.Danger);
            }
            else
            {
                text = Theme.TextDim;
                using (SolidBrush brush = new SolidBrush(Theme.CardSoft))
                    Theme.FillRounded(g, brush, rect, Radius);
                using (Pen pen = new Pen(Theme.BorderSoft, 1f))
                    Theme.DrawRounded(g, pen, rect, Radius);
            }

            Size textSize = TextRenderer.MeasureText(Text ?? string.Empty, Font,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int x = Math.Max(4, (Width - textSize.Width) / 2);
            if (!string.IsNullOrEmpty(Text))
            {
                TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, textSize.Width + 2, Height), text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }

        private void GetColors(out float strength, out Color text)
        {
            switch (Style)
            {
                case UiButtonStyle.Primary:
                    strength = _pressed ? 0.82f : (_hover ? 1f : 0.93f);
                    text = Theme.OnFlow;
                    break;
                case UiButtonStyle.Soft:
                    strength = _pressed ? 0.2f : (_hover ? 0.36f : 0.28f);
                    text = Theme.Text;
                    break;
                case UiButtonStyle.Ghost:
                    strength = _pressed ? 0.07f : (_hover ? 0.19f : 0.11f);
                    text = _hover ? Theme.Text : Theme.AccentHover;
                    break;
                case UiButtonStyle.Danger:
                    strength = _pressed ? 0.1f : (_hover ? 0.29f : 0.16f);
                    text = _hover ? Theme.Text : Theme.Danger;
                    break;
                default:
                    strength = _pressed ? 0.11f : (_hover ? 0.25f : 0.17f);
                    text = Theme.Text;
                    break;
            }
        }

    }

    internal class IconButton : Control
    {
        private bool _hover;
        private bool _pressed;
        private readonly bool _closeStyle;

        public string Glyph { get; set; }

        public IconButton(bool closeStyle = false)
        {
            _closeStyle = closeStyle;
            Width = 38;
            Height = 32;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = false;
            AccessibleRole = AccessibleRole.PushButton;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (_hover)
            {
                Theme.FillFlow(g, new RectangleF(2, 2, Width - 4, Height - 4), 7f,
                    _pressed ? 0.2f : 0.32f, _closeStyle);
            }
            Color color = _closeStyle && _hover ? Color.White : (_hover ? Theme.Text : Theme.TextMuted);
            TextRenderer.DrawText(g, Glyph ?? string.Empty, Theme.Icon12, ClientRectangle, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    internal class NavButton : Control
    {
        private bool _hover;
        private bool _active;

        public string Glyph { get; set; }
        public bool Active
        {
            get { return _active; }
            set { _active = value; Invalidate(); }
        }

        public NavButton()
        {
            Height = 46;
            Cursor = Cursors.Hand;
            Font = Theme.NavFont;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { OnClick(EventArgs.Empty); e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            if (_active)
            {
                Theme.FillFlow(g, rect, 9f, _hover ? 0.27f : 0.2f);
                using (SolidBrush brush = new SolidBrush(Theme.Accent))
                    Theme.FillRounded(g, brush, new RectangleF(0, 12, 3, Height - 24), 1.5f);
            }
            else if (_hover)
            {
                Theme.FillFlow(g, rect, 9f, 0.11f);
            }

            Color iconColor = _active ? Theme.Accent : (_hover ? Theme.Text : Theme.TextMuted);
            Color textColor = _active ? Theme.Text : (_hover ? Theme.Text : Theme.TextMuted);
            TextRenderer.DrawText(g, Glyph ?? string.Empty, Theme.Icon16, new Rectangle(16, 0, 24, Height), iconColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text ?? string.Empty, Font, new Rectangle(50, 0, Width - 60, Height), textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        }
    }

    internal class ToggleSwitch : Control
    {
        private bool _checked;

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                OnCheckedChanged(EventArgs.Empty);
            }
        }

        public event EventHandler CheckedChanged;

        public ToggleSwitch()
        {
            Width = 44;
            Height = 24;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = true;
            AccessibleRole = AccessibleRole.CheckButton;
        }

        protected virtual void OnCheckedChanged(EventArgs e)
        {
            EventHandler handler = CheckedChanged;
            if (handler != null) handler(this, e);
        }

        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { Checked = !Checked; e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF track = new RectangleF(1, (Height - 20) / 2f, Width - 2, 20);
            if (_checked)
                Theme.FillFlow(g, track, 10f, 0.93f);
            else
                using (SolidBrush brush = new SolidBrush(Theme.Track))
                    Theme.FillRounded(g, brush, track, 10f);
            float knobX = _checked ? Width - 18 : 4;
            using (SolidBrush brush = new SolidBrush(_checked ? Theme.OnFlow : Theme.Text))
                g.FillEllipse(brush, knobX, (Height - 14) / 2f, 14, 14);
        }
    }

    internal class ModernSlider : Control
    {
        private int _minimum = 0;
        private int _maximum = 100;
        private int _value = 50;
        private bool _dragging;
        private int _step = 1;

        public int Minimum { get { return _minimum; } set { _minimum = value; Value = _value; Invalidate(); } }
        public int Maximum { get { return _maximum; } set { _maximum = Math.Max(value, _minimum + 1); Value = _value; Invalidate(); } }
        public int Step { get { return _step; } set { _step = Math.Max(1, value); } }
        public int Value
        {
            get { return _value; }
            set
            {
                int clamped = Math.Max(_minimum, Math.Min(_maximum, value));
                if (clamped == _value) return;
                _value = clamped;
                Invalidate();
                OnValueChanged(EventArgs.Empty);
            }
        }

        public event EventHandler ValueChanged;

        public ModernSlider()
        {
            Height = 28;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = true;
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler handler = ValueChanged;
            if (handler != null) handler(this, e);
        }

        private void SetFromX(int x)
        {
            int left = 8;
            int right = Width - 8;
            float ratio = (float)(Math.Max(left, Math.Min(right, x)) - left) / Math.Max(1, right - left);
            int raw = _minimum + (int)Math.Round(ratio * (_maximum - _minimum));
            int stepped = _minimum + (int)Math.Round((double)(raw - _minimum) / _step) * _step;
            Value = stepped;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { _dragging = true; SetFromX(e.X); Focus(); }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_dragging) SetFromX(e.X);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _dragging = false;
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) { Value -= _step; e.Handled = true; }
            else if (e.KeyCode == Keys.Right) { Value += _step; e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int left = 8;
            int right = Width - 8;
            int cy = Height / 2;
            using (Pen pen = new Pen(Theme.Track, 4f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, left, cy, right, cy);
            }

            float ratio = (float)(_value - _minimum) / Math.Max(1, _maximum - _minimum);
            float x = left + ratio * (right - left);
            using (Pen pen = new Pen(Theme.Accent, 4f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, left, cy, x, cy);
            }
            using (SolidBrush brush = new SolidBrush(Theme.Accent))
                g.FillEllipse(brush, x - 8, cy - 8, 16, 16);
            using (Pen pen = new Pen(Theme.Card, 2f))
                g.DrawEllipse(pen, x - 6, cy - 6, 12, 12);
        }
    }

    internal class Chip : Control
    {
        private bool _selected;
        private bool _hover;

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        public Chip()
        {
            Height = 28;
            Font = Theme.Small;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            TabStop = false;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            float strength = _selected ? (_hover ? 1f : 0.93f) : (_hover ? 0.2f : 0.09f);
            Theme.FillFlow(g, rect, 7f, strength);
            Color text = _selected ? Theme.OnFlow : (_hover ? Theme.Text : Theme.TextMuted);
            TextRenderer.DrawText(g, Text ?? string.Empty, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    internal class NumberField : Control
    {
        private const int ButtonWidth = 30;
        private readonly TextBox _text;
        private int _minimum = 3;
        private int _maximum = 3600;
        private int _step = 1;
        private int _value = 30;
        private bool _suppress;
        private bool _hoverMinus;
        private bool _hoverPlus;

        public int Minimum { get { return _minimum; } set { _minimum = value; Value = _value; } }
        public int Maximum { get { return _maximum; } set { _maximum = Math.Max(value, _minimum + 1); Value = _value; } }
        public int Step { get { return _step; } set { _step = Math.Max(1, value); } }
        public int Value
        {
            get { return _value; }
            set
            {
                int next = Math.Max(_minimum, Math.Min(_maximum, value));
                if (next == _value && _text.Text == next.ToString()) return;
                _value = next;
                _suppress = true;
                _text.Text = _value.ToString();
                _suppress = false;
                Invalidate();
                OnValueChanged(EventArgs.Empty);
            }
        }

        public event EventHandler ValueChanged;

        public NumberField()
        {
            Width = 132;
            Height = 38;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;

            _text = new TextBox();
            _text.BorderStyle = BorderStyle.None;
            _text.BackColor = Theme.CardSoft;
            _text.ForeColor = Theme.Text;
            _text.Font = Theme.BodyBold;
            _text.TextAlign = HorizontalAlignment.Center;
            _text.Text = _value.ToString();
            _text.ShortcutsEnabled = true;
            _text.KeyDown += TextKeyDown;
            _text.LostFocus += delegate { CommitText(); };
            _text.GotFocus += delegate { _text.SelectAll(); };
            _text.TextChanged += delegate { if (!_suppress) Invalidate(); };
            Controls.Add(_text);
            LayoutText();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutText();
        }

        private void LayoutText()
        {
            if (_text == null) return;
            _text.SetBounds(ButtonWidth + 2, (Height - _text.Height) / 2, Math.Max(20, Width - ButtonWidth * 2 - 4), _text.Height);
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler handler = ValueChanged;
            if (handler != null) handler(this, e);
        }

        private void CommitText()
        {
            int parsed;
            if (int.TryParse(_text.Text.Trim(), out parsed)) Value = parsed;
            else Value = _value;
            _text.Text = _value.ToString();
            Invalidate();
        }

        private void TextKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CommitText();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Up) { Value += _step; e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Down) { Value -= _step; e.SuppressKeyPress = true; }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool left = e.X < ButtonWidth;
            bool right = e.X > Width - ButtonWidth;
            if (left != _hoverMinus || right != _hoverPlus)
            {
                _hoverMinus = left;
                _hoverPlus = right;
                Cursor = (left || right) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverMinus = _hoverPlus = false;
            Cursor = Cursors.Default;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.X < ButtonWidth) Value -= _step;
                else if (e.X > Width - ButtonWidth) Value += _step;
                else { _text.Focus(); _text.SelectAll(); }
            }
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            const float radius = 8f;
            float fillWidth = ButtonWidth + radius;
            Theme.FillFlow(g, new RectangleF(rect.Left, rect.Top, fillWidth, rect.Height), radius, _hoverMinus ? 0.22f : 0.11f);
            Theme.FillFlow(g, new RectangleF(rect.Right - fillWidth, rect.Top, fillWidth, rect.Height), radius, _hoverPlus ? 0.22f : 0.11f);
            using (SolidBrush brush = new SolidBrush(Theme.CardSoft))
                g.FillRectangle(brush, ButtonWidth, 1, Width - 2 * ButtonWidth, Height - 2);
            using (Pen pen = new Pen(Theme.Border, 1f))
                Theme.DrawRounded(g, pen, rect, radius);

            Color minusColor = _hoverMinus ? Theme.Text : Theme.TextMuted;
            Color plusColor = _hoverPlus ? Theme.Text : Theme.TextMuted;
            TextRenderer.DrawText(g, "-", Theme.H2, new Rectangle(0, 0, ButtonWidth, Height), minusColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "+", Theme.H2, new Rectangle(Width - ButtonWidth, 0, ButtonWidth, Height), plusColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            using (Pen pen = new Pen(Theme.BorderSoft, 1f))
            {
                g.DrawLine(pen, ButtonWidth, 9, ButtonWidth, Height - 9);
                g.DrawLine(pen, Width - ButtonWidth, 9, Width - ButtonWidth, Height - 9);
            }
        }
    }

    internal class ThinProgressBar : Control
    {
        private int _value;

        public int Value
        {
            get { return _value; }
            set { _value = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        public ThinProgressBar()
        {
            Height = 6;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.CardSoft;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brush = new SolidBrush(Theme.Track))
                Theme.FillRounded(g, brush, new RectangleF(0, 0, Width, Height), Height / 2f);
            float w = Width * (_value / 100f);
            if (w > 0.5f)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(0, 0, Math.Max(2, w), Height), Theme.Accent, Theme.FlowBlue, 0f))
                    Theme.FillRounded(g, brush, new RectangleF(0, 0, Math.Max(2, w), Height), Height / 2f);
            }
        }
    }

    internal class LogoControl : Control
    {
        public LogoControl()
        {
            Width = 32;
            Height = 32;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            AppIcon.DrawLogo(e.Graphics, ClientRectangle);
        }
    }

    internal class PreviewBox : Control
    {
        private Image _image;
        private string _title = string.Empty;
        private string _subtitle = string.Empty;
        private string _badge = string.Empty;
        private string _glyph = string.Empty;
        private Color _badgeColor = Theme.Success;
        private bool _videoMode;

        public Image PreviewImage
        {
            get { return _image; }
            set
            {
                if (ReferenceEquals(_image, value)) return;
                _image = value;
                Invalidate();
            }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value ?? string.Empty; Invalidate(); }
        }

        public string Subtitle
        {
            get { return _subtitle; }
            set { _subtitle = value ?? string.Empty; Invalidate(); }
        }

        public string Badge
        {
            get { return _badge; }
            set { _badge = value ?? string.Empty; Invalidate(); }
        }

        public Color BadgeColor
        {
            get { return _badgeColor; }
            set { _badgeColor = value; Invalidate(); }
        }

        public bool VideoMode
        {
            get { return _videoMode; }
            set { _videoMode = value; Invalidate(); }
        }

        public string Glyph
        {
            get { return _glyph; }
            set { _glyph = value ?? string.Empty; Invalidate(); }
        }

        public PreviewBox()
        {
            BackColor = Theme.Background;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF outer = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            using (GraphicsPath clip = Theme.RoundedRect(outer, 12f))
            {
                g.SetClip(clip);
                using (LinearGradientBrush fallback = new LinearGradientBrush(ClientRectangle,
                    Theme.AccentSoft, Theme.Background, 35f))
                    g.FillRectangle(fallback, ClientRectangle);

                if (_image != null)
                {
                    try
                    {
                        float scale = Math.Max((float)Width / _image.Width, (float)Height / _image.Height);
                        float w = _image.Width * scale;
                        float h = _image.Height * scale;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(_image, (Width - w) / 2f, (Height - h) / 2f, w, h);
                    }
                    catch { }
                }
                else
                {
                    DrawPlaceholder(g);
                }

                using (LinearGradientBrush shade = new LinearGradientBrush(
                    new RectangleF(0, Height * 0.35f, Width, Height * 0.65f),
                    Color.FromArgb(0, Theme.Black), Color.FromArgb(210, Theme.Black), 90f))
                    g.FillRectangle(shade, 0, Height * 0.35f, Width, Height * 0.65f);
            }

            using (Pen pen = new Pen(Theme.Border, 1f))
                Theme.DrawRounded(g, pen, outer, 12f);

            if (!string.IsNullOrEmpty(_badge))
            {
                Size badgeText = TextRenderer.MeasureText(_badge, Theme.SmallBold, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                int bw = badgeText.Width + 30;
                RectangleF pill = new RectangleF(14, 14, bw, 26);
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(190, Theme.Black)))
                    Theme.FillRounded(g, brush, pill, 13f);
                using (SolidBrush dot = new SolidBrush(_badgeColor))
                    g.FillEllipse(dot, 24, 24, 6, 6);
                TextRenderer.DrawText(g, _badge, Theme.SmallBold, new Rectangle(34, 14, bw - 38, 26), Theme.Text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            }

            if (_image == null && _videoMode)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
                using (GraphicsPath circle = Theme.Circle(new RectangleF(Width / 2f - 32, Height / 2f - 50, 64, 64)))
                    g.FillPath(brush, circle);
                using (SolidBrush brush = new SolidBrush(Theme.Black))
                {
                    float cx = Width / 2f;
                    float cy = Height / 2f - 18;
                    g.FillPolygon(brush, new PointF[]
                    {
                        new PointF(cx - 7, cy - 12), new PointF(cx - 7, cy + 12), new PointF(cx + 13, cy)
                    });
                }
            }
            else if (_image != null && _videoMode)
            {
                float size = 38;
                RectangleF circle = new RectangleF(Width - size - 14, 14, size, size);
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, Theme.Black)))
                    g.FillEllipse(brush, circle);
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    float cx = circle.X + size / 2f;
                    float cy = circle.Y + size / 2f;
                    g.FillPolygon(brush, new PointF[]
                    {
                        new PointF(cx - 4, cy - 7), new PointF(cx - 4, cy + 7), new PointF(cx + 8, cy)
                    });
                }
            }

            int textWidth = Width - 32;
            string title = Theme.Ellipsis(_title, Theme.H3, textWidth);
            string subtitle = Theme.Ellipsis(_subtitle, Theme.Small, textWidth);
            int titleY = Height - (string.IsNullOrEmpty(subtitle) ? 38 : 54);
            if (!string.IsNullOrEmpty(title))
                TextRenderer.DrawText(g, title, Theme.H3, new Rectangle(16, titleY, textWidth, 24), Theme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            if (!string.IsNullOrEmpty(subtitle))
                TextRenderer.DrawText(g, subtitle, Theme.Small, new Rectangle(16, titleY + 24, textWidth, 20), Theme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void DrawPlaceholder(Graphics g)
        {
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(24, 255, 255, 255)))
            using (GraphicsPath path = Theme.Circle(new RectangleF(Width / 2f - 28, Height / 2f - 45, 56, 56)))
            {
                g.FillPath(brush, path);
            }
            TextRenderer.DrawText(g, string.IsNullOrEmpty(_glyph) ? "\uE91B" : _glyph, Theme.Icon24,
                new Rectangle(0, (int)(Height / 2f - 45), Width, 56), Theme.AccentHover,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    internal class SettingRow : Control
    {
        private readonly ToggleSwitch _toggle;

        public string Title { get; set; }
        public string Description { get; set; }

        public bool Checked
        {
            get { return _toggle.Checked; }
            set { _toggle.Checked = value; }
        }

        public event EventHandler CheckedChanged;

        public SettingRow()
        {
            Height = 64;
            BackColor = Theme.Card;
            Title = string.Empty;
            Description = string.Empty;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _toggle = new ToggleSwitch();
            _toggle.CheckedChanged += delegate
            {
                Invalidate();
                EventHandler handler = CheckedChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            };
            Controls.Add(_toggle);
            Cursor = Cursors.Hand;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_toggle != null) _toggle.Location = new Point(Width - _toggle.Width - 2, (Height - _toggle.Height) / 2);
        }

        protected override void OnClick(EventArgs e)
        {
            _toggle.Checked = !_toggle.Checked;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int textWidth = Math.Max(20, Width - _toggle.Width - 24);
            TextRenderer.DrawText(g, Theme.Ellipsis(Title, Theme.BodyBold, textWidth), Theme.BodyBold,
                new Rectangle(2, 10, textWidth, 22), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Theme.Ellipsis(Description, Theme.Small, textWidth), Theme.Small,
                new Rectangle(2, 31, textWidth, 22), Theme.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    internal class ToastControl : Control
    {
        private const float Radius = 9f;
        private readonly Timer _timer;
        private string _text = string.Empty;
        private bool _error;

        public ToastControl()
        {
            Visible = false;
            BackColor = Theme.CardHover;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(220, 38);
            _timer = new Timer { Interval = 2400 };
            _timer.Tick += delegate { _timer.Stop(); Visible = false; };
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            // Clip the window itself so the page underneath shows at the corners.
            using (GraphicsPath path = Theme.RoundedRect(ClientRectangle, Radius))
                Region = new Region(path);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { _timer.Stop(); } catch { }
                try { _timer.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }

        public void ShowToast(string text, bool error = false)
        {
            _text = text ?? string.Empty;
            _error = error;
            using (Graphics g = CreateGraphics())
            {
                Size size = TextRenderer.MeasureText(g, _text, Theme.SmallBold, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                Width = size.Width + 42;
            }
            Visible = true;
            BringToFront();
            Invalidate();
            _timer.Stop();
            _timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            using (Pen pen = new Pen(_error ? Theme.Blend(Theme.Danger, Theme.Border, 0.45f) : Theme.Border, 1f))
                Theme.DrawRounded(g, pen, rect, Radius - 0.5f);
            using (SolidBrush dot = new SolidBrush(_error ? Theme.Danger : Theme.Success))
                g.FillEllipse(dot, 14, Height / 2f - 3, 6, 6);
            TextRenderer.DrawText(g, _text, Theme.SmallBold, new Rectangle(26, 0, Width - 32, Height),
                _error ? Theme.Danger : Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        }
    }
}

