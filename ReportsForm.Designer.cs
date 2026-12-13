namespace ComplaintManagementSystem;
partial class ReportsForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        this.cmbReport = new System.Windows.Forms.ComboBox();
            this.cmbReport.Name = "cmbReport";
            this.cmbReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReport.Width = 170;
this.btnView = new System.Windows.Forms.Button();
            this.btnView.Name = "btnView";
            this.btnView.Text = "View";
            this.btnView.AutoSize = true;
            this.btnView.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnBack = new System.Windows.Forms.Button();
            this.btnBack.Name = "btnBack";
            this.btnBack.Text = "Back";
            this.btnBack.AutoSize = true;
            this.btnBack.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.gridData = new System.Windows.Forms.DataGridView();
            this.gridData.Name = "gridData";
            this.gridData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridData.ReadOnly = true;
            this.gridData.AllowUserToAddRows = false;
            this.gridData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridData.MultiSelect = false;
            this.gridData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridData.BackgroundColor = System.Drawing.Color.White;
            this.gridData.RowHeadersVisible = false;
        this.SuspendLayout();
        this.Text = "Reports";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Size = new System.Drawing.Size(1150, 720);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.BackColor = System.Drawing.Color.FromArgb(245,247,251);
        this.ResumeLayout(false);
    }
    internal System.Windows.Forms.ComboBox cmbReport;
internal System.Windows.Forms.Button btnView;
internal System.Windows.Forms.Button btnBack;
internal System.Windows.Forms.DataGridView gridData;
}
