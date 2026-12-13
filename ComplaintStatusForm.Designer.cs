namespace ComplaintManagementSystem;
partial class ComplaintStatusForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        this.txtComplaintId = new System.Windows.Forms.TextBox();
            this.txtComplaintId.Name = "txtComplaintId";
            this.txtComplaintId.Width = 170;
this.txtStaffId = new System.Windows.Forms.TextBox();
            this.txtStaffId.Name = "txtStaffId";
            this.txtStaffId.Width = 170;
this.txtComments = new System.Windows.Forms.TextBox();
            this.txtComments.Name = "txtComments";
            this.txtComments.Width = 170;
this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Width = 170;
this.btnSave = new System.Windows.Forms.Button();
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Save";
            this.btnSave.AutoSize = true;
            this.btnSave.Padding = new System.Windows.Forms.Padding(8,4,8,4);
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
        this.Text = "Complaint Status";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Size = new System.Drawing.Size(1150, 720);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.BackColor = System.Drawing.Color.FromArgb(245,247,251);
        this.ResumeLayout(false);
    }
    internal System.Windows.Forms.TextBox txtComplaintId;
internal System.Windows.Forms.TextBox txtStaffId;
internal System.Windows.Forms.TextBox txtComments;
internal System.Windows.Forms.ComboBox cmbStatus;
internal System.Windows.Forms.Button btnSave;
internal System.Windows.Forms.Button btnBack;
internal System.Windows.Forms.DataGridView gridData;
}
