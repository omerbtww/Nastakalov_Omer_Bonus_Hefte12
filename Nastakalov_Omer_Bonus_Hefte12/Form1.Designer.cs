using System.Drawing;
using System.Windows.Forms;

namespace StudentImporter
{
    public partial class Form1
    {
        internal Button btnLoad;
        internal Label lblStatus;
        internal DataGridView dgvStudents;
        internal ListBox lstErrors;

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Tələbə Siyahısı İdxalçısı";
            ClientSize = new Size(850, 540);
            MinimumSize = new Size(730, 490);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(238, 243, 248);
            Font = new Font("Segoe UI", 10F);

            var title = new Label
            {
                Text = "Tələbə Siyahısı İdxalçısı",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(19, 42, 68),
                AutoSize = true,
                Location = new Point(20, 17)
            };
            btnLoad = new Button
            {
                Name = "btnLoad", Text = "Faylı yüklə",
                Location = new Point(680, 19), Size = new Size(147, 37),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(24, 89, 153), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Click += btnLoad_Click;
            lblStatus = new Label
            {
                Name = "lblStatus", Text = "students.json faylını yükləyin.",
                Location = new Point(22, 65), Size = new Size(805, 49),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(21, 87, 102),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            var goodLabel = new Label
            {
                Text = "Düzgün tələbələr", Location = new Point(22, 121),
                AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            dgvStudents = new DataGridView
            {
                Name = "dgvStudents", Location = new Point(22, 150),
                Size = new Size(805, 184),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false
            };
            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(19, 42, 68);
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
                { HeaderText = "Ad və soyad", DataPropertyName = nameof(Student.Name), FillWeight = 42 });
            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
                { HeaderText = "Yaş", DataPropertyName = nameof(Student.Age), FillWeight = 15 });
            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
                { HeaderText = "E-poçt", DataPropertyName = nameof(Student.Email), FillWeight = 43 });
            dgvStudents.RowTemplate.Height = 30;

            var badLabel = new Label
            {
                Text = "Xətalı elementlər", Location = new Point(22, 348),
                AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            lstErrors = new ListBox
            {
                Name = "lstErrors", Location = new Point(22, 376),
                Size = new Size(805, 140), HorizontalScrollbar = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                IntegralHeight = false, ForeColor = Color.FromArgb(133, 36, 36)
            };
            Controls.AddRange(new Control[] {title, btnLoad, lblStatus, goodLabel, dgvStudents, badLabel, lstErrors});
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
