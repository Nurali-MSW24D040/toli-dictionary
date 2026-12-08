using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace toli
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Data Source=C:\toli-db\toli.db";
        private readonly string savedConnectionString =
            @"Data Source=C:\toli-db\saved.db";
        private bool showSavedWords = false;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadWords();
        }

        // DATABASE uusgeh
        private void InitializeDatabase()
        {
            Directory.CreateDirectory(@"C:\toli-db");

            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS words (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        eng TEXT NOT NULL,
                        mon TEXT NOT NULL,
                        rus TEXT NOT NULL
                    );";

                using var cmd = new SqliteCommand(sql, con);
                cmd.ExecuteNonQuery();

                using var countCmd =
                    new SqliteCommand("SELECT COUNT(*) FROM words", con);

                long count = (long)countCmd.ExecuteScalar();

                if (count == 0)
                {
                    string insert = @"
                        INSERT INTO words (eng, mon, rus) VALUES
                        ('one', 'нэг', 'один'),
                        ('two', 'хоёр', 'два'),
                        ('three', 'гурав', 'три'),
                        ('four', 'дөрөв', 'четыре'),
                        ('five', 'тав', 'пять'),
                        ('six', 'зургаа', 'шесть'),
                        ('seven', 'долоо', 'семь'),
                        ('eight', 'найм', 'восемь'),
                        ('nine', 'ес', 'девять'),
                        ('ten', 'арав', 'десять');";

                    using var insertCmd =
                        new SqliteCommand(insert, con);

                    insertCmd.ExecuteNonQuery();
                }
            }

            using (var con = new SqliteConnection(savedConnectionString))
            {
                con.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS saved_words (
                        id INTEGER PRIMARY KEY,
                        eng TEXT NOT NULL,
                        mon TEXT NOT NULL,
                        rus TEXT NOT NULL,
                        saved_at TEXT DEFAULT CURRENT_TIMESTAMP
                    );";

                using var cmd = new SqliteCommand(sql, con);
                cmd.ExecuteNonQuery();
            }
        }

        // Ugsiig husnegted haruulah
        private void LoadWords()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string language = cmbLanguage.Text;

                string sql;

                if (showSavedWords)
                {
                    sql = @"SELECT id, eng, mon, rus
                            FROM saved_words
                            WHERE eng LIKE @search
                            OR mon LIKE @search
                            OR rus LIKE @search
                            ORDER BY eng;";
                }
                else
                {
                    sql = @"SELECT id, eng, mon, rus
                            FROM words
                            WHERE (
                                eng LIKE @search
                                OR mon LIKE @search
                                OR rus LIKE @search
                            )";

                    if (language == "Англи")
                        sql += " AND eng LIKE @search";

                    else if (language == "Монгол")
                        sql += " AND mon LIKE @search";

                    else if (language == "Орос")
                        sql += " AND rus LIKE @search";

                    sql += " ORDER BY id;";
                }

                string db = showSavedWords
                    ? savedConnectionString
                    : connectionString;

                using var con = new SqliteConnection(db);
                con.Open();

                using var cmd = new SqliteCommand(sql, con);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                using var reader = cmd.ExecuteReader();

                DataTable table = new DataTable();
                table.Load(reader);

                dgvWords.DataSource = table;

                if (dgvWords.Columns.Contains("id"))
                    dgvWords.Columns["id"].Visible = false;

                dgvWords.Columns["eng"].HeaderText = "Англи";
                dgvWords.Columns["mon"].HeaderText = "Монгол";
                dgvWords.Columns["rus"].HeaderText = "Орос";

                dgvWords.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Унших үед алдаа гарлаа: " + ex.Message);
            }
        }

        // Ug nemeh
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (showSavedWords)
            {
                MessageBox.Show("Үг нэмэхийн тулд бүх үг рүү буцна уу.");
                return;
            }

            using var dialog = new WordEditForm();

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                using var con = new SqliteConnection(connectionString);
                con.Open();

                string sql = @"INSERT INTO words (eng, mon, rus)
                               VALUES (@eng, @mon, @rus)";

                using var cmd = new SqliteCommand(sql, con);

                cmd.Parameters.AddWithValue("@eng", dialog.English);
                cmd.Parameters.AddWithValue("@mon", dialog.Mongolian);
                cmd.Parameters.AddWithValue("@rus", dialog.Russian);

                cmd.ExecuteNonQuery();

                LoadWords();
            }
        }

        // Ug zasah
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (showSavedWords)
            {
                MessageBox.Show("Хадгалсан үгсийн жагсаалтаас засах боломжгүй.");
                return;
            }

            if (dgvWords.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dgvWords.CurrentRow.Cells["id"].Value);

            using var dialog = new WordEditForm(
                dgvWords.CurrentRow.Cells["eng"].Value.ToString(),
                dgvWords.CurrentRow.Cells["mon"].Value.ToString(),
                dgvWords.CurrentRow.Cells["rus"].Value.ToString()
            );

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                using var con = new SqliteConnection(connectionString);
                con.Open();

                string sql = @"UPDATE words
                               SET eng=@eng, mon=@mon, rus=@rus
                               WHERE id=@id";

                using var cmd = new SqliteCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@eng", dialog.English);
                cmd.Parameters.AddWithValue("@mon", dialog.Mongolian);
                cmd.Parameters.AddWithValue("@rus", dialog.Russian);

                cmd.ExecuteNonQuery();

                LoadWords();
            }
        }

        // Ug ustgah
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWords.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dgvWords.CurrentRow.Cells["id"].Value);

            if (MessageBox.Show(
                "Сонгосон үгийг устгах уу?",
                "Баталгаажуулах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string db = showSavedWords
                ? savedConnectionString
                : connectionString;

            string table = showSavedWords ? "saved_words" : "words";

            using var con = new SqliteConnection(db);
            con.Open();

            using var cmd = new SqliteCommand(
                $"DELETE FROM {table} WHERE id=@id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            LoadWords();
        }

        // Songoson ugiig hadgalah
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (showSavedWords || dgvWords.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dgvWords.CurrentRow.Cells["id"].Value);

            string eng = dgvWords.CurrentRow.Cells["eng"].Value.ToString();
            string mon = dgvWords.CurrentRow.Cells["mon"].Value.ToString();
            string rus = dgvWords.CurrentRow.Cells["rus"].Value.ToString();

            using var con = new SqliteConnection(savedConnectionString);
            con.Open();

            string sql = @"
                INSERT OR IGNORE INTO saved_words (id, eng, mon, rus)
                VALUES (@id, @eng, @mon, @rus)";

            using var cmd = new SqliteCommand(sql, con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@eng", eng);
            cmd.Parameters.AddWithValue("@mon", mon);
            cmd.Parameters.AddWithValue("@rus", rus);

            int result = cmd.ExecuteNonQuery();

            MessageBox.Show(result > 0
                ? "Үг хадгалагдлаа!"
                : "Энэ үг өмнө нь хадгалагдсан байна.");

            LoadWords();
        }

        // Hadgalsan ugs / Buh ug
        private void btnSaved_Click(object sender, EventArgs e)
        {
            showSavedWords = !showSavedWords;

            btnSaved.Text = showSavedWords
                ? "Бүх үг"
                : "Хадгалсан үгс";

            btnAdd.Enabled = !showSavedWords;
            btnEdit.Enabled = !showSavedWords;
            btnSave.Enabled = !showSavedWords;

            LoadWords();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbLanguage.SelectedIndex = 0;
            LoadWords();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadWords();
        }

        private void cmbLanguage_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadWords();
        }
    }

    // Ug nemeh, Zasah tsonh
    public class WordEditForm : Form
    {
        private TextBox txtEnglish = new TextBox();
        private TextBox txtMongolian = new TextBox();
        private TextBox txtRussian = new TextBox();

        public string English => txtEnglish.Text.Trim();
        public string Mongolian => txtMongolian.Text.Trim();
        public string Russian => txtRussian.Text.Trim();

        public WordEditForm(
            string english = "",
            string mongolian = "",
            string russian = "")
        {
            Text = "Үг оруулах";
            Size = new System.Drawing.Size(400, 280);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            txtEnglish.Text = english;
            txtMongolian.Text = mongolian;
            txtRussian.Text = russian;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                ColumnCount = 2,
                RowCount = 4
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 100));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            AddRow(layout, "Англи:", txtEnglish, 0);
            AddRow(layout, "Монгол:", txtMongolian, 1);
            AddRow(layout, "Орос:", txtRussian, 2);

            var btnOK = new Button
            {
                Text = "Хадгалах",
                DialogResult = DialogResult.OK,
                Width = 100
            };

            var btnCancel = new Button
            {
                Text = "Болих",
                DialogResult = DialogResult.Cancel,
                Width = 100
            };

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };

            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnOK);

            layout.Controls.Add(buttons, 0, 3);
            layout.SetColumnSpan(buttons, 2);

            Controls.Add(layout);

            AcceptButton = btnOK;
            CancelButton = btnCancel;

            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(English) ||
                    string.IsNullOrWhiteSpace(Mongolian) ||
                    string.IsNullOrWhiteSpace(Russian))
                {
                    MessageBox.Show("Гурван хэлний үгийг бүрэн оруулна уу.");
                    DialogResult = DialogResult.None;
                }
            };
        }

        private void AddRow(
            TableLayoutPanel layout,
            string label,
            TextBox box,
            int row)
        {
            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25));

            layout.Controls.Add(new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            }, 0, row);

            box.Dock = DockStyle.Fill;
            layout.Controls.Add(box, 1, row);
        }
    }
}
