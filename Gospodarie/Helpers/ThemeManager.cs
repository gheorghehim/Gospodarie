using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public static class ThemeManager
    {
        public const string LightTheme = "light";
        public const string DarkTheme = "dark";

        public static string CurrentTheme { get; private set; } = LightTheme;

        private static bool IsDark
        {
            get { return CurrentTheme == DarkTheme; }
        }

        private static Color Background
        {
            get { return IsDark ? Color.FromArgb(30, 30, 30) : Color.WhiteSmoke; }
        }

        private static Color Surface
        {
            get { return IsDark ? Color.FromArgb(45, 45, 48) : Color.White; }
        }

        private static Color TextColor
        {
            get { return IsDark ? Color.FromArgb(245, 245, 245) : Color.Black; }
        }

        private static Color MutedTextColor
        {
            get { return IsDark ? Color.FromArgb(210, 210, 210) : Color.FromArgb(100, 100, 100); }
        }

        private static Color HeaderColor
        {
            get { return IsDark ? Color.FromArgb(25, 111, 61) : Color.FromArgb(34, 139, 34); }
        }

        private static Color SidebarColor
        {
            get { return IsDark ? Color.FromArgb(24, 24, 26) : Color.FromArgb(45, 45, 45); }
        }

        public static void LoadThemeForUser(int userId)
        {
            CurrentTheme = LightTheme;

            try
            {
                EnsureThemeTable();

                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT tema FROM setari WHERE id_utilizator = @id", conn);
                    cmd.Parameters.AddWithValue("@id", userId);
                    object value = cmd.ExecuteScalar();

                    if (value != null && value.ToString() == DarkTheme)
                        CurrentTheme = DarkTheme;
                }
            }
            catch
            {
                CurrentTheme = LightTheme;
            }
        }

        public static void SaveThemeForUser(int userId, string theme)
        {
            CurrentTheme = theme == DarkTheme ? DarkTheme : LightTheme;

            try
            {
                EnsureThemeTable();

                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "INSERT INTO setari (id_utilizator, tema) VALUES (@id, @tema) " +
                        "ON DUPLICATE KEY UPDATE tema = @tema", conn);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.Parameters.AddWithValue("@tema", CurrentTheme);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvarea temei: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ApplyTheme(Control root)
        {
            if (root == null) return;

            ApplyThemeToControl(root);

            foreach (Control child in root.Controls)
                ApplyTheme(child);
        }

        private static void ApplyThemeToControl(Control control)
        {
            string name = control.Name ?? string.Empty;

            if (control is Form)
            {
                control.BackColor = Background;
                control.ForeColor = TextColor;
                return;
            }

            if (control is Panel || control is TableLayoutPanel)
            {
                if (name.IndexOf("Header", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf("Top", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    control.BackColor = HeaderColor;
                    control.ForeColor = Color.White;
                }
                else if (name.IndexOf("Sidebar", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    control.BackColor = SidebarColor;
                    control.ForeColor = Color.White;
                }
                else
                {
                    control.BackColor = IsDashboardCard(control) ? Surface : Background;
                    control.ForeColor = TextColor;
                }
            }
            else if (control is Label)
            {
                control.ForeColor = IsInsideHeaderOrSidebar(control) ? Color.White : TextColor;

                if (name == "label6")
                    control.ForeColor = MutedTextColor;
            }
            else if (control is Button)
            {
                Button button = (Button)control;
                button.FlatStyle = FlatStyle.Flat;

                if (IsInsideHeaderOrSidebar(button) && !IsDangerButton(button))
                {
                    button.BackColor = SidebarColor;
                    button.ForeColor = Color.White;
                }
            }
            else if (control is TextBox || control is ComboBox || control is ListBox)
            {
                control.BackColor = Surface;
                control.ForeColor = TextColor;
            }
            else if (control is DataGridView)
            {
                ApplyGridTheme((DataGridView)control);
            }
        }

        private static void ApplyGridTheme(DataGridView grid)
        {
            grid.BackgroundColor = Background;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = HeaderColor;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor =
                IsDark ? Color.FromArgb(38, 38, 42) : Color.FromArgb(240, 248, 240);
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
        }

        private static bool IsDashboardCard(Control control)
        {
            Panel panel = control as Panel;

            return (panel != null && panel.BorderStyle == BorderStyle.FixedSingle) ||
                   control.Parent is TableLayoutPanel;
        }

        private static bool IsInsideHeaderOrSidebar(Control control)
        {
            Control current = control;
            while (current != null)
            {
                string name = current.Name ?? string.Empty;
                if (name.IndexOf("Header", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf("Sidebar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf("Top", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;

                current = current.Parent;
            }

            return false;
        }

        private static bool IsDangerButton(Button button)
        {
            return button.BackColor.R > 180 && button.BackColor.G < 100 && button.BackColor.B < 100;
        }

        private static void EnsureThemeTable()
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "CREATE TABLE IF NOT EXISTS setari (" +
                    "id_utilizator INT NOT NULL PRIMARY KEY, " +
                    "tema VARCHAR(10) NOT NULL DEFAULT 'light'" +
                    ")", conn);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
