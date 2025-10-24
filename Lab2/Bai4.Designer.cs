namespace Lab2
{
    partial class Bai4
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnWriteInput = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtNameL = new System.Windows.Forms.TextBox();
            this.txtIdL = new System.Windows.Forms.TextBox();
            this.txtPhoneL = new System.Windows.Forms.TextBox();
            this.txtC1L = new System.Windows.Forms.TextBox();
            this.txtC2L = new System.Windows.Forms.TextBox();
            this.txtC3L = new System.Windows.Forms.TextBox();
            this.lblNameL = new System.Windows.Forms.Label();
            this.lblIdL = new System.Windows.Forms.Label();
            this.lblPhoneL = new System.Windows.Forms.Label();
            this.lblC1L = new System.Windows.Forms.Label();
            this.lblC2L = new System.Windows.Forms.Label();
            this.lblC3L = new System.Windows.Forms.Label();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.btnReadAndCompute = new System.Windows.Forms.Button();
            this.txtNameR = new System.Windows.Forms.TextBox();
            this.txtIdR = new System.Windows.Forms.TextBox();
            this.txtPhoneR = new System.Windows.Forms.TextBox();
            this.txtC1R = new System.Windows.Forms.TextBox();
            this.txtC2R = new System.Windows.Forms.TextBox();
            this.txtC3R = new System.Windows.Forms.TextBox();
            this.txtAvgR = new System.Windows.Forms.TextBox();
            this.lblNameR = new System.Windows.Forms.Label();
            this.lblIdR = new System.Windows.Forms.Label();
            this.lblPhoneR = new System.Windows.Forms.Label();
            this.lblC1R = new System.Windows.Forms.Label();
            this.lblC2R = new System.Windows.Forms.Label();
            this.lblC3R = new System.Windows.Forms.Label();
            this.lblAvgR = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Form
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "Bai4";
            this.Text = "Bài 4 - JsonSerializer (Students)";
            // 
            // Left column layout helpers (manual)
            // 
            int Lx = 20, Ly = 20, W = 240, H = 28, gap = 8;

            // btnWriteInput
            this.btnWriteInput.Location = new System.Drawing.Point(Lx, Ly);
            this.btnWriteInput.Name = "btnWriteInput";
            this.btnWriteInput.Size = new System.Drawing.Size(W, 35);
            this.btnWriteInput.Text = "Write to a File (output4.txt)";
            this.btnWriteInput.UseVisualStyleBackColor = true;
            this.btnWriteInput.Click += new System.EventHandler(this.btnWriteInput_Click);

            // lblNameL + txtNameL
            this.lblNameL.AutoSize = true;
            this.lblNameL.Location = new System.Drawing.Point(Lx, Ly + 50);
            this.lblNameL.Name = "lblNameL";
            this.lblNameL.Text = "Name";
            this.txtNameL.Location = new System.Drawing.Point(Lx, this.lblNameL.Bottom + 3);
            this.txtNameL.Name = "txtNameL";
            this.txtNameL.Size = new System.Drawing.Size(W, H);

            // lblIdL + txtIdL
            this.lblIdL.AutoSize = true;
            this.lblIdL.Location = new System.Drawing.Point(Lx, this.txtNameL.Bottom + 12);
            this.lblIdL.Name = "lblIdL";
            this.lblIdL.Text = "ID (MSSV)";
            this.txtIdL.Location = new System.Drawing.Point(Lx, this.lblIdL.Bottom + 3);
            this.txtIdL.Name = "txtIdL";
            this.txtIdL.Size = new System.Drawing.Size(W, H);

            // lblPhoneL + txtPhoneL
            this.lblPhoneL.AutoSize = true;
            this.lblPhoneL.Location = new System.Drawing.Point(Lx, this.txtIdL.Bottom + 12);
            this.lblPhoneL.Name = "lblPhoneL";
            this.lblPhoneL.Text = "Phone";
            this.txtPhoneL.Location = new System.Drawing.Point(Lx, this.lblPhoneL.Bottom + 3);
            this.txtPhoneL.Name = "txtPhoneL";
            this.txtPhoneL.Size = new System.Drawing.Size(W, H);

            // lblC1L + txtC1L
            this.lblC1L.AutoSize = true;
            this.lblC1L.Location = new System.Drawing.Point(Lx, this.txtPhoneL.Bottom + 12);
            this.lblC1L.Name = "lblC1L";
            this.lblC1L.Text = "Course 1";
            this.txtC1L.Location = new System.Drawing.Point(Lx, this.lblC1L.Bottom + 3);
            this.txtC1L.Name = "txtC1L";
            this.txtC1L.Size = new System.Drawing.Size(W, H);

            // lblC2L + txtC2L
            this.lblC2L.AutoSize = true;
            this.lblC2L.Location = new System.Drawing.Point(Lx, this.txtC1L.Bottom + 12);
            this.lblC2L.Name = "lblC2L";
            this.lblC2L.Text = "Course 2";
            this.txtC2L.Location = new System.Drawing.Point(Lx, this.lblC2L.Bottom + 3);
            this.txtC2L.Name = "txtC2L";
            this.txtC2L.Size = new System.Drawing.Size(W, H);

            // lblC3L + txtC3L
            this.lblC3L.AutoSize = true;
            this.lblC3L.Location = new System.Drawing.Point(Lx, this.txtC2L.Bottom + 12);
            this.lblC3L.Name = "lblC3L";
            this.lblC3L.Text = "Course 3";
            this.txtC3L.Location = new System.Drawing.Point(Lx, this.lblC3L.Bottom + 3);
            this.txtC3L.Name = "txtC3L";
            this.txtC3L.Size = new System.Drawing.Size(W, H);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(Lx, this.txtC3L.Bottom + 16);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(W, 35);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // rtbLog (middle)
            this.rtbLog.Location = new System.Drawing.Point(300, 20);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.Size = new System.Drawing.Size(300, 480);
            this.rtbLog.ReadOnly = true;

            // Right column base
            int Rx = 620, Ry = 20;

            // btnReadAndCompute
            this.btnReadAndCompute.Location = new System.Drawing.Point(Rx, Ry);
            this.btnReadAndCompute.Name = "btnReadAndCompute";
            this.btnReadAndCompute.Size = new System.Drawing.Size(300, 35);
            this.btnReadAndCompute.Text = "Button to read a File (input4.txt)";
            this.btnReadAndCompute.UseVisualStyleBackColor = true;
            this.btnReadAndCompute.Click += new System.EventHandler(this.btnReadAndCompute_Click);

            // Name R
            this.lblNameR.AutoSize = true;
            this.lblNameR.Location = new System.Drawing.Point(Rx, Ry + 50);
            this.lblNameR.Name = "lblNameR";
            this.lblNameR.Text = "Name";
            this.txtNameR.Location = new System.Drawing.Point(Rx, this.lblNameR.Bottom + 3);
            this.txtNameR.Name = "txtNameR";
            this.txtNameR.ReadOnly = true;
            this.txtNameR.Size = new System.Drawing.Size(300, H);

            // ID R
            this.lblIdR.AutoSize = true;
            this.lblIdR.Location = new System.Drawing.Point(Rx, this.txtNameR.Bottom + 12);
            this.lblIdR.Name = "lblIdR";
            this.lblIdR.Text = "ID";
            this.txtIdR.Location = new System.Drawing.Point(Rx, this.lblIdR.Bottom + 3);
            this.txtIdR.Name = "txtIdR";
            this.txtIdR.ReadOnly = true;
            this.txtIdR.Size = new System.Drawing.Size(300, H);

            // Phone R
            this.lblPhoneR.AutoSize = true;
            this.lblPhoneR.Location = new System.Drawing.Point(Rx, this.txtIdR.Bottom + 12);
            this.lblPhoneR.Name = "lblPhoneR";
            this.lblPhoneR.Text = "Phone";
            this.txtPhoneR.Location = new System.Drawing.Point(Rx, this.lblPhoneR.Bottom + 3);
            this.txtPhoneR.Name = "txtPhoneR";
            this.txtPhoneR.ReadOnly = true;
            this.txtPhoneR.Size = new System.Drawing.Size(300, H);

            // Course1 R
            this.lblC1R.AutoSize = true;
            this.lblC1R.Location = new System.Drawing.Point(Rx, this.txtPhoneR.Bottom + 12);
            this.lblC1R.Name = "lblC1R";
            this.lblC1R.Text = "Course 1";
            this.txtC1R.Location = new System.Drawing.Point(Rx, this.lblC1R.Bottom + 3);
            this.txtC1R.Name = "txtC1R";
            this.txtC1R.ReadOnly = true;
            this.txtC1R.Size = new System.Drawing.Size(300, H);

            // Course2 R
            this.lblC2R.AutoSize = true;
            this.lblC2R.Location = new System.Drawing.Point(Rx, this.txtC1R.Bottom + 12);
            this.lblC2R.Name = "lblC2R";
            this.lblC2R.Text = "Course 2";
            this.txtC2R.Location = new System.Drawing.Point(Rx, this.lblC2R.Bottom + 3);
            this.txtC2R.Name = "txtC2R";
            this.txtC2R.ReadOnly = true;
            this.txtC2R.Size = new System.Drawing.Size(300, H);

            // Course3 R
            this.lblC3R.AutoSize = true;
            this.lblC3R.Location = new System.Drawing.Point(Rx, this.txtC2R.Bottom + 12);
            this.lblC3R.Name = "lblC3R";
            this.lblC3R.Text = "Course 3";
            this.txtC3R.Location = new System.Drawing.Point(Rx, this.lblC3R.Bottom + 3);
            this.txtC3R.Name = "txtC3R";
            this.txtC3R.ReadOnly = true;
            this.txtC3R.Size = new System.Drawing.Size(300, H);

            // Average R
            this.lblAvgR.AutoSize = true;
            this.lblAvgR.Location = new System.Drawing.Point(Rx, this.txtC3R.Bottom + 12);
            this.lblAvgR.Name = "lblAvgR";
            this.lblAvgR.Text = "Average";
            this.txtAvgR.Location = new System.Drawing.Point(Rx, this.lblAvgR.Bottom + 3);
            this.txtAvgR.Name = "txtAvgR";
            this.txtAvgR.ReadOnly = true;
            this.txtAvgR.Size = new System.Drawing.Size(300, H);

            // Pagination
            this.btnBack.Location = new System.Drawing.Point(Rx, this.txtAvgR.Bottom + 18);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(80, 32);
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.lblPage.AutoSize = true;
            this.lblPage.Location = new System.Drawing.Point(Rx + 120, this.txtAvgR.Bottom + 25);
            this.lblPage.Name = "lblPage";
            this.lblPage.Text = "0 / 0";

            this.btnNext.Location = new System.Drawing.Point(Rx + 220, this.txtAvgR.Bottom + 18);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(80, 32);
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            // Add controls to form
            this.Controls.Add(this.btnWriteInput);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtNameL);
            this.Controls.Add(this.txtIdL);
            this.Controls.Add(this.txtPhoneL);
            this.Controls.Add(this.txtC1L);
            this.Controls.Add(this.txtC2L);
            this.Controls.Add(this.txtC3L);
            this.Controls.Add(this.lblNameL);
            this.Controls.Add(this.lblIdL);
            this.Controls.Add(this.lblPhoneL);
            this.Controls.Add(this.lblC1L);
            this.Controls.Add(this.lblC2L);
            this.Controls.Add(this.lblC3L);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.btnReadAndCompute);
            this.Controls.Add(this.txtNameR);
            this.Controls.Add(this.txtIdR);
            this.Controls.Add(this.txtPhoneR);
            this.Controls.Add(this.txtC1R);
            this.Controls.Add(this.txtC2R);
            this.Controls.Add(this.txtC3R);
            this.Controls.Add(this.txtAvgR);
            this.Controls.Add(this.lblNameR);
            this.Controls.Add(this.lblIdR);
            this.Controls.Add(this.lblPhoneR);
            this.Controls.Add(this.lblC1R);
            this.Controls.Add(this.lblC2R);
            this.Controls.Add(this.lblC3R);
            this.Controls.Add(this.lblAvgR);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lblPage);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnWriteInput;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtNameL;
        private System.Windows.Forms.TextBox txtIdL;
        private System.Windows.Forms.TextBox txtPhoneL;
        private System.Windows.Forms.TextBox txtC1L;
        private System.Windows.Forms.TextBox txtC2L;
        private System.Windows.Forms.TextBox txtC3L;
        private System.Windows.Forms.Label lblNameL;
        private System.Windows.Forms.Label lblIdL;
        private System.Windows.Forms.Label lblPhoneL;
        private System.Windows.Forms.Label lblC1L;
        private System.Windows.Forms.Label lblC2L;
        private System.Windows.Forms.Label lblC3L;

        private System.Windows.Forms.RichTextBox rtbLog;

        private System.Windows.Forms.Button btnReadAndCompute;
        private System.Windows.Forms.TextBox txtNameR;
        private System.Windows.Forms.TextBox txtIdR;
        private System.Windows.Forms.TextBox txtPhoneR;
        private System.Windows.Forms.TextBox txtC1R;
        private System.Windows.Forms.TextBox txtC2R;
        private System.Windows.Forms.TextBox txtC3R;
        private System.Windows.Forms.TextBox txtAvgR;
        private System.Windows.Forms.Label lblNameR;
        private System.Windows.Forms.Label lblIdR;
        private System.Windows.Forms.Label lblPhoneR;
        private System.Windows.Forms.Label lblC1R;
        private System.Windows.Forms.Label lblC2R;
        private System.Windows.Forms.Label lblC3R;
        private System.Windows.Forms.Label lblAvgR;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPage;
    }
}
