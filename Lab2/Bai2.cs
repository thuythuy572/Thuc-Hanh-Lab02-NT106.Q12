using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string content = "";
                    string filePath = ofd.FileName;
                    string fileName = ofd.SafeFileName;
                    long fileSize = 0;
                    //using sẽ tự đóng StreamReader và FileStream sau khi dùng xong,và bạn vẫn có thể lấy thông tin ngay trong block đó
                    //không bị lỗi "cannot access to closed file
                    using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        content = sr.ReadToEnd();
                        fileSize = fs.Length;
                    }

                    // Sau khi using đóng, ta đã có đủ thông tin
                    richTextBox1.Text = content;
                    txtFileName.Text = fileName;
                    txtURL.Text = filePath;
                    txtSize.Text = fileSize + " bytes";
                    txtLineCount.Text = content.Split('\n').Length.ToString();
                    txtWordCount.Text = content.Split(new char[] { ' ', '\n', '\r', '\t' },
                                          StringSplitOptions.RemoveEmptyEntries).Length.ToString();
                    txtCharCount.Text = content.Length.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message);
            }
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
