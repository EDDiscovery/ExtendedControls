/*
 * Copyright © 2016-2025 EDDiscovery development team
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
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ExtendedControls
{
    // Standard themes

    public class ThemeList
    {
        private List<Theme> themelist;

        public ThemeList()
        {
            themelist = new List<Theme>();           // theme list in
        }

        public void LoadBaseThemes()                                    // base themes load
        {
            bool windows = Environment.OSVersion.Platform == PlatformID.Win32NT;

            themelist.Clear();

            string stdfont = windows ? "Microsoft Sans Serif" : "Ubuntu Sans";
            if (!FontHandler.IsFontAvailable(stdfont))
                stdfont = "DejaVu Sans";
            string Arial = windows ? "Arial" : "Liberation Sans";
            string Verdana = windows ? "Verdana" : "DejaVu Sans";
            string EuroCaps = "Euro Caps";
            string CalistoMT = windows ? "Calisto MT" : "FreeSerif";
            string ArialNarrow = windows ? "Arial Narrow" : "Liberation Sans Narrow";

            themelist.Add(new Theme("Windows Default", stdfont));         // windows default..

            var wd = new Theme("Windows Default Gradient Buttons", stdfont);
            wd.ButtonStyle = Theme.ButtonstyleGradient;
            themelist.Add(wd);

            wd = new Theme("Windows Default Flat Buttons", stdfont);
            wd.ButtonStyle = Theme.ButtonstyleFlat;
            themelist.Add(wd);

            Color hgb = Color.FromArgb(255, 10, 90, 10);
            Color c64 = Color.FromArgb(255, 64, 64, 64);
            Color c55 = Color.FromArgb(255, 55, 55, 55);
            Color c48 = Color.FromArgb(255, 48, 48, 48);
            Color c32 = Color.FromArgb(255, 32, 32, 32);

            var orangetheme = new Theme("Orange Delight", Color.Black,
                c48, Color.Orange, Color.DarkOrange, Theme.ButtonstyleGradient, // button
                Color.FromArgb(255, 176, 115, 0), Color.Black,  // grid border
                Color.Black, Color.Black, Color.Orange, Color.Orange, hgb,     // back/alt text/alt
                Color.DarkOrange, // borderlines
                Color.Black, Color.Orange, Color.DarkOrange, // grid slider, arrow, button
                Color.Black, Color.Orange, Color.Red, Color.Green, Color.DarkOrange, Theme.TextboxborderstyleColor, // text box
                Color.Black, Color.Orange, Color.DarkOrange, // text back, arrow, button
                Color.Orange, Color.FromArgb(255, 65, 33, 33), c64, // checkbox
                Color.Black, Color.Orange, Color.DarkOrange, Color.Yellow,  // menu
                Color.Orange,  // label
                Color.FromArgb(255, 32, 32, 32), Color.Orange, Color.FromArgb(255, 130, 71, 0), // group back, text, border
                Color.DarkOrange, // tab control
                Color.Black, Color.DarkOrange,
                Color.Orange, // spanel
                Color.Green, // overlay
                false, 95, stdfont, 8.25F, FontStyle.Regular);

            var elite = new Theme("Elite " + EuroCaps + " Less Border",
                // Form
                Color.Black,
                // ButtonBackColor (+2)/CheckBoxBorderColor, ButtonTextColor, ButtonBorderColor, ButtonStyle
                c64, Color.Orange, Color.FromArgb(255, 96, 96, 96), Theme.ButtonstyleGradient,
                // GridBorderBack, GridBorderText
                Color.FromArgb(255, 176, 115, 0), Color.Black,
                // GridCellBack, GridCellAltBack, GridCellText, GridCellAltText, GridHightLightBack
                c32, c32, Color.Orange, Color.Orange, hgb,
                // GridBorderLines
                Color.DarkOrange,
                // GridSliderBack (+2), GridScrollArrowBack and GridScrollButtonBack (2), GridArrow 
                c32, Color.Orange, Color.DarkOrange,
                // TextBlockBackColor, TextBoxForeColor, TextBlockHighLightColor, TextBoxSuccessColor
                c32, Color.Orange, Color.Red, Color.Green,
                // TextBoxBorderColor (+2), 
                c64, Theme.TextboxborderstyleColor,
                // TextBoxSliderBack (+2), TextBoxScrollArrow/ComboBoxScrollArrow, TextBoxScrollArrowBack (+2) and TextBoxScrollButtonBack (+2)
                c32, Color.Orange, Color.DarkOrange,
                // CheckBoxText/CheckBoxBack (+2), CheckBoxTick, CheckBoxButtonTickedBack (+2)
                Color.Orange, Color.FromArgb(255, 65, 33, 33), c64,
                // MenuBack, MenuFore, MenuSelectedBack, MenuSelectedText
                Color.Black, Color.Orange, Color.DarkOrange, Color.Yellow,
                // LabelColor
                Color.Orange,
                // GroupBack[], GroupFore, GroupBorder (+2)
                Color.Black, Color.Orange, Color.FromArgb(255, 130, 71, 0),
                // TabControlBorder (+2)
                Color.DarkOrange,
                // MenuDropDownBack, MenuBorder
                Color.Black, Color.DarkOrange,
                // SPanelColor, TransparentColorKey
                Color.Orange, Color.Green,
                // WindowsFrame, Opacity
                false, 100,
                // FontName, FontSize, FontStyle
                EuroCaps, 12F, FontStyle.Regular);


            var elitegradient = new Theme(elite, "Elite " + EuroCaps + " Gradient");
            elitegradient.Panel1[0] = elitegradient.TabControlBack[0] = elitegradient.TabStripBack[0] = c32;
            elitegradient.Panel1[1] = elitegradient.TabControlBack[1] = elitegradient.TabStripBack[1] = Color.Red.Multiply(0.4f);
            elitegradient.Panel1[2] = elitegradient.TabControlBack[2] = elitegradient.TabStripBack[2] = Color.Magenta.Multiply(0.4f);
            elitegradient.Panel1[3] = elitegradient.TabControlBack[3] = elitegradient.TabStripBack[3] = c32;
            elitegradient.GroupBack[0] = elitegradient.Panel1[0].Multiply(0.5f);
            elitegradient.GroupBack[1] = elitegradient.Panel1[1].Multiply(0.5f);
            elitegradient.GroupBack[2] = elitegradient.Panel1[2].Multiply(0.5f);
            elitegradient.GroupBack[3] = elitegradient.Panel1[3].Multiply(0.5f);
            elitegradient.ListBoxBackColor = elitegradient.GroupBack[1];
            elitegradient.ListBoxBackColor2 = elitegradient.GroupBack[2];
            elitegradient.ComboBoxBackColor = elitegradient.GroupBack[1];
            elitegradient.ComboBoxBackColor2 = elitegradient.GroupBack[2];
            elitegradient.ComboBoxBackAndDropDownGradientDirection = 0;

            var easydark = new Theme("Easy Dark", Color.FromArgb(255, 65, 65, 65), // form
                Color.FromArgb(255, 75, 75, 75), Color.FromArgb(255, 245, 120, 30), Color.FromArgb(255, 41, 46, 51), Theme.ButtonstyleFlat, // button back, text, border
                Color.FromArgb(255, 62, 68, 77), Color.FromArgb(255, 255, 120, 30), // grid borderback, bordertext
                Color.FromArgb(255, 79, 73, 68), Color.FromArgb(255, 79, 73, 68), Color.FromArgb(255, 223, 227, 238), Color.FromArgb(255, 223, 227, 238), hgb, //back/alt fore/alt
                Color.FromArgb(255, 50, 50, 50), // borderlines
                Color.FromArgb(255, 80, 75, 70), Color.FromArgb(255, 240, 240, 240), Color.FromArgb(255, 75, 75, 75), // grid sliderback, arrow, scrollbutton
                Color.FromArgb(255, 28, 30, 34), Color.FromArgb(255, 240, 240, 240), Color.FromArgb(255, 248, 148, 6), Color.FromArgb(255, 90, 196, 90), Color.FromArgb(255, 46, 51, 56), Theme.TextboxborderstyleColor, // textbox back, fore, highlight, success, border
                Color.FromArgb(255, 28, 30, 34), Color.FromArgb(255, 235, 110, 20), Color.FromArgb(255, 75, 75, 75), // text sliderback, scrollarrow, scrollbutton
                Color.FromArgb(255, 240, 240, 240), Color.FromArgb(255, 235, 116, 20), c64,// checkbox, checkboxtick
                Color.FromArgb(255, 60, 55, 50), Color.FromArgb(255, 233, 227, 238), Color.FromArgb(255, 60, 55, 50), Color.FromArgb(255, 245, 245, 245),  // menuback, fore, dropdownback, dropdownfore
                Color.FromArgb(255, 240, 240, 240),  // label
                Color.FromArgb(255, 45, 50, 55), Color.FromArgb(255, 235, 110, 20), Color.FromArgb(255, 60, 55, 50), // group back, text, border
                Color.FromArgb(255, 40, 45, 50), // tab control borderlines
                Color.FromArgb(255, 75, 75, 75), Color.FromArgb(255, 45, 50, 55),
                Color.FromArgb(255, 250, 150, 8), // spanel
                Color.Green, // overlay
                false, 100, Arial, 9.75F, FontStyle.Regular);

            var edsm = new Theme("EDSM", Color.FromArgb(255, 39, 43, 48), // form
                Color.FromArgb(255, 71, 77, 84), Color.FromArgb(255, 245, 245, 245), Color.FromArgb(255, 41, 46, 51), Theme.ButtonstyleFlat, // button back, text, border
                Color.FromArgb(255, 62, 68, 77), Color.FromArgb(255, 200, 200, 200), // grid borderback, bordertext
                Color.FromArgb(255, 28, 30, 34), Color.FromArgb(255, 28, 30, 34), Color.FromArgb(255, 200, 200, 200), Color.FromArgb(255, 200, 200, 200), hgb, // back/alt fore/alt
                Color.FromArgb(255, 62, 68, 77), // borderlines
                Color.FromArgb(255, 28, 30, 34), Color.FromArgb(255, 200, 200, 200), Color.FromArgb(255, 72, 78, 85), // grid sliderback, arrow, scrollbutton

                Color.FromArgb(255, 28, 30, 34), Color.FromArgb(255, 200, 200, 200), Color.FromArgb(255, 248, 148, 6), Color.FromArgb(255, 90, 196, 90), Color.FromArgb(255, 46, 51, 56), Theme.TextboxborderstyleColor, // textbox back, fore, highlight, success, border
                Color.FromArgb(255, 28, 30, 34), Color.FromArgb(255, 200, 200, 200), Color.FromArgb(255, 72, 78, 85), // text sliderback, scrollarrow, scrollbutton
                Color.FromArgb(255, 200, 200, 200), Color.FromArgb(255, 0, 129, 0), c64, // checkbox, checkboxtick
                Color.FromArgb(255, 58, 63, 68), Color.FromArgb(255, 245, 245, 245), Color.FromArgb(255, 58, 63, 68), Color.FromArgb(255, 200, 200, 200),  // menuback, fore, dropdownback, dropdownfore
                Color.FromArgb(255, 200, 200, 200),  // label
                Color.FromArgb(255, 46, 51, 56), Color.FromArgb(255, 200, 200, 200), Color.FromArgb(255, 41, 46, 51), // group back, text, border
                Color.FromArgb(255, 41, 46, 51), // tab control borderlines
                Color.FromArgb(255, 71, 77, 84), Color.FromArgb(255, 46, 51, 56),
                Color.FromArgb(255, 255, 0, 0), // spanel
                Color.Green, // overlay
                false, 100, Arial, 10.25F, FontStyle.Regular);

            var materialdark = new Theme("Material Dark", Color.FromArgb(255, 54, 57, 63), // form
                Color.FromArgb(255, 75, 75, 75), Color.FromArgb(255, 255, 160, 0), Color.FromArgb(255, 41, 46, 51), Theme.ButtonstyleFlat, // button back, text, border
                Color.FromArgb(255, 47, 49, 54), Color.FromArgb(255, 255, 160, 0), // grid borderback, bordertext
                Color.FromArgb(255, 37, 37, 38), Color.FromArgb(255, 37, 37, 38), Color.FromArgb(255, 223, 227, 238), Color.FromArgb(255, 223, 227, 238), hgb,//back/alt fore/alt
                Color.FromArgb(255, 82, 94, 164), // borderlines
                Color.FromArgb(255, 37, 37, 38), Color.FromArgb(255, 82, 94, 164), Color.FromArgb(255, 82, 94, 164), // grid sliderback, arrow, scrollbutton
                Color.FromArgb(255, 47, 49, 54), Color.FromArgb(255, 240, 240, 240), Color.FromArgb(255, 255, 160, 0), Color.FromArgb(255, 90, 196, 90), Color.FromArgb(255, 82, 94, 164), Theme.TextboxborderstyleColor, // textbox back, fore, highlight, success, border
                Color.FromArgb(255, 47, 49, 54), Color.FromArgb(255, 255, 160, 0), Color.FromArgb(255, 75, 75, 75), // text sliderback, scrollarrow, scrollbutton
                Color.FromArgb(255, 240, 240, 240), Color.FromArgb(255, 255, 160, 0), c64, // checkbox, checkboxtick
                Color.FromArgb(255, 60, 55, 50), Color.FromArgb(255, 196, 196, 196), Color.FromArgb(255, 60, 55, 50), Color.FromArgb(255, 245, 245, 245),  // menuback, fore, dropdownback, dropdownfore
                Color.FromArgb(255, 240, 240, 240),  // label
                Color.FromArgb(255, 45, 50, 55), Color.FromArgb(255, 255, 160, 0), Color.FromArgb(255, 129, 138, 192), // group back, text, border
                Color.FromArgb(255, 40, 45, 50), // tab control borderlines
                Color.FromArgb(255, 75, 75, 75), Color.FromArgb(255, 45, 50, 55),
                Color.FromArgb(255, 250, 150, 8), // spanel
                Color.Green, // overlay
                false, 100, stdfont, 9.75F, FontStyle.Regular);

            Color r1 = Color.FromArgb(255, 160, 0, 0);
            Color r2 = Color.FromArgb(255, 64, 0, 0);

            var nightvision = new Theme("Night Vision", Color.Black,
                Color.FromArgb(255, 48, 48, 48), r1, r2, Theme.ButtonstyleGradient, // button
                r2, Color.Black,  // grid border/text
                Color.Black, Color.Black, r1, r1, hgb, // back/alt fore/alt
                r2, // borderlines
                Color.Black, r1, r2, // grid slider, arrow, button
                Color.Black, r1, Color.Orange, Color.Green, r2, Theme.TextboxborderstyleColor, // text box
                Color.Black, r1, r2, // text back, arrow, button
                r1, Color.FromArgb(255, 65, 33, 33), c64, // checkbox
                Color.Black, r1, r2, Color.Yellow,  // menu
                r1,  // label
                Color.FromArgb(255, 8, 8, 8), r1, Color.FromArgb(255, 130, 71, 0), // group
                r2, // tab control
                Color.Black, r2,
                r1, // spanel
                Color.Green, // overlay
                false, 95, stdfont, 10F, FontStyle.Regular);

            var eurocapsgrey = new Theme(EuroCaps + " Grey",
                                        SystemColors.Menu,
                                        SystemColors.Control, SystemColors.ControlText, Color.DarkGray, Theme.ButtonstyleGradient,// button
                                        SystemColors.Menu, SystemColors.MenuText,  // grid border
                                        SystemColors.ControlLightLight, SystemColors.ControlLightLight, SystemColors.MenuText, SystemColors.MenuText, Color.FromArgb(255, 30, 192, 30), //back/alt fore/alt
                                        SystemColors.ControlDark, // borderlines
                                        SystemColors.ControlLightLight, SystemColors.MenuText, SystemColors.ControlDark, // grid scroll
                                        SystemColors.Window, SystemColors.WindowText, Color.Red, Color.Green, Color.DarkGray, Theme.TextboxborderstyleColor,// text
                                        SystemColors.ControlLightLight, SystemColors.MenuText, SystemColors.ControlDark, // text box
                                        SystemColors.MenuText, SystemColors.MenuHighlight, c64, // checkbox
                                        SystemColors.Menu, SystemColors.MenuText, SystemColors.ControlLightLight, SystemColors.MenuText,  // menu
                                        SystemColors.MenuText,  // label
                                        SystemColors.Menu, SystemColors.MenuText, SystemColors.ControlDark, // group
                                        SystemColors.ControlDark, // tab control
                                        SystemColors.Menu, SystemColors.Menu,
                                        SystemColors.ControlLightLight, // spanel
                                        Color.Green, // overlay
                                        false, 95, EuroCaps, 12F, FontStyle.Regular);

            var verdanagrey = new Theme(Verdana + " Grey",
                                        SystemColors.Menu,
                                        SystemColors.Control, SystemColors.ControlText, Color.DarkGray, Theme.ButtonstyleGradient,// button
                                        SystemColors.Menu, SystemColors.MenuText,  // grid border
                                        SystemColors.ControlLightLight, SystemColors.ControlLightLight, SystemColors.MenuText, SystemColors.MenuText, Color.FromArgb(255, 30, 192, 30), //back/alt fore/alt
                                        SystemColors.ControlDark, // borderlines
                                        SystemColors.ControlLightLight, SystemColors.MenuText, SystemColors.ControlDark, // grid scroll
                                        SystemColors.Window, SystemColors.WindowText, Color.Red, Color.Green, Color.DarkGray, Theme.TextboxborderstyleColor,// text
                                        SystemColors.ControlLightLight, SystemColors.MenuText, SystemColors.ControlDark, // text box
                                        SystemColors.MenuText, SystemColors.MenuHighlight, c64, // checkbox
                                        SystemColors.Menu, SystemColors.MenuText, SystemColors.ControlLightLight, SystemColors.MenuText,  // menu
                                        SystemColors.MenuText,  // label
                                        SystemColors.Menu, SystemColors.MenuText, SystemColors.ControlDark, // group
                                        SystemColors.ControlDark, // tab control
                                        SystemColors.Menu, SystemColors.Menu,
                                        SystemColors.ControlLightLight, // spanel
                                        Color.Green, // overlay
                                        false, 95, Verdana, 8F, FontStyle.Regular);

            var bluewonder = new Theme("Blue Wonder", Color.DarkBlue,
                                               Color.Blue, Color.White, Color.White, Theme.ButtonstyleGradient,// button
                                               Color.DarkBlue, Color.White,  // grid border
                                               Color.DarkBlue, Color.DarkBlue, Color.White, Color.White, hgb, // back/alt fore/alt
                                               Color.Blue, // borderlines
                                               Color.DarkBlue, Color.White, Color.Blue, // grid scroll
                                               Color.DarkBlue, Color.White, Color.Red, Color.Green, Color.White, Theme.TextboxborderstyleColor,// text box
                                               Color.DarkBlue, Color.White, Color.Blue, // text scroll
                                               Color.White, Color.Black, c64, // checkbox
                                               Color.DarkBlue, Color.White, Color.DarkBlue, Color.White,  // menu
                                               Color.White,  // label
                                               Color.DarkBlue, Color.White, Color.Blue, // group
                                               Color.Blue,
                                               Color.DarkBlue, Color.White,
                                               Color.LightBlue, // spanel
                                               Color.Green, // overlay
                                               false, 95, stdfont, 8.25F, FontStyle.Regular);

            Color baizegreen = Color.FromArgb(255, 13, 68, 13);
            var green = new Theme("Green Baize", baizegreen,
                                               baizegreen, Color.White, Color.White, Theme.ButtonstyleGradient,// button
                                               baizegreen, Color.White,  // grid border
                                               baizegreen, baizegreen, Color.White, Color.White, Color.FromArgb(255, 30, 192, 30),//back/alt fore/alt
                                               Color.LightGreen, // borderlines
                                               baizegreen, Color.White, Color.LightGreen, // grid scroll
                                               baizegreen, Color.White, Color.Red, Color.Green, Color.White, Theme.TextboxborderstyleColor,// text box
                                               baizegreen, Color.White, Color.LightGreen, // text scroll
                                               Color.White, Color.Black, c64,// checkbox
                                               baizegreen, Color.White, baizegreen, Color.White,  // menu
                                               Color.White,  // label
                                               baizegreen, Color.White, Color.LightGreen, // group
                                               Color.LightGreen,    // tabcontrol
                                               baizegreen, Color.White,
                                               baizegreen,  // spanel
                                               Color.Green, // overlay
                                               false, 95, stdfont, 8.25F, FontStyle.Regular);

            var deepbluesky = new Theme("Deep Blue Sky",
                            Color.FromArgb(255, 0, 0, 0), // form
                            c64, // button_back
                            Color.FromArgb(255, 100, 177, 255), // button_text
                            Color.FromArgb(255, 96, 96, 96), // button_border
                            Theme.ButtonstyleGradient,
                            Color.FromArgb(255, 0, 84, 168), // grid_borderback
                            Color.FromArgb(255, 202, 228, 255), // grid_bordertext
                            Color.FromArgb(255, 32, 32, 32), // grid_cellbackground
                            Color.FromArgb(255, 32, 32, 32), // grid_altcellbackground
                            Color.FromArgb(255, 130, 192, 255), // grid_celltext
                            Color.FromArgb(255, 130, 192, 255), // grid_altcelltext
                            hgb,
                            Color.FromArgb(255, 0, 50, 100), // grid_borderlines
                            Color.FromArgb(255, 32, 32, 32), // grid_sliderback
                            Color.FromArgb(255, 98, 176, 255), // grid_scrollarrow
                            Color.FromArgb(255, 55, 155, 255), // grid_scrollbutton
                            Color.FromArgb(255, 32, 32, 32), // textbox_back
                            Color.FromArgb(255, 91, 173, 255), // textbox_fore
                            Color.FromArgb(255, 255, 0, 0), // textbox_highlight
                            Color.FromArgb(255, 0, 128, 0), // textbox_success
                            c64, // textbox_border
                            Theme.TextboxborderstyleColor,
                            Color.FromArgb(255, 32, 32, 32), // textbox_sliderback
                            Color.FromArgb(255, 85, 170, 255), // textbox_scrollarrow
                            Color.FromArgb(255, 0, 128, 255), // textbox_scrollbutton
                            Color.FromArgb(255, 0, 128, 255), // checkbox
                            Color.FromArgb(255, 65, 33, 33), // checkbox_tick
                            c64,
                            Color.FromArgb(255, 0, 0, 0), // menu_back
                            Color.FromArgb(255, 113, 184, 255), // menu_fore
                            Color.FromArgb(255, 0, 98, 196), // menu_dropdownback
                            Color.FromArgb(255, 193, 224, 255), // menu_dropdownfore
                            Color.FromArgb(255, 0, 128, 255), // label
                            Color.FromArgb(255, 0, 0, 0), // group_back
                            Color.FromArgb(255, 117, 186, 255), // group_text
                            Color.FromArgb(255, 130, 71, 0), // group_borderlines
                            Color.FromArgb(255, 0, 50, 100), // tabcontrol_borderlines
                            Color.FromArgb(255, 0, 0, 0), // toolstrip_back
                            Color.FromArgb(255, 0, 50, 100), // toolstrip_border
                            Color.FromArgb(255, 0, 128, 255), // s_panel
                            Color.FromArgb(255, 0, 128, 0), // transparentcolorkey
                            false, 100, Verdana, 8, FontStyle.Regular);

            // Now form the theme list up from the above basic sets

            themelist.Add(orangetheme);

            // ON purpose, always show them the euro caps one to give a hint!
            themelist.Add(new Theme(orangetheme, "Elite " + EuroCaps, EuroCaps, 12F, 95));

            if (FontHandler.IsFontAvailable(EuroCaps))
            {
                themelist.Add(new Theme(orangetheme, "Elite " + EuroCaps + " High DPI", EuroCaps, 20F, 95));
                themelist.Add(elite);
                themelist.Add(elitegradient);
            }

            if (FontHandler.IsFontAvailable(Verdana))
            {
                themelist.Add(new Theme(elite, "Elite " + Verdana + "", Verdana, 10F));
                themelist.Add(new Theme(elite, "Elite " + Verdana + " Skinny Scroll", Verdana, 10F) { SkinnyScrollBars = true, SkinnyScrollBarsHaveButtons = false});
                themelist.Add(new Theme(elite, "Elite " + Verdana + " Left Tabs Skinny Scroll", Verdana, 10F) { SkinnyScrollBars = true, SkinnyScrollBarsHaveButtons = false, MainTabControlPosition = TabAlignment.Left.ToString(), MainTabControlTabShape = new TabStyleRoundedButtons().Name, MainTabControlStyle = Theme.ButtonstyleGradient });
                themelist.Add(new Theme(elitegradient, "Elite " + Verdana + " Gradiant", Verdana, 10F));
                themelist.Add(new Theme(elitegradient, "Elite " + Verdana + " Gradiant Skinny Scroll Buttons", Verdana, 10F) { SkinnyScrollBars = true, SkinnyScrollBarsHaveButtons = true });
                themelist.Add(new Theme(elitegradient, "Elite " + Verdana + " Left Tabs Gradiant Skinny Scroll Buttons", Verdana, 10F) { SkinnyScrollBars = true, SkinnyScrollBarsHaveButtons = true, MainTabControlPosition = TabAlignment.Left.ToString(), MainTabControlTabShape = new TabStyleRoundedButtons().Name, MainTabControlStyle = Theme.ButtonstyleGradient });
                themelist.Add(new Theme(elite, "Elite " + Verdana + " Small", Verdana, 8F));        // NOTE USED BY EDD AS THE DEFAULT
                themelist.Add(new Theme(elite, "Elite " + Verdana + " Small Skinny Scroll Buttons", Verdana, 8F) { SkinnyScrollBars = true, SkinnyScrollBarsHaveButtons = true });
                themelist.Add(new Theme(elitegradient, "Elite " + Verdana + " Small Gradiant Skinny Scroll Buttons", Verdana, 8F) { SkinnyScrollBars = true, SkinnyScrollBarsHaveButtons = true });
                themelist.Add(new Theme(elite, "Elite " + Verdana + " High DPI", Verdana, 20F));
                themelist.Add(new Theme(elite, "Elite " + Verdana + " Alt Grid", Verdana, 10F) { GridCellAltBack = c55 });
                themelist.Add(new Theme(elitegradient, "Elite " + Verdana + " Gradiant Alt Grid", Verdana, 10F) { GridCellAltBack = c55 });
                themelist.Add(new Theme(elite, "Elite " + Verdana + " Alt Grid High DPI", Verdana, 20F) { GridCellAltBack = c55 });
                themelist.Add(new Theme(elitegradient, "Elite " + Verdana + " Gradiant Alt Grid High DPI", Verdana, 20F) { GridCellAltBack = c55 });
            }

            if (FontHandler.IsFontAvailable(CalistoMT))
            {
                themelist.Add(new Theme(elite, "Elite " + CalistoMT + "", CalistoMT, 12F));
                themelist.Add(new Theme(elite, "Elite " + CalistoMT + " Small", CalistoMT, 8F));
                themelist.Add(new Theme(elite, "Elite " + CalistoMT + " High DPI", CalistoMT, 20F));
            }

            themelist.Add(easydark);
            themelist.Add(new Theme(easydark, "Easy Dark High DPI", Arial, 20F));

            themelist.Add(edsm);
            themelist.Add(new Theme(edsm, "EDSM Left Tabs Skinny Scroll") { SkinnyScrollBars = true, MainTabControlPosition = TabAlignment.Left.ToString(), MainTabControlTabShape = new TabStyleRoundedButtons().Name, MainTabControlStyle = Theme.ButtonstyleGradient });
            themelist.Add(new Theme(edsm, "EDSM Skinny Scroll", Arial) { SkinnyScrollBars = true });
            themelist.Add(new Theme(edsm, "EDSM High DPI", Arial, 20F));

            if (FontHandler.IsFontAvailable(ArialNarrow))
            {
                themelist.Add(new Theme(edsm, "EDSM " + ArialNarrow, ArialNarrow, 10.25F, 95));
                themelist.Add(new Theme(edsm, "EDSM " + ArialNarrow + " High DPI", ArialNarrow, 20F, 95));
            }
            if (FontHandler.IsFontAvailable(EuroCaps))
            {
                themelist.Add(new Theme(edsm, "EDSM " + EuroCaps, EuroCaps, 10.25F, 95));
                themelist.Add(new Theme(edsm, "EDSM " + EuroCaps + " High DPI", EuroCaps, 20F, 95));
            }

            themelist.Add(materialdark);
            themelist.Add(new Theme(materialdark, "Material Dark High DPI", stdfont, 20F));

            themelist.Add(nightvision);

            if (FontHandler.IsFontAvailable(EuroCaps))
                themelist.Add(new Theme(themelist[themelist.Count - 1], "Night Vision " + EuroCaps, EuroCaps, 12F, 95));

            if (FontHandler.IsFontAvailable(EuroCaps))
                themelist.Add(eurocapsgrey);

            if (FontHandler.IsFontAvailable(Verdana))
                themelist.Add(verdanagrey);

            themelist.Add(bluewonder);

            themelist.Add(green);

            if (FontHandler.IsFontAvailable(Verdana))
            {                                                                               // exported via theme load in EDDiscovery
                themelist.Add(deepbluesky);
                themelist.Add(new Theme(deepbluesky, "Deep Blue Sky High DPI", Verdana, 20));
            }
        }

        // load from a path all themes, using their file names as the theme names
        public bool Load(string path, string filewildcard)
        {
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(path);
                FileInfo[] allFiles = dirInfo.GetFiles(filewildcard);

                foreach (FileInfo fi in allFiles)
                {
                    string name = Path.GetFileNameWithoutExtension(fi.Name);

                    Theme set = Theme.LoadFile(fi.FullName, name);

                    if (set != null)
                    {
                        int cur = FindThemeIndex(name);
                        if (cur >= 0)
                            themelist.RemoveAt(cur);        // don't duplicate names in list
                        themelist.Add(set);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Theme load file error {ex}");
                return false;
            }
        }


        public List<string> GetThemeNames()
        {
            return themelist.Select(x => x.Name).ToList();
        }

        public int FindThemeIndex(string themename)     // -1 not
        {
            return themelist.FindIndex(x => x.Name.Equals(themename));
        }

        public Theme FindTheme(string themename)
        {
            return themelist.Find(x => x.Name.Equals(themename));
        }

        public bool IsFontAvailable(string themename, out string fontwanted)
        {
            int i = FindThemeIndex(themename);
            fontwanted = null;

            if (i != -1)
            {
                int size = (int)themelist[i].FontSize;
                fontwanted = themelist[i].FontName;
                if (size < 1)
                    size = 9;

                return FontHandler.IsFontAvailable(fontwanted, FontStyle.Regular);
            }

            return false;
        }

        public bool SetThemeByName(string themename)               // given a theme name, select it if possible
        {
            int i = FindThemeIndex(themename);
            if (i != -1)
            {
                Theme.Current = new Theme(themelist[i]);           // do a copy, not a reference assign..
                return true;
            }
            return false;
        }
    }
}
