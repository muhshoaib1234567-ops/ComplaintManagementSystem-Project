using Microsoft.Data.SqlClient;
namespace ComplaintManagementSystem;
public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        TextBoxStyle();
        Label heading = new() { Text="COMPLAINT MANAGEMENT SYSTEM", Font=new Font("Segoe UI",17,FontStyle.Bold), AutoSize=true, ForeColor=Color.FromArgb(27,45,76), Location=new Point(55,35) };
        Controls.Add(heading);
        AddLabel("Username", new Point(80,115)); txtUsername.SetBounds(80,140,340,34);
        AddLabel("Password", new Point(80,195)); txtPassword.SetBounds(80,220,340,34); txtPassword.UseSystemPasswordChar=true;
        btnLogin.Text="LOGIN"; btnLogin.SetBounds(80,280,340,42); btnLogin.BackColor=Color.FromArgb(27,45,76); btnLogin.ForeColor=Color.White; btnLogin.Click += BtnLogin_Click;
        Controls.AddRange(new Control[]{txtUsername,txtPassword,btnLogin});
        AcceptButton=btnLogin;
    }
    private void TextBoxStyle() { }
    private void AddLabel(string text, Point point) => Controls.Add(new Label { Text=text, Location=point, AutoSize=true, ForeColor=Color.FromArgb(55,65,81) });
    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        if (txtUsername.Text.Trim()=="" || txtPassword.Text=="") { MessageBox.Show("Enter username and password."); return; }
        try
        {
            var dt=Db.GetTable("SELECT UserID, Name, Role FROM dbo.Users WHERE Username=@u AND UserPassword=@p AND Status='Active'",
                Db.P("@u",txtUsername.Text.Trim()), Db.P("@p",txtPassword.Text));
            if(dt.Rows.Count==0) { MessageBox.Show("Invalid username or password."); return; }
            int id=Convert.ToInt32(dt.Rows[0]["UserID"]); string name=dt.Rows[0]["Name"].ToString()!; string role=dt.Rows[0]["Role"].ToString()!;
            Hide(); using DashboardForm f=new(id,name,role); f.ShowDialog(); Close();
        }
        catch(Exception ex) { MessageBox.Show("Database connection failed:\n"+ex.Message); }
    }
}
