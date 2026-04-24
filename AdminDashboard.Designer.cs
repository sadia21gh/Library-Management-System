
namespace LIBRARY_MANAGEMENT_SYSTEM
{
    partial class AdminDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.BooksToolStripMenuIte = new System.Windows.Forms.ToolStripMenuItem();
            this.addBooksToolStripMenuIte = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewBooksToolStripMenuIte = new System.Windows.Forms.ToolStripMenuItem();
            this.LibrariantoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AddLibrariantoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewLibrariantoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.StudentStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AddStudenttoolStripMIAdminD = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewStudenttoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.issueBooksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.retrunBooksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.issueReturnInformationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LogouttoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.RosyBrown;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BooksToolStripMenuIte,
            this.LibrariantoolStripMenuItem,
            this.StudentStripMenuItem,
            this.LogouttoolStripMenuItem});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
            this.menuStrip1.Size = new System.Drawing.Size(1054, 58);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // BooksToolStripMenuIte
            // 
            this.BooksToolStripMenuIte.AutoSize = false;
            this.BooksToolStripMenuIte.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addBooksToolStripMenuIte,
            this.ViewBooksToolStripMenuIte});
            this.BooksToolStripMenuIte.Image = ((System.Drawing.Image)(resources.GetObject("BooksToolStripMenuIte.Image")));
            this.BooksToolStripMenuIte.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.BooksToolStripMenuIte.Name = "BooksToolStripMenuIte";
            this.BooksToolStripMenuIte.Size = new System.Drawing.Size(220, 56);
            this.BooksToolStripMenuIte.Text = "Books";
            // 
            // addBooksToolStripMenuIte
            // 
            this.addBooksToolStripMenuIte.Image = global::LIBRARY_MANAGEMENT_SYSTEM.Properties.Resources.icons8_add_book_48;
            this.addBooksToolStripMenuIte.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.addBooksToolStripMenuIte.Name = "addBooksToolStripMenuIte";
            this.addBooksToolStripMenuIte.Size = new System.Drawing.Size(237, 56);
            this.addBooksToolStripMenuIte.Text = "Add Books";
            this.addBooksToolStripMenuIte.Click += new System.EventHandler(this.addBooksToolStripMenuIte_Click);
            // 
            // ViewBooksToolStripMenuIte
            // 
            this.ViewBooksToolStripMenuIte.Image = ((System.Drawing.Image)(resources.GetObject("ViewBooksToolStripMenuIte.Image")));
            this.ViewBooksToolStripMenuIte.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ViewBooksToolStripMenuIte.Name = "ViewBooksToolStripMenuIte";
            this.ViewBooksToolStripMenuIte.Size = new System.Drawing.Size(237, 56);
            this.ViewBooksToolStripMenuIte.Text = "View Books Info";
            this.ViewBooksToolStripMenuIte.Click += new System.EventHandler(this.ViewBooksToolStripMenuIte_Click);
            // 
            // LibrariantoolStripMenuItem
            // 
            this.LibrariantoolStripMenuItem.AutoSize = false;
            this.LibrariantoolStripMenuItem.BackColor = System.Drawing.Color.RosyBrown;
            this.LibrariantoolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddLibrariantoolStripMenuItem,
            this.ViewLibrariantoolStripMenuItem});
            this.LibrariantoolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("LibrariantoolStripMenuItem.Image")));
            this.LibrariantoolStripMenuItem.Name = "LibrariantoolStripMenuItem";
            this.LibrariantoolStripMenuItem.Size = new System.Drawing.Size(220, 54);
            this.LibrariantoolStripMenuItem.Text = "Librarian";
            // 
            // AddLibrariantoolStripMenuItem
            // 
            this.AddLibrariantoolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("AddLibrariantoolStripMenuItem.Image")));
            this.AddLibrariantoolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.AddLibrariantoolStripMenuItem.Name = "AddLibrariantoolStripMenuItem";
            this.AddLibrariantoolStripMenuItem.Size = new System.Drawing.Size(266, 56);
            this.AddLibrariantoolStripMenuItem.Text = "Add Librarian";
            this.AddLibrariantoolStripMenuItem.Click += new System.EventHandler(this.AddLibrariantoolStripMenuItem_Click);
            // 
            // ViewLibrariantoolStripMenuItem
            // 
            this.ViewLibrariantoolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ViewLibrariantoolStripMenuItem.Image")));
            this.ViewLibrariantoolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ViewLibrariantoolStripMenuItem.Name = "ViewLibrariantoolStripMenuItem";
            this.ViewLibrariantoolStripMenuItem.Size = new System.Drawing.Size(266, 56);
            this.ViewLibrariantoolStripMenuItem.Text = "View Librarians Info";
            this.ViewLibrariantoolStripMenuItem.Click += new System.EventHandler(this.ViewLibrariantoolStripMenuItem_Click);
            // 
            // StudentStripMenuItem
            // 
            this.StudentStripMenuItem.AutoSize = false;
            this.StudentStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddStudenttoolStripMIAdminD,
            this.ViewStudenttoolStripMenuItem,
            this.issueBooksToolStripMenuItem,
            this.retrunBooksToolStripMenuItem,
            this.issueReturnInformationToolStripMenuItem});
            this.StudentStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("StudentStripMenuItem.Image")));
            this.StudentStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.StudentStripMenuItem.Name = "StudentStripMenuItem";
            this.StudentStripMenuItem.Size = new System.Drawing.Size(182, 54);
            this.StudentStripMenuItem.Text = "Student";
            // 
            // AddStudenttoolStripMIAdminD
            // 
            this.AddStudenttoolStripMIAdminD.AutoSize = false;
            this.AddStudenttoolStripMIAdminD.Image = ((System.Drawing.Image)(resources.GetObject("AddStudenttoolStripMIAdminD.Image")));
            this.AddStudenttoolStripMIAdminD.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.AddStudenttoolStripMIAdminD.Name = "AddStudenttoolStripMIAdminD";
            this.AddStudenttoolStripMIAdminD.Size = new System.Drawing.Size(296, 60);
            this.AddStudenttoolStripMIAdminD.Text = "Add Student Info";
            this.AddStudenttoolStripMIAdminD.Click += new System.EventHandler(this.AddStudenttoolStripMIAdminD_Click);
            // 
            // ViewStudenttoolStripMenuItem
            // 
            this.ViewStudenttoolStripMenuItem.AutoSize = false;
            this.ViewStudenttoolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ViewStudenttoolStripMenuItem.Image")));
            this.ViewStudenttoolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ViewStudenttoolStripMenuItem.Name = "ViewStudenttoolStripMenuItem";
            this.ViewStudenttoolStripMenuItem.Size = new System.Drawing.Size(296, 60);
            this.ViewStudenttoolStripMenuItem.Text = "View Student Info";
            this.ViewStudenttoolStripMenuItem.Click += new System.EventHandler(this.ViewStudenttoolStripMenuItem_Click);
            // 
            // issueBooksToolStripMenuItem
            // 
            this.issueBooksToolStripMenuItem.AutoSize = false;
            this.issueBooksToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("issueBooksToolStripMenuItem.Image")));
            this.issueBooksToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.issueBooksToolStripMenuItem.Name = "issueBooksToolStripMenuItem";
            this.issueBooksToolStripMenuItem.Size = new System.Drawing.Size(296, 60);
            this.issueBooksToolStripMenuItem.Text = "Issue Books";
            this.issueBooksToolStripMenuItem.Click += new System.EventHandler(this.issueBooksToolStripMenuItem_Click);
            // 
            // retrunBooksToolStripMenuItem
            // 
            this.retrunBooksToolStripMenuItem.AutoSize = false;
            this.retrunBooksToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("retrunBooksToolStripMenuItem.Image")));
            this.retrunBooksToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.retrunBooksToolStripMenuItem.Name = "retrunBooksToolStripMenuItem";
            this.retrunBooksToolStripMenuItem.Size = new System.Drawing.Size(296, 60);
            this.retrunBooksToolStripMenuItem.Text = "Retrun Books";
            this.retrunBooksToolStripMenuItem.Click += new System.EventHandler(this.retrunBooksToolStripMenuItem_Click);
            // 
            // issueReturnInformationToolStripMenuItem
            // 
            this.issueReturnInformationToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("issueReturnInformationToolStripMenuItem.Image")));
            this.issueReturnInformationToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.issueReturnInformationToolStripMenuItem.Name = "issueReturnInformationToolStripMenuItem";
            this.issueReturnInformationToolStripMenuItem.Size = new System.Drawing.Size(299, 56);
            this.issueReturnInformationToolStripMenuItem.Text = "IssueReturn Information";
            this.issueReturnInformationToolStripMenuItem.Click += new System.EventHandler(this.issueReturnInformationToolStripMenuItem_Click);
            // 
            // LogouttoolStripMenuItem
            // 
            this.LogouttoolStripMenuItem.AutoSize = false;
            this.LogouttoolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("LogouttoolStripMenuItem.Image")));
            this.LogouttoolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.LogouttoolStripMenuItem.Name = "LogouttoolStripMenuItem";
            this.LogouttoolStripMenuItem.Size = new System.Drawing.Size(220, 54);
            this.LogouttoolStripMenuItem.Text = "Log out";
            this.LogouttoolStripMenuItem.Click += new System.EventHandler(this.LogouttoolStripMenuItem_Click);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1054, 442);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AdminDashboard";
            this.Text = "AdminDashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem BooksToolStripMenuIte;
        private System.Windows.Forms.ToolStripMenuItem addBooksToolStripMenuIte;
        private System.Windows.Forms.ToolStripMenuItem ViewBooksToolStripMenuIte;
        private System.Windows.Forms.ToolStripMenuItem LibrariantoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AddLibrariantoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ViewLibrariantoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem StudentStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AddStudenttoolStripMIAdminD;
        private System.Windows.Forms.ToolStripMenuItem ViewStudenttoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem LogouttoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem issueBooksToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem retrunBooksToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem issueReturnInformationToolStripMenuItem;
    }
}

