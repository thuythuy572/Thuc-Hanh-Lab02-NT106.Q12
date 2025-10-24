using System;
using System.IO;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        // Nút ĐỌC FILE
        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Đọc toàn bộ nội dung file
                    string content = File.ReadAllText(ofd.FileName);
                    richTextBox1.Text = content;  // Hiển thị nội dung file
                    MessageBox.Show("Đọc file thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message);
            }
        }

        // Nút GHI FILE
        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                sfd.FileName = "output1.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Lấy nội dung hiện tại, chuyển sang chữ in hoa
                    string upperContent = richTextBox1.Text.ToUpper();

                    // Ghi ra file mới
                    File.WriteAllText(sfd.FileName, upperContent);
                    MessageBox.Show("Đã ghi file thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ghi file: " + ex.Message);
            }
        }
    }
}
