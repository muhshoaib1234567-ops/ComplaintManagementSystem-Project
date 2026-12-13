
namespace ComplaintManagementSystem;

partial class UserManagementForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.txtId = new System.Windows.Forms.TextBox();
        this.txtName = new System.Windows.Forms.TextBox();
        this.txtExtra1 = new System.Windows.Forms.TextBox();
        this.txtExtra2 = new System.Windows.Forms.TextBox();
        this.txtExtra3 = new System.Windows.Forms.TextBox();
        this.txtExtra4 = new System.Windows.Forms.TextBox();

        this.cmbChoice1 = new System.Windows.Forms.ComboBox();
        this.cmbChoice2 = new System.Windows.Forms.ComboBox();

        this.txtSearch = new System.Windows.Forms.TextBox();

        this.btnAdd = new System.Windows.Forms.Button();
        this.btnUpdate = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnSearch = new System.Windows.Forms.Button();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();
        this.btnBack = new System.Windows.Forms.Button();

        this.gridData = new System.Windows.Forms.DataGridView();

        this.SuspendLayout();

        // User ID
        this.txtId.Location = new System.Drawing.Point(150, 30);
        this.txtId.Size = new System.Drawing.Size(200, 25);

        // Name
        this.txtName.Location = new System.Drawing.Point(150, 75);
        this.txtName.Size = new System.Drawing.Size(200, 25);

        // Extra fields
        this.txtExtra1.Location = new System.Drawing.Point(150, 120);
        this.txtExtra1.Size = new System.Drawing.Size(200, 25);

        this.txtExtra2.Location = new System.Drawing.Point(150, 165);
        this.txtExtra2.Size = new System.Drawing.Size(200, 25);

        this.txtExtra3.Location = new System.Drawing.Point(450, 30);
        this.txtExtra3.Size = new System.Drawing.Size(200, 25);

        this.txtExtra4.Location = new System.Drawing.Point(450, 75);
        this.txtExtra4.Size = new System.Drawing.Size(200, 25);

        // Choice 1
        this.cmbChoice1.Location = new System.Drawing.Point(450, 120);
        this.cmbChoice1.Size = new System.Drawing.Size(200, 25);
        this.cmbChoice1.DropDownStyle =
            System.Windows.Forms.ComboBoxStyle.DropDownList;

        // Choice 2
        this.cmbChoice2.Location = new System.Drawing.Point(450, 165);
        this.cmbChoice2.Size = new System.Drawing.Size(200, 25);
        this.cmbChoice2.DropDownStyle =
            System.Windows.Forms.ComboBoxStyle.DropDownList;

        // Search
        this.txtSearch.Location = new System.Drawing.Point(150, 220);
        this.txtSearch.Size = new System.Drawing.Size(250, 25);

        // Buttons
        this.btnAdd.Text = "Add";
        this.btnAdd.Location = new System.Drawing.Point(30, 280);
        this.btnAdd.Size = new System.Drawing.Size(90, 35);

        this.btnUpdate.Text = "Update";
        this.btnUpdate.Location = new System.Drawing.Point(130, 280);
        this.btnUpdate.Size = new System.Drawing.Size(90, 35);

        this.btnDelete.Text = "Delete";
        this.btnDelete.Location = new System.Drawing.Point(230, 280);
        this.btnDelete.Size = new System.Drawing.Size(90, 35);

        this.btnSearch.Text = "Search";
        this.btnSearch.Location = new System.Drawing.Point(420, 215);
        this.btnSearch.Size = new System.Drawing.Size(90, 35);

        this.btnRefresh.Text = "Refresh";
        this.btnRefresh.Location = new System.Drawing.Point(330, 280);
        this.btnRefresh.Size = new System.Drawing.Size(90, 35);

        this.btnClear.Text = "Clear";
        this.btnClear.Location = new System.Drawing.Point(430, 280);
        this.btnClear.Size = new System.Drawing.Size(90, 35);

        this.btnBack.Text = "Back";
        this.btnBack.Location = new System.Drawing.Point(530, 280);
        this.btnBack.Size = new System.Drawing.Size(90, 35);

        // DataGridView
        this.gridData.Location = new System.Drawing.Point(20, 350);
        this.gridData.Size = new System.Drawing.Size(1080, 300);
        this.gridData.ReadOnly = true;
        this.gridData.AllowUserToAddRows = false;
        this.gridData.SelectionMode =
            System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridData.MultiSelect = false;
        this.gridData.AutoSizeColumnsMode =
            System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.gridData.BackgroundColor = System.Drawing.Color.White;
        this.gridData.RowHeadersVisible = false;

        // Add all controls to form
        this.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            txtId, txtName,
            txtExtra1, txtExtra2, txtExtra3, txtExtra4,
            cmbChoice1, cmbChoice2,
            txtSearch,
            btnAdd, btnUpdate, btnDelete,
            btnSearch, btnRefresh, btnClear, btnBack,
            gridData
        });

        // Form settings
        this.Text = "User Management";
        this.StartPosition =
            System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Size = new System.Drawing.Size(1150, 720);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.BackColor = System.Drawing.Color.FromArgb(245, 247, 251);

        this.ResumeLayout(false);
    }

    internal System.Windows.Forms.TextBox txtId;
    internal System.Windows.Forms.TextBox txtName;
    internal System.Windows.Forms.TextBox txtExtra1;
    internal System.Windows.Forms.TextBox txtExtra2;
    internal System.Windows.Forms.TextBox txtExtra3;
    internal System.Windows.Forms.TextBox txtExtra4;

    internal System.Windows.Forms.ComboBox cmbChoice1;
    internal System.Windows.Forms.ComboBox cmbChoice2;

    internal System.Windows.Forms.TextBox txtSearch;

    internal System.Windows.Forms.Button btnAdd;
    internal System.Windows.Forms.Button btnUpdate;
    internal System.Windows.Forms.Button btnDelete;
    internal System.Windows.Forms.Button btnSearch;
    internal System.Windows.Forms.Button btnRefresh;
    internal System.Windows.Forms.Button btnClear;
    internal System.Windows.Forms.Button btnBack;

    internal System.Windows.Forms.DataGridView gridData;
}
