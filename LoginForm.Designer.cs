namespace ComplaintManagementSystem;
partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Width = 170;
this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Width = 170;
this.btnLogin = new System.Windows.Forms.Button();
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Text = "Login";
            this.btnLogin.AutoSize = true;
            this.btnLogin.Padding = new System.Windows.Forms.Padding(8,4,8,4);
        this.SuspendLayout();
        this.Text = "Complaint Management System - Login";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Size = new System.Drawing.Size(520, 420);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.BackColor = System.Drawing.Color.FromArgb(245,247,251);
        this.ResumeLayout(false);
    }
    internal System.Windows.Forms.TextBox txtUsername;
internal System.Windows.Forms.TextBox txtPassword;
internal System.Windows.Forms.Button btnLogin;
}
