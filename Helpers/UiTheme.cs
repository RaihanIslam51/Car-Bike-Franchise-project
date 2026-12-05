namespace Car___Bike_Reselling.Helpers
{
    /// <summary>
    /// Enforces the 3-color university project theme across all forms:
    /// Background = White, Text = Black, Headers & Buttons = Blue.
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color BackgroundColor = Color.White;
        public static readonly Color TextColor = Color.Black;
        public static readonly Color PrimaryBlue = Color.FromArgb(25, 118, 210);
        public static readonly Color PrimaryBlueDark = Color.FromArgb(21, 101, 192);
        public static readonly Color HeaderTextColor = Color.White;

        public static void ApplyToForm(Form form)
        {
            form.BackColor = BackgroundColor;
            form.ForeColor = TextColor;
            ApplyToControls(form.Controls);
        }

        public static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Button btn)
                {
                    StyleButton(btn);
                }
                else if (ctrl is Panel pnl)
                {
                    if (pnl.Tag?.ToString() == "header")
                    {
                        StyleHeaderPanel(pnl);
                    }
                    else
                    {
                        pnl.BackColor = BackgroundColor;
                        pnl.ForeColor = TextColor;
                    }
                }
                else if (ctrl is DataGridView dgv)
                {
                    StyleGrid(dgv);
                }
                else if (ctrl is LinkLabel lnk)
                {
                    lnk.BackColor = BackgroundColor;
                    lnk.LinkColor = PrimaryBlue;
                    lnk.ActiveLinkColor = PrimaryBlueDark;
                }
                else if (ctrl is TextBox || ctrl is ComboBox || ctrl is NumericUpDown || ctrl is DateTimePicker)
                {
                    ctrl.BackColor = BackgroundColor;
                    ctrl.ForeColor = TextColor;
                }
                else
                {
                    ctrl.ForeColor = TextColor;
                }

                if (ctrl.HasChildren && ctrl.Tag?.ToString() != "header")
                {
                    ApplyToControls(ctrl.Controls);
                }
            }
        }

        public static void StyleHeaderPanel(Panel header)
        {
            header.BackColor = PrimaryBlue;
            header.ForeColor = HeaderTextColor;
            foreach (Control child in header.Controls)
            {
                if (child is Button btn)
                {
                    StyleButton(btn);
                }
                else
                {
                    child.BackColor = PrimaryBlue;
                    child.ForeColor = HeaderTextColor;
                }
            }
        }

        public static void StyleButton(Button btn)
        {
            btn.BackColor = PrimaryBlue;
            btn.ForeColor = HeaderTextColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryBlueDark;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = BackgroundColor;
            dgv.DefaultCellStyle.BackColor = BackgroundColor;
            dgv.DefaultCellStyle.ForeColor = TextColor;
            dgv.DefaultCellStyle.SelectionBackColor = PrimaryBlue;
            dgv.DefaultCellStyle.SelectionForeColor = HeaderTextColor;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = HeaderTextColor;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
