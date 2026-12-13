using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;
namespace ComplaintManagementSystem;
public partial class UserManagementForm : Form
{
    public UserManagementForm(){InitializeComponent(); Setup("User ID","Full Name","Username","Password","Email","Phone","Address","Role","Status"); LoadData();}
    private void Setup(params string[] labels)
    {
        BuildCommon(labels);
        cmbChoice1.Items.AddRange(new object[]{"User","Admin"});cmbChoice2.Items.AddRange(new object[]{"Active","Inactive"});
        btnAdd.Click+=(_,_)=>Run(()=>Db.Execute("INSERT INTO Users(UserID,Name,Username,UserPassword,Email,Phone,Address,Role,Status) VALUES(@id,@n,@u,@p,@e,@ph,@a,@r,@s)",P("@id",txtId.Text),P("@n",txtName.Text),P("@u",txtExtra1.Text),P("@p",txtExtra2.Text),P("@e",txtExtra3.Text),P("@ph",txtExtra4.Text),P("@a",txtAddress.Text),P("@r",cmbChoice1.Text),P("@s",cmbChoice2.Text)));
        btnUpdate.Click+=(_,_)=>Run(()=>Db.Execute("UPDATE Users SET Name=@n,Username=@u,UserPassword=@p,Email=@e,Phone=@ph,Address=@a,Role=@r,Status=@s WHERE UserID=@id",P("@n",txtName.Text),P("@u",txtExtra1.Text),P("@p",txtExtra2.Text),P("@e",txtExtra3.Text),P("@ph",txtExtra4.Text),P("@a",txtAddress.Text),P("@r",cmbChoice1.Text),P("@s",cmbChoice2.Text),P("@id",txtId.Text)));
        btnDelete.Click+=(_,_)=>Delete("DELETE FROM Users WHERE UserID=@id");
        btnSearch.Click+=(_,_)=>Search("SELECT * FROM Users WHERE CAST(UserID AS varchar) LIKE @q OR Name LIKE @q OR Username LIKE @q OR Email LIKE @q");
        btnRefresh.Click+=(_,_)=>LoadData();btnClear.Click+=(_,_)=>ClearFields();
        gridData.SelectionChanged+=(_,_)=>{if(gridData.CurrentRow==null)return; txtId.Text=V("UserID");txtName.Text=V("Name");txtExtra1.Text=V("Username");txtExtra2.Text=V("UserPassword");txtExtra3.Text=V("Email");txtExtra4.Text=V("Phone");txtAddress.Text=V("Address");cmbChoice1.Text=V("Role");cmbChoice2.Text=V("Status");};
    }
    private TextBox txtAddress=new();
    private void LoadData()=>gridData.DataSource=Db.GetTable("SELECT * FROM Users");
    private void Run(Action a){try{a();LoadData();MessageBox.Show("Operation completed.");}catch(Exception ex){MessageBox.Show(ex.Message);}}

    private void Delete(string sql)
    {
        try
        {
            // Check User ID
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            // Ask for confirmation
            if (MessageBox.Show("Are you sure you want to delete this user?",
                "Confirm Delete",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            // Check whether user has complaints
            DataTable dt = Db.GetTable(
                "SELECT COUNT(*) AS Total FROM Complaint WHERE UserID=@id",
                P("@id", txtId.Text));

            int total = Convert.ToInt32(dt.Rows[0]["Total"]);

            if (total > 0)
            {
                // User has complaints, so make account inactive
                Db.Execute(
                    "UPDATE Users SET Status='Inactive' WHERE UserID=@id",
                    P("@id", txtId.Text));

                MessageBox.Show(
                    "This user has complaints. Account status changed to Inactive instead of deleting the record.");
            }
            else
            {
                // User has no complaints, delete permanently
                Db.Execute(sql, P("@id", txtId.Text));

                MessageBox.Show("User deleted successfully.");
            }

            // Refresh records
            LoadData();

            // Clear fields
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Delete Error");
        }
    }

    private void Search(string sql){try{gridData.DataSource=Db.GetTable(sql,P("@q","%"+txtSearch.Text+"%"));}catch(Exception ex){MessageBox.Show(ex.Message);}}
    private string V(string c)=>gridData.CurrentRow?.Cells[c].Value?.ToString()??"";
    private Microsoft.Data.SqlClient.SqlParameter P(string n,object? v)=>new Microsoft.Data.SqlClient.SqlParameter(n,v??DBNull.Value);
    private void ClearFields(){foreach(Control c in new Control[]{txtId,txtName,txtExtra1,txtExtra2,txtExtra3,txtExtra4,txtAddress,txtSearch})c.Text="";cmbChoice1.SelectedIndex=-1;cmbChoice2.SelectedIndex=-1;}

    private void BuildCommon(string[] labels)
    {
        Text = "User Management";

        var names = new[]
        {
        (labels[0], txtId),
        (labels[1], txtName),
        (labels[2], txtExtra1),
        (labels[3], txtExtra2),
        (labels[4], txtExtra3),
        (labels[5], txtExtra4),
        (labels[6], txtAddress)
    };

        int x = 20, y = 20;

        foreach (var item in names)
        {
            Controls.Add(new Label
            {
                Text = item.Item1,
                Location = new Point(x, y),
                AutoSize = true
            });

            item.Item2.SetBounds(x, y + 22, 160, 28);
            Controls.Add(item.Item2);

            x += 175;

            if (x > 900)
            {
                x = 20;
                y += 62;
            }
        }

        Controls.Add(new Label
        {
            Text = labels[7],
            Location = new Point(20, y + 65),
            AutoSize = true
        });
        cmbChoice1.SetBounds(20, y + 88, 160, 28);

        Controls.Add(new Label
        {
            Text = labels[8],
            Location = new Point(200, y + 65),
            AutoSize = true
        });
        cmbChoice2.SetBounds(200, y + 88, 160, 28);

        Controls.Add(new Label
        {
            Text = "Search",
            Location = new Point(390, y + 65),
            AutoSize = true
        });
        txtSearch.SetBounds(390, y + 88, 180, 28);

        var btns = new[]
        {
        btnAdd, btnUpdate, btnDelete,
        btnSearch, btnRefresh, btnClear
    };

        string[] bnames =
        {
        "Add", "Update", "Delete",
        "Search", "Refresh", "Clear"
    };

        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].Text = bnames[i];
            btns[i].SetBounds(20 + i * 125, y + 130, 110, 34);
            Controls.Add(btns[i]);
        }

        btnBack.Text = "Back";
        btnBack.SetBounds(800, 20, 100, 34);
        btnBack.Click += (_, _) => Close();
        Controls.Add(btnBack);

        gridData.SetBounds(20, y + 180, 1050, 300);
        Controls.Add(gridData);
    }

}
public partial class StaffManagementForm : Form
{
    private readonly Dictionary<string, Control> fields = new();
    private DataGridView grid = new();
    private TextBox searchBox = new();

    public StaffManagementForm()
    {
        InitializeComponent();
        Text = "Staff Management"; Size = new Size(1150, 760); MinimumSize = new Size(950, 650);
        BuildScreen(); LoadStaff();
    }

    private void BuildScreen()
    {
        Controls.Clear(); BackColor = Color.FromArgb(245,247,251);
        var root = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=3, Padding=new Padding(18) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 245));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);
        var heading = new Label { Text="STAFF MANAGEMENT", Dock=DockStyle.Top, Height=34, Font=new Font("Segoe UI",16,FontStyle.Bold), ForeColor=Color.FromArgb(27,45,76) };
        var fieldsPanel = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=4, RowCount=3, Padding=new Padding(5) };
        for(int i=0;i<4;i++) fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
        for(int i=0;i<3;i++) fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Percent,33.33f));
        AddField(fieldsPanel,"Staff ID","StaffID",0,0); AddField(fieldsPanel,"Staff Name","Name",1,0);
        AddField(fieldsPanel,"Email Address","Email",2,0); AddField(fieldsPanel,"Phone Number","Phone",3,0);
        AddField(fieldsPanel,"Department","Department",0,1,new[]{"Technical","Billing","Support"});
        AddField(fieldsPanel,"Job Role","Role",1,1,new[]{"Technician","Officer","Manager"});
        AddField(fieldsPanel,"Employment Status","Status",2,1,new[]{"Active","Inactive"});
        var top = new Panel { Dock=DockStyle.Fill }; top.Controls.Add(fieldsPanel); top.Controls.Add(heading); root.Controls.Add(top,0,0);
        var actions = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.LeftToRight, WrapContents=false, Padding=new Padding(0,8,0,0) };
        AddButton(actions,"Add Staff",AddStaff); AddButton(actions,"Update",UpdateStaff); AddButton(actions,"Delete",DeleteStaff); AddButton(actions,"Clear",ClearFields);
        searchBox.Width=190; searchBox.Margin=new Padding(16,8,5,0); searchBox.PlaceholderText="Search staff..."; actions.Controls.Add(searchBox);
        AddButton(actions,"Search",SearchStaff); AddButton(actions,"Refresh",LoadStaff); AddButton(actions,"Back",()=>Close()); root.Controls.Add(actions,0,1);
        grid = new DataGridView { Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect, MultiSelect=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor=Color.White, RowHeadersVisible=false };
        grid.SelectionChanged += (_,_)=>FillFromGrid(); root.Controls.Add(grid,0,2);
    }
    private void AddField(TableLayoutPanel panel,string label,string key,int col,int row,string[]? choices=null)
    {
        var box=new Panel{Dock=DockStyle.Fill,Padding=new Padding(5)};
        var lab=new Label{Text=label,Dock=DockStyle.Top,Height=22,Font=new Font("Segoe UI",9,FontStyle.Bold)};
        Control input;
        if(choices!=null){var cb=new ComboBox{Dock=DockStyle.Top,DropDownStyle=ComboBoxStyle.DropDownList};cb.Items.AddRange(choices.Cast<object>().ToArray());input=cb;}
        else input=new TextBox{Dock=DockStyle.Top};
        box.Controls.Add(input); box.Controls.Add(lab); panel.Controls.Add(box,col,row); fields[key]=input;
    }
    private string Val(string key)=>fields[key] is ComboBox cb?cb.Text:fields[key].Text;
    private void SetVal(string key,string value){if(fields[key] is ComboBox cb)cb.Text=value;else fields[key].Text=value;}
    private void AddButton(FlowLayoutPanel p,string text,Action action){var b=new Button{Text=text,Width=100,Height=34,Margin=new Padding(4)};b.Click+=(_,_)=>action();p.Controls.Add(b);}
    private SqlParameter Param(string n,object? v)=>new(n,v??DBNull.Value);
    private void LoadStaff(){try{grid.DataSource=Db.GetTable("SELECT StaffID, Name, Email, Phone, Department, Role, Status FROM Staff ORDER BY StaffID");}catch(Exception ex){MessageBox.Show(ex.Message);}}
    private void AddStaff(){Run(()=>Db.Execute("INSERT INTO Staff(StaffID,Name,Email,Phone,Department,Role,Status) VALUES(@id,@name,@email,@phone,@dept,@role,@status)",Param("@id",Val("StaffID")),Param("@name",Val("Name")),Param("@email",Val("Email")),Param("@phone",Val("Phone")),Param("@dept",Val("Department")),Param("@role",Val("Role")),Param("@status",Val("Status"))));}
    private void UpdateStaff(){Run(()=>Db.Execute("UPDATE Staff SET Name=@name,Email=@email,Phone=@phone,Department=@dept,Role=@role,Status=@status WHERE StaffID=@id",Param("@name",Val("Name")),Param("@email",Val("Email")),Param("@phone",Val("Phone")),Param("@dept",Val("Department")),Param("@role",Val("Role")),Param("@status",Val("Status")),Param("@id",Val("StaffID"))));}
    private void DeleteStaff(){if(MessageBox.Show("Delete this staff member?","Confirm",MessageBoxButtons.YesNo)==DialogResult.Yes)Run(()=>Db.Execute("DELETE FROM Staff WHERE StaffID=@id",Param("@id",Val("StaffID"))));}
    private void SearchStaff(){try{grid.DataSource=Db.GetTable("SELECT StaffID,Name,Email,Phone,Department,Role,Status FROM Staff WHERE CAST(StaffID AS varchar) LIKE @q OR Name LIKE @q OR Email LIKE @q OR Department LIKE @q",Param("@q","%"+searchBox.Text+"%"));}catch(Exception ex){MessageBox.Show(ex.Message);}}
    private void Run(Action action){try{action();LoadStaff();MessageBox.Show("Staff record operation completed.");}catch(Exception ex){MessageBox.Show(ex.Message,"Staff Management");}}
    private void ClearFields(){foreach(var c in fields.Values){if(c is ComboBox cb)cb.SelectedIndex=-1;else c.Text="";}}
    private void FillFromGrid(){if(grid.CurrentRow==null)return;foreach(string k in fields.Keys)if(grid.Columns.Contains(k))SetVal(k,grid.CurrentRow.Cells[k].Value?.ToString()??"");}
}

public partial class ComplaintManagementForm : Form
{
    private readonly Dictionary<string, Control> fields = new();
    private DataGridView grid = new(); private TextBox searchBox = new();
    public ComplaintManagementForm(){InitializeComponent();Text="Complaint Management";Size=new Size(1200,800);MinimumSize=new Size(1000,680);BuildScreen();LoadComplaints();}
    private void BuildScreen()
    {
        Controls.Clear();BackColor=Color.FromArgb(245,247,251);
        var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(18)};
        root.RowStyles.Add(new RowStyle(SizeType.Absolute,300));root.RowStyles.Add(new RowStyle(SizeType.Absolute,55));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));Controls.Add(root);
        var top=new Panel{Dock=DockStyle.Fill};var heading=new Label{Text="COMPLAINT MANAGEMENT",Dock=DockStyle.Top,Height=35,Font=new Font("Segoe UI",16,FontStyle.Bold),ForeColor=Color.FromArgb(27,45,76)};top.Controls.Add(heading);
        var panel=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=3,Padding=new Padding(5,40,5,0)};for(int i=0;i<3;i++)panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.33f));for(int i=0;i<3;i++)panel.RowStyles.Add(new RowStyle(SizeType.Percent,33.33f));
        AddField(panel,"Complaint ID","ComplaintID",0,0);AddField(panel,"User ID","UserID",1,0);AddField(panel,"Staff ID","StaffID",2,0);
        AddField(panel,"Complaint Title","Title",0,1);AddField(panel,"Description","Description",1,1);AddField(panel,"Category","Category",2,1);
        AddField(panel,"Priority","Priority",0,2,new[]{"Low","Medium","High"});AddField(panel,"Status","Status",1,2,new[]{"Pending","Assigned","In Progress","Resolved"});AddField(panel,"Created Date (YYYY-MM-DD)","CreatedDate",2,2);
        top.Controls.Add(panel);root.Controls.Add(top,0,0);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.LeftToRight,WrapContents=false,Padding=new Padding(0,8,0,0)};
        AddButton(actions,"Add Complaint",AddComplaint);AddButton(actions,"Update",UpdateComplaint);AddButton(actions,"Delete",DeleteComplaint);AddButton(actions,"Clear",ClearFields);
        searchBox.Width=190;searchBox.Margin=new Padding(14,8,4,0);searchBox.PlaceholderText="Search complaints...";actions.Controls.Add(searchBox);AddButton(actions,"Search",SearchComplaints);AddButton(actions,"Refresh",LoadComplaints);AddButton(actions,"Back",()=>Close());root.Controls.Add(actions,0,1);
        grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,RowHeadersVisible=false};grid.SelectionChanged+=(_,_)=>FillFromGrid();root.Controls.Add(grid,0,2);
    }
    private void AddField(TableLayoutPanel panel,string label,string key,int col,int row,string[]? choices=null)
    {var box=new Panel{Dock=DockStyle.Fill,Padding=new Padding(5)};var lab=new Label{Text=label,Dock=DockStyle.Top,Height=22,Font=new Font("Segoe UI",9,FontStyle.Bold)};Control input;if(choices!=null){var cb=new ComboBox{Dock=DockStyle.Top,DropDownStyle=ComboBoxStyle.DropDownList};cb.Items.AddRange(choices.Cast<object>().ToArray());input=cb;}else input=new TextBox{Dock=DockStyle.Top};box.Controls.Add(input);box.Controls.Add(lab);panel.Controls.Add(box,col,row);fields[key]=input;}
    private string Val(string key)=>fields[key] is ComboBox cb?cb.Text:fields[key].Text;
    private void SetVal(string key,string value){if(fields[key] is ComboBox cb)cb.Text=value;else fields[key].Text=value;}
    private void AddButton(FlowLayoutPanel p,string text,Action action){var b=new Button{Text=text,Width=112,Height=34,Margin=new Padding(4)};b.Click+=(_,_)=>action();p.Controls.Add(b);}
    private SqlParameter Param(string n,object? v)=>new(n,v??DBNull.Value);

    private void LoadComplaints()
    {
        try
        {
            grid.DataSource = Db.GetTable(
                "SELECT ComplaintID,UserID,StaffID,Title,Description,Category,Priority,Status,CreatedDate " +
                "FROM Complaint WHERE IsDeleted=0 ORDER BY ComplaintID");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void AddComplaint(){Run(()=>Db.Execute("INSERT INTO Complaint(ComplaintID,UserID,StaffID,Title,Description,Category,Priority,Status,CreatedDate) VALUES(@id,@uid,@sid,@title,@desc,@cat,@priority,@status,@date)",Param("@id",Val("ComplaintID")),Param("@uid",Val("UserID")),Param("@sid",Val("StaffID")),Param("@title",Val("Title")),Param("@desc",Val("Description")),Param("@cat",Val("Category")),Param("@priority",Val("Priority")),Param("@status",Val("Status")),Param("@date",Val("CreatedDate"))));}
    private void UpdateComplaint(){Run(()=>Db.Execute("UPDATE Complaint SET UserID=@uid,StaffID=@sid,Title=@title,Description=@desc,Category=@cat,Priority=@priority,Status=@status,CreatedDate=@date WHERE ComplaintID=@id",Param("@uid",Val("UserID")),Param("@sid",Val("StaffID")),Param("@title",Val("Title")),Param("@desc",Val("Description")),Param("@cat",Val("Category")),Param("@priority",Val("Priority")),Param("@status",Val("Status")),Param("@date",Val("CreatedDate")),Param("@id",Val("ComplaintID"))));}

    private void DeleteComplaint()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Val("ComplaintID")))
            {
                MessageBox.Show("Please select a complaint first.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this complaint?",
                "Confirm Delete",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            // Check complaint history
            DataTable dt = Db.GetTable(
                "SELECT COUNT(*) AS Total FROM ComplaintStatus WHERE ComplaintID=@id",
                Param("@id", Val("ComplaintID")));

            int total = Convert.ToInt32(dt.Rows[0]["Total"]);

            if (total > 0)
            {
                // Archive complaint
                Db.Execute(
                    "UPDATE Complaint SET IsDeleted=1 WHERE ComplaintID=@id",
                    Param("@id", Val("ComplaintID")));

                MessageBox.Show("Complaint archived successfully.");
            }
            else
            {
                // Permanently delete complaint
                Db.Execute(
                    "DELETE FROM Complaint WHERE ComplaintID=@id",
                    Param("@id", Val("ComplaintID")));

                MessageBox.Show("Complaint deleted successfully.");
            }

            LoadComplaints();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Delete Error");
        }
    }

    private void SearchComplaints()
    {
        try
        {
            grid.DataSource = Db.GetTable(
                "SELECT ComplaintID,UserID,StaffID,Title,Description,Category,Priority,Status,CreatedDate " +
                "FROM Complaint WHERE IsDeleted=0 AND " +
                "(CAST(ComplaintID AS varchar) LIKE @q OR Title LIKE @q OR Category LIKE @q OR Status LIKE @q)",
                Param("@q", "%" + searchBox.Text + "%"));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    private void Run(Action action){try{action();LoadComplaints();MessageBox.Show("Complaint record operation completed.");}catch(Exception ex){MessageBox.Show(ex.Message,"Complaint Management");}}
    private void ClearFields(){foreach(var c in fields.Values){if(c is ComboBox cb)cb.SelectedIndex=-1;else c.Text="";}}
    private void FillFromGrid(){if(grid.CurrentRow==null)return;foreach(string k in fields.Keys)if(grid.Columns.Contains(k))SetVal(k,grid.CurrentRow.Cells[k].Value?.ToString()??"");}
}
