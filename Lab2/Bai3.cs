using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        // Xử lý sự kiện Đọc và Tính toán
        private void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string inputPath = ofd.FileName;
                    string[] lines = File.ReadAllLines(inputPath);

                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    sfd.FileName = "output3.txt";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        List<string> outputLines = new List<string>();

                        foreach (string line in lines)
                        {
                            if (string.IsNullOrWhiteSpace(line)) continue;

                            string expression = line.Trim();
                            double result = EvaluateExpression(expression);
                            string formatted = $"{expression} = {result}";
                            outputLines.Add(formatted);
                        }

                        File.WriteAllLines(sfd.FileName, outputLines);
                        MessageBox.Show("Đã ghi kết quả vào file output3.txt thành công!");
                        richTextBox1.Lines = outputLines.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xử lý file: " + ex.Message);
            }
        }

        // Nút thoát
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Hàm tính toán biểu thức thủ công
        private double EvaluateExpression(string expr)
        {
            try
            {
                return Evaluate(expr.Replace("–", "-")); // thay dấu – Unicode
            }
            catch
            {
                return double.NaN;
            }
        }

        // Triển khai bộ tính toán (recursive descent parser đơn giản)
        private int index;
        private string input;

        private double Evaluate(string s)
        {
            input = s;
            index = 0;
            return ParseExpression();
        }

        private double ParseExpression()
        {
            double x = ParseTerm();
            while (index < input.Length)
            {
                if (input[index] == '+')
                {
                    index++;
                    x += ParseTerm();
                }
                else if (input[index] == '-')
                {
                    index++;
                    x -= ParseTerm();
                }
                else break;
            }
            return x;
        }

        private double ParseTerm()
        {
            double x = ParseFactor();
            while (index < input.Length)
            {
                if (input[index] == '*')
                {
                    index++;
                    x *= ParseFactor();
                }
                else if (input[index] == '/')
                {
                    index++;
                    x /= ParseFactor();
                }
                else break;
            }
            return x;
        }

        private double ParseFactor()
        {
            while (index < input.Length && input[index] == ' ')
                index++;

            if (index < input.Length && input[index] == '(')
            {
                index++;
                double x = ParseExpression();
                index++; // bỏ dấu ')'
                return x;
            }

            string num = "";
            while (index < input.Length &&
                   (char.IsDigit(input[index]) || input[index] == '.'))
            {
                num += input[index++];
            }

            return double.Parse(num);
        }
    }
}
