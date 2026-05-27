using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Lab27
{
    public partial class Form1 : Form
    {
        private string currentPath = "";



        public Form1()
        {
            InitializeComponent();
            LoadDrives();
        }

        //  DRIVES
        private void LoadDrives()
        {
            tvFileSystem.Nodes.Clear();
            lvProperties.Items.Clear();

            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive;
                node.ImageIndex = 0;
                node.SelectedImageIndex = 0;
                if (drive.IsReady)
                    node.Nodes.Add(new TreeNode("..."));
                tvFileSystem.Nodes.Add(node);
            }
        }

        private void ShowDriveProperties(DriveInfo drive)
        {
            lvProperties.Items.Clear();
            lvProperties.Groups.Clear();

            ListViewGroup grp = new ListViewGroup("Властивості диску: " + drive.Name);
            lvProperties.Groups.Add(grp);

            AddProp(grp, "Назва", drive.Name);
            AddProp(grp, "Тип", drive.DriveType.ToString());
            AddProp(grp, "Готовий", drive.IsReady ? "Так" : "Ні");

            if (drive.IsReady)
            {
                AddProp(grp, "Файлова система", drive.DriveFormat);
                AddProp(grp, "Мітка тому", drive.VolumeLabel);
                AddProp(grp, "Загальний розмір", FormatBytes(drive.TotalSize));
                AddProp(grp, "Вільне місце", FormatBytes(drive.TotalFreeSpace));
                AddProp(grp, "Доступне місце", FormatBytes(drive.AvailableFreeSpace));
                AddProp(grp, "Кореневий каталог", drive.RootDirectory.FullName);
                int pct = drive.TotalSize > 0 ? (int)((drive.TotalSize - drive.TotalFreeSpace) * 100L / drive.TotalSize) : 0;
                statusLabel.Text = string.Format("Диск {0}  |  Зайнято: {1}%  |  Вільно: {2} з {3}",
                    drive.Name, pct, FormatBytes(drive.TotalFreeSpace), FormatBytes(drive.TotalSize));
            }
            else
            {
                statusLabel.Text = "Диск " + drive.Name + " не готовий";
            }
        }

        //  TREE
        private void tvFileSystem_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            if (node.Nodes.Count == 1 && node.Nodes[0].Text == "...")
            {
                node.Nodes.Clear();
                string path = GetNodePath(node);
                PopulateTreeNode(node, path);
            }
        }

        private void PopulateTreeNode(TreeNode parentNode, string path)
        {
            try
            {
                string dirFilter = txtDirFilter.Text.Trim();
                string[] dirs = Directory.GetDirectories(path);
                foreach (string dir in dirs)
                {
                    string name = Path.GetFileName(dir);
                    if (!string.IsNullOrEmpty(dirFilter) &&
                        name.IndexOf(dirFilter, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    TreeNode node = new TreeNode(name);
                    node.Tag = new DirectoryInfo(dir);
                    node.ImageIndex = 1;
                    node.SelectedImageIndex = 2;
                    node.Nodes.Add(new TreeNode("..."));
                    parentNode.Nodes.Add(node);
                }
            }
            catch { }
        }

        private string GetNodePath(TreeNode node)
        {
            if (node.Tag is DriveInfo)
                return ((DriveInfo)node.Tag).RootDirectory.FullName;
            if (node.Tag is DirectoryInfo)
                return ((DirectoryInfo)node.Tag).FullName;
            return "";
        }

        private void tvFileSystem_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            lvFiles.Items.Clear();
            pictureBox.Image = null;
            txtFileContent.Clear();

            if (node.Tag is DriveInfo)
            {
                DriveInfo drive = (DriveInfo)node.Tag;
                currentPath = drive.IsReady ? drive.RootDirectory.FullName : "";
                ShowDriveProperties(drive);
                if (drive.IsReady) LoadFiles(currentPath);
            }
            else if (node.Tag is DirectoryInfo)
            {
                DirectoryInfo dir = (DirectoryInfo)node.Tag;
                currentPath = dir.FullName;
                ShowDirectoryProperties(dir);
                LoadFiles(currentPath);
            }
        }

        //  DIRECTORY PROPERTIES
        private void ShowDirectoryProperties(DirectoryInfo dir)
        {
            lvProperties.Items.Clear();
            lvProperties.Groups.Clear();

            ListViewGroup grp = new ListViewGroup("Властивості каталогу");
            lvProperties.Groups.Add(grp);

            AddProp(grp, "Назва", dir.Name);
            AddProp(grp, "Повний шлях", dir.FullName);
            AddProp(grp, "Існує", dir.Exists ? "Так" : "Ні");
            AddProp(grp, "Кореневий каталог", dir.Root.FullName);
            AddProp(grp, "Батьківський каталог", dir.Parent != null ? dir.Parent.FullName : "—");
            AddProp(grp, "Час створення", dir.CreationTime.ToString("dd.MM.yyyy HH:mm:ss"));
            AddProp(grp, "Останній доступ", dir.LastAccessTime.ToString("dd.MM.yyyy HH:mm:ss"));
            AddProp(grp, "Остання зміна", dir.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss"));

            ListViewGroup secGrp = new ListViewGroup("Атрибути безпеки");
            lvProperties.Groups.Add(secGrp);
            try
            {
                DirectorySecurity sec = dir.GetAccessControl();
                foreach (FileSystemAccessRule rule in sec.GetAccessRules(true, true, typeof(NTAccount)))
                {
                    string t = rule.AccessControlType == AccessControlType.Allow ? "Дозволено" : "Заборонено";
                    AddProp(secGrp, rule.IdentityReference.Value, t + ": " + rule.FileSystemRights.ToString());
                }
            }
            catch { AddProp(secGrp, "Безпека", "Немає доступу"); }

            int fc = 0, dc = 0;
            try { fc = Directory.GetFiles(dir.FullName).Length; } catch { }
            try { dc = Directory.GetDirectories(dir.FullName).Length; } catch { }

            ListViewGroup sg = new ListViewGroup("Статистика");
            lvProperties.Groups.Add(sg);
            AddProp(sg, "Файлів", fc.ToString());
            AddProp(sg, "Підкаталогів", dc.ToString());

            statusLabel.Text = string.Format("{0}  |  Файлів: {1}  |  Підкаталогів: {2}", dir.FullName, fc, dc);
        }

        //  FILE LIST
        private void LoadFiles(string path)
        {
            lvFiles.Items.Clear();
            string pattern = string.IsNullOrWhiteSpace(txtFileFilter.Text) || txtFileFilter.Text == "*"
                ? "*" : txtFileFilter.Text.Trim();
            try
            {
                FileInfo[] files = new DirectoryInfo(path).GetFiles(pattern);
                foreach (FileInfo fi in files)
                {
                    ListViewItem item = new ListViewItem(fi.Name);
                    item.SubItems.Add(FormatBytes(fi.Length));
                    item.SubItems.Add(fi.Extension);
                    item.SubItems.Add(fi.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    item.Tag = fi;

                    string ext = fi.Extension.ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif")
                        item.ImageIndex = 3;
                    else if (ext == ".exe" || ext == ".dll")
                        item.ImageIndex = 5;
                    else
                        item.ImageIndex = 4;

                    lvFiles.Items.Add(item);
                }
                statusLabel.Text = string.Format("{0}  |  Файлів: {1}", path, files.Length);
            }
            catch (Exception ex) { statusLabel.Text = "Помилка: " + ex.Message; }
        }

        //  FILE SELECTION
        private void lvFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0) return;
            FileInfo fi = lvFiles.SelectedItems[0].Tag as FileInfo;
            if (fi == null) return;
            ShowFileProperties(fi);
            PreviewFile(fi);
        }

        private void ShowFileProperties(FileInfo fi)
        {
            lvProperties.Items.Clear();
            lvProperties.Groups.Clear();

            ListViewGroup grp = new ListViewGroup("Властивості файлу");
            lvProperties.Groups.Add(grp);

            AddProp(grp, "Назва", fi.Name);
            AddProp(grp, "Розширення", fi.Extension);
            AddProp(grp, "Повний шлях", fi.FullName);
            AddProp(grp, "Розмір", FormatBytes(fi.Length));
            AddProp(grp, "Каталог", fi.DirectoryName ?? "");
            AddProp(grp, "Час створення", fi.CreationTime.ToString("dd.MM.yyyy HH:mm:ss"));
            AddProp(grp, "Останній доступ", fi.LastAccessTime.ToString("dd.MM.yyyy HH:mm:ss"));
            AddProp(grp, "Остання зміна", fi.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss"));
            AddProp(grp, "Тільки читання", fi.IsReadOnly ? "Так" : "Ні");
            AddProp(grp, "Атрибути", fi.Attributes.ToString());

            ListViewGroup secGrp = new ListViewGroup("Атрибути безпеки");
            lvProperties.Groups.Add(secGrp);
            try
            {
                FileSecurity sec = fi.GetAccessControl();
                foreach (FileSystemAccessRule rule in sec.GetAccessRules(true, true, typeof(NTAccount)))
                {
                    string t = rule.AccessControlType == AccessControlType.Allow ? "Дозволено" : "Заборонено";
                    AddProp(secGrp, rule.IdentityReference.Value, t + ": " + rule.FileSystemRights.ToString());
                }
            }
            catch { AddProp(secGrp, "Безпека", "Немає доступу"); }

            statusLabel.Text = string.Format("{0}  |  {1}", fi.FullName, FormatBytes(fi.Length));
        }

        private void PreviewFile(FileInfo fi)
        {
            pictureBox.Image = null;
            txtFileContent.Clear();

            string ext = fi.Extension.ToLower();
            string[] imgExts = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".ico", ".tiff" };
            string[] txtExts = { ".txt", ".log", ".cs", ".xml", ".json", ".html", ".htm", ".css", ".js", ".ini", ".bat" };

            bool isImg = Array.IndexOf(imgExts, ext) >= 0;
            bool isTxt = Array.IndexOf(txtExts, ext) >= 0;

            if (isImg)
            {
                tabPreview.SelectedTab = tabImage;
                try
                {
                    using (FileStream stream = new FileStream(fi.FullName, FileMode.Open, FileAccess.Read))
                        pictureBox.Image = Image.FromStream(stream);
                }
                catch (Exception ex)
                {
                    txtFileContent.Text = "Помилка відображення: " + ex.Message;
                    tabPreview.SelectedTab = tabText;
                }
            }
            else if (isTxt)
            {
                tabPreview.SelectedTab = tabText;
                try
                {
                    if (fi.Length < 1048576)
                        txtFileContent.Text = File.ReadAllText(fi.FullName);
                    else
                        txtFileContent.Text = "[Файл занадто великий для перегляду]";
                }
                catch (Exception ex) { txtFileContent.Text = "Помилка читання: " + ex.Message; }
            }
            else
            {
                tabPreview.SelectedTab = tabText;
                txtFileContent.Text = "Перегляд недоступний для файлів типу '" + ext + "'";
            }
        }

        //  FILTERS & REFRESH
        private void btnApplyFileFilter_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentPath)) LoadFiles(currentPath);
        }

        private void btnApplyDirFilter_Click(object sender, EventArgs e)
        {
            TreeNode node = tvFileSystem.SelectedNode;
            if (node == null) return;
            node.Nodes.Clear();
            node.Nodes.Add(new TreeNode("..."));
            node.Collapse();
            node.Expand();
        }

        private void btnClearFileFilter_Click(object sender, EventArgs e)
        {
            txtFileFilter.Text = "*";
            if (!string.IsNullOrEmpty(currentPath)) LoadFiles(currentPath);
        }

        private void btnClearDirFilter_Click(object sender, EventArgs e)
        {
            txtDirFilter.Clear();
            btnApplyDirFilter_Click(sender, e);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDrives();
            statusLabel.Text = "Оновлено";
        }

        //  HELPERS
        private void AddProp(ListViewGroup g, string key, string value)
        {
            ListViewItem item = new ListViewItem(key);
            item.SubItems.Add(value);
            item.Group = g;
            lvProperties.Items.Add(item);
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes >= 1073741824L) return string.Format("{0:F2} ГБ", bytes / 1073741824.0);
            if (bytes >= 1048576L) return string.Format("{0:F2} МБ", bytes / 1048576.0);
            if (bytes >= 1024L) return string.Format("{0:F2} КБ", bytes / 1024.0);
            return bytes + " Б";
        }
    }
}