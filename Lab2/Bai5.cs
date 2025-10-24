using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab2
{
    public partial class Bai5 : Form
    {
        // ======== Models ========
        public class Room
        {
            public string Name { get; set; }
            public int Capacity { get; set; }
            public int Sold { get; set; }
        }

        public class Movie
        {
            public string Title { get; set; }
            public decimal BasePrice { get; set; }
            public List<Room> Rooms { get; set; } = new List<Room>();

            public int TotalCapacity => Rooms.Sum(r => r.Capacity);
            public int TotalSold => Rooms.Sum(r => r.Sold);
            public int Remaining => Math.Max(0, TotalCapacity - TotalSold);
            public decimal Revenue => TotalSold * BasePrice;
            public double SellThrough => TotalCapacity == 0 ? 0 : (double)TotalSold / TotalCapacity;
        }

        // left-side scratch building
        private Movie _draftMovie = new Movie();
        private readonly List<Movie> _inputMovies = new List<Movie>();   // built to write input5.txt
        private readonly List<Movie> _loadedMovies = new List<Movie>();  // read from input5.txt

        public Bai5()
        {
            InitializeComponent();
            dgvStats.AutoGenerateColumns = false;
            SetupGrid();
        }

        // ======== UI helpers ========
        private void SetupGrid()
        {
            dgvStats.Columns.Clear();
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Movie", Width = 180 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalSold", HeaderText = "Sold", Width = 70 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Remaining", HeaderText = "Remain", Width = 80 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Sell-through",
                Width = 100,
                DataPropertyName = "SellThroughDisplay"
            });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Revenue",
                Width = 120,
                DataPropertyName = "RevenueDisplay"
            });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Rank", HeaderText = "Rank", Width = 60 });
        }

        // show draft movie block in preview
        private void RefreshPreview()
        {
            rtbPreview.Clear();
            if (_inputMovies.Count == 0 && string.IsNullOrWhiteSpace(txtMovie.Text)) return;

            void appendMovie(Movie m)
            {
                rtbPreview.AppendText($"{m.Title}\n");
                rtbPreview.AppendText($"{m.BasePrice.ToString(CultureInfo.InvariantCulture)}\n");
                foreach (var r in m.Rooms)
                    rtbPreview.AppendText($"{r.Name};{r.Capacity};{r.Sold}\n");
                rtbPreview.AppendText("\n");
            }

            foreach (var m in _inputMovies) appendMovie(m);
            // current draft
            if (!string.IsNullOrWhiteSpace(txtMovie.Text))
            {
                var draft = new Movie { Title = txtMovie.Text.Trim() };
                decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var p);
                draft.BasePrice = p;
                draft.Rooms.AddRange(_draftMovie.Rooms);
                appendMovie(draft);
            }
        }

        private void ClearDraft()
        {
            txtMovie.Clear();
            txtPrice.Clear();
            txtRoom.Clear();
            txtCapacity.Clear();
            txtSold.Clear();
            _draftMovie = new Movie();
        }

        private bool ParseInt(string s, out int v) =>
            int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v);

        private bool ParseDecimal(string s, out decimal v) =>
            decimal.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v);

        private void Toast(string msg) => MessageBox.Show(msg);

        // ======== Left panel: create input5.txt ========
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoom.Text))
            {
                Toast("Room name is required.");
                return;
            }
            if (!ParseInt(txtCapacity.Text, out int cap) || cap < 0)
            {
                Toast("Capacity must be a non-negative integer.");
                return;
            }
            if (!ParseInt(txtSold.Text, out int sold) || sold < 0 || sold > cap)
            {
                Toast("Sold must be 0..Capacity.");
                return;
            }
            _draftMovie.Rooms.Add(new Room { Name = txtRoom.Text.Trim(), Capacity = cap, Sold = sold });
            txtRoom.Clear(); txtCapacity.Clear(); txtSold.Clear();
            RefreshPreview();
        }

        private void btnCommitMovie_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMovie.Text))
            {
                Toast("Movie title is required.");
                return;
            }
            if (!ParseDecimal(txtPrice.Text, out decimal price) || price < 0)
            {
                Toast("Base price must be a non-negative number (use dot for decimals).");
                return;
            }
            if (_draftMovie.Rooms.Count == 0)
            {
                Toast("Please add at least one room.");
                return;
            }
            _draftMovie.Title = txtMovie.Text.Trim();
            _draftMovie.BasePrice = price;
            _inputMovies.Add(_draftMovie);
            ClearDraft();
            RefreshPreview();
            Toast("Movie committed. You can add another or save to input5.txt.");
        }

        private void btnSaveInput_Click(object sender, EventArgs e)
        {
            if (_inputMovies.Count == 0)
            {
                Toast("No movies to save.");
                return;
            }
            var sfd = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = "input5.txt"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (var sw = new StreamWriter(sfd.FileName))
            {
                foreach (var m in _inputMovies)
                {
                    sw.WriteLine(m.Title);
                    sw.WriteLine(m.BasePrice.ToString(CultureInfo.InvariantCulture));
                    foreach (var r in m.Rooms)
                        sw.WriteLine($"{r.Name};{r.Capacity};{r.Sold}");
                    sw.WriteLine();
                }
            }
            Toast("Saved input5.txt successfully.");
        }

        // ======== Right panel: load, compute, export ========
        private void btnLoadInput_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Open input5.txt"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _loadedMovies.Clear();
                foreach (var m in ParseMovies(File.ReadAllText(ofd.FileName)))
                    _loadedMovies.Add(m);

                // Build stats and bind to grid
                var stats = BuildStats(_loadedMovies);
                dgvStats.DataSource = stats;
                Toast($"Loaded {_loadedMovies.Count} movies.");
            }
            catch (Exception ex)
            {
                Toast("Failed to load: " + ex.Message);
            }
        }

        private void btnExportOutput_Click(object sender, EventArgs e)
        {
            if (_loadedMovies.Count == 0)
            {
                Toast("Load input5.txt first.");
                return;
            }
            var sfd = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = "output5.txt"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var stats = BuildStats(_loadedMovies);

                progressBar.Minimum = 0;
                progressBar.Maximum = stats.Count;
                progressBar.Value = 0;

                using (var sw = new StreamWriter(sfd.FileName))
                {
                    sw.WriteLine("Movie | Sold | Remain | SellThrough% | Revenue | Rank");
                    int step = 0;
                    foreach (var s in stats)
                    {
                        sw.WriteLine($"{s.Title} | {s.TotalSold} | {s.Remaining} | {s.SellThroughDisplay} | {s.RevenueDisplay} | {s.Rank}");
                        step++;
                        progressBar.Value = step;
                        Application.DoEvents();
                    }
                }
                Toast("Exported output5.txt successfully.");
            }
            catch (Exception ex)
            {
                Toast("Export failed: " + ex.Message);
            }
        }

        // ======== Core logic ========
        private IEnumerable<Movie> ParseMovies(string text)
        {
            var lines = text.Replace("\r\n", "\n").Split('\n');
            int i = 0;
            while (i < lines.Length)
            {
                // skip blanks
                while (i < lines.Length && string.IsNullOrWhiteSpace(lines[i])) i++;
                if (i >= lines.Length) yield break;

                string title = lines[i++].Trim();
                while (i < lines.Length && string.IsNullOrWhiteSpace(lines[i])) i++;
                if (i >= lines.Length) yield break;

                if (!decimal.TryParse(lines[i++].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var price))
                    throw new Exception($"Invalid price for movie '{title}'.");

                var mv = new Movie { Title = title, BasePrice = price };

                // read rooms until blank line or EOF
                while (i < lines.Length && !string.IsNullOrWhiteSpace(lines[i]))
                {
                    var ln = lines[i++].Trim();
                    // Accept "A;120;118" or "A 120 118"
                    var parts = ln.Contains(";") ? ln.Split(';') : ln.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length != 3) throw new Exception($"Invalid room line: {ln}");

                    string rn = parts[0].Trim();
                    if (!int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int cap) || cap < 0)
                        throw new Exception($"Invalid capacity in: {ln}");
                    if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int sold) || sold < 0 || sold > cap)
                        throw new Exception($"Invalid sold in: {ln}");

                    mv.Rooms.Add(new Room { Name = rn, Capacity = cap, Sold = sold });
                }
                // consume blank line
                while (i < lines.Length && string.IsNullOrWhiteSpace(lines[i])) i++;

                yield return mv;
            }
        }

        private class MovieStat
        {
            public string Title { get; set; }
            public int TotalSold { get; set; }
            public int Remaining { get; set; }
            public string SellThroughDisplay { get; set; }
            public string RevenueDisplay { get; set; }
            public int Rank { get; set; }
        }

        private List<MovieStat> BuildStats(List<Movie> movies)
        {
            // compute & rank by revenue desc
            var ordered = movies
                .Select(m => new
                {
                    m.Title,
                    m.TotalSold,
                    m.Remaining,
                    SellThrough = m.SellThrough,
                    Revenue = m.Revenue
                })
                .OrderByDescending(x => x.Revenue)
                .ToList();

            var stats = new List<MovieStat>();
            for (int idx = 0; idx < ordered.Count; idx++)
            {
                var x = ordered[idx];
                stats.Add(new MovieStat
                {
                    Title = x.Title,
                    TotalSold = x.TotalSold,
                    Remaining = x.Remaining,
                    SellThroughDisplay = (x.SellThrough * 100.0).ToString("0.##", CultureInfo.InvariantCulture) + " %",
                    RevenueDisplay = x.Revenue.ToString("#,0", CultureInfo.InvariantCulture),
                    Rank = idx + 1
                });
            }
            return stats;
        }
    }
}
