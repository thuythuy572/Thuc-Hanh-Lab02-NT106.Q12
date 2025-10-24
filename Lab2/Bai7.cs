using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
            LoadDrives();
        }

        // ===== Load all drives as roots =====
        private void LoadDrives()
        {
            tv.Nodes.Clear();
            foreach (var d in DriveInfo.GetDrives())
            {
                var n = new TreeNode($"{d.Name}") { Tag = d.RootDirectory };
                n.Nodes.Add(new TreeNode("...")); // placeholder for lazy-load
                tv.Nodes.Add(n);
            }
        }

        // ===== Lazy load on expand =====
        private void tv_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "...")
            {
                e.Node.Nodes.Clear();
                TryPopulate(e.Node);
            }
        }

        private void TryPopulate(TreeNode dirNode)
        {
            if (!(dirNode.Tag is DirectoryInfo dir)) return;

            try
            {
                // directories
                foreach (var sub in dir.GetDirectories())
                {
                    // skip system/hidden when cannot access
                    if ((sub.Attributes & (FileAttributes.System | FileAttributes.Hidden)) != 0) continue;

                    var dn = new TreeNode(sub.Name) { Tag = sub };
                    dn.Nodes.Add(new TreeNode("..."));
                    dirNode.Nodes.Add(dn);
                }
                // files
                foreach (var f in dir.GetFiles())
                {
                    if ((f.Attributes & FileAttributes.Hidden) != 0) continue;
                    var fn = new TreeNode(f.Name) { Tag = f };
                    dirNode.Nodes.Add(fn);
                }
            }
            catch { /* ignore folders without permission */ }
        }

        // ===== Double-click: expand/collapse folder =====
        private void tv_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node?.Tag is DirectoryInfo)
            {
                if (!e.Node.IsExpanded) e.Node.Expand();
                else e.Node.Collapse();
            }
        }

        // ===== Select node: show file content or path =====
        private void tv_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is FileInfo fi)
            {
                ShowFile(fi);
            }
            else if (e.Node?.Tag is DirectoryInfo di)
            {
                // show directory path
                ShowInfo($"Folder: {di.FullName}");
            }
            else
            {
                ClearView();
            }
        }

        // ===== Render helpers =====
        private void ShowFile(FileInfo fi)
        {
            lblPath.Text = $"{fi.FullName}  |  {fi.Length:n0} bytes";
            var ext = fi.Extension.ToLowerInvariant();

            // image?
            string[] img = { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff" };
            if (img.Contains(ext))
            {
                using (var fs = new FileStream(fi.FullName, FileMode.Open, FileAccess.Read))
                {
                    // avoid file locking by loading via stream to memory
                    pic.Image = Image.FromStream(fs);
                }
                pic.Visible = true;
                rtb.Visible = false;
                return;
            }

            // text?
            string[] txt = { ".txt", ".csv", ".log", ".xml", ".json", ".ini", ".cs", ".md" };
            if (txt.Contains(ext))
            {
                string content;
                try
                {
                    content = File.ReadAllText(fi.FullName);  // default encoding ok for lab
                }
                catch (Exception ex)
                {
                    content = "Cannot read text file: " + ex.Message;
                }
                rtb.Text = content;
                rtb.Visible = true;
                pic.Visible = false;
                return;
            }

            // other types -> show basic info
            ShowInfo($"File: {fi.FullName}\nSize: {fi.Length:n0} bytes\nType: {ext}");
        }

        private void ShowInfo(string s)
        {
            rtb.Text = s;
            rtb.Visible = true;
            pic.Visible = false;
            lblPath.Text = s.Split('\n')[0];
        }

        private void ClearView()
        {
            rtb.Clear();
            pic.Image = null;
            lblPath.Text = "";
        }
    }
}
