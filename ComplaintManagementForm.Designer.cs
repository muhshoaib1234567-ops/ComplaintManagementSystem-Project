namespace ComplaintManagementSystem;
partial class ComplaintManagementForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if(disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.Text = "Complaint Management";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.ClientSize = new System.Drawing.Size(1150, 740);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.ResumeLayout(false);
    }
}
