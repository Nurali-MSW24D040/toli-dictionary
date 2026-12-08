namespace toli
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.DataGridView dgvWords;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSaved;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            topPanel = new Panel();
            lblTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            cmbLanguage = new ComboBox();
            bottomPanel = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnSaved = new Button();
            btnClear = new Button();
            dgvWords = new DataGridView();
            topPanel.SuspendLayout();
            bottomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWords).BeginInit();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(30, 55, 90);
            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblSearch);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(cmbLanguage);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Margin = new Padding(4);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(1312, 181);
            topPanel.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(31, 15);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(812, 52);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ГУРВАН ХЭЛНИЙ ТОЛЬ БИЧИГ";
            // 
            // lblSearch
            // 
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.ForeColor = Color.White;
            lblSearch.Location = new Point(34, 104);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(94, 38);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Үг хайх:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(131, 100);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(412, 37);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbLanguage
            // 
            cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLanguage.Font = new Font("Segoe UI", 10F);
            cmbLanguage.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            cmbLanguage.Location = new Point(569, 100);
            cmbLanguage.Margin = new Padding(4);
            cmbLanguage.Name = "cmbLanguage";
            cmbLanguage.Size = new Size(199, 36);
            cmbLanguage.TabIndex = 3;
            cmbLanguage.SelectedIndexChanged += cmbLanguage_SelectedIndexChanged;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.FromArgb(240, 243, 248);
            bottomPanel.Controls.Add(btnAdd);
            bottomPanel.Controls.Add(btnEdit);
            bottomPanel.Controls.Add(btnDelete);
            bottomPanel.Controls.Add(btnSave);
            bottomPanel.Controls.Add(btnSaved);
            bottomPanel.Controls.Add(btnClear);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 718);
            bottomPanel.Margin = new Padding(4);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(1312, 94);
            bottomPanel.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(19, 22);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(117, 42);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Үг нэмэх";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Blue;
            btnEdit.Location = new Point(204, 22);
            btnEdit.Margin = new Padding(4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(115, 42);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Засах";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(394, 22);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(109, 42);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Устгах";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Blue;
            btnSave.Location = new Point(588, 22);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 42);
            btnSave.TabIndex = 3;
            btnSave.Text = "Хадгалах";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSaved
            // 
            btnSaved.BackColor = Color.Blue;
            btnSaved.Location = new Point(769, 22);
            btnSaved.Margin = new Padding(4);
            btnSaved.Name = "btnSaved";
            btnSaved.Size = new Size(143, 42);
            btnSaved.TabIndex = 4;
            btnSaved.Text = "Хадгалсан үгс";
            btnSaved.UseVisualStyleBackColor = false;
            btnSaved.Click += btnSaved_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Red;
            btnClear.Location = new Point(994, 22);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(119, 42);
            btnClear.TabIndex = 5;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // dgvWords
            // 
            dgvWords.AllowUserToAddRows = false;
            dgvWords.AllowUserToDeleteRows = false;
            dgvWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWords.BackgroundColor = Color.White;
            dgvWords.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(220, 230, 242);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvWords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvWords.ColumnHeadersHeight = 40;
            dgvWords.Dock = DockStyle.Fill;
            dgvWords.EnableHeadersVisualStyles = false;
            dgvWords.Font = new Font("Segoe UI", 11F);
            dgvWords.Location = new Point(0, 181);
            dgvWords.Margin = new Padding(4);
            dgvWords.MultiSelect = false;
            dgvWords.Name = "dgvWords";
            dgvWords.ReadOnly = true;
            dgvWords.RowHeadersVisible = false;
            dgvWords.RowHeadersWidth = 62;
            dgvWords.RowTemplate.Height = 38;
            dgvWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWords.Size = new Size(1312, 537);
            dgvWords.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1312, 812);
            Controls.Add(dgvWords);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
            Margin = new Padding(4);
            MinimumSize = new Size(994, 611);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Гурван хэлний толь бичиг";
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            bottomPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWords).EndInit();
            ResumeLayout(false);
        }

        private void SetupButton(
            System.Windows.Forms.Button button,
            string text,
            System.Drawing.Color color)
        {
            button.Text = text;
            button.Size = new System.Drawing.Size(145, 40);
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = System.Drawing.Color.White;
            button.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            button.Cursor = System.Windows.Forms.Cursors.Hand;
        }
    }
}
