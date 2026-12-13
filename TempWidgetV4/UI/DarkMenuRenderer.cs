using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace TempWidgetV4.UI
{
    /// <summary>
    /// Hem ana menüde hem tüm alt menülerde birebir aynı koyu slate arka plan ve hover rengini çizer.
    /// </summary>
    public sealed class DarkMenuRenderer : Forms.ToolStripProfessionalRenderer
    {
        private static readonly Drawing.Color BgColor = Drawing.Color.FromArgb(30, 34, 44);
        private static readonly Drawing.Color HoverColor = Drawing.Color.FromArgb(46, 53, 68);
        private static readonly Drawing.Color HoverBorderColor = Drawing.Color.FromArgb(68, 78, 98);

        public DarkMenuRenderer() : base(new DarkMenuColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderMenuItemBackground(Forms.ToolStripItemRenderEventArgs e)
        {
            var rect = new Drawing.Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2);
            if (e.Item.Enabled && (e.Item.Selected || e.Item.Pressed))
            {
                using var fill = new Drawing.SolidBrush(HoverColor);
                using var pen = new Drawing.Pen(HoverBorderColor);
                e.Graphics.FillRectangle(fill, rect);
                e.Graphics.DrawRectangle(pen, rect);
            }
            else
            {
                using var fill = new Drawing.SolidBrush(BgColor);
                e.Graphics.FillRectangle(fill, new Drawing.Rectangle(Drawing.Point.Empty, e.Item.Size));
            }
        }

        protected override void OnRenderItemText(Forms.ToolStripItemTextRenderEventArgs e)
        {
            // Grup başlığı olarak kullanılan devre dışı öğeleri zarif soluk gri renkle çiz.
            e.TextColor = e.Item.Enabled
                ? Drawing.Color.FromArgb(240, 242, 248)
                : Drawing.Color.FromArgb(142, 154, 176);

            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(Forms.ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Drawing.Color.FromArgb(180, 188, 204);
            base.OnRenderArrow(e);
        }

        protected override void OnRenderSeparator(Forms.ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using var pen = new Drawing.Pen(Drawing.Color.FromArgb(52, 59, 74));
            e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
        }

        protected override void OnRenderItemCheck(Forms.ToolStripItemImageRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var r = e.ImageRectangle;
            using var pen = new Drawing.Pen(Drawing.Color.FromArgb(240, 242, 248), 1.8f);
            e.Graphics.DrawLines(pen, new[]
            {
                new Drawing.Point(r.Left + 3, r.Top + r.Height / 2),
                new Drawing.Point(r.Left + r.Width / 2 - 1, r.Bottom - 4),
                new Drawing.Point(r.Right - 3, r.Top + 4)
            });
        }
    }

    internal sealed class DarkMenuColorTable : Forms.ProfessionalColorTable
    {
        private static readonly Drawing.Color Bg = Drawing.Color.FromArgb(30, 34, 44);
        private static readonly Drawing.Color Hover = Drawing.Color.FromArgb(46, 53, 68);
        private static readonly Drawing.Color Border = Drawing.Color.FromArgb(58, 65, 82);

        public override Drawing.Color ToolStripDropDownBackground => Bg;
        public override Drawing.Color ImageMarginGradientBegin => Bg;
        public override Drawing.Color ImageMarginGradientMiddle => Bg;
        public override Drawing.Color ImageMarginGradientEnd => Bg;
        public override Drawing.Color MenuBorder => Border;
        public override Drawing.Color MenuItemBorder => Hover;
        public override Drawing.Color MenuItemSelected => Hover;
        public override Drawing.Color MenuItemSelectedGradientBegin => Hover;
        public override Drawing.Color MenuItemSelectedGradientEnd => Hover;
        public override Drawing.Color MenuItemPressedGradientBegin => Hover;
        public override Drawing.Color MenuItemPressedGradientEnd => Hover;
        public override Drawing.Color CheckBackground => Drawing.Color.Transparent;
        public override Drawing.Color CheckSelectedBackground => Drawing.Color.Transparent;
        public override Drawing.Color CheckPressedBackground => Drawing.Color.Transparent;
        public override Drawing.Color SeparatorDark => Drawing.Color.FromArgb(52, 59, 74);
        public override Drawing.Color SeparatorLight => Drawing.Color.FromArgb(52, 59, 74);
    }
}
