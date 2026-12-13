using Microsoft.Data.SqlClient;
using System.Data;
namespace ComplaintManagementSystem;
public partial class ComplaintAssignmentForm : Form
{
 public ComplaintAssignmentForm(){InitializeComponent(); AddLabel("Complaint ID",txtComplaintId,20,20);AddLabel("Staff ID",txtStaffId,220,20);btnAssign.Text="Assign";btnAssign.SetBounds(420,42,100,30);btnBack.Text="Back";btnBack.SetBounds(540,42,100,30);Controls.AddRange(new Control[]{txtComplaintId,txtStaffId,btnAssign,btnBack,gridData}); gridData.Dock = DockStyle.None; gridData.SetBounds(20,100,1050,500);gridData.DataSource=Db.GetTable("SELECT ComplaintID,Title,StaffID,Priority,Status FROM Complaint");btnAssign.Click+=(_,_)=>{try{Db.Execute("UPDATE Complaint SET StaffID=@s,Status='Assigned' WHERE ComplaintID=@c",Db.P("@s",int.Parse(txtStaffId.Text)),Db.P("@c",int.Parse(txtComplaintId.Text)));gridData.DataSource=Db.GetTable("SELECT ComplaintID,Title,StaffID,Priority,Status FROM Complaint");MessageBox.Show("Complaint assigned.");}catch(Exception ex){MessageBox.Show(ex.Message);}};btnBack.Click+=(_,_)=>Close();}
 private void AddLabel(string t,TextBox b,int x,int y){Controls.Add(new Label{Text=t,Location=new Point(x,y),AutoSize=true});b.SetBounds(x,y+22,170,28);}
}

public partial class ComplaintStatusForm : Form
{
    public ComplaintStatusForm()
    {
        InitializeComponent();

        Text = "Complaint Status";
        Size = new Size(1150, 650);
        MinimumSize = new Size(950, 550);

        SuspendLayout();

        // Complaint ID
        Label lblComplaint = new Label
        {
            Text = "Complaint ID",
            Location = new Point(20, 22),
            AutoSize = true
        };

        txtComplaintId.Dock = DockStyle.None;
        txtComplaintId.SetBounds(20, 45, 150, 28);

        // Staff ID
        Label lblStaff = new Label
        {
            Text = "Staff ID",
            Location = new Point(190, 22),
            AutoSize = true
        };

        txtStaffId.Dock = DockStyle.None;
        txtStaffId.SetBounds(190, 45, 150, 28);

        // New Status
        Label lblStatus = new Label
        {
            Text = "New Status",
            Location = new Point(360, 22),
            AutoSize = true
        };

        cmbStatus.Dock = DockStyle.None;
        cmbStatus.SetBounds(360, 45, 160, 28);
        cmbStatus.Items.Clear();
        cmbStatus.Items.AddRange(new object[]
        {
            "Pending",
            "Assigned",
            "In Progress",
            "Resolved"
        });

        // Comments
        Label lblComments = new Label
        {
            Text = "Comments",
            Location = new Point(540, 22),
            AutoSize = true
        };

        txtComments.Dock = DockStyle.None;
        txtComments.SetBounds(540, 45, 200, 28);

        // Save Button
        btnSave.Dock = DockStyle.None;
        btnSave.Text = "Save Status";
        btnSave.SetBounds(760, 42, 120, 32);

        // Back Button
        btnBack.Dock = DockStyle.None;
        btnBack.Text = "Back";
        btnBack.SetBounds(900, 42, 90, 32);

        // DataGridView
        gridData.Dock = DockStyle.None;
        gridData.SetBounds(20, 100, 1080, 480);

        gridData.Anchor = AnchorStyles.Top |
                          AnchorStyles.Bottom |
                          AnchorStyles.Left |
                          AnchorStyles.Right;

        gridData.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        // Add controls
        Controls.Add(lblComplaint);
        Controls.Add(txtComplaintId);

        Controls.Add(lblStaff);
        Controls.Add(txtStaffId);

        Controls.Add(lblStatus);
        Controls.Add(cmbStatus);

        Controls.Add(lblComments);
        Controls.Add(txtComments);

        Controls.Add(btnSave);
        Controls.Add(btnBack);
        Controls.Add(gridData);

        // Load complaint records
        gridData.DataSource =
            Db.GetTable("SELECT * FROM Complaint");

        // Button events
        btnSave.Click -= SaveStatus;
        btnSave.Click += SaveStatus;

        btnBack.Click += (_, _) => Close();

        ResumeLayout(true);
    }

    private void SaveStatus(object? s, EventArgs e)
    {
        try
        {
            int cid = int.Parse(txtComplaintId.Text);
            int sid = int.Parse(txtStaffId.Text);

            using SqlConnection c =
                new(Db.ConnectionString);

            c.Open();

            using SqlTransaction tx = c.BeginTransaction();

            try
            {
                using SqlCommand u = new(
                    "UPDATE Complaint SET Status=@s WHERE ComplaintID=@c",
                    c, tx);

                u.Parameters.AddWithValue("@s", cmbStatus.Text);
                u.Parameters.AddWithValue("@c", cid);

                if (u.ExecuteNonQuery() == 0)
                    throw new Exception("Complaint not found.");

                int statusId = Convert.ToInt32(
                    new SqlCommand(
                        "SELECT ISNULL(MAX(StatusID),0)+1 FROM ComplaintStatus",
                        c, tx).ExecuteScalar());

                using SqlCommand a = new(
                    "INSERT INTO ComplaintStatus VALUES(@i,@c,@s,CAST(GETDATE() AS date),@by)",
                    c, tx);

                a.Parameters.AddWithValue("@i", statusId);
                a.Parameters.AddWithValue("@c", cid);
                a.Parameters.AddWithValue("@s", cmbStatus.Text);
                a.Parameters.AddWithValue("@by", sid);

                a.ExecuteNonQuery();

                int hist = Convert.ToInt32(
                    new SqlCommand(
                        "SELECT ISNULL(MAX(HistoryID),0)+1 FROM ComplaintHistory",
                        c, tx).ExecuteScalar());

                using SqlCommand h = new(
                    "INSERT INTO ComplaintHistory VALUES(@i,@c,@st,@by,CAST(GETDATE() AS date),@cm)",
                    c, tx);

                h.Parameters.AddWithValue("@i", hist);
                h.Parameters.AddWithValue("@c", cid);
                h.Parameters.AddWithValue("@st", statusId);
                h.Parameters.AddWithValue("@by", sid);
                h.Parameters.AddWithValue("@cm", txtComments.Text);

                h.ExecuteNonQuery();

                tx.Commit();

                gridData.DataSource =
                    Db.GetTable("SELECT * FROM Complaint");

                MessageBox.Show("Status updated.");
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}

public partial class ComplaintHistoryForm : Form
{
    public ComplaintHistoryForm()
    {
        InitializeComponent();

        // Form settings
        Text = "Complaint History";
        Size = new Size(1150, 650);
        MinimumSize = new Size(900, 500);

        // Prevent controls from overlapping
        SuspendLayout();

        // Label
        Label lblComplaintId = new Label
        {
            Text = "Complaint ID",
            Location = new Point(20, 22),
            AutoSize = true
        };

        // TextBox
        txtComplaintId.Dock = DockStyle.None;
        txtComplaintId.SetBounds(120, 16, 150, 28);
        txtComplaintId.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        // Search Button
        btnSearch.Dock = DockStyle.None;
        btnSearch.Text = "Search";
        btnSearch.SetBounds(290, 14, 100, 32);
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        // Back Button
        btnBack.Dock = DockStyle.None;
        btnBack.Text = "Back";
        btnBack.SetBounds(410, 14, 90, 32);
        btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        // DataGridView
        gridData.Dock = DockStyle.None;
        gridData.SetBounds(20, 65, 1050, 500);
        gridData.Anchor = AnchorStyles.Top |
                          AnchorStyles.Bottom |
                          AnchorStyles.Left |
                          AnchorStyles.Right;

        gridData.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        // Add controls
        Controls.Add(lblComplaintId);
        Controls.Add(txtComplaintId);
        Controls.Add(btnSearch);
        Controls.Add(btnBack);
        Controls.Add(gridData);

        // Keep buttons visible above the grid
        lblComplaintId.BringToFront();
        txtComplaintId.BringToFront();
        btnSearch.BringToFront();
        btnBack.BringToFront();

        // Load complaint history
        string q = "SELECT * FROM ComplaintHistory";

        gridData.DataSource = Db.GetTable(q);

        // Search functionality
        btnSearch.Click += (_, _) =>
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtComplaintId.Text))
                {
                    MessageBox.Show("Please enter Complaint ID.");
                    return;
                }

                if (!int.TryParse(txtComplaintId.Text, out int id))
                {
                    MessageBox.Show("Please enter a valid Complaint ID.");
                    return;
                }

                gridData.DataSource = Db.GetTable(
                    q + " WHERE ComplaintID=@id",
                    Db.P("@id", id)
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        };

        // Back button
        btnBack.Click += (_, _) => Close();

        ResumeLayout(true);
    }
}

public partial class ReportsForm : Form
{
 public ReportsForm(){InitializeComponent();Controls.AddRange(new Control[]{new Label{Text="Select Report",Location=new Point(20,20),AutoSize=true},cmbReport,btnView,btnBack,gridData});cmbReport.SetBounds(130,17,250,30);cmbReport.Items.AddRange(new object[]{"All Complaints","Resolved Complaints","Unresolved Complaints","Staff Performance","Complaint Summary By Priority"});cmbReport.SelectedIndex=0;btnView.Text="View Report";btnView.SetBounds(400,16,120,32);btnBack.Text="Back";btnBack.SetBounds(540,16,90,32);gridData.SetBounds(20,75,1050,500);btnView.Click+=(_,_)=>{try{string q=cmbReport.Text switch{"Resolved Complaints"=>"SELECT * FROM dbo.fn_ComplaintsByStatus('Resolved')","Unresolved Complaints"=>"SELECT * FROM Complaint WHERE Status<>'Resolved'","Staff Performance"=>"SELECT * FROM dbo.fn_StaffPerformanceSummary()","Complaint Summary By Priority"=>"SELECT * FROM dbo.fn_ComplaintSummaryByPriority()",_=>"EXEC dbo.EasyViewComplaintDetails"};gridData.DataSource=Db.GetTable(q);}catch(Exception ex){MessageBox.Show(ex.Message);}};btnBack.Click+=(_,_)=>Close();}
}
