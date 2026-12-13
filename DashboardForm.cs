namespace ComplaintManagementSystem;
public partial class DashboardForm : Form
{
    private readonly int userId; private readonly string userName; private readonly string role;
    public DashboardForm(int id,string name,string userRole)
    {
        InitializeComponent(); userId=id; userName=name; role=userRole;
        BackColor=Color.FromArgb(245,247,251);
        Label title=new(){Text="COMPLAINT MANAGEMENT SYSTEM",Font=new Font("Segoe UI",21,FontStyle.Bold),ForeColor=Color.FromArgb(27,45,76),AutoSize=true,Location=new Point(35,25)};
        Label welcome=new(){Text=$"Welcome, {name} ({role})",Font=new Font("Segoe UI",11),AutoSize=true,Location=new Point(40,85)};
        Controls.Add(title); Controls.Add(welcome);
        Button[] buttons={btnUsers,btnStaff,btnComplaints,btnAssignment,btnStatus,btnHistory,btnReports};
        string[] labels={"User Management","Staff Management","Complaint Management","Complaint Assignment","Complaint Status","Complaint History","Reports"};
        for(int i=0;i<buttons.Length;i++){buttons[i].Text=labels[i];buttons[i].SetBounds(45+(i%2)*470,145+(i/2)*105,410,65);buttons[i].BackColor=Color.FromArgb(35,66,101);buttons[i].ForeColor=Color.White;buttons[i].Font=new Font("Segoe UI",12,FontStyle.Bold);}
        btnUsers.Click+=(_,_)=>OpenPage("User Management");
        btnStaff.Click+=(_,_)=>OpenPage("Staff Management");
        btnComplaints.Click+=(_,_)=>OpenPage("Complaint Management");
        btnAssignment.Click+=(_,_)=>OpenPage("Complaint Assignment");
        btnStatus.Click+=(_,_)=>OpenPage("Complaint Status");
        btnHistory.Click+=(_,_)=>OpenPage("Complaint History");
        btnReports.Click+=(_,_)=>OpenPage("Reports");
        btnLogout.Text="Logout";btnLogout.SetBounds(850,35,150,40);btnLogout.Click+=(_,_)=>Close();Controls.AddRange(buttons);Controls.Add(btnLogout);
    }
    private void OpenPage(string page)
    {
        Form? f=page switch {
            "User Management"=>new UserManagementForm(),
            "Staff Management"=>new StaffManagementForm(),
            "Complaint Management"=>new ComplaintManagementForm(),
            "Complaint Assignment"=>new ComplaintAssignmentForm(),
            "Complaint Status"=>new ComplaintStatusForm(),
            "Complaint History"=>new ComplaintHistoryForm(),
            "Reports"=>new ReportsForm(),
            _=>null
        };
        if(f!=null) f.ShowDialog(this);
    }
}
