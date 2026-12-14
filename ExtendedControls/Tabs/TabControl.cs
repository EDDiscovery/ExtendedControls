/*
 * Copyright 2016-2025 EDDiscovery development team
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

using BaseUtils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ExtendedControls
{
    public class ExtTabControl : TabControl, IThemeable, ITranslatableControl
    {
        #region Properties

        // BackColor is whole window control
        // ForeColor is not used

        // Invalidate to repaint - only useful if not system Flatstyle
        public Color TabControlBorderColor { get; set; } = Color.LightGray;     // bright colour
        public Color TabControlBorderColor2 { get; set; } = Color.DarkGray;     // darker colour

        public Color TabNotSelectedBorderColor { get; set; } = Color.Gray;     //Unselected tabs are outlined in this

        public Color TabNotSelectedColor { get; set; } = Color.LightGray;        // tabs are filled with this
        public Color TabNotSelectedColor2 { get; set; } = Color.Gray;            // tabs are filled with this
        public Color TextNotSelectedColor { get; set; } = SystemColors.ControlText;
        public float TabGradientDirection { get; set; } = 90F;

        public Color TabSelectedColor { get; set; } = Color.LightGray;
        public Color TabSelectedColor2 { get; set; } = Color.Gray;
        public Color TextSelectedColor { get; set; } = SystemColors.ControlText;             // text is painted in this..

        public Color TabMouseOverColor { get; set; } = Color.White;
        public Color TabMouseOverColor2 { get; set; } = Color.White;

        public float TabDisabledScaling { get; set; } = 0.5F;                   // how much darker if not selected.

        // ThemeColors only used if ThemeColourSet>=0.  
        public Color[] ThemeColors { get; set; } = new Color[4] { SystemColors.Control, SystemColors.Control, SystemColors.Control, SystemColors.Control };
        // -1 = system, 0 use tabstrip theme colours, else use panel set 1,2,3,4.. 
        public int ThemeColorSet { get; set; } = -1;
        public float TabBackgroundGradientDirection { get; set; } = 0F;

        // if you set this to a colour, the tab strip background becomes that colour, for transparency purposes.
        // If you set it to Color.Transparent, it goes to normal painting
        public Color PaintTransparentColor { get { return transparency; } set { transparency = value; Invalidate(); } }

        // Auto Invalidates, style is Flat, Popup (gradient) and System
        public FlatStyle FlatStyle { get { return flatstyle; } set { if (value != flatstyle) SetStyle(value); } }

        // Auto Invalidates attach a tab style class which determines the shape and formatting.
        public TabStyleCustom TabStyle { get { return tabstyle; } set { if (value != tabstyle) SetStyle(null, value); } }
        public new TabAlignment Alignment { get { return base.Alignment; } set { base.Alignment = value; SetItemSize(); } }

        // same as TabPages except in in Left/Right mode. In this case its the real list.
        public List<TabPage> inttablist { get; set; } = new List<TabPage>();

        // change both, or either
        public void SetStyle(FlatStyle? fsstyle, TabStyleCustom tabstylep = null)
        {
            if (tabstylep != null)
            {
                tabstyle = tabstylep;
                Invalidate();
            }

            if (fsstyle.HasValue && fsstyle.Value != FlatStyle)
            {
                flatstyle = fsstyle.Value;

                if (flatstyle == FlatStyle.System)
                    SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, false);
                else
                    SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);

                Invalidate();
            }
        }

        // reordering 
        public bool AllowDragReorder { get; set; } = false;
        // Tab clicked.. reports last tab clicked
        public int LastTabClicked { get; private set; } = -1;
        public void ClearLastTab() { LastTabClicked = -1; }

        public bool TranslateDoChildren => true;

        #endregion

        #region Initialisation and Helpers

        public ExtTabControl() : base()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        public TabPage FindTabPageByName(string name)
        {
            foreach (TabPage p in TabPages)
            {
                if (p.Text.Equals(name, StringComparison.InvariantCultureIgnoreCase))
                {
                    return p;
                }
            }

            return null;
        }

        // given fonts and the tab text, whats the minimum width? Only needed externally if your in fixed mode
        public SizeF CalculateMinimumTabWidthHeight()
        {
            SizeF min = new Size(16, 12);

            foreach (TabPage p in TabPages)
            {
                //Console.WriteLine("Text is " + p.Text);
                SizeF sz = BitMapHelpers.MeasureStringInBitmap(p.Text, this.Font);

                min = new SizeF(Math.Max(min.Width, sz.Width), Math.Max(min.Height, sz.Height));
            }

            return min;
        }

        public int TabAt(Point position)
        {
            int count = TabCount;
            for (int i = 0; i < count; i++)
            {
                if (GetTabRect(i).Contains(position))
                    return i;
            }

            return -1;
        }

        // You should only need to call this if 1) you defined your own tab control font and 2) you scale the control (say by changing parent font)
        // setting your own TC font stops the OnFontChanged being called for this class, and its at that point this fix needs to be applied
        public void ForceTabUpdate()
        {
            OnFontChanged(null);
        }

        #endregion

        #region Mouse

        protected override void OnMouseDown(MouseEventArgs e)
        {
            LastTabClicked = lasttabclickedinside = TabAt(e.Location);
            //System.Diagnostics.Debug.WriteLine($"Tab Clicked on {LastTabClicked}");
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            int currentmouseover = mouseover;

            mouseover = TabAt(e.Location);

            //System.Diagnostics.Debug.WriteLine($"Tab Mouse Move {currentmouseover} to {mouseover}");

            // ok for lasttabclickedinside and not arrow/down
            if (e.Button == MouseButtons.Left && lasttabclickedinside != -1 && AllowDragReorder &&
                TabPages[lasttabclickedinside] != uparrow && TabPages[lasttabclickedinside] != downarrow)
            {
                // ok for mouse over and not up/down

                if (lasttabclickedinside != mouseover && mouseover != -1 &&
                            TabPages[mouseover] != uparrow && TabPages[mouseover] != downarrow)
                {
                    TabPage t1 = TabPages[lasttabclickedinside];
                    TabPage t2 = TabPages[mouseover];

                    TabPages[lasttabclickedinside] = t2;        // swap
                    TabPages[mouseover] = t1;

                    int ir = inttablist.IndexOf(t1);              // swap real list
                    int ir2 = inttablist.IndexOf(t2);
                    inttablist[ir] = t2;
                    inttablist[ir2] = t1;

                    lasttabclickedinside = LastTabClicked = mouseover;
                    SelectedIndex = mouseover;
                }
            }
            else
            {
                if (mouseover != currentmouseover && FlatStyle != FlatStyle.System)
                    Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (mouseover != -1)
            {
                //System.Diagnostics.Debug.WriteLine($"Tab Mouse Leave {mouseover}");
                mouseover = -1;
                lasttabclickedinside = -1;

                if (FlatStyle != FlatStyle.System)
                    Invalidate();
            }
        }


        #endregion

        #region Side tab system

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);

            if (SelectedTab != null && realselected == null)        // at start up, adding a first tab selected the tab
                realselected = SelectedTab;

            if (!preventdoubleaddremove)
            {
                inttablist.Add((TabPage)e.Control);                   // keep a list of controls
                //SideTabSetup();
                System.Diagnostics.Debug.WriteLine($"Added {e.Control.Name} {e.Control.Text}");
            }
        }
        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);

            if (!preventdoubleaddremove)
            {
                inttablist.Remove((TabPage)e.Control);
                System.Diagnostics.Debug.WriteLine($"Removed {e.Control.Name} {e.Control.Text}");
            }
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);

            if (preventdoubleaddremove)
                return;

            System.Diagnostics.Debug.WriteLine($"Selected index {SelectedIndex}");
            if (SelectedTab == uparrow)
            {
                if (realpointer > 0)
                {
                    realpointer--;
                    if (realpointer == 1)
                        realpointer = 0;
                    SideTabSetup();
                }

            }
            else if (SelectedTab == downarrow)
            {
                int totaltabs = ClientRectangle.Height / ItemSize.Width;
                int tabavailable = totaltabs - 1;       // 1 less for up..

                if (realpointer < inttablist.Count - tabavailable)
                {
                    if (realpointer == 0)
                        realpointer = 2;
                    else
                        realpointer++;
                    SideTabSetup();
                }
            }
            else
            {
                realselected = SelectedTab;
                SideTabSetup();
            }
        }



        public void SideTabSetup()
        {
            System.Diagnostics.Debug.Assert(preventdoubleaddremove == false);

            if ((Alignment == TabAlignment.Left || Alignment == TabAlignment.Right))
            {
                //for (int i = 0; i < Controls.Count; i++)
                //{
                //    if (TabPages[i] != Controls[i])
                //    {

                //    }
                //}

                // Removing a tab causes an auto selection, so we need to know what the current situation is right now

                int dir = SelectedTab == uparrow ? -1 : SelectedTab == downarrow ? 1 : 0;       // determine if we pressed an up/down

                TabPage selected = realselected;        // the real selected tab

                preventdoubleaddremove = true;  // prevent up/down and add/remove affecting the real list

                int totaltabs = ClientRectangle.Height / ItemSize.Width;
                int totalrealslotsavailable;
                bool hasupbutton, hasdownbutton;

                while (true)
                {
                    totalrealslotsavailable = totaltabs;

                    hasupbutton = realpointer > 0;
                    if (hasupbutton)
                        totalrealslotsavailable--;

                    hasdownbutton = realpointer + totalrealslotsavailable < inttablist.Count;
                    if (hasdownbutton)
                        totalrealslotsavailable--;

                    if (realpointer > 0 && realpointer + totalrealslotsavailable > inttablist.Count)
                        realpointer--;
                    else
                        break;
                }

                System.Diagnostics.Debug.WriteLine($"\r\nSideTab Entry `{selected?.Name}` dir {dir} realpointer {realpointer} up {hasupbutton} dn {hasdownbutton} realslots {totalrealslotsavailable}");

                // first make sure entry 0 is an up button if required, or remove it if not Version 5002..

                int realstart = 0;

                if (hasupbutton)
                {
                    if (TabPages[0] != uparrow)       
                    {
                        TabPages.Insert(0,uparrow);
                        Refresh();
                    }
                    realstart++;
                }
                else
                {
                    if (TabPages.Contains(uparrow))         // at zero, no need for uparrow
                    {
                        TabPages.Remove(uparrow);
                        Refresh();
                    }
                }

                bool needdownbutton = hasdownbutton && TabPages[TabPages.Count - 1] != downarrow;
                if (needdownbutton)
                {
                    TabPages.Add(downarrow);
                    Refresh();
                }

                int realtabs = Math.Min(totalrealslotsavailable, inttablist.Count);
                int totaladj = (hasupbutton ? 1 : 0) + (hasdownbutton ? 1 : 0) + realtabs;

                // this is the amount of buttons needed. Down only counts if its there, else we lose 1 slot for the down to be added

                while (TabPages.Count > totaladj)           // remove any excess, may be shorter of course
                {
                    TabPages.Remove(TabPages[TabPages.Count - (hasdownbutton ? 2 : 1)]);
                    Refresh();
                }

                while (TabPages.Count < totaladj)           // add any extras
                {
                    TabPages.Insert(TabPages.Count-(hasdownbutton?2:1), new TabPage());
                    Refresh();
                }

                // see what tabpages[realstart] is and add/delete until true


                // make sure tab pages are set to the real tabs, and if we do not have enough add more
                for ( int i = 0; i < realtabs; i++ )
                {
                    if (TabPages[realstart + i] != inttablist[realpointer + i])
                    {
//                        Control out of sync because duplicate controls are in the list


                        System.Diagnostics.Debug.WriteLine($"Tab {i} replace {TabPages[realstart + i].Name} with {inttablist[realpointer + i].Name}");
                        TabPages.RemoveAt(realstart + i);
                        Refresh();
                        TabPages.Insert(realstart + i, inttablist[realpointer + i]);
                        Refresh();
                    }
                }


                if (SelectedTab != selected)            // the one we want is not selected
                {
                    if (TabPages.Contains(selected))    // if its still there, select it
                        SelectedTab = selected;
                    else if (dir == 1)
                        SelectedTab = TabPages[1];      // if we pressed down, select the top one
                    else
                        SelectedTab = TabPages[TabPages.Count - 2];   // else select the bottom one
                }


             //   System.Diagnostics.Debug.WriteLine($"Selected tab {SelectedTab.Name}");

                preventdoubleaddremove = false;
            }
        }

#endregion

        #region CustomPainting

        // we always draw now the tab background.  If you want it transparent, set the tab back colours to the transparent key
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Parent == null || Width < 1 || Height < 1)
                return;

            if (PaintTransparentColor != Color.Transparent)
            {
                e.Graphics.DrawFilledRectangle(ClientRectangle, PaintTransparentColor);     // draw entire screen
            }
            else
            {
                var tabarea = TabArea(); //else just draw the tab area

                //   System.Diagnostics.Debug.WriteLine($"Client rect {ClientRectangle} DisplayRect {DisplayRectangle} Is {ItemSize} pad {Padding} ta {tabarea}");
                if (ThemeColorSet < 0)
                {
                    using (Brush br = new SolidBrush(BackColor))
                        e.Graphics.FillRectangle(br, tabarea);
                }
                else
                {
                    e.Graphics.DrawMultiColouredRectangles(tabarea, ThemeColors, TabBackgroundGradientDirection);
                }
            }

            if (TabCount > 0)
            {
                for (int i = TabCount - 1; i >= 0; i--)
                {
                    if (i != SelectedIndex)
                        DrawTab(i, e.Graphics, false, mouseover == i);
                }

                // seen instances of SelectedIndex being set BEFORE tab up, meaning selected index is out of range
                if (SelectedIndex >= 0 && SelectedIndex < TabCount)      // and if its selected, we did not draw it     -- seen it above TabCount.. protect
                    DrawTab(SelectedIndex, e.Graphics, true, false);     // we paint the selected one last, in case it overwrites the other ones.
            }

            DrawBorder(e.Graphics);
        }

        private void DrawTab(int i, Graphics gr, bool selected, bool mouseover)
        {
            Rectangle tabrect = GetTabRect(i);

            if (Alignment == TabAlignment.Left)
            {
                tabrect.Width -= 3;
            }
            else if (Alignment == TabAlignment.Right)
            {
                tabrect.X += 3;
                tabrect.Width -= 3;
            }

            if (tabrect.Area() < 1)     // defensive check
                return;

            Color tabtextc = (Enabled) ? ((selected) ? TextSelectedColor : TextNotSelectedColor) : TextNotSelectedColor.Multiply(TabDisabledScaling);

            if (TabPages[i] == uparrow || TabPages[i] == downarrow)
            {
                int dir = TabPages[i] == uparrow ? 1 : -1;
                Point pos1 = new Point(tabrect.XCenter(), tabrect.YCenter() - tabrect.Height / 4 * dir);
                Point pos2 = new Point(tabrect.XCenter() - tabrect.Width / 4, tabrect.YCenter() + tabrect.Height / 4 * dir);
                Point pos3 = new Point(tabrect.XCenter() + tabrect.Width / 4, tabrect.YCenter() + tabrect.Height / 4 * dir);

                using (Brush b = new SolidBrush(tabtextc))
                    gr.FillPolygon(b, new Point[] { pos1, pos2, pos3 });
            }
            else
            {

                if (TabStyle == null)
                    throw new ArgumentNullException("Custom style not attached");

                Color tabc1 = Enabled ? (selected ? TabSelectedColor : mouseover ? TabMouseOverColor : TabNotSelectedColor) : TabNotSelectedColor.Multiply(TabDisabledScaling);
                Color tabc2 = Enabled ? (selected ? TabSelectedColor2 : mouseover ? TabMouseOverColor2 : TabNotSelectedColor2) : TabNotSelectedColor.Multiply(TabDisabledScaling);
                Color taboutline = (selected) ? TabControlBorderColor : TabNotSelectedBorderColor;

                Image tabimage = null;

                //    System.Diagnostics.Debug.WriteLine($"Tab {i} {tabrect}");

                TabStyle.DrawTab(gr, tabrect, i, selected, tabc1, tabc2, taboutline, Alignment, TabGradientDirection);

                if (this.ImageList != null && this.TabPages[i].ImageIndex >= 0 && this.TabPages[i].ImageIndex < this.ImageList.Images.Count)
                    tabimage = this.ImageList.Images[this.TabPages[i].ImageIndex];

                TabStyle.DrawText(gr, tabrect, i, selected, tabtextc, this.TabPages[i].Text, Font, tabimage);

                gr.SmoothingMode = SmoothingMode.Default;
            }
        }


        private void DrawBorder(Graphics gr)
        {
            Pen outerrectangle = new Pen(TabControlBorderColor, 1.0F);    // based on 4 width border, bright colour
            Pen innerrectangle = new Pen(TabControlBorderColor2, 1.0F);     // just a touch brighter, darker colour
            Pen widefill = new Pen(TabControlBorderColor, 2.0F);

            // for a top alignment tab
            // its 2 spare
            // 20 tab
            // 20 tab
            // 2 spare
            // display rectangle
            // 4 spare
            // width display rectangle leaves 4 on each side

            //var b1 = new Rectangle(DisplayRectangle.X-(Alignment == TabAlignment.Left ? 2 :4), DisplayRectangle.Y-2, DisplayRectangle.Width + 4, DisplayRectangle.Height+3);
            var b1 = new Rectangle(DisplayRectangle.X-4, DisplayRectangle.Y-2, DisplayRectangle.Width + 4, DisplayRectangle.Height+3);

            gr.DrawRectangle(outerrectangle, b1);

            // right line
            gr.DrawLine(widefill, b1.Right + 2, b1.Y, b1.Right + 2, b1.Bottom + 1);
            // inner rectangle - inside the outer rectangle
            b1.Inflate(-1, -1);
            gr.DrawRectangle(innerrectangle, b1);
            // fill in the left vert bar
            gr.DrawLine(widefill, b1.X + 2, b1.Y + 1, b1.X + 2, b1.Y + b1.Height);
            // fill in bottom horz bar
            gr.DrawLine(widefill, b1.X + 3, b1.Y + b1.Height - 1, b1.X + b1.Width, b1.Y + b1.Height - 1);

            innerrectangle.Dispose();
            widefill.Dispose();
            outerrectangle.Dispose();
        }

        #endregion

        #region Reactors to events

        private Rectangle TabArea()
        {
            if (Alignment == TabAlignment.Top)
                return new Rectangle(0, 0, ClientRectangle.Width, DisplayRectangle.Y);
            else if (Alignment == TabAlignment.Bottom)
                return new Rectangle(0,DisplayRectangle.Bottom, ClientRectangle.Width, ClientRectangle.Height - DisplayRectangle.Bottom);
            else if (Alignment == TabAlignment.Left)
                return new Rectangle(0, 0, DisplayRectangle.X, ClientRectangle.Height);
            else
                return new Rectangle(DisplayRectangle.Right, 0, ClientRectangle.Width-DisplayRectangle.Right, ClientRectangle.Height);
        }

        // if not fixed, recreate the handle with the font setting item size
        private void SetItemSize()
        {
            if (SizeMode != TabSizeMode.Fixed)
            {
                SizeF sf = BitMapHelpers.MeasureStringInBitmap("akakAKAKAKyyyyxzzzyyjj0192892", this.Font);
                // set the height only, width is auto calculated but takes into account Padding.X. Padding.Y in system mode appears to be height at top
                var size = new Size(1, ((int)sf.Height) + Padding.Y * 2);       
                ItemSize = size;
                //System.Diagnostics.Debug.WriteLine($"TabControl set tab size {size}");

                RecreateHandle();           // only sure way of making the font change work with tab sizing, as all other methods end up calling this
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);

            //System.Diagnostics.Debug.WriteLine($"Tabcontrol OnFontChange: {Font}  {Font.Height} : Item size {ItemSize} Multiline {Multiline} RowCount {RowCount} {flatstyle}");

            // Put it back into system mode. if we don't put it back into system draw, it seems to never resize the tabs
            if (FlatStyle != FlatStyle.System)
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, false);      // go back to system

            SetItemSize();

            if (FlatStyle != FlatStyle.System)
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
        }

        #endregion

        #region Themer

        public bool Theme(Theme t, Font fnt)
        {
            if (t.IsButtonSystemStyle) // not system
            {
                SetStyle(FlatStyle.System, new TabStyleAngled());
            }
            else
            {

                TabControlBorderColor = t.TabControlBorder;
                TabControlBorderColor2 = t.IsTextBoxBorderNone ? t.TabControlBorder2 : t.TabControlBorder;

                TabNotSelectedColor = t.TabControlButtonBack;
                TabNotSelectedColor2 = t.IsButtonFlatStyle ? TabNotSelectedColor : t.TabControlButtonBack2;
                TabGradientDirection = t.TabControlTabGradientDirection;

                TextSelectedColor = t.TabControlText;
                TextNotSelectedColor = t.TabControlText.Multiply(0.8F);

                TabNotSelectedBorderColor = t.TabControlBorder.Multiply(t.DisabledScaling);

                TabSelectedColor = TabNotSelectedColor.Multiply(t.MouseSelectedScaling);
                TabSelectedColor2 = TabNotSelectedColor2.Multiply(t.MouseSelectedScaling);

                TabMouseOverColor = TabNotSelectedColor.Multiply(t.MouseOverScaling);
                TabMouseOverColor2 = TabNotSelectedColor2.Multiply(t.MouseOverScaling);

                TabDisabledScaling = t.DisabledScaling;

                if (ThemeColorSet > 0)
                {
                    ThemeColors = t.GetPanelSet(ThemeColorSet);
                    TabBackgroundGradientDirection = t.GetPanelDirection(ThemeColorSet);
                }
                else
                {
                    ThemeColors = t.TabControlBack;
                    TabBackgroundGradientDirection = t.TabControlBackGradientDirection;
                }

                SetStyle(t.ButtonFlatStyle, new TabStyleAngled());
            }

            Invalidate();
            return true;
        }

        #endregion

        #region Members
        private FlatStyle flatstyle = FlatStyle.System;
        private TabStyleCustom tabstyle = new TabStyleSquare();     // change for the shape of tabs.
        private int mouseover = -1;                                 // where the mouse if hovering
        private int lasttabclickedinside = -1;                              // LastTabClicked is persistent.. this is wiped by leaving the control
        private Color transparency = Color.Transparent;
        int realpointer = 0;

        TabPage uparrow = new TabPage() { Text = "Up", Name = "Up" };
        TabPage downarrow = new TabPage() { Text = "Down", Name = "Down" };
        TabPage realselected = null;

        bool preventdoubleaddremove = false;

        #endregion
    }
}

