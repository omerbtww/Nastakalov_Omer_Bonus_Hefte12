using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace StudentImporter
{
    internal static class SelfTest
    {
        internal static int Run(string output)
        {
            Directory.CreateDirectory(output);
            string report = Path.Combine(output, "result.txt");
            string testDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test-" + Guid.NewGuid());
            Directory.CreateDirectory(testDir);
            try
            {
                using (var f = new Form1())
                {
                    f.ShowErrorDialogs = false;
                    f.Show();
                    Application.DoEvents();
                    Click(f);
                    Assert(f.dgvStudents.Rows.Count == 3, "3 düzgün tələbə");
                    Assert(f.lstErrors.Items.Count == 4, "4 xətalı tələbə");
                    Assert(f.lblStatus.Text.Contains("əməliyyat bitdi"), "finally");
                    Screenshot(f, Path.Combine(output, "success.png"));
                    Click(f);
                    Assert(f.dgvStudents.Rows.Count == 3 && f.lstErrors.Items.Count == 4, "təkrar yükləmə");

                    f.FilePath = Path.Combine(testDir, "missing.json");
                    Click(f);
                    Assert(f.lstErrors.Items[0].ToString().Contains("tapılmadı"), "fayl yoxdur");
                    Assert(f.dgvStudents.Rows.Count == 0, "köhnə nəticələr təmizləndi");
                    Screenshot(f, Path.Combine(output, "missing.png"));

                    f.FilePath = Path.Combine(testDir, "bad.json");
                    File.WriteAllText(f.FilePath, "[{");
                    Click(f);
                    Assert(f.lblStatus.Text.Contains("JSON faylı düzgün deyil"), "pozulmuş JSON");
                    File.WriteAllText(f.FilePath, "null");
                    Click(f);
                    Assert(f.lblStatus.Text.Contains("JSON faylı düzgün deyil"), "null siyahı");

                    File.WriteAllText(f.FilePath, "[null, 5, {\"Name\":\"Test\",\"Age\":\"16\",\"Email\":\"test@example.com\"}, {\"Name\":\"Test 2\",\"Age\":\"60\",\"Email\":\"test2@example.com\"}]");
                    Click(f);
                    Assert(f.dgvStudents.Rows.Count == 2 && f.lstErrors.Items.Count == 2, "pis element, yaş sərhədləri");
                    f.Close();
                }
                File.WriteAllText(report, "PASS: 3 valid, 4 errors; repeat; missing file; malformed JSON; null; invalid elements; boundaries.");
                return 0;
            }
            catch (Exception ex)
            {
                File.WriteAllText(report, "FAIL: " + ex);
                return 1;
            }
        }

        private static void Click(Form1 f)
        {
            f.btnLoad.PerformClick();
            Application.DoEvents();
        }

        private static void Screenshot(Form1 f, string path)
        {
            using (var bitmap = new Bitmap(f.Width, f.Height))
            {
                f.DrawToBitmap(bitmap, new Rectangle(Point.Empty, f.Size));
                bitmap.Save(path, ImageFormat.Png);
            }
        }

        private static void Assert(bool condition, string description)
        {
            if (!condition) throw new Exception("Sınaq uğursuz: " + description);
        }
    }
}
