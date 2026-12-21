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
        static public TabStyleCustom Create(string name)
        {
            if (name.EqualsIIC("Square"))
                return new TabStyleSquare();
            else if (name.EqualsIIC("RoundedEdge"))
                return new TabStyleRoundedEdge();
            else if (name.EqualsIIC("RoundedButtons"))
                return new TabStyleRoundedButtons();
            else if (name.EqualsIIC("LeftSlant"))
                return new TabStyleLeftSlant();
            else if (name.EqualsIIC("RightSlant"))
                return new TabStyleRightSlant();
            else
                return new TabStyleAngled();
        }

        static public string[] TabStyles = { "Angled", "Square", "RoundedEdge", "RoundedButtons", "LeftSlant", "RightSlant" };

        public abstract void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle);
        public abstract void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon, TabAlignment alignment);
        public abstract string Name { get; }
        protected void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon)        // provide a standard version..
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
        public override string Name => "Square";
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
            border.AddLine(borderrect.X, yfar, xfar, yfar);

            gr.SmoothingMode = SmoothingMode.Default;
            using (Brush b = new LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);
            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon, TabAlignment alignment)        // provide a standard version..
        {
            borderrect.X -= 4;
            borderrect.Width += 8;  // little nerf is required
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }

    }

    public class TabStyleRoundedEdge : TabStyleCustom
    {
        public override string Name => "RoundedEdge";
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

            GraphicsPath fill = new GraphicsPath();

            if (alignment == TabAlignment.Bottom)
            {
                border.AddLine(borderrect.X, yfar, borderrect.X, borderrect.Y);
                border.AddLine(borderrect.X, borderrect.Y, xfar, borderrect.Y);
                border.AddArc(xfar-radius*2, yfar-radius*2, radius * 2, radius * 2, 0, 90);
                border.AddLine(xfar-radius*2, yfar, borderrect.X, yfar);
                fill.AddLine(borderrect.X + 1, yfar + 1, borderrect.X + 1, borderrect.Y);
                fill.AddLine(borderrect.X, borderrect.Y, xfar, borderrect.Y);
                fill.AddArc(xfar - radius * 2, yfar - radius*2, radius * 2, radius * 2, 0, 90);
                fill.AddLine(xfar - radius*2, yfar + 1, borderrect.X, yfar + 1);
            }
            else
            {
                if (!attopbottom)             // rounded on left
                {
                    border.AddLine(borderrect.X, yfar, borderrect.X, borderrect.Y + radius * 2);        // line from bottom left to radius point
                    border.AddArc(borderrect.X, borderrect.Y, radius * 2, radius * 2, 180, 90);         // draw a circle from 180 going around 90
                    fill.AddLine(borderrect.X+1, yfar+1, borderrect.X, borderrect.Y + radius * 2);
                    fill.AddArc(borderrect.X, borderrect.Y, radius * 2, radius * 2, 180, 90);
                }
                else
                {
                    border.AddLine(borderrect.X, yfar, borderrect.X, borderrect.Y);
                    fill.AddLine(borderrect.X + 1, yfar + 1, borderrect.X + 1, borderrect.Y);
                }

                border.AddArc(xfar - radius * 2, borderrect.Y, radius * 2, radius * 2, 270, 90);
                border.AddLine(xfar, yfar, xfar, yfar);
                border.AddLine(borderrect.X, yfar, xfar, yfar);
                fill.AddArc(xfar - radius * 2, borderrect.Y, radius * 2, radius * 2, 270, 90);
                fill.AddLine(xfar, yfar + 1, xfar, yfar + 1);
            }

            gr.SmoothingMode = SmoothingMode.Default;

            using (Brush b = new System.Drawing.Drawing2D.LinearGradientBrush(borderrect, color1, color2, angle))
               gr.FillPath(b, fill);

            gr.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon, TabAlignment alignment)        // provide a standard version..
        {
            borderrect.X -= 4;
            borderrect.Width += 8;  // little nerf is required
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }

    }

    public class TabStyleAngled : TabStyleCustom
    {
        public override string Name => "Angled";
        const int slant = 6;

        public override void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle)
        {
            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;

            GraphicsPath border = new GraphicsPath();
            GraphicsPath fill = new GraphicsPath();

            int xfar = borderrect.Right - 1;

            if (!attopbottom)
            {
                borderrect.Y += 2;
                xfar -= slant;
            }

            int ybot = alignment == TabAlignment.Bottom ? (borderrect.Y) : (borderrect.Bottom - 1);
            int ytop = alignment == TabAlignment.Bottom ? (borderrect.Bottom - 1 - ((selected) ? 0 : 2)) : alignment == TabAlignment.Top ? (borderrect.Y - ((selected) ? 2 : 0)) : borderrect.Y;

            //            System.Diagnostics.Debug.WriteLine($"Tab {index} {alignment} {borderrect} ytop {ytop} ybot {ybot}");

            if (attopbottom)
            {
                border.AddLine(borderrect.X, ybot, borderrect.X + slant, ytop);    // left line
                border.AddLine(borderrect.X + slant, ytop, xfar, ytop);   // top line         
                border.AddLine(xfar, ytop, xfar + slant, ybot);
                border.AddLine(xfar + slant, ybot, borderrect.X, ybot);
                fill.AddLine(borderrect.X, ybot + 1, borderrect.X + slant, ytop);
                fill.AddLine(borderrect.X + slant, ytop, xfar, ytop);
                fill.AddLine(xfar, ytop, xfar + slant, ybot + 1);
            }
            else
            {
                int ymid = (ybot + ytop) / 2;
                border.AddLine(borderrect.X + slant, ybot, borderrect.X, ymid);
                border.AddLine(borderrect.X, ymid, borderrect.X + slant, ytop);
                border.AddLine(borderrect.X + slant, ytop, xfar, ytop);   // top line         
                border.AddLine(xfar, ytop, xfar + slant, ymid);
                border.AddLine(xfar+slant, ymid, xfar, ybot);
                border.AddLine(xfar, ybot, borderrect.X+slant, ybot);

                fill.AddLine(borderrect.X + slant, ybot + 1, borderrect.X, ymid);
                fill.AddLine(borderrect.X, ymid, borderrect.X+slant, ytop);
                fill.AddLine(borderrect.X + slant, ytop, xfar, ytop);
                fill.AddLine(xfar, ytop, xfar + slant, ymid);
                fill.AddLine(xfar+slant, ymid, xfar, ybot);
                fill.AddLine(xfar, ybot+1, borderrect.X+ slant, ybot + 1);

            }


            gr.SmoothingMode = SmoothingMode.Default;

            using (Brush b = new System.Drawing.Drawing2D.LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);

            gr.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon, TabAlignment alignment)        // provide a standard version..
        {
            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;
            if (attopbottom)
                borderrect.Width += slant;
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }
    }
    public class TabStyleRoundedButtons : TabStyleCustom
    {
        public override string Name => "RoundedButtons";
        const int slant = 6;

        public override void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle)
        {
            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;

            GraphicsPath border = new GraphicsPath();
            GraphicsPath fill = new GraphicsPath();

            int radius = 10;
            int xfar = borderrect.Right - 1;
            int yfar = borderrect.Bottom - 1;

            border.AddLine(borderrect.X + radius, borderrect.Y, xfar - radius * 2, borderrect.Y);
            border.AddArc(xfar - radius * 2, borderrect.Y, radius * 2, radius * 2, 270, 90);
            border.AddArc(xfar - radius * 2, yfar - radius * 2, radius * 2, radius * 2, 0, 90);
            border.AddArc(borderrect.X, yfar - radius * 2, radius * 2, radius * 2, 90, 90);
            border.AddArc(borderrect.X, borderrect.Y, radius * 2, radius * 2, 180, 90);

            fill.AddLine(borderrect.X + radius, borderrect.Y, xfar - radius * 2, borderrect.Y);
            fill.AddArc(xfar - radius * 2, borderrect.Y, radius * 2, radius * 2, 270, 90);
            fill.AddArc(xfar - radius * 2, yfar - radius * 2 +1, radius * 2, radius * 2, 0, 90);
            fill.AddArc(borderrect.X, yfar - radius * 2 +1, radius * 2, radius * 2, 90, 90);
            fill.AddArc(borderrect.X, borderrect.Y, radius * 2, radius * 2, 180, 90);

            gr.SmoothingMode = SmoothingMode.Default;

            using (Brush b = new System.Drawing.Drawing2D.LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);

            gr.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon, TabAlignment alignment)        // provide a standard version..
        {
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }
    }

    public class TabStyleLeftSlant : TabStyleCustom
    {
        public override string Name => "LeftSlant";
        const int slant = 6;

        public override void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle)
        {
            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;

            GraphicsPath border = new GraphicsPath();
            GraphicsPath fill = new GraphicsPath();

            int xfar = borderrect.Right - 1;

            if (!attopbottom)
            {
                borderrect.Y += 2;
            }

            int ybot = alignment == TabAlignment.Bottom ? (borderrect.Y) : (borderrect.Bottom - 1);
            int ytop = alignment == TabAlignment.Bottom ? (borderrect.Bottom - 1 - ((selected) ? 0 : 2)) : alignment == TabAlignment.Top ? (borderrect.Y - ((selected) ? 2 : 0)) : borderrect.Y;

            //            System.Diagnostics.Debug.WriteLine($"Tab {index} {alignment} {borderrect} ytop {ytop} ybot {ybot}");

            border.AddLine(borderrect.X, ybot, borderrect.X + slant, ytop);    // left line
            border.AddLine(borderrect.X + slant, ytop, xfar, ytop);   // top line         
            border.AddLine(xfar, ytop, xfar, ybot);
            border.AddLine(xfar, ybot, borderrect.X, ybot);
            fill.AddLine(borderrect.X, ybot + 1, borderrect.X + slant, ytop);
            fill.AddLine(borderrect.X + slant, ytop, xfar, ytop);
            fill.AddLine(xfar, ytop, xfar, ybot + 1);

            gr.SmoothingMode = SmoothingMode.Default;

            using (Brush b = new System.Drawing.Drawing2D.LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);

            gr.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon, TabAlignment alignment)        // provide a standard version..
        {
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }
    }
    public class TabStyleRightSlant : TabStyleCustom
    {
        public override string Name => "RightSlant";
        const int slant = 6;

        public override void DrawTab(Graphics gr, Rectangle borderrect, int index, bool selected, Color color1, Color color2, Color coloroutline, TabAlignment alignment, float angle)
        {
            bool attopbottom = alignment == TabAlignment.Top || alignment == TabAlignment.Bottom;

            GraphicsPath border = new GraphicsPath();
            GraphicsPath fill = new GraphicsPath();

            int xfar = borderrect.Right - 1;

            if (!attopbottom)
            {
                borderrect.Y += 2;
            }

            int ybot = alignment == TabAlignment.Bottom ? (borderrect.Y) : (borderrect.Bottom - 1);
            int ytop = alignment == TabAlignment.Bottom ? (borderrect.Bottom - 1 - ((selected) ? 0 : 2)) : alignment == TabAlignment.Top ? (borderrect.Y - ((selected) ? 2 : 0)) : borderrect.Y;

            //            System.Diagnostics.Debug.WriteLine($"Tab {index} {alignment} {borderrect} ytop {ytop} ybot {ybot}");

            border.AddLine(borderrect.X, ybot, borderrect.X, ytop);    // left line
            border.AddLine(borderrect.X,ytop, xfar-slant, ytop);   // top line         
            border.AddLine(xfar-slant, ytop, xfar, ybot);
            border.AddLine(xfar, ybot, borderrect.X, ybot);
            fill.AddLine(borderrect.X, ybot + 1, borderrect.X, ytop);
            fill.AddLine(borderrect.X, ytop, xfar-slant, ytop);
            fill.AddLine(xfar-slant, ytop, xfar, ybot + 1);

            gr.SmoothingMode = SmoothingMode.Default;

            using (Brush b = new System.Drawing.Drawing2D.LinearGradientBrush(borderrect, color1, color2, angle))
                gr.FillPath(b, fill);

            gr.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(coloroutline, 1.0F))
                gr.DrawPath(p, border);
        }

        public override void DrawText(Graphics gr, Rectangle borderrect, int index, bool selected, Color color, string text, Font ft, Image icon, TabAlignment alignment)        // provide a standard version..
        {
            base.DrawText(gr, borderrect, index, selected, color, text, ft, icon);
        }
    }

}

