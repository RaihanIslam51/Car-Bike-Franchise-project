using System.Windows.Forms.DataVisualization.Charting;

namespace Car___Bike_Reselling.Helpers
{
    /// <summary>
    /// Centralized flat UI theme enforcing the brand palette:
    /// Primary (Navy #1E3A5F), Accent (Orange #F28C28), Background (Light Gray #F4F6F8),
    /// and White (#FFFFFF), with dark red reserved exclusively for error messages.
    /// </summary>
    public static class Theme
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#1E3A5F");
        public static readonly Color Accent = ColorTranslator.FromHtml("#F28C28");
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F6F8");
        public static readonly Color White = Color.White;
        public static readonly Color TextLight = Color.White;
        public static readonly Color TextDark = ColorTranslator.FromHtml("#1E3A5F");
        public static readonly Color Error = Color.FromArgb(180, 35, 24);

        // Chart-only derived shades of Primary, Accent, and neutral Gray
        private static readonly Color PrimaryShade = Color.FromArgb(58, 92, 134);
        private static readonly Color AccentShade = Color.FromArgb(247, 174, 102);
        private static readonly Color GrayShade = Color.FromArgb(165, 174, 184);
        private static readonly Color GrayLight = Color.FromArgb(218, 223, 229);

        public static readonly Font DefaultFont = new("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font BoldFont = new("Segoe UI", 10F, FontStyle.Bold);

        private static readonly HashSet<string> PrimaryActionNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "btnLogin", "btnRegister", "btnSave", "btnCreate", "btnCheckout", "btnPlace",
            "btnTestConnection", "btnSubmit", "btnAddCart", "btnUpdateStatus", "btnSearch",
            "btnGenerate", "btnReply", "btnSaveProfile"
        };

        /// <summary>
        /// Creates a neat vertically stacked Label + Input container for responsive FlowLayoutPanels.
        /// </summary>
        public static Panel CreateFieldBlock(string labelText, Control input, int width, string panelTag = "white")
        {
            var container = new Panel
            {
                Size = new Size(width, 64),
                Margin = new Padding(0, 0, 12, 10),
                Tag = panelTag
            };

            var lbl = new Label
            {
                Text = labelText,
                AutoSize = false,
                Size = new Size(width, 24),
                Location = new Point(0, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseMnemonic = false
            };

            input.Location = new Point(0, 26);
            input.Width = width;
            if (input is TextBox || input is ComboBox || input is NumericUpDown || input is DateTimePicker)
                input.Height = 32;

            container.Controls.Add(lbl);
            container.Controls.Add(input);
            return container;
        }

        /// <summary>
        /// Sets the form background, typography, and recursively styles all child controls.
        /// </summary>
        public static void ApplyTheme(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = TextDark;
            form.Font = DefaultFont;
            ApplyToControls(form.Controls);
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                switch (ctrl)
                {
                    case Button b:
                        bool isPrimary = b.Tag?.ToString() == "primary" || PrimaryActionNames.Contains(b.Name);
                        StyleButton(b, isPrimary);
                        break;
                    case DataGridView g:
                        StyleGrid(g);
                        break;
                    case TextBox t:
                        StyleTextBox(t);
                        break;
                    case ComboBox c:
                        StyleComboBox(c);
                        break;
                    case Panel p:
                        StylePanel(p);
                        break;
                    case Label l when l is not LinkLabel:
                        StyleLabel(l);
                        break;
                    case LinkLabel lnk:
                        StyleLinkLabel(lnk);
                        break;
                    case MenuStrip m:
                        StyleMenuStrip(m);
                        break;
                    case TabControl tc:
                        StyleTabControl(tc);
                        break;
                    case Chart ch:
                        StyleChart(ch);
                        break;
                    case NumericUpDown nud:
                        nud.BackColor = White;
                        nud.ForeColor = TextDark;
                        nud.BorderStyle = BorderStyle.FixedSingle;
                        nud.Font = DefaultFont;
                        break;
                    case DateTimePicker dtp:
                        dtp.CalendarForeColor = TextDark;
                        dtp.CalendarMonthBackground = White;
                        dtp.CalendarTitleBackColor = Primary;
                        dtp.CalendarTitleForeColor = TextLight;
                        dtp.Font = DefaultFont;
                        break;
                    case RadioButton rb:
                        rb.BackColor = GetContainerSurfaceColor(rb.Parent);
                        rb.ForeColor = TextDark;
                        rb.Font = DefaultFont;
                        rb.UseMnemonic = false;
                        break;
                    case CheckBox cb:
                        cb.BackColor = GetContainerSurfaceColor(cb.Parent);
                        cb.ForeColor = TextDark;
                        cb.Font = DefaultFont;
                        cb.UseMnemonic = false;
                        break;
                    case PictureBox pb:
                        pb.BackColor = White;
                        pb.BorderStyle = BorderStyle.FixedSingle;
                        break;
                    default:
                        ctrl.ForeColor = IsDarkSurface(ctrl.Parent) ? TextLight : TextDark;
                        break;
                }

                if (ctrl.HasChildren && ctrl is not DataGridView && ctrl is not NumericUpDown && ctrl is not MenuStrip)
                {
                    ApplyToControls(ctrl.Controls);
                }
            }
        }

        public static void StyleButton(Button b, bool isPrimaryAction)
        {
            b.BackColor = isPrimaryAction ? Accent : Primary;
            b.ForeColor = TextLight;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = isPrimaryAction ? Primary : Accent;
            b.FlatAppearance.MouseDownBackColor = isPrimaryAction ? Primary : Accent;
            b.UseVisualStyleBackColor = false;
            b.UseCompatibleTextRendering = false;
            b.UseMnemonic = false;
            b.AutoEllipsis = false;
            b.Cursor = Cursors.Hand;
            b.Font = BoldFont;

            if (b.Tag?.ToString() == "sidebar")
            {
                b.Padding = new Padding(14, 0, 8, 0);
                b.TextAlign = ContentAlignment.MiddleLeft;
                if (b.Height < 40) b.Height = 40;
                return;
            }

            b.Padding = b.TextAlign == ContentAlignment.MiddleLeft
                ? new Padding(12, 0, 10, 0)
                : new Padding(10, 0, 10, 0);

            Size textSize = TextRenderer.MeasureText(b.Text, b.Font);
            int minWidth = textSize.Width + b.Padding.Horizontal + 18;
            int minHeight = Math.Max(38, textSize.Height + 14);
            if (b.Height < minHeight) b.Height = minHeight;
            if (b.Width < minWidth) b.Width = minWidth;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = White;
            g.GridColor = Background;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.None;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextLight;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextLight;
            g.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            g.ColumnHeadersHeight = 40;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            g.DefaultCellStyle.BackColor = White;
            g.DefaultCellStyle.ForeColor = TextDark;
            g.DefaultCellStyle.SelectionBackColor = Accent;
            g.DefaultCellStyle.SelectionForeColor = TextLight;
            g.DefaultCellStyle.Font = DefaultFont;
            g.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);

            g.AlternatingRowsDefaultCellStyle.BackColor = Background;
            g.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Accent;
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextLight;

            g.RowTemplate.Height = 34;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.ScrollBars = ScrollBars.Both;

            g.DataBindingComplete -= OnGridDataBindingComplete;
            g.DataBindingComplete += OnGridDataBindingComplete;
        }

        private static void OnGridDataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is not DataGridView g || g.Columns.Count == 0)
                return;

            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            int totalWidth = 0;
            foreach (DataGridViewColumn col in g.Columns)
            {
                if (col.Visible)
                {
                    col.MinimumWidth = 75;
                    totalWidth += col.Width;
                }
            }

            if (totalWidth > 0 && totalWidth < g.ClientSize.Width - 24)
            {
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        public static void StyleTextBox(TextBox t)
        {
            t.BackColor = White;
            t.ForeColor = TextDark;
            t.Font = t.Font.Size > 10.5F ? new Font("Segoe UI", t.Font.Size, t.Font.Style) : DefaultFont;
            t.BorderStyle = t.Tag?.ToString() == "underline" ? BorderStyle.None : BorderStyle.FixedSingle;
        }

        public static void StyleComboBox(ComboBox c)
        {
            c.BackColor = White;
            c.ForeColor = TextDark;
            c.FlatStyle = FlatStyle.Flat;
            c.Font = DefaultFont;
        }

        public static void StylePanel(Panel p)
        {
            string tag = p.Tag?.ToString() ?? string.Empty;
            if (p is not TableLayoutPanel && p is not FlowLayoutPanel)
                p.BorderStyle = BorderStyle.None;

            if (tag == "header" || tag == "primary")
            {
                p.BackColor = Primary;
                p.ForeColor = TextLight;
            }
            else if (tag == "accent")
            {
                p.BackColor = Accent;
                p.ForeColor = TextLight;
            }
            else if (tag == "card" || tag == "white")
            {
                p.BackColor = White;
                p.ForeColor = TextDark;
            }
            else if (tag == "divider-light")
            {
                p.BackColor = White;
            }
            else if (tag == "divider-accent")
            {
                p.BackColor = Accent;
            }
            else if (p.Parent != null && (p.Parent.Tag?.ToString() == "white" || p.Parent.Tag?.ToString() == "card"))
            {
                p.BackColor = White;
                p.ForeColor = TextDark;
            }
            else
            {
                p.BackColor = GetContainerSurfaceColor(p.Parent);
                p.ForeColor = IsDarkSurface(p.Parent) ? TextLight : TextDark;
            }
        }

        public static void StyleLabel(Label l)
        {
            string tag = l.Tag?.ToString() ?? string.Empty;
            bool onDark = IsDarkSurface(l.Parent);

            l.UseMnemonic = false;

            if (tag == "error")
                l.ForeColor = Error;
            else if (tag == "success")
                l.ForeColor = Primary;
            else if (tag == "accent")
                l.ForeColor = Accent;
            else
                l.ForeColor = onDark ? TextLight : TextDark;

            if (tag == "kpi")
            {
                l.BackColor = White;
                l.ForeColor = TextDark;
                l.BorderStyle = BorderStyle.FixedSingle;
                l.Padding = new Padding(8);
            }
            else
            {
                l.BackColor = GetContainerSurfaceColor(l.Parent);
            }

            float size = l.Font.Size > 10.5F ? l.Font.Size : (l.Font.Size < 9.5F ? 9.5F : 10F);
            l.Font = new Font("Segoe UI", size, l.Font.Style);
        }

        public static void StyleLinkLabel(LinkLabel lnk)
        {
            bool onDark = IsDarkSurface(lnk.Parent);
            lnk.UseMnemonic = false;
            lnk.BackColor = GetContainerSurfaceColor(lnk.Parent);
            lnk.LinkColor = onDark ? TextLight : Accent;
            lnk.ActiveLinkColor = onDark ? Accent : Primary;
            lnk.VisitedLinkColor = onDark ? TextLight : Primary;
            lnk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        public static void StyleMenuStrip(MenuStrip m)
        {
            m.BackColor = Primary;
            m.ForeColor = TextLight;
            m.Font = DefaultFont;
            m.Padding = new Padding(8, 4, 8, 4);
            m.Renderer = new ToolStripProfessionalRenderer(new BrandColorTable());

            foreach (ToolStripItem item in m.Items)
            {
                item.ForeColor = TextLight;
                if (item is ToolStripMenuItem menuItem)
                {
                    StyleDropDownItems(menuItem);
                }
            }
        }

        private static void StyleDropDownItems(ToolStripMenuItem parent)
        {
            foreach (ToolStripItem child in parent.DropDownItems)
            {
                child.BackColor = White;
                child.ForeColor = TextDark;
                child.Font = DefaultFont;
                if (child is ToolStripMenuItem nested)
                    StyleDropDownItems(nested);
            }
        }

        public static void StyleTabControl(TabControl tc)
        {
            tc.BackColor = Background;
            tc.ForeColor = TextDark;
            tc.Font = DefaultFont;
            foreach (TabPage page in tc.TabPages)
            {
                page.BackColor = Background;
                page.ForeColor = TextDark;
                page.Padding = new Padding(8);
                ApplyToControls(page.Controls);
            }
        }

        /// <summary>
        /// Styles a WinForms Chart using only Primary, Accent, and neutral Gray shades.
        /// </summary>
        public static void StyleChart(Chart c)
        {
            c.BackColor = White;
            c.BorderlineColor = GrayLight;
            c.BorderlineDashStyle = ChartDashStyle.Solid;
            c.BorderlineWidth = 1;
            c.Palette = ChartColorPalette.None;
            c.PaletteCustomColors = new[] { Primary, Accent, PrimaryShade, AccentShade, GrayShade };

            foreach (Title title in c.Titles)
            {
                title.ForeColor = TextDark;
                title.Font = BoldFont;
            }

            foreach (Legend legend in c.Legends)
            {
                legend.BackColor = White;
                legend.ForeColor = TextDark;
                legend.Font = DefaultFont;
            }

            foreach (ChartArea area in c.ChartAreas)
            {
                area.BackColor = White;
                area.BorderColor = GrayLight;

                area.AxisX.LabelStyle.ForeColor = TextDark;
                area.AxisX.LabelStyle.Font = DefaultFont;
                area.AxisX.LineColor = GrayShade;
                area.AxisX.MajorGrid.LineColor = GrayLight;
                area.AxisX.TitleForeColor = TextDark;

                area.AxisY.LabelStyle.ForeColor = TextDark;
                area.AxisY.LabelStyle.Font = DefaultFont;
                area.AxisY.LineColor = GrayShade;
                area.AxisY.MajorGrid.LineColor = GrayLight;
                area.AxisY.TitleForeColor = TextDark;
            }

            Color[] seriesColors = { Primary, Accent, PrimaryShade, AccentShade, GrayShade };
            for (int i = 0; i < c.Series.Count; i++)
            {
                Series s = c.Series[i];
                s.Color = seriesColors[i % seriesColors.Length];
                s.LabelForeColor = TextDark;
                s.Font = DefaultFont;
            }
        }

        private static bool IsDarkSurface(Control? parent)
        {
            if (parent == null) return false;
            string tag = parent.Tag?.ToString() ?? string.Empty;
            return tag == "header" || tag == "primary" || tag == "accent"
                   || parent.BackColor == Primary || parent.BackColor == Accent;
        }

        private static Color GetContainerSurfaceColor(Control? parent)
        {
            if (parent == null) return Background;
            string tag = parent.Tag?.ToString() ?? string.Empty;
            if (tag == "header" || tag == "primary" || parent.BackColor == Primary) return Primary;
            if (tag == "accent" || parent.BackColor == Accent) return Accent;
            if (tag == "card" || tag == "white" || parent.BackColor == White) return White;
            return Background;
        }

        private sealed class BrandColorTable : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Primary;
            public override Color MenuStripGradientEnd => Primary;
            public override Color MenuItemSelected => Accent;
            public override Color MenuItemSelectedGradientBegin => Accent;
            public override Color MenuItemSelectedGradientEnd => Accent;
            public override Color MenuItemBorder => Accent;
            public override Color MenuItemPressedGradientBegin => Accent;
            public override Color MenuItemPressedGradientEnd => Accent;
            public override Color ToolStripDropDownBackground => White;
            public override Color ImageMarginGradientBegin => Background;
            public override Color ImageMarginGradientMiddle => Background;
            public override Color ImageMarginGradientEnd => Background;
            public override Color MenuBorder => GrayLight;
        }
    }
}
