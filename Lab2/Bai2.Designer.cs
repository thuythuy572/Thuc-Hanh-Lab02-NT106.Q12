namespace Lab2
{
    partial class Bai2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnRead = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.txtURL = new System.Windows.Forms.TextBox();
            this.txtLineCount = new System.Windows.Forms.TextBox();
            this.txtWordCount = new System.Windows.Forms.TextBox();
            this.txtCharCount = new System.Windows.Forms.TextBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.lblFileName = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblURL = new System.Windows.Forms.Label();
            this.lblLineCount = new System.Windows.Forms.Label();
            this.lblWordCount = new System.Windows.Forms.Label();
            this.lblCharCount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnRead
            // 
            this.btnRead.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnRead.Location = new System.Drawing.Point(50, 20);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(300, 40);
            this.btnRead.TabIndex = 0;
            this.btnRead.Text = "Read from File";
            this.btnRead.UseVisualStyleBackColor = false;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Lime;
            this.btnExit.Location = new System.Drawing.Point(50, 360);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(300, 40);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(160, 80);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(190, 22);
            this.txtFileName.TabIndex = 2;
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(160, 110);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(190, 22);
            this.txtSize.TabIndex = 3;
            // 
            // txtURL
            // 
            this.txtURL.Location = new System.Drawing.Point(160, 140);
            this.txtURL.Name = "txtURL";
            this.txtURL.Size = new System.Drawing.Size(190, 22);
            this.txtURL.TabIndex = 4;
            // 
            // txtLineCount
            // 
            this.txtLineCount.Location = new System.Drawing.Point(160, 170);
            this.txtLineCount.Name = "txtLineCount";
            this.txtLineCount.Size = new System.Drawing.Size(190, 22);
            this.txtLineCount.TabIndex = 5;
            // 
            // txtWordCount
            // 
            this.txtWordCount.Location = new System.Drawing.Point(160, 200);
            this.txtWordCount.Name = "txtWordCount";
            this.txtWordCount.Size = new System.Drawing.Size(190, 22);
            this.txtWordCount.TabIndex = 6;
            // 
            // txtCharCount
            // 
            this.txtCharCount.Location = new System.Drawing.Point(160, 230);
            this.txtCharCount.Name = "txtCharCount";
            this.txtCharCount.Size = new System.Drawing.Size(190, 22);
            this.txtCharCount.TabIndex = 7;
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.richTextBox1.ForeColor = System.Drawing.Color.White;
            this.richTextBox1.Location = new System.Drawing.Point(400, 20);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(450, 380);
            this.richTextBox1.TabIndex = 8;
            this.richTextBox1.Text = "";
            // 
            // Labels
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.ForeColor = System.Drawing.Color.Blue;
            this.lblFileName.Location = new System.Drawing.Point(60, 83);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Text = "File name";

            this.lblSize.AutoSize = true;
            this.lblSize.ForeColor = System.Drawing.Color.Blue;
            this.lblSize.Location = new System.Drawing.Point(60, 113);
            this.lblSize.Text = "Size";

            this.lblURL.AutoSize = true;
            this.lblURL.ForeColor = System.Drawing.Color.Blue;
            this.lblURL.Location = new System.Drawing.Point(60, 143);
            this.lblURL.Text = "URL";

            this.lblLineCount.AutoSize = true;
            this.lblLineCount.ForeColor = System.Drawing.Color.Blue;
            this.lblLineCount.Location = new System.Drawing.Point(60, 173);
            this.lblLineCount.Text = "Line count";

            this.lblWordCount.AutoSize = true;
            this.lblWordCount.ForeColor = System.Drawing.Color.Blue;
            this.lblWordCount.Location = new System.Drawing.Point(60, 203);
            this.lblWordCount.Text = "Words count";

            this.lblCharCount.AutoSize = true;
            this.lblCharCount.ForeColor = System.Drawing.Color.Blue;
            this.lblCharCount.Location = new System.Drawing.Point(60, 233);
            this.lblCharCount.Text = "Character count";
            // 
            // Bai2
            // 
            this.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.ClientSize = new System.Drawing.Size(880, 420);
            this.Controls.Add(this.lblFileName);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblURL);
            this.Controls.Add(this.lblLineCount);
            this.Controls.Add(this.lblWordCount);
            this.Controls.Add(this.lblCharCount);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.txtURL);
            this.Controls.Add(this.txtLineCount);
            this.Controls.Add(this.txtWordCount);
            this.Controls.Add(this.txtCharCount);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRead);
            this.Name = "Bai2";
            this.Text = "Bai2";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.TextBox txtURL;
        private System.Windows.Forms.TextBox txtLineCount;
        private System.Windows.Forms.TextBox txtWordCount;
        private System.Windows.Forms.TextBox txtCharCount;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblURL;
        private System.Windows.Forms.Label lblLineCount;
        private System.Windows.Forms.Label lblWordCount;
        private System.Windows.Forms.Label lblCharCount;
    }
}
