using System.Drawing;
using System.Windows.Forms;

namespace UiTheme
{
    /// <summary>
    /// Єдина світла тема для форм: спокійне тло, пласкі акцентні кнопки,
    /// охайні поля вводу, таблиці та меню. Застосовується після
    /// InitializeComponent() і не змінює розміри й розташування елементів.
    /// Елементи з власними кольорами (вибір кольору, картинки, ігрове поле)
    /// не перефарбовуються.
    /// </summary>
    internal static class Theme
    {
        public static readonly Color Background = Color.FromArgb(245, 247, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color Text = Color.FromArgb(31, 41, 55);
        public static readonly Color MutedText = Color.FromArgb(100, 116, 139);
        public static readonly Color Border = Color.FromArgb(209, 213, 219);
        public static readonly Color Accent = Color.FromArgb(79, 70, 229);
        public static readonly Color AccentHover = Color.FromArgb(99, 91, 255);
        public static readonly Color AccentPressed = Color.FromArgb(67, 56, 202);
        public static readonly Color AccentLight = Color.FromArgb(238, 242, 255);

        public static void Apply(Form form)
        {
            if (IsDefault(form.BackColor))
                form.BackColor = Background;
            if (form.ForeColor == SystemColors.ControlText)
                form.ForeColor = Text;
            if (form.StartPosition == FormStartPosition.WindowsDefaultLocation)
                form.StartPosition = FormStartPosition.CenterScreen;

            ApplyTo(form.Controls);
        }

        private static bool IsDefault(Color color) =>
            color == SystemColors.Control || color == SystemColors.ButtonFace;

        private static void ApplyTo(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                Style(control);
                if (control.HasChildren && !(control is DataGridView) && !(control is NumericUpDown) && !(control is UpDownBase))
                    ApplyTo(control.Controls);
            }
        }

        private static void Style(Control control)
        {
            if (control.ForeColor == SystemColors.ControlText)
                control.ForeColor = Text;

            switch (control)
            {
                case Button button:
                    StyleButton(button);
                    break;
                case TextBoxBase textBox:
                    if (textBox.BorderStyle == BorderStyle.Fixed3D)
                        textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ComboBox combo:
                    combo.FlatStyle = FlatStyle.Flat;
                    break;
                case ListBox list:
                    if (list.BorderStyle == BorderStyle.Fixed3D)
                        list.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case UpDownBase upDown:
                    if (upDown.BorderStyle == BorderStyle.Fixed3D)
                        upDown.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case DataGridView grid:
                    StyleGrid(grid);
                    break;
                case TreeView tree:
                    if (tree.BorderStyle == BorderStyle.Fixed3D)
                        tree.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ToolStrip strip: // MenuStrip, ToolStrip, StatusStrip
                    strip.Renderer = new ToolStripProfessionalRenderer(new Colors());
                    strip.BackColor = Surface;
                    strip.ForeColor = Text;
                    break;
                case GroupBox group:
                    if (group.ForeColor == Text)
                        group.ForeColor = MutedText;
                    break;
                case TrackBar trackBar:
                    if (IsDefault(trackBar.BackColor))
                        trackBar.BackColor = Background;
                    break;
                case Panel panel:
                    if (IsDefault(panel.BackColor))
                        panel.BackColor = Background;
                    break;
            }
        }

        private static void StyleButton(Button button)
        {
            // Кнопки з власним кольором чи картинкою (наприклад, вибір кольору) не чіпаємо.
            // Колір тла, успадкований від уже перефарбованої форми, теж вважається стандартним.
            bool defaultBack = IsDefault(button.BackColor) || button.BackColor == Background;
            if (!defaultBack || button.BackgroundImage != null || button.Image != null)
                return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = AccentHover;
            button.FlatAppearance.MouseDownBackColor = AccentPressed;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            var header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = AccentLight;
            header.ForeColor = Text;
            header.SelectionBackColor = AccentLight;
            header.SelectionForeColor = Text;
            header.Font = new Font(grid.Font, FontStyle.Bold);

            grid.RowHeadersDefaultCellStyle.BackColor = AccentLight;
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = Accent;

            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        }

        /// <summary>Кольори меню: біле тло, світло-акцентне підсвічування пунктів.</summary>
        private sealed class Colors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Surface;
            public override Color MenuStripGradientEnd => Surface;
            public override Color ToolStripGradientBegin => Surface;
            public override Color ToolStripGradientMiddle => Surface;
            public override Color ToolStripGradientEnd => Surface;
            public override Color ToolStripDropDownBackground => Surface;
            public override Color ImageMarginGradientBegin => Surface;
            public override Color ImageMarginGradientMiddle => Surface;
            public override Color ImageMarginGradientEnd => Surface;
            public override Color MenuItemSelected => AccentLight;
            public override Color MenuItemBorder => AccentLight;
            public override Color MenuItemSelectedGradientBegin => AccentLight;
            public override Color MenuItemSelectedGradientEnd => AccentLight;
            public override Color MenuItemPressedGradientBegin => AccentLight;
            public override Color MenuItemPressedGradientEnd => AccentLight;
            public override Color MenuBorder => Border;
            public override Color ToolStripBorder => Surface;
        }
    }
}
