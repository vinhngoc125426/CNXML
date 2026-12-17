namespace QuanLyCuaHangTraiCay.Forms
{
    partial class frmQuanLyXML
    {
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.ProgressBar progress;
        private System.Windows.Forms.Panel footer;

        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.title = new System.Windows.Forms.Label();
            this.status = new System.Windows.Forms.Label();
            this.progress = new System.Windows.Forms.ProgressBar();
            this.footer = new System.Windows.Forms.Panel();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            this.title.Dock = System.Windows.Forms.DockStyle.Top;
            this.title.Height = 60;
            this.title.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.title.BackColor = System.Drawing.Color.FromArgb(25, 83, 127);
            this.title.ForeColor = System.Drawing.Color.White;
            this.title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.title.Text = "FRUIT STORE    /    Trung tâm quản lý XML";
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Padding = new System.Drawing.Point(14, 9);
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.AutoEllipsis = true;
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.status.Text = "Sẵn sàng";
            this.progress.Dock = System.Windows.Forms.DockStyle.Right;
            this.progress.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progress.Visible = false;
            this.footer.Controls.Add(this.status);
            this.footer.Controls.Add(this.progress);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Height = 40;
            this.footer.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(239, 245, 250);
            this.ForeColor = System.Drawing.Color.FromArgb(24, 60, 86);
            this.ClientSize = new System.Drawing.Size(1130, 695);
            this.MinimumSize = new System.Drawing.Size(820, 530);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Trung tâm quản lý XML · Fruit Store";
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.title);
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
