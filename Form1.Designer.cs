namespace Lab27
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitLeft;
        private System.Windows.Forms.SplitContainer splitRight;
        private System.Windows.Forms.TreeView tvFileSystem;
        private System.Windows.Forms.ListView lvProperties;
        private System.Windows.Forms.ListView lvFiles;
        private System.Windows.Forms.TabControl tabPreview;
        private System.Windows.Forms.TabPage tabImage;
        private System.Windows.Forms.TabPage tabText;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.RichTextBox txtFileContent;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnRefresh;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel panelDirFilter;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.TextBox txtFileFilter;
        private System.Windows.Forms.TextBox txtDirFilter;
        private System.Windows.Forms.Button btnApplyFileFilter;
        private System.Windows.Forms.Button btnApplyDirFilter;
        private System.Windows.Forms.Button btnClearFileFilter;
        private System.Windows.Forms.Button btnClearDirFilter;
        private System.Windows.Forms.ImageList imageList;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            imageList = new System.Windows.Forms.ImageList(components);
            imageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            imageList.ImageSize = new System.Drawing.Size(16, 16);
            imageList.Images.Add(MakeIcon(System.Drawing.Color.SteelBlue));   // 0 drive
            imageList.Images.Add(MakeIcon(System.Drawing.Color.Gold));         // 1 folder
            imageList.Images.Add(MakeIcon(System.Drawing.Color.Orange));       // 2 folder open
            imageList.Images.Add(MakeIcon(System.Drawing.Color.MediumOrchid));// 3 image
            imageList.Images.Add(MakeIcon(System.Drawing.Color.SeaGreen));    // 4 text
            imageList.Images.Add(MakeIcon(System.Drawing.Color.Tomato));       // 5 exe

            // ToolStrip
            toolStrip = new System.Windows.Forms.ToolStrip();
            toolStrip.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            btnRefresh = new System.Windows.Forms.ToolStripButton();
            btnRefresh.Text = "Оновити диски";
            btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            toolStrip.Items.Add(btnRefresh);

            // StatusStrip
            statusStrip = new System.Windows.Forms.StatusStrip();
            statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            statusLabel.Text = "Готово";
            statusLabel.Spring = true;
            statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            statusStrip.Items.Add(statusLabel);

            // Dir filter panel
            panelDirFilter = new System.Windows.Forms.Panel();
            panelDirFilter.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelDirFilter.Height = 32;
            panelDirFilter.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            System.Windows.Forms.Label lblDirFilter = new System.Windows.Forms.Label();
            lblDirFilter.Text = "Фільтр каталогів:";
            lblDirFilter.AutoSize = true;
            lblDirFilter.Location = new System.Drawing.Point(2, 8);

            txtDirFilter = new System.Windows.Forms.TextBox();
            txtDirFilter.Location = new System.Drawing.Point(115, 5);
            txtDirFilter.Width = 80;

            btnApplyDirFilter = new System.Windows.Forms.Button();
            btnApplyDirFilter.Text = "OK";
            btnApplyDirFilter.Location = new System.Drawing.Point(200, 4);
            btnApplyDirFilter.Size = new System.Drawing.Size(30, 23);
            btnApplyDirFilter.Click += new System.EventHandler(this.btnApplyDirFilter_Click);

            btnClearDirFilter = new System.Windows.Forms.Button();
            btnClearDirFilter.Text = "X";
            btnClearDirFilter.Location = new System.Drawing.Point(234, 4);
            btnClearDirFilter.Size = new System.Drawing.Size(24, 23);
            btnClearDirFilter.Click += new System.EventHandler(this.btnClearDirFilter_Click);

            panelDirFilter.Controls.Add(lblDirFilter);
            panelDirFilter.Controls.Add(txtDirFilter);
            panelDirFilter.Controls.Add(btnApplyDirFilter);
            panelDirFilter.Controls.Add(btnClearDirFilter);

            // TreeView
            tvFileSystem = new System.Windows.Forms.TreeView();
            tvFileSystem.Dock = System.Windows.Forms.DockStyle.Fill;
            tvFileSystem.ImageList = imageList;
            tvFileSystem.Font = new System.Drawing.Font("Segoe UI", 9f);
            tvFileSystem.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.tvFileSystem_BeforeExpand);
            tvFileSystem.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvFileSystem_AfterSelect);

            System.Windows.Forms.Panel panelTree = new System.Windows.Forms.Panel();
            panelTree.Dock = System.Windows.Forms.DockStyle.Fill;
            panelTree.Controls.Add(tvFileSystem);
            panelTree.Controls.Add(panelDirFilter);

            // File filter panel
            panelFilters = new System.Windows.Forms.Panel();
            panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            panelFilters.Height = 32;
            panelFilters.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            System.Windows.Forms.Label lblFileFilter = new System.Windows.Forms.Label();
            lblFileFilter.Text = "Фільтр файлів:";
            lblFileFilter.AutoSize = true;
            lblFileFilter.Location = new System.Drawing.Point(2, 8);

            txtFileFilter = new System.Windows.Forms.TextBox();
            txtFileFilter.Location = new System.Drawing.Point(100, 5);
            txtFileFilter.Width = 100;
            txtFileFilter.Text = "*";

            btnApplyFileFilter = new System.Windows.Forms.Button();
            btnApplyFileFilter.Text = "OK";
            btnApplyFileFilter.Location = new System.Drawing.Point(205, 4);
            btnApplyFileFilter.Size = new System.Drawing.Size(30, 23);
            btnApplyFileFilter.Click += new System.EventHandler(this.btnApplyFileFilter_Click);

            btnClearFileFilter = new System.Windows.Forms.Button();
            btnClearFileFilter.Text = "X";
            btnClearFileFilter.Location = new System.Drawing.Point(239, 4);
            btnClearFileFilter.Size = new System.Drawing.Size(24, 23);
            btnClearFileFilter.Click += new System.EventHandler(this.btnClearFileFilter_Click);

            panelFilters.Controls.Add(lblFileFilter);
            panelFilters.Controls.Add(txtFileFilter);
            panelFilters.Controls.Add(btnApplyFileFilter);
            panelFilters.Controls.Add(btnClearFileFilter);

            // ListView files
            lvFiles = new System.Windows.Forms.ListView();
            lvFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            lvFiles.View = System.Windows.Forms.View.Details;
            lvFiles.FullRowSelect = true;
            lvFiles.GridLines = true;
            lvFiles.SmallImageList = imageList;
            lvFiles.Font = new System.Drawing.Font("Segoe UI", 9f);
            lvFiles.Columns.Add("Назва файлу", 200);
            lvFiles.Columns.Add("Розмір", 80, System.Windows.Forms.HorizontalAlignment.Right);
            lvFiles.Columns.Add("Тип", 60);
            lvFiles.Columns.Add("Змінено", 130);
            lvFiles.SelectedIndexChanged += new System.EventHandler(this.lvFiles_SelectedIndexChanged);

            System.Windows.Forms.Panel panelFiles = new System.Windows.Forms.Panel();
            panelFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            panelFiles.Controls.Add(lvFiles);
            panelFiles.Controls.Add(panelFilters);

            // ListView properties
            lvProperties = new System.Windows.Forms.ListView();
            lvProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            lvProperties.View = System.Windows.Forms.View.Details;
            lvProperties.FullRowSelect = true;
            lvProperties.GridLines = true;
            lvProperties.ShowGroups = true;
            lvProperties.Font = new System.Drawing.Font("Segoe UI", 9f);
            lvProperties.Columns.Add("Властивість", 160);
            lvProperties.Columns.Add("Значення", 300);

            // Preview tabs
            tabPreview = new System.Windows.Forms.TabControl();
            tabPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            tabPreview.Font = new System.Drawing.Font("Segoe UI", 9f);

            tabImage = new System.Windows.Forms.TabPage("Зображення");
            pictureBox = new System.Windows.Forms.PictureBox();
            pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            tabImage.Controls.Add(pictureBox);

            tabText = new System.Windows.Forms.TabPage("Текст");
            txtFileContent = new System.Windows.Forms.RichTextBox();
            txtFileContent.Dock = System.Windows.Forms.DockStyle.Fill;
            txtFileContent.ReadOnly = true;
            txtFileContent.Font = new System.Drawing.Font("Consolas", 9f);
            txtFileContent.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            txtFileContent.ForeColor = System.Drawing.Color.FromArgb(212, 212, 212);
            txtFileContent.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            tabText.Controls.Add(txtFileContent);

            tabPreview.TabPages.Add(tabImage);
            tabPreview.TabPages.Add(tabText);

            // Splits
            splitRight = new System.Windows.Forms.SplitContainer();
            splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
            splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            splitRight.SplitterDistance = 260;
            splitRight.Panel1.Controls.Add(lvProperties);
            splitRight.Panel2.Controls.Add(tabPreview);

            splitLeft = new System.Windows.Forms.SplitContainer();
            splitLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            splitLeft.SplitterDistance = 340;
            splitLeft.Panel1.Controls.Add(panelFiles);
            splitLeft.Panel2.Controls.Add(splitRight);

            splitMain = new System.Windows.Forms.SplitContainer();
            splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            splitMain.SplitterDistance = 260;
            splitMain.Panel1.Controls.Add(panelTree);
            splitMain.Panel2.Controls.Add(splitLeft);

            // Form
            this.Text = "Файловий менеджер - Лаб. 27";
            this.Size = new System.Drawing.Size(1100, 680);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(splitMain);
            this.Controls.Add(toolStrip);
            this.Controls.Add(statusStrip);
        }

        private System.Drawing.Image MakeIcon(System.Drawing.Color color)
        {
            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(16, 16);
            using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
            {
                g.Clear(System.Drawing.Color.Transparent);
                using (System.Drawing.SolidBrush brush = new System.Drawing.SolidBrush(color))
                    g.FillRectangle(brush, 1, 1, 14, 14);
                using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(80, 80, 80)))
                    g.DrawRectangle(pen, 1, 1, 13, 13);
            }
            return bmp;
        }
    }
}