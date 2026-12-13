namespace ComplaintManagementSystem;
partial class DashboardForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        this.btnUsers = new System.Windows.Forms.Button();
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Text = "Users";
            this.btnUsers.AutoSize = true;
            this.btnUsers.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnStaff = new System.Windows.Forms.Button();
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Text = "Staff";
            this.btnStaff.AutoSize = true;
            this.btnStaff.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnComplaints = new System.Windows.Forms.Button();
            this.btnComplaints.Name = "btnComplaints";
            this.btnComplaints.Text = "Complaints";
            this.btnComplaints.AutoSize = true;
            this.btnComplaints.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnAssignment = new System.Windows.Forms.Button();
            this.btnAssignment.Name = "btnAssignment";
            this.btnAssignment.Text = "Assignment";
            this.btnAssignment.AutoSize = true;
            this.btnAssignment.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnStatus = new System.Windows.Forms.Button();
            this.btnStatus.Name = "btnStatus";
            this.btnStatus.Text = "Status";
            this.btnStatus.AutoSize = true;
            this.btnStatus.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnHistory = new System.Windows.Forms.Button();
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Text = "History";
            this.btnHistory.AutoSize = true;
            this.btnHistory.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnReports = new System.Windows.Forms.Button();
            this.btnReports.Name = "btnReports";
            this.btnReports.Text = "Reports";
            this.btnReports.AutoSize = true;
            this.btnReports.Padding = new System.Windows.Forms.Padding(8,4,8,4);
this.btnLogout = new System.Windows.Forms.Button();
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Text = "Logout";
            this.btnLogout.AutoSize = true;
            this.btnLogout.Padding = new System.Windows.Forms.Padding(8,4,8,4);
        this.SuspendLayout();
        this.Text = "Complaint Management System - Dashboard";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Size = new System.Drawing.Size(1100, 700);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.BackColor = System.Drawing.Color.FromArgb(245,247,251);
        this.ResumeLayout(false);
    }
    internal System.Windows.Forms.Button btnUsers;
internal System.Windows.Forms.Button btnStaff;
internal System.Windows.Forms.Button btnComplaints;
internal System.Windows.Forms.Button btnAssignment;
internal System.Windows.Forms.Button btnStatus;
internal System.Windows.Forms.Button btnHistory;
internal System.Windows.Forms.Button btnReports;
internal System.Windows.Forms.Button btnLogout;
}
