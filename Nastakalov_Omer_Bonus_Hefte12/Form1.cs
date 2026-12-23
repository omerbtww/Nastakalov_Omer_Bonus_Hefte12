using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace StudentImporter
{
    public partial class Form1 : Form
    {
        private readonly HashSet<string> _emails =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Sınaqda da eyni düymə və idxal metodu işlədilir.
        internal string FilePath { get; set; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students.json");
        internal bool ShowErrorDialogs { get; set; } = true;

        public Form1()
        {
            InitializeComponent();
        }

        private Student Validate(StudentDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Tələbə məlumatı boşdur");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("E-poçt boşdur");

            int age;
            if (!int.TryParse(dto.Age, out age))
                throw new InvalidAgeException("Yaş ədəd deyil: " + dto.Age);
            if (age < 16 || age > 60)
                throw new InvalidAgeException("Yaş 16–60 aralığında olmalıdır: " + age);

            string email = dto.Email.Trim();
            if (!_emails.Add(email))
                throw new DuplicateEmailException(email);

            return new Student { Name = dto.Name, Age = age, Email = email };
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Yüklənir...";
            lstErrors.Items.Clear();
            _emails.Clear();
            var students = new List<Student>();
            dgvStudents.DataSource = null;

            try
            {
                // using faylı iş bitəndə avtomatik bağlayır.
                string json;
                using (var reader = new StreamReader(FilePath))
                {
                    json = reader.ReadToEnd();
                }

                // Hər obyekt ayrıca DTO-ya çevrilir ki, tək bir pis element
                // bütün düzgün tələbələrin oxunmasına mane olmasın.
                var items = JsonConvert.DeserializeObject<List<JToken>>(json);
                if (items == null)
                    throw new JsonException("Tələbə siyahısı null və ya boş mətndir.");

                for (int i = 0; i < items.Count; i++)
                {
                    try
                    {
                        StudentDto dto = items[i]?.ToObject<StudentDto>();
                        students.Add(Validate(dto));
                    }
                    catch (InvalidAgeException ex) { AddError(i, ex.Message); }
                    catch (DuplicateEmailException ex) { AddError(i, ex.Message); }
                    catch (ArgumentException ex) { AddError(i, ex.Message); }
                    catch (JsonException ex) { AddError(i, "Element düzgün deyil: " + ex.Message); }
                }

                dgvStudents.DataSource = students;
                lblStatus.Text = "Hazırdır: " + students.Count + " düzgün, " +
                    lstErrors.Items.Count + " xətalı element";
            }
            catch (FileNotFoundException)
            {
                ShowFileError("students.json faylı tapılmadı.");
            }
            catch (DirectoryNotFoundException)
            {
                ShowFileError("students.json faylı tapılmadı.");
            }
            catch (JsonException ex)
            {
                ShowFileError("JSON faylı düzgün deyil: " + ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                ShowFileError("Fayla giriş icazəsi yoxdur.");
            }
            catch (IOException ex)
            {
                ShowFileError("Faylı oxumaq mümkün olmadı: " + ex.Message);
            }
            finally
            {
                lblStatus.Text += " (əməliyyat bitdi)";
            }
        }

        private void AddError(int index, string message)
        {
            lstErrors.Items.Add("Element " + (index + 1) + ": " + message);
        }

        private void ShowFileError(string message)
        {
            lblStatus.Text = "Xəta: " + message;
            lstErrors.Items.Add(message);
            if (ShowErrorDialogs)
                MessageBox.Show(this, message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
