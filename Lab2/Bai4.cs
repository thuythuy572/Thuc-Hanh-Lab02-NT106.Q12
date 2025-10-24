using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json; // NuGet: Newtonsoft.Json

namespace Lab2
{
    public partial class Bai4 : Form
    {
        // Left panel buffer to write input4.txt
        private readonly List<Student> _bufferToWrite = new List<Student>();

        // Right panel: loaded students (after compute), for paging
        private List<Student> _loaded = new List<Student>();
        private int _index = 0;

        public Bai4()
        {
            InitializeComponent();
            lblPage.Text = "0 / 0";
        }

        // ================= Model =================
        public class Student
        {
            public string FullName { get; set; }
            public int MSSV { get; set; }
            public string Phone { get; set; }
            public float Course1 { get; set; }
            public float Course2 { get; set; }
            public float Course3 { get; set; }
            public float Average { get; set; } // computed

            public float ComputeAverage()
            {
                Average = (Course1 + Course2 + Course3) / 3f;
                return Average;
            }
        }

        // ================= Validation helpers =================
        private bool IsValidPhone(string s) =>
            !string.IsNullOrWhiteSpace(s) && s.Length == 10 && s.StartsWith("0") && long.TryParse(s, out _);

        private bool IsValidMssv(string s) =>
            !string.IsNullOrWhiteSpace(s) && s.Length == 8 && int.TryParse(s, out _);

        private bool IsValidScore(string s, out float v)
        {
            bool ok = float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
            return ok && v >= 0f && v <= 10f;
        }

        private void ShowToast(string msg) => MessageBox.Show(msg);

        // ================= Left panel: Add + Write input4.txt =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNameL.Text))
            {
                ShowToast("Name is required.");
                return;
            }
            if (!IsValidMssv(txtIdL.Text))
            {
                ShowToast("MSSV must be an 8-digit integer.");
                return;
            }
            if (!IsValidPhone(txtPhoneL.Text))
            {
                ShowToast("Phone must be 10 digits and start with 0.");
                return;
            }
            if (!IsValidScore(txtC1L.Text, out float c1) ||
                !IsValidScore(txtC2L.Text, out float c2) ||
                !IsValidScore(txtC3L.Text, out float c3))
            {
                ShowToast("Each course score must be in [0,10]. Use dot for decimals.");
                return;
            }

            var st = new Student
            {
                FullName = txtNameL.Text.Trim(),
                MSSV = int.Parse(txtIdL.Text.Trim(), CultureInfo.InvariantCulture),
                Phone = txtPhoneL.Text.Trim(),
                Course1 = c1,
                Course2 = c2,
                Course3 = c3,
                Average = 0
            };
            _bufferToWrite.Add(st);

            // Show in middle log
            rtbLog.AppendText($"{st.FullName}\n{st.MSSV}\n{st.Phone}\n{st.Course1}\n{st.Course2}\n{st.Course3}\n\n");

            // Clear inputs
            txtNameL.Clear(); txtIdL.Clear(); txtPhoneL.Clear();
            txtC1L.Clear(); txtC2L.Clear(); txtC3L.Clear();
            txtNameL.Focus();
        }

        private void btnWriteInput_Click(object sender, EventArgs e)
        {
            if (_bufferToWrite.Count == 0)
            {
                ShowToast("No students to write. Add some on the left.");
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = "input4.txt"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            // Write JSON WITHOUT Average
            var toWrite = _bufferToWrite.ConvertAll(s => new
            {
                s.FullName,
                s.MSSV,
                s.Phone,
                s.Course1,
                s.Course2,
                s.Course3
            });
            string json = JsonConvert.SerializeObject(toWrite, Formatting.Indented);
            File.WriteAllText(sfd.FileName, json);

            ShowToast("Saved input4.txt successfully.");
        }

        // ================= Right panel: Read (auto JSON/plain), compute, write output4.txt =================
        private void btnReadAndCompute_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Open input4.txt"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string raw = File.ReadAllText(ofd.FileName);

                // Auto-detect format
                if (raw.TrimStart().StartsWith("["))
                {
                    // JSON array
                    _loaded = JsonConvert.DeserializeObject<List<Student>>(raw) ?? new List<Student>();
                }
                else
                {
                    // Plain-text blocks
                    _loaded = ParseStudentsFromPlainText(raw);
                }

                // Validate list again (defensive) and compute averages
                var valid = new List<Student>();
                foreach (var s in _loaded)
                {
                    bool ok =
                        !string.IsNullOrWhiteSpace(s.FullName) &&
                        IsValidMssv(s.MSSV.ToString(CultureInfo.InvariantCulture)) &&
                        IsValidPhone(s.Phone) &&
                        s.Course1 >= 0 && s.Course1 <= 10 &&
                        s.Course2 >= 0 && s.Course2 <= 10 &&
                        s.Course3 >= 0 && s.Course3 <= 10;
                    if (ok)
                    {
                        s.ComputeAverage();
                        valid.Add(s);
                    }
                }
                _loaded = valid;

                if (_loaded.Count == 0)
                {
                    ShowToast("No valid student found in file.");
                    return;
                }

                // Save output4.txt (with Average)
                var sfd = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                    FileName = "output4.txt"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string outJson = JsonConvert.SerializeObject(_loaded, Formatting.Indented);
                    File.WriteAllText(sfd.FileName, outJson);
                    ShowToast("Computed and saved output4.txt successfully.");
                }

                _index = 0;
                ShowCurrent();
            }
            catch (Exception ex)
            {
                ShowToast("Error reading/computing: " + ex.Message);
            }
        }

        // -------- Plain-text parser (Name, MSSV, Phone, C1, C2, C3, optional '0') --------
        private List<Student> ParseStudentsFromPlainText(string text)
        {
            var list = new List<Student>();
            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            int i = 0;

            while (i < lines.Length)
            {
                // skip empty lines
                while (i < lines.Length && string.IsNullOrWhiteSpace(lines[i])) i++;
                if (i >= lines.Length) break;

                // need at least 6 lines for 1 student
                if (i + 5 >= lines.Length) break;

                string name = lines[i++].Trim();
                string mssvS = lines[i++].Trim();
                string phone = lines[i++].Trim();
                string c1S = lines[i++].Trim();
                string c2S = lines[i++].Trim();
                string c3S = lines[i++].Trim();

                // optional 7th line (often "0") -> consume if numeric, else leave
                int j = i;
                while (j < lines.Length && string.IsNullOrWhiteSpace(lines[j])) j++;
                if (j < lines.Length && float.TryParse(lines[j].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    i = j + 1;

                if (!IsValidMssv(mssvS)) continue;
                if (!IsValidPhone(phone)) continue;
                if (!float.TryParse(c1S, NumberStyles.Float, CultureInfo.InvariantCulture, out float c1)) continue;
                if (!float.TryParse(c2S, NumberStyles.Float, CultureInfo.InvariantCulture, out float c2)) continue;
                if (!float.TryParse(c3S, NumberStyles.Float, CultureInfo.InvariantCulture, out float c3)) continue;

                var st = new Student
                {
                    FullName = name,
                    MSSV = int.Parse(mssvS, CultureInfo.InvariantCulture),
                    Phone = phone,
                    Course1 = c1,
                    Course2 = c2,
                    Course3 = c3
                };
                st.ComputeAverage();
                list.Add(st);
            }

            return list;
        }

        // ================= Paging =================
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_loaded.Count == 0) return;
            if (_index < _loaded.Count - 1)
            {
                _index++;
                ShowCurrent();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_loaded.Count == 0) return;
            if (_index > 0)
            {
                _index--;
                ShowCurrent();
            }
        }

        private void ShowCurrent()
        {
            if (_loaded.Count == 0)
            {
                ClearRight();
                lblPage.Text = "0 / 0";
                return;
            }

            var s = _loaded[_index];
            txtNameR.Text = s.FullName;
            txtIdR.Text = s.MSSV.ToString(CultureInfo.InvariantCulture);
            txtPhoneR.Text = s.Phone;
            txtC1R.Text = s.Course1.ToString(CultureInfo.InvariantCulture);
            txtC2R.Text = s.Course2.ToString(CultureInfo.InvariantCulture);
            txtC3R.Text = s.Course3.ToString(CultureInfo.InvariantCulture);
            txtAvgR.Text = Math.Round(s.Average, 2).ToString(CultureInfo.InvariantCulture);
            lblPage.Text = $"{_index + 1} / {_loaded.Count}";
        }

        private void ClearRight()
        {
            txtNameR.Clear();
            txtIdR.Clear();
            txtPhoneR.Clear();
            txtC1R.Clear();
            txtC2R.Clear();
            txtC3R.Clear();
            txtAvgR.Clear();
        }
    }
}
