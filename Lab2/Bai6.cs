using System;
using System.Data;
using System.Data.SQLite; // NuGet: System.Data.SQLite.Core
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Bai6 : Form
    {
        private readonly string _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bai6.db");
        private string ConnStr => $"Data Source={_dbPath};Version=3;";

        public Bai6()
        {
            InitializeComponent();
            InitListView();
        }

        // ================== DB bootstrap ==================
        private void btnInitDb_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_dbPath))
                    SQLiteConnection.CreateFile(_dbPath);

                using (var cn = new SQLiteConnection(ConnStr))
                {
                    cn.Open();
                    using (var cmd = new SQLiteCommand(cn))
                    {
                        cmd.CommandText =
@"
CREATE TABLE IF NOT EXISTS NguoiDung(
    IDNCC    INTEGER PRIMARY KEY,
    HoVaTen  TEXT NOT NULL,
    QuyenHan TEXT
);

CREATE TABLE IF NOT EXISTS MonAn(
    IDMA      INTEGER PRIMARY KEY AUTOINCREMENT,
    TenMonAn  TEXT NOT NULL,
    HinhAnh   TEXT,
    IDNCC     INTEGER NOT NULL,
    FOREIGN KEY(IDNCC) REFERENCES NguoiDung(IDNCC)
);
";
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Database is ready (bai6.db).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Init DB error: " + ex.Message);
            }
        }

        // ================== Insert: NguoiDung / MonAn ==================
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtUserId.Text.Trim(), out int id))
            {
                MessageBox.Show("User ID (IDNCC) must be integer.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full name is required.");
                return;
            }

            try
            {
                using (var cn = new SQLiteConnection(ConnStr))
                {
                    cn.Open();
                    using (var cmd = new SQLiteCommand(
                        "INSERT OR REPLACE INTO NguoiDung(IDNCC, HoVaTen, QuyenHan) VALUES(@id, @name, @role)", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@role", txtRole.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Saved user.");
                txtUserId.Clear(); txtFullName.Clear(); txtRole.Clear();
                txtUserId.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add user error: " + ex.Message);
            }
        }

        private void btnChooseImg_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All Files|*.*"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtImgPath.Text = ofd.FileName;
                TryPreviewImage(ofd.FileName);
            }
        }

        private void btnAddDish_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDishName.Text))
            {
                MessageBox.Show("Dish name required.");
                return;
            }
            if (!int.TryParse(txtDishUserId.Text.Trim(), out int idncc))
            {
                MessageBox.Show("Contributor ID (IDNCC) must be integer.");
                return;
            }

            string img = txtImgPath.Text.Trim();
            // Lưu path ảnh (tuyệt đối). Nếu muốn copy ảnh về thư mục app, bạn có thể thêm đoạn copy.
            try
            {
                using (var cn = new SQLiteConnection(ConnStr))
                {
                    cn.Open();
                    // ensure user exists
                    using (var check = new SQLiteCommand("SELECT COUNT(1) FROM NguoiDung WHERE IDNCC=@id", cn))
                    {
                        check.Parameters.AddWithValue("@id", idncc);
                        long c = (long)check.ExecuteScalar();
                        if (c == 0)
                        {
                            MessageBox.Show("Contributor not found. Please add user first.");
                            return;
                        }
                    }
                    using (var cmd = new SQLiteCommand(
                        "INSERT INTO MonAn(TenMonAn, HinhAnh, IDNCC) VALUES(@ten, @img, @id)", cn))
                    {
                        cmd.Parameters.AddWithValue("@ten", txtDishName.Text.Trim());
                        cmd.Parameters.AddWithValue("@img", img);
                        cmd.Parameters.AddWithValue("@id", idncc);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Saved dish.");
                txtDishName.Clear(); txtImgPath.Clear(); txtDishUserId.Clear();
                pictureBox.Image = null;
                LoadAll(); // refresh list
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add dish error: " + ex.Message);
            }
        }

        // ================== Query / Display ==================
        private void btnLoad_Click(object sender, EventArgs e) => LoadAll();

        private void LoadAll()
        {
            try
            {
                lvDishes.Items.Clear();
                using (var cn = new SQLiteConnection(ConnStr))
                {
                    cn.Open();
                    string sql =
@"SELECT m.IDMA, m.TenMonAn, n.HoVaTen, n.QuyenHan, m.HinhAnh
  FROM MonAn m
  JOIN NguoiDung n ON m.IDNCC = n.IDNCC
  ORDER BY m.IDMA DESC;";
                    using (var da = new SQLiteDataAdapter(sql, cn))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        foreach (DataRow r in dt.Rows)
                        {
                            var item = new ListViewItem(r["IDMA"].ToString());
                            item.SubItems.Add(r["TenMonAn"].ToString());
                            item.SubItems.Add(r["HoVaTen"].ToString());
                            item.SubItems.Add(r["QuyenHan"].ToString());
                            item.SubItems.Add(r["HinhAnh"].ToString());
                            lvDishes.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }

        private void lvDishes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDishes.SelectedItems.Count == 0) return;
            var it = lvDishes.SelectedItems[0];
            txtSelected.Text = $"{it.SubItems[1].Text} — {it.SubItems[2].Text}";
            TryPreviewImage(it.SubItems[4].Text);
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            try
            {
                using (var cn = new SQLiteConnection(ConnStr))
                {
                    cn.Open();
                    string sql =
@"SELECT m.TenMonAn, m.HinhAnh, n.HoVaTen
  FROM MonAn m
  JOIN NguoiDung n ON m.IDNCC = n.IDNCC
  ORDER BY RANDOM()
  LIMIT 1;";
                    using (var cmd = new SQLiteCommand(sql, cn))
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            string ten = rd.GetString(0);
                            string img = rd.IsDBNull(1) ? "" : rd.GetString(1);
                            string nguoi = rd.GetString(2);
                            txtSelected.Text = $"{ten} — {nguoi}";
                            TryPreviewImage(img);
                        }
                        else
                        {
                            MessageBox.Show("No dish found. Add some data first.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Random error: " + ex.Message);
            }
        }

        // ================== UI helpers ==================
        private void InitListView()
        {
            lvDishes.View = View.Details;
            lvDishes.FullRowSelect = true;
            lvDishes.Columns.Clear();
            lvDishes.Columns.Add("ID", 60);
            lvDishes.Columns.Add("Dish", 180);
            lvDishes.Columns.Add("Contributor", 160);
            lvDishes.Columns.Add("Role", 100);
            lvDishes.Columns.Add("ImagePath", 260);
        }

        private void TryPreviewImage(string path)
        {
            try
            {
                pictureBox.Image = null;
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    // tránh lock file: dùng stream copy vào memory
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        pictureBox.Image = Image.FromStream(fs);
                    }
                }
            }
            catch { /* ignore preview errors */ }
        }
    }
}
