namespace Lab2
{
    partial class Bai5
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
            this.grpLeft = new System.Windows.Forms.GroupBox();
            this.btnSaveInput = new System.Windows.Forms.Button();
            this.btnCommitMovie = new System.Windows.Forms.Button();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.txtSold = new System.Windows.Forms.TextBox();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtMovie = new System.Windows.Forms.TextBox();
            this.lblSold = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblMovie = new System.Windows.Forms.Label();
            this.rtbPreview = new System.Windows.Forms.RichTextBox();
            this.grpRight = new System.Windows.Forms.GroupBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnExportOutput = new System.Windows.Forms.Button();
            this.btnLoadInput = new System.Windows.Forms.Button();
            this.dgvStats = new System.Windows.Forms.DataGridView();
            this.grpLeft.SuspendLayout();
            this.grpRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).BeginInit();
            this.SuspendLayout();
            // 
            // Bai5
            // 
            this.ClientSize = new System.Drawing.Size(1140, 560);
            this.Name = "Bai5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài 5 – Quản lý phòng vé (v2)";
            // 
            // grpLeft
            // 
            this.grpLeft.Controls.Add(this.btnSaveInput);
            this.grpLeft.Controls.Add(this.btnCommitMovie);
            this.grpLeft.Controls.Add(this.btnAddRoom);
            this.grpLeft.Controls.Add(this.txtSold);
            this.grpLeft.Controls.Add(this.txtCapacity);
            this.grpLeft.Controls.Add(this.txtRoom);
            this.grpLeft.Controls.Add(this.txtPrice);
            this.grpLeft.Controls.Add(this.txtMovie);
            this.grpLeft.Controls.Add(this.lblSold);
            this.grpLeft.Controls.Add(this.lblCapacity);
            this.grpLeft.Controls.Add(this.lblRoom);
            this.grpLeft.Controls.Add(this.lblPrice);
            this.grpLeft.Controls.Add(this.lblMovie);
            this.grpLeft.Location = new System.Drawing.Point(20, 18);
            this.grpLeft.Name = "grpLeft";
            this.grpLeft.Size = new System.Drawing.Size(320, 520);
            this.grpLeft.TabIndex = 0;
            this.grpLeft.TabStop = false;
            this.grpLeft.Text = "Create input5.txt";
            // 
            // Labels & TextBoxes (left)
            // 
            this.lblMovie.Location = new System.Drawing.Point(16, 30);
            this.lblMovie.Text = "Movie";
            this.lblMovie.AutoSize = true;
            this.txtMovie.Location = new System.Drawing.Point(20, 50);
            this.txtMovie.Size = new System.Drawing.Size(280, 22);

            this.lblPrice.Location = new System.Drawing.Point(16, 84);
            this.lblPrice.Text = "Base price";
            this.lblPrice.AutoSize = true;
            this.txtPrice.Location = new System.Drawing.Point(20, 104);
            this.txtPrice.Size = new System.Drawing.Size(180, 22);

            this.lblRoom.Location = new System.Drawing.Point(16, 146);
            this.lblRoom.Text = "Room";
            this.lblRoom.AutoSize = true;
            this.txtRoom.Location = new System.Drawing.Point(20, 166);
            this.txtRoom.Size = new System.Drawing.Size(180, 22);

            this.lblCapacity.Location = new System.Drawing.Point(16, 202);
            this.lblCapacity.Text = "Capacity";
            this.lblCapacity.AutoSize = true;
            this.txtCapacity.Location = new System.Drawing.Point(20, 222);
            this.txtCapacity.Size = new System.Drawing.Size(120, 22);

            this.lblSold.Location = new System.Drawing.Point(16, 258);
            this.lblSold.Text = "Sold";
            this.lblSold.AutoSize = true;
            this.txtSold.Location = new System.Drawing.Point(20, 278);
            this.txtSold.Size = new System.Drawing.Size(120, 22);

            this.btnAddRoom.Location = new System.Drawing.Point(20, 314);
            this.btnAddRoom.Size = new System.Drawing.Size(180, 32);
            this.btnAddRoom.Text = "Add room";
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);

            this.btnCommitMovie.Location = new System.Drawing.Point(20, 360);
            this.btnCommitMovie.Size = new System.Drawing.Size(180, 32);
            this.btnCommitMovie.Text = "Commit movie";
            this.btnCommitMovie.Click += new System.EventHandler(this.btnCommitMovie_Click);

            this.btnSaveInput.Location = new System.Drawing.Point(20, 406);
            this.btnSaveInput.Size = new System.Drawing.Size(220, 36);
            this.btnSaveInput.Text = "Save as input5.txt";
            this.btnSaveInput.Click += new System.EventHandler(this.btnSaveInput_Click);

            // 
            // rtbPreview
            // 
            this.rtbPreview.Location = new System.Drawing.Point(360, 18);
            this.rtbPreview.Name = "rtbPreview";
            this.rtbPreview.ReadOnly = true;
            this.rtbPreview.Size = new System.Drawing.Size(320, 520);
            this.rtbPreview.TabIndex = 1;
            this.rtbPreview.Text = "";

            // 
            // grpRight
            // 
            this.grpRight.Controls.Add(this.progressBar);
            this.grpRight.Controls.Add(this.btnExportOutput);
            this.grpRight.Controls.Add(this.btnLoadInput);
            this.grpRight.Controls.Add(this.dgvStats);
            this.grpRight.Location = new System.Drawing.Point(700, 18);
            this.grpRight.Name = "grpRight";
            this.grpRight.Size = new System.Drawing.Size(420, 520);
            this.grpRight.TabIndex = 2;
            this.grpRight.TabStop = false;
            this.grpRight.Text = "Statistics & Export";

            // 
            // dgvStats
            // 
            this.dgvStats.Location = new System.Drawing.Point(16, 64);
            this.dgvStats.Name = "dgvStats";
            this.dgvStats.Size = new System.Drawing.Size(388, 360);
            this.dgvStats.TabIndex = 0;
            this.dgvStats.ReadOnly = true;
            this.dgvStats.AllowUserToAddRows = false;
            this.dgvStats.AllowUserToDeleteRows = false;
            this.dgvStats.RowHeadersVisible = false;

            // 
            // btnLoadInput
            // 
            this.btnLoadInput.Location = new System.Drawing.Point(16, 24);
            this.btnLoadInput.Name = "btnLoadInput";
            this.btnLoadInput.Size = new System.Drawing.Size(160, 30);
            this.btnLoadInput.Text = "Load input5.txt";
            this.btnLoadInput.Click += new System.EventHandler(this.btnLoadInput_Click);

            // 
            // btnExportOutput
            // 
            this.btnExportOutput.Location = new System.Drawing.Point(192, 24);
            this.btnExportOutput.Name = "btnExportOutput";
            this.btnExportOutput.Size = new System.Drawing.Size(160, 30);
            this.btnExportOutput.Text = "Export output5.txt";
            this.btnExportOutput.Click += new System.EventHandler(this.btnExportOutput_Click);

            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(16, 442);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(388, 20);

            // 
            // Add controls to Form
            // 
            this.Controls.Add(this.grpLeft);
            this.Controls.Add(this.rtbPreview);
            this.Controls.Add(this.grpRight);

            this.grpLeft.ResumeLayout(false);
            this.grpLeft.PerformLayout();
            this.grpRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpLeft;
        private System.Windows.Forms.Button btnSaveInput;
        private System.Windows.Forms.Button btnCommitMovie;
        private System.Windows.Forms.Button btnAddRoom;
        private System.Windows.Forms.TextBox txtSold;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtMovie;
        private System.Windows.Forms.Label lblSold;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblMovie;

        private System.Windows.Forms.RichTextBox rtbPreview;

        private System.Windows.Forms.GroupBox grpRight;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button btnExportOutput;
        private System.Windows.Forms.Button btnLoadInput;
        private System.Windows.Forms.DataGridView dgvStats;
    }
}
