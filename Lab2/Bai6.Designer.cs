namespace Lab2
{
    partial class Bai6
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpUsers = new System.Windows.Forms.GroupBox();
            this.btnInitDb = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.txtRole = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblUserId = new System.Windows.Forms.Label();

            this.grpDishes = new System.Windows.Forms.GroupBox();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.btnChooseImg = new System.Windows.Forms.Button();
            this.txtDishUserId = new System.Windows.Forms.TextBox();
            this.txtImgPath = new System.Windows.Forms.TextBox();
            this.txtDishName = new System.Windows.Forms.TextBox();
            this.lblDishUser = new System.Windows.Forms.Label();
            this.lblImg = new System.Windows.Forms.Label();
            this.lblDish = new System.Windows.Forms.Label();

            this.lvDishes = new System.Windows.Forms.ListView();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnRandom = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.txtSelected = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // Form
            this.ClientSize = new System.Drawing.Size(1150, 600);
            this.Name = "Bai6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài 06 – Hôm nay ăn gì? (SQLite)";

            // grpUsers
            this.grpUsers.Location = new System.Drawing.Point(16, 16);
            this.grpUsers.Name = "grpUsers";
            this.grpUsers.Size = new System.Drawing.Size(320, 210);
            this.grpUsers.Text = "NguoiDung";

            this.lblUserId.Location = new System.Drawing.Point(16, 28);
            this.lblUserId.AutoSize = true;
            this.lblUserId.Text = "IDNCC";
            this.txtUserId.Location = new System.Drawing.Point(100, 24);
            this.txtUserId.Size = new System.Drawing.Size(190, 22);

            this.lblFullName.Location = new System.Drawing.Point(16, 60);
            this.lblFullName.AutoSize = true;
            this.lblFullName.Text = "HoVaTen";
            this.txtFullName.Location = new System.Drawing.Point(100, 56);
            this.txtFullName.Size = new System.Drawing.Size(190, 22);

            this.lblRole.Location = new System.Drawing.Point(16, 92);
            this.lblRole.AutoSize = true;
            this.lblRole.Text = "QuyenHan";
            this.txtRole.Location = new System.Drawing.Point(100, 88);
            this.txtRole.Size = new System.Drawing.Size(190, 22);

            this.btnInitDb.Location = new System.Drawing.Point(19, 130);
            this.btnInitDb.Size = new System.Drawing.Size(120, 30);
            this.btnInitDb.Text = "Init DB";
            this.btnInitDb.Click += new System.EventHandler(this.btnInitDb_Click);

            this.btnAddUser.Location = new System.Drawing.Point(170, 130);
            this.btnAddUser.Size = new System.Drawing.Size(120, 30);
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            this.grpUsers.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblUserId, this.txtUserId, this.lblFullName, this.txtFullName,
                this.lblRole, this.txtRole, this.btnInitDb, this.btnAddUser
            });

            // grpDishes
            this.grpDishes.Location = new System.Drawing.Point(16, 240);
            this.grpDishes.Name = "grpDishes";
            this.grpDishes.Size = new System.Drawing.Size(320, 220);
            this.grpDishes.Text = "MonAn";

            this.lblDish.Location = new System.Drawing.Point(16, 30);
            this.lblDish.AutoSize = true;
            this.lblDish.Text = "TenMonAn";
            this.txtDishName.Location = new System.Drawing.Point(110, 26);
            this.txtDishName.Size = new System.Drawing.Size(180, 22);

            this.lblImg.Location = new System.Drawing.Point(16, 62);
            this.lblImg.AutoSize = true;
            this.lblImg.Text = "HinhAnh";
            this.txtImgPath.Location = new System.Drawing.Point(110, 58);
            this.txtImgPath.Size = new System.Drawing.Size(140, 22);
            this.btnChooseImg.Location = new System.Drawing.Point(260, 57);
            this.btnChooseImg.Size = new System.Drawing.Size(30, 24);
            this.btnChooseImg.Text = "...";
            this.btnChooseImg.Click += new System.EventHandler(this.btnChooseImg_Click);

            this.lblDishUser.Location = new System.Drawing.Point(16, 94);
            this.lblDishUser.AutoSize = true;
            this.lblDishUser.Text = "IDNCC";
            this.txtDishUserId.Location = new System.Drawing.Point(110, 90);
            this.txtDishUserId.Size = new System.Drawing.Size(180, 22);

            this.btnAddDish.Location = new System.Drawing.Point(110, 126);
            this.btnAddDish.Size = new System.Drawing.Size(120, 32);
            this.btnAddDish.Text = "Add Dish";
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);

            this.grpDishes.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblDish, this.txtDishName, this.lblImg, this.txtImgPath, this.btnChooseImg,
                this.lblDishUser, this.txtDishUserId, this.btnAddDish
            });

            // ListView
            this.lvDishes.Location = new System.Drawing.Point(360, 16);
            this.lvDishes.Size = new System.Drawing.Size(760, 280);
            this.lvDishes.FullRowSelect = true;
            this.lvDishes.HideSelection = false;
            this.lvDishes.SelectedIndexChanged += new System.EventHandler(this.lvDishes_SelectedIndexChanged);

            // Buttons Load/Random
            this.btnLoad.Location = new System.Drawing.Point(360, 308);
            this.btnLoad.Size = new System.Drawing.Size(140, 30);
            this.btnLoad.Text = "Load All";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            this.btnRandom.Location = new System.Drawing.Point(520, 308);
            this.btnRandom.Size = new System.Drawing.Size(160, 30);
            this.btnRandom.Text = "Pick Random Dish";
            this.btnRandom.Click += new System.EventHandler(this.btnRandom_Click);

            // PictureBox + selected text
            this.pictureBox.Location = new System.Drawing.Point(360, 350);
            this.pictureBox.Size = new System.Drawing.Size(300, 220);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.txtSelected.Location = new System.Drawing.Point(680, 350);
            this.txtSelected.Size = new System.Drawing.Size(440, 22);
            this.txtSelected.ReadOnly = true;

            // Add to form
            this.Controls.Add(this.grpUsers);
            this.Controls.Add(this.grpDishes);
            this.Controls.Add(this.lvDishes);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnRandom);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.txtSelected);

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpUsers;
        private System.Windows.Forms.Button btnInitDb;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblUserId;

        private System.Windows.Forms.GroupBox grpDishes;
        private System.Windows.Forms.Button btnAddDish;
        private System.Windows.Forms.Button btnChooseImg;
        private System.Windows.Forms.TextBox txtDishUserId;
        private System.Windows.Forms.TextBox txtImgPath;
        private System.Windows.Forms.TextBox txtDishName;
        private System.Windows.Forms.Label lblDishUser;
        private System.Windows.Forms.Label lblImg;
        private System.Windows.Forms.Label lblDish;

        private System.Windows.Forms.ListView lvDishes;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnRandom;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.TextBox txtSelected;
    }
}
