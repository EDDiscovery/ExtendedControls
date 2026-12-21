/*
 * Copyright 2016-2026 EDDiscovery development team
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
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;

namespace ExtendedControls
{
    public class ExtMultiTabControl : TabControl, IThemeable, ITranslatableControl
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
        public FlatStyle FlatStyle { get { return flatstyle; } set { if (value != flatstyle) SetFlatStyle(value); } }

        // Auto Invalidates attach a tab style class which determines the shape and formatting.
        public TabStyleCustom TabStyle { get { return tabstyle; } set { if (value != tabstyle) { tabstyle = value; Invalidate(); } } }

        // Alignment to be applied outside of System style.  System style is always top
        public new TabAlignment Alignment { get { return intalignment; } set { SetAlignment(value); } }

        // size of side tabs, note backwards horz/vert
        public Size SideTabSize { get { return sideTabSize; } set { sideTabSize = value; SetAlignment(intalignment); } }

        // same as TabPages except in in Left/Right mode. In this case its the real list.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<TabPage> TabList { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        // don't use this - use Alignment
        public new TabSizeMode SizeMode { get { return base.SizeMode; } set { throw new NotImplementedException(); } }

        // can't use this, use Add/Remove/Insert etc
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("This property has been deprecated and should no longer be used.", true)]
        public new TabPageCollection TabPages => throw new NotImplementedException();

        // can't use this, use TabList.Count to know how many tabs
        [Obsolete("This property has been deprecated and should no longer be used.", true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new int TabCount => throw new NotImplementedException();

        // return physical index
        public new int SelectedIndex {  get { return base.SelectedIndex; } set { base.SelectedIndex = value; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new TabPage SelectedTab { get { return base.SelectedTab; } set { SetSelectedTab(value);} }

        [Obsolete("This property has been deprecated and should no longer be used.", true)]
        public new void SelectTab(TabPage p) => throw new NotImplementedException();

        public int MaximumNumberOfSideTabs { get; set; } = 9999;

        public void Clear()
        {
            foreach( var x in TabList)
            {
                x.Dispose();
            }
            TabList.Clear();

        }

        // reordering 
        public bool AllowDragReorder { get; set; } = false;

        // Last tab clicked, you can clear if required
        public TabPage LastTabClicked { get; private set; } = null;

        public void ClearLastTab() { LastTabClicked = null; lastPhysicalTabClicked = -1; }
        
        #endregion

        #region Initialisation and Helpers

        public ExtMultiTabControl() : base()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            TabList = new List<TabPage>();
        }

        public TabPage FindTabPageByName(string name)
        {
            return TabList.Where(x => x.Text.EqualsIIC(name)).FirstOrDefault();
        }

        // Use these to Add/Remove/Insert

        public void Add(TabPage page)
        {
            TabList.Add(page);
            if (isOperationalAlignmentLeftRight)
                SideTabReorder();
            else
                base.TabPages.Add(page);
        }
        public void Remove(TabPage page)
        {
            if (base.TabPages.Contains(page))
                base.TabPages.Remove(page);
            page.Dispose();
            TabList.Remove(page);
            if (isOperationalAlignmentLeftRight)
                SideTabReorder();
        }

        public void Insert(int insertpos, TabPage page)
        {
            TabList.Insert(insertpos, page);
            if (isOperationalAlignmentLeftRight)
            {
                base.TabPages.Clear();
                SideTabReorder();
            }
            else
                base.TabPages.Insert(insertpos, page);
        }

        #endregion

        #region Mouse

        private int tabreorderfirstclickedtab = -1;                      // -1 if not active
        private int leftrightresize = -1;                               // -1 if not active
        private int phymouseovertab = -1;                                  // -1 if not over

        private int itemsizewidth = 0;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            lastPhysicalTabClicked = TabAt(e.Location);                         // record the peristent lastTabClicked may be -1
            LastTabClicked = lastPhysicalTabClicked >= 0 ? base.TabPages[lastPhysicalTabClicked] : null;
            //System.Diagnostics.Debug.WriteLine($"Tab Clicked on {LastTabClicked}");
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            CancelMouse();
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            CancelMouse();

            if (phymouseovertab != -1 && FlatStyle != FlatStyle.System)
            {
                Invalidate();
                phymouseovertab = -1;
            }
        }

        private void CancelMouse()
        {
            if (tabreorderfirstclickedtab != -1)
            {
                //System.Diagnostics.Debug.WriteLine($"Tab Up {LastTabClicked} {tabreorderfirstclickedtab}");
                Cursor = Cursors.Default;
                tabreorderfirstclickedtab = -1;
            }

            if (leftrightresize >= 0)
            {
                //System.Diagnostics.Debug.WriteLine($"left/right resize {LastTabClicked} {tabreorderfirstclickedtab}");
                Cursor = Cursors.Default;
                leftrightresize = -1;
            }
        }

        private bool isOperationalAlignmentLeftRight => base.Alignment == TabAlignment.Left || base.Alignment == TabAlignment.Right;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            int lastmouseovertab = phymouseovertab;
            
            phymouseovertab = TabAt(e.Location);

            // so can't be resizing, and allowed, and left pressed, not arrows, and over a tab..

            if (leftrightresize == -1 && AllowDragReorder && e.Button == MouseButtons.Left && base.TabPages[lastPhysicalTabClicked] != uparrow && base.TabPages[lastPhysicalTabClicked] != downarrow && phymouseovertab != -1)
            {
                if (tabreorderfirstclickedtab == -1)
                {
                    Cursor = Cursors.Hand;
                    tabreorderfirstclickedtab = phymouseovertab;
                }
                else
                {
                    if (phymouseovertab != tabreorderfirstclickedtab && phymouseovertab != -1 && base.TabPages[phymouseovertab] != uparrow && base.TabPages[phymouseovertab] != downarrow)
                    {
                        //System.Diagnostics.Debug.WriteLine($"Tab Mouse Move {tabreorderfirstclickedtab} to {mouseovertab}");

                        TabPage t1 = base.TabPages[tabreorderfirstclickedtab];
                        TabPage t2 = base.TabPages[phymouseovertab];

                        base.TabPages[tabreorderfirstclickedtab] = t2;        // swap
                        base.TabPages[phymouseovertab] = t1;

                        int ir = TabList.IndexOf(t1);              // swap real list
                        int ir2 = TabList.IndexOf(t2);
                        TabList[ir] = t2;
                        TabList[ir2] = t1;

                        tabreorderfirstclickedtab = lastPhysicalTabClicked = phymouseovertab;
                        base.SelectedIndex = phymouseovertab;
                    }
                }
            }

            // check to see if we can operate the sizer, the operational alignment must be left/right

            if (tabreorderfirstclickedtab == -1 && isOperationalAlignmentLeftRight)
            {
                int offset = base.Alignment == TabAlignment.Left ? (DisplayRectangle.X - e.X) : (e.X - DisplayRectangle.Width);
                if (offset < 8 && leftrightresize == -1)
                {
                    leftrightresize = e.X;
                    itemsizewidth = ItemSize.Height;
                    Cursor = Cursors.SizeWE;
                }

                if (leftrightresize >= 0)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        int delta = intalignment == TabAlignment.Left ? e.X - leftrightresize : leftrightresize - e.X;
                        //System.Diagnostics.Debug.WriteLine($"Move sizer {e.X} from {leftrightresize} {delta}");
                        SideTabSize= ItemSize = new Size(ItemSize.Width, Math.Max(64, itemsizewidth + delta));
                    }
                    else if ( offset > 8)
                    {
                        leftrightresize = -1;
                        Cursor = Cursors.Default;
                    }
                }
            }

            // need to invalidate to cause a repaint for mouse tab highlighting
            if (lastmouseovertab != phymouseovertab && FlatStyle != FlatStyle.System)
                Invalidate();
        }


        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);

            if (preventdoubleaddremove)
                return;

            //System.Diagnostics.Debug.WriteLine($"Selected index {SelectedIndex}");

            if (SelectedTab == uparrow)
            {
                if (realpointer > 0)
                {
                    realpointer--;
                    if (realpointer == 1)
                        realpointer = 0;
                    SideTabReorder();
                }
            }
            else if (SelectedTab == downarrow)
            {
                int totaltabs = ClientRectangle.Height / ItemSize.Width;
                int tabavailable = totaltabs - 1;       // 1 less for up..

                if (realpointer < TabList.Count - tabavailable)
                {
                    if (realpointer == 0)
                        realpointer = 2;
                    else
                        realpointer++;
                    SideTabReorder();
                }
            }
            else
            {
                realselected = SelectedTab;
            }

            //for (int i = 0; i < TabPages.Count; i++) System.Diagnostics.Debug.WriteLine($"SI Control {i} : {Controls[i].Name} {TabPages[i].Name}");
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);

            //System.Diagnostics.Debug.WriteLine($"Tabcontrol OnFontChange: {Font}  {Font.Height} : Item size {ItemSize} Multiline {Multiline} RowCount {RowCount} {flatstyle}");

            // Put it back into system mode. if we don't put it back into system draw, it seems to never resize the tabs
            if (FlatStyle != FlatStyle.System)
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, false);      // go back to system

            SetItemSizeForTopBottom();

            if (FlatStyle != FlatStyle.System)
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // only if in alignement left/right and we have tabs we check to see if number of tab slots changed, if so, recalc
            if (isOperationalAlignmentLeftRight && TabList.Count > 0)
            {
                int totaltabsspace = DisplayRectangle.Height / ItemSize.Width;
                if (totaltabsspace != sidetabs)
                    SideTabReorder();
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
                Rectangle tabarea;
                if (base.Alignment == TabAlignment.Top)
                    tabarea = new Rectangle(0, 0, ClientRectangle.Width, DisplayRectangle.Y);
                else if (base.Alignment == TabAlignment.Bottom)
                    tabarea = new Rectangle(0, DisplayRectangle.Bottom, ClientRectangle.Width, ClientRectangle.Height - DisplayRectangle.Bottom);
                else if (base.Alignment == TabAlignment.Left)
                    tabarea = new Rectangle(0, 0, DisplayRectangle.X, ClientRectangle.Height);
                else
                    tabarea = new Rectangle(DisplayRectangle.Right, 0, ClientRectangle.Width - DisplayRectangle.Right, ClientRectangle.Height);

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

            if (base.TabCount > 0)
            {
                for (int i = base.TabCount - 1; i >= 0; i--)
                {
                    if (i != base.SelectedIndex)
                        DrawTab(i, e.Graphics, false, phymouseovertab == i);
                }

                // seen instances of SelectedIndex being set BEFORE tab up, meaning selected index is out of range
                if (base.SelectedIndex >= 0 && base.SelectedIndex < base.TabCount)      // and if its selected, we did not draw it     -- seen it above TabCount.. protect
                    DrawTab(base.SelectedIndex, e.Graphics, true, false);     // we paint the selected one last, in case it overwrites the other ones.
            }

            DrawBorder(e.Graphics);
        }

        private void DrawTab(int i, Graphics gr, bool selected, bool mouseover)
        {
            Rectangle tabrect = GetTabRect(i);

            if (base.Alignment == TabAlignment.Left)
            {
                tabrect.Width -= 3;
            }
            else if (base.Alignment == TabAlignment.Right)
            {
                tabrect.X += 3;
                tabrect.Width -= 3;
            }

            if (tabrect.Area() < 1)     // defensive check
                return;

            Color tabtextc = (Enabled) ? ((selected) ? TextSelectedColor : TextNotSelectedColor) : TextNotSelectedColor.Multiply(TabDisabledScaling);

            if (base.TabPages[i] == uparrow || base.TabPages[i] == downarrow)
            {
                int dir = base.TabPages[i] == uparrow ? 1 : -1;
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

                TabStyle.DrawTab(gr, tabrect, i, selected, tabc1, tabc2, taboutline, base.Alignment, TabGradientDirection);

                if (this.ImageList != null && base.TabPages[i].ImageIndex >= 0 && base.TabPages[i].ImageIndex < this.ImageList.Images.Count)
                    tabimage = this.ImageList.Images[base.TabPages[i].ImageIndex];

                TabStyle.DrawText(gr, tabrect, i, selected, tabtextc, base.TabPages[i].Text, Font, tabimage, base.Alignment);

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

        #region Helpers

        // set up side tabs - in side tab mode
        public void SideTabReorder()
        {
            System.Diagnostics.Debug.Assert(preventdoubleaddremove == false);
            System.Diagnostics.Debug.Assert(base.Alignment == TabAlignment.Left || base.Alignment == TabAlignment.Right);

            preventdoubleaddremove = true;  // prevent up/down and add/remove affecting the real list

            if (TabList.Count > 0)
            {
                SuspendLayout();

                bool debug = false;

                sidetabs = Math.Min(DisplayRectangle.Height / ItemSize.Width, MaximumNumberOfSideTabs);

                if (debug)
                {
                    System.Diagnostics.Debug.WriteLine($"SideTab begin with {sidetabs} slots and {base.TabCount} pages");
                    for (int i = 0; i < Controls.Count; i++) System.Diagnostics.Debug.WriteLine($"   Control {i} : {Controls[i].Name}");
                    for (int i = 0; i < base.TabPages.Count; i++) System.Diagnostics.Debug.WriteLine($"   TabPage {i} : {base.TabPages[i].Name}");
                }

                int totalrealslotsavailable = 0;
                bool needsuparrow = false, needsdownarrow = false;

                if (sidetabs > 2) // need space to do anything. If not, we remove all arrows at least
                {
                    while (true)
                    {
                        totalrealslotsavailable = sidetabs;

                        needsuparrow = realpointer > 0;
                        if (needsuparrow)
                            totalrealslotsavailable--;

                        needsdownarrow = realpointer + totalrealslotsavailable < TabList.Count;
                        if (needsdownarrow)
                            totalrealslotsavailable--;

                        if (realpointer > 0 && realpointer + totalrealslotsavailable > TabList.Count)
                            realpointer--;
                        else
                            break;
                    }
                }

                int firstrealindex = needsuparrow ? 1 : 0;

                int indexofuparrow = base.TabPages.IndexOf(uparrow);     // may be -1
                int indexofdownarrow = base.TabPages.IndexOf(downarrow);

                if (debug)
                    System.Diagnostics.Debug.WriteLine($"   Realpointer {realpointer} up {indexofuparrow} nup {needsuparrow} dn {indexofdownarrow} ndn {needsdownarrow} realslots {totalrealslotsavailable} first index {firstrealindex}");

                // add/remove arrows
                if (needsuparrow)
                {
                    if (indexofuparrow != 0)        // if not in right place
                    {
                        base.TabPages.Remove(uparrow);   // possible unlikely removal
                        if (debug)
                            System.Diagnostics.Debug.WriteLine($"   Add up arrow");
                        base.TabPages.Insert(0, uparrow);
                    }
                }
                else if (indexofuparrow>=0)
                {
                    if (debug)
                        System.Diagnostics.Debug.WriteLine($"   Remove up arrow");
                    base.TabPages.Remove(uparrow);
                }

                if (needsdownarrow)
                {
                    if (indexofdownarrow == -1 || indexofdownarrow != base.TabPages.Count-1)       // must be the last slot
                    {
                        base.TabPages.Remove(downarrow);   // Can occur after an add of a page and we already are in arrow situation
                        if (debug)
                            System.Diagnostics.Debug.WriteLine($"   Add down arrow");
                        base.TabPages.Add(downarrow);
                    }
                }
                else if (indexofdownarrow>=0)
                {
                    if (debug)
                        System.Diagnostics.Debug.WriteLine($"   Remove down arrow");
                    base.TabPages.Remove(downarrow);
                }

                if (debug)
                {
                    Refresh();
                    for (int i = 0; i < Controls.Count; i++) System.Diagnostics.Debug.WriteLine($"   2Control {i} : {Controls[i].Name}");
                    for (int i = 0; i < base.TabPages.Count; i++) System.Diagnostics.Debug.WriteLine($"   2TabPage {i} : {base.TabPages[i].Name}");
                }

                // this has taken about 5 billion years to get right, and i still don't trust

                if (sidetabs >= 1)     // need some space to do anything
                {
                    int lastrealindex = base.TabPages.Count - (needsdownarrow ? 2 : 1);

                    int firstindex = base.TabCount>firstrealindex ? TabList.IndexOf(base.TabPages[firstrealindex]) : -1;

                    if (firstindex >= 0)
                    {
                        while (firstindex < realpointer)                // if first index is less than real pointer, then we have excess 
                        {
                            if (debug)
                                System.Diagnostics.Debug.WriteLine($"{firstindex} {realpointer} remove entry at {firstrealindex} {TabList[firstindex].Name}");
                            base.TabPages.Remove(TabList[firstindex]);
                            if (debug)
                                Refresh();
                            firstindex++;
                            lastrealindex--;
                        }

                        int inserpos = 0;
                        while (firstindex > realpointer)                // if first index is greater than real pointer (so
                        {
                            if (debug)
                                System.Diagnostics.Debug.WriteLine($"{firstindex} {realpointer} add entry at {realpointer + inserpos}");
                            base.TabPages.Insert(firstrealindex + inserpos, TabList[realpointer + inserpos]);
                            if (debug)
                                Refresh();
                            firstindex--;
                            inserpos++;
                            lastrealindex++;
                        }
                    }

                    {
                        int numberpresent = lastrealindex - firstrealindex + 1;

                        int inserpos = realpointer + numberpresent;
                        while (numberpresent < totalrealslotsavailable && inserpos < TabList.Count)
                        {
                            if (debug)
                                System.Diagnostics.Debug.WriteLine($"add entry at end {lastrealindex + 1} {TabList[inserpos].Name}");
                            base.TabPages.Insert(lastrealindex + 1, TabList[inserpos]);
                            if (debug)
                                Refresh();
                            lastrealindex++;
                            inserpos++;
                            numberpresent++;
                        }

                        int removeindex = firstindex + totalrealslotsavailable;

                        while (numberpresent > totalrealslotsavailable)
                        {
                            var entry = base.TabPages[base.TabPages.Count - 2];         // we must have a down arrow, so it must be the last but 1 to remove...
                            if (debug)
                                System.Diagnostics.Debug.WriteLine($"{firstindex} {realpointer} remove entry at end {entry.Name}");
                            System.Diagnostics.Debug.Assert(base.TabPages.Contains(entry));
                            Controls.Remove(entry);
                            if (debug)
                                Refresh();
                            removeindex++;
                            numberpresent--;
                        }
                    }

                    //for (int i = 0; i < TabPages.Count; i++) System.Diagnostics.Debug.WriteLine($"SideTab Exit Control {i} : {Controls[i].Name} {TabPages[i].Name}");

                    if (realselected == null)
                    {
                        realselected = base.TabPages.Count >= 1 && base.TabPages[0] != uparrow ? base.TabPages[0] : base.TabPages.Count >= 2 && base.TabPages[1] != uparrow ? base.TabPages[1] : null;
                    }

                    if (realselected != null && SelectedTab != realselected)            // the one we want is not selected
                    {
                        int dir = SelectedTab == uparrow ? -1 : SelectedTab == downarrow ? 1 : 0;       // determine if we pressed an up/down

                        if (base.TabPages.Contains(realselected))    // if its still there, select it
                            SelectedTab = realselected;
                        else if (dir == 1)
                            SelectedTab = base.TabPages[1];      // if we pressed down, select the top one
                        else
                            SelectedTab = base.TabPages[base.TabPages.Count - 2];   // else select the bottom one
                    }
                }

                if (debug)
                {
                    for (int i = 0; i < Controls.Count; i++) System.Diagnostics.Debug.WriteLine($"   3Control {i} : {Controls[i].Name}");
                    for (int i = 0; i < base.TabPages.Count; i++) System.Diagnostics.Debug.WriteLine($"   3TabPage {i} : {base.TabPages[i].Name}");
                }
                ResumeLayout();
            }

            preventdoubleaddremove = false;
        }

        // Change flat style
        private void SetFlatStyle(FlatStyle fsstyle)
        {
            if (fsstyle != flatstyle)                   // if a change
            {
                SuspendLayout();
                flatstyle = fsstyle;

                if (flatstyle == FlatStyle.System)      
                {
                    // system forces tabs to top, in normal with an estimated height

                    SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, false);
                    base.Alignment = TabAlignment.Top;      // forced control to top alignment
                    base.SizeMode = TabSizeMode.Normal;     // and reset tab size mode and estimate
                    SetItemSizeForTopBottom();
                }
                else
                {
                    // others ask for us to draw, and we restate the alignment if the base alignment is not ordered alignment

                    SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
                    if (base.Alignment != intalignment)     // if not in our wanted alignement, change back
                        SetAlignment(intalignment);
                }

                ResumeLayout();
                Invalidate();
            }
        }

        // set alignment. We restate ever time even if alignment is base alignment
        private void SetAlignment(TabAlignment alignment)
        {
            intalignment = alignment;                   // we keep what we ordered, but we only obey it outside of system

            if (flatstyle != FlatStyle.System)          // if in system we are in top, forced above by SetFlatStyle, no change needed
            {
                SuspendLayout();
                base.Alignment = intalignment;             // otherwise set control alignment

                if (intalignment == TabAlignment.Left || intalignment == TabAlignment.Right)
                {
                    base.SizeMode = TabSizeMode.Fixed;
                    base.ItemSize = SideTabSize;
                    SideTabReorder();
                }
                else
                {
                    base.TabPages.Remove(uparrow);
                    base.TabPages.Remove(downarrow);
                    base.SizeMode = TabSizeMode.Normal;
                    SetItemSizeForTopBottom();
                }

                ResumeLayout();
                Invalidate();
            }
        }

        // if not fixed, recreate the handle with the font setting item size
        private void SetItemSizeForTopBottom()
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
        private int TabAt(Point position)
        {
            int count = base.TabCount;
            for (int i = 0; i < count; i++)
            {
                if (GetTabRect(i).Contains(position))
                    return i;
            }

            return -1;
        }

        private void SetSelectedTab(TabPage p)
        {
            if (base.TabPages.Contains(p))
                base.SelectedTab = p;
            else if ( TabList.Contains(p))
            {
                realpointer = TabList.IndexOf(p);       // TBD improve
                SideTabReorder();
            }
        }


        #endregion

        #region Themer
        public bool TranslateDoChildren => true;

        public bool Theme(Theme t, Font fnt)
        {
            if (t.IsButtonSystemStyle) // not system
            {
                SetFlatStyle(FlatStyle.System);
                base.Alignment = TabAlignment.Top;          // forced
                base.SizeMode = TabSizeMode.Normal;
                SetItemSizeForTopBottom();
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

                SetFlatStyle(t.ButtonFlatStyle);
            }

            if (tabstyle == null)
                tabstyle = new TabStyleAngled();

            Invalidate();
            return true;
        }

        public void ThemeAsMainTab(Theme t)
        {
            bool system = t.MainTabControlStyle.EqualsIIC("System");
            bool gradient = t.MainTabControlStyle.EqualsIIC("Gradient");
            FlatStyle = system ? FlatStyle.System : gradient ? FlatStyle.Popup : FlatStyle.Flat;
            Alignment = (TabAlignment)Enum.Parse(typeof(TabAlignment), t.MainTabControlPosition);
            TabStyle = TabStyleCustom.Create(t.MainTabControlTabShape);
            TabNotSelectedColor2 = gradient ? t.TabControlButtonBack2 : TabNotSelectedColor;        // this changes according to flat/gradient style
            Invalidate();
        }

        #endregion

        #region Members
        private TabAlignment intalignment = TabAlignment.Top;
        private FlatStyle flatstyle = FlatStyle.System;
        private TabStyleCustom tabstyle = new TabStyleSquare();     // change for the shape of tabs.
        private Color transparency = Color.Transparent;
        int sidetabs = 0;       // current side tabs as set up by SetupReorder
        public Size sideTabSize = new Size(20, 100);
        TabPage uparrow = new TabPage() { Text = "Up", Name = "Up" };
        TabPage downarrow = new TabPage() { Text = "Down", Name = "Down" };
        TabPage realselected = null;
        int realpointer = 0;


        bool preventdoubleaddremove = false;
        private int lastPhysicalTabClicked = -1;

        #endregion
    }
}

