/*
 * Copyright 2016-2019 EDDiscovery development team
 *
 * Licensed under the Apache License, Version 2.0 (the "License"); you may not use this
 * file except in compliance with the License. You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software distributed under
 * the License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF
 * ANY KIND, either express or implied. See the License for the specific language
 * governing permissions and limitations under the License.
 */

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ExtendedControls
{
    public abstract class TabStyleCustom
    {
        public abstract void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle);

        public virtual void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon)        // provide a standard version..
        {
            bool textpresent = text.Length > 0;

            if ( icon != null )
            {
                int off = 8;
                Point pos = new Point(borderrect.X + off, borderrect.Y + borderrect.Height / 2 - icon.Height / 2);

                if ( !textpresent )
                    pos = new Point(borderrect.X + borderrect.Width/2 - icon.Width/2, borderrect.Y + borderrect.Height / 2 - icon.Height / 2);

                gr.SmoothingMode = SmoothingMode.Default;
                gr.DrawImage(icon, pos);
                borderrect.X += icon.Width+off/2;
                borderrect.Width -= icon.Width + off/2;
            }

            if (textpresent)
            {
                gr.SmoothingMode = SmoothingMode.AntiAlias;

                using (StringFormat f = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    using (Brush textb = new SolidBrush(color))
                        gr.DrawString(text, ft, textb, borderrect, f);
                }
            }
        }
    }

    public class TabStyleSquare : TabStyleCustom
    {
        public override void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle)
        {
            //System.Diagnostics.Debug.Assert(alignment == TabAlignment.Top);

            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;

            if (attopbottom)
            {
                if (!selected )
                {
                    borderrect.Height -= 2;                     // shorter by this.
                    borderrect.Y += 2;
                }
            }
            else
            {
                borderrect.Y += 2;
            }

            int xfar = borderrect.Right - 1;
            int yfar = borderrect.Bottom - 1;

            GraphicsPath fill = new GraphicsPath();
            fill.AddLine(borderrect.X, yfar + 1, borderrect.X, borderrect.Y);
            fill.AddLine(borderrect.X, borderrect.Y, xfar, borderrect.Y);
            fill.AddLine(xfar, borderrect.Y, xfar, yfar + 1);
            GraphicsPath border = new GraphicsPath();
            border.AddLine(borderrect.X, yfar, borderrect.X, borderrect.Y);
            border.AddLine(borderrect.X, borderrect.Y, xfar, borderrect.Y);
            border.AddLine(xfar, borderrect.Y, xfar, yfar);
            if (!attopbottom)
                border.AddLine(borderrect.X, yfar, xfar, yfar);

            gr.SmoothingMode = SmoothingMode.Default;
            using (Brush b = new LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);
            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon)        // provide a standard version..
        {
            borderrect.X -= 4;
            borderrect.Width += 8;  // little nerf is required
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }

    }

    public class TabStyleRoundedEdge : TabStyleCustom
    {
        public override void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline , TabAlignment alignment, float angle)
        {
            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;

            if (attopbottom)
            {
                if (!selected)
                {
                    borderrect.Height -= 2;                     // shorter by this.
                    borderrect.Y += 2;
                }
            }
            else
            {
                borderrect.Y += 2;
            }

            int radius = 10;
            int xfar = borderrect.Right - 1;
            int yfar = borderrect.Bottom - 1;

            GraphicsPath border = new GraphicsPath();
            border.AddLine(borderrect.X, yfar, borderrect.X, borderrect.Y);
            border.AddArc(xfar - radius * 2, borderrect.Y, radius * 2, radius * 2, 270, 90);
            border.AddLine(xfar, yfar, xfar, yfar);

            GraphicsPath fill = new GraphicsPath();
            fill.AddLine(borderrect.X + 1, yfar + 1 , borderrect.X + 1, borderrect.Y);
            fill.AddArc(xfar - radius * 2, borderrect.Y, radius * 2, radius * 2, 270, 90);
            fill.AddLine(xfar, yfar + 1, xfar, yfar + 1);
            if (!attopbottom)
                border.AddLine(borderrect.X, yfar, xfar, yfar);

            gr.SmoothingMode = SmoothingMode.Default;

            using (Brush b = new System.Drawing.Drawing2D.LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);

            gr.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon)        // provide a standard version..
        {
            borderrect.X -= 4;
            borderrect.Width += 8;  // little nerf is required
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }

    }

    public class TabStyleAngled : TabStyleCustom
    {
        private const int shift = 6;

        public override void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle)
        {
            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;

            GraphicsPath border = new GraphicsPath();
            GraphicsPath fill = new GraphicsPath();

            int xfar = borderrect.Right - 1;

            if ( !attopbottom) 
            {
                borderrect.Y += 2;
            }

            int ybot = alignment == TabAlignment.Bottom ? (borderrect.Y) : (borderrect.Bottom - 1);
            int ytop = alignment == TabAlignment.Bottom ? (borderrect.Bottom-1-((selected)?0:2)) : alignment == TabAlignment.Top ? (borderrect.Y - ((selected) ? 2 : 0)) : borderrect.Y;

            //            System.Diagnostics.Debug.WriteLine($"Tab {index} {alignment} {borderrect} ytop {ytop} ybot {ybot}");

            border.AddLine(borderrect.X, ybot, borderrect.X + shift, ytop);
            border.AddLine(borderrect.X + shift, ytop, xfar, ytop);
            border.AddLine(xfar, ytop, xfar + shift, ybot);

            fill.AddLine(borderrect.X, ybot + 1, borderrect.X + shift, ytop);
            fill.AddLine(borderrect.X + shift, ytop, xfar, ytop);
            fill.AddLine(xfar, ytop, xfar + shift, ybot + 1);
            if (!attopbottom)
                border.AddLine(borderrect.X, ybot, xfar, ybot);

            gr.SmoothingMode = SmoothingMode.Default;

            using (Brush b = new System.Drawing.Drawing2D.LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);

            gr.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon)        // provide a standard version..
        {
            borderrect.Width += shift;
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }
    }
}

