using Microsoft.Data.SqlClient;
using System.Data;

namespace ComplaintManagementSystem;
internal static class Db
{
    public static string ConnectionString =
        @"Data Source=DESKTOP-9QBVOSE\SQLEXPRESS03;Initial Catalog=ComplaintManagementDB;Integrated Security=True;TrustServerCertificate=True;";

    public static DataTable GetTable(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection con = new(ConnectionString);
        using SqlCommand cmd = new(sql, con);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        using SqlDataAdapter da = new(cmd);
        DataTable dt = new(); da.Fill(dt); return dt;
    }
    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection con = new(ConnectionString); con.Open();
        using SqlCommand cmd = new(sql, con);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }
    public static SqlParameter P(string name, object? value) => new(name, value ?? DBNull.Value);
}
