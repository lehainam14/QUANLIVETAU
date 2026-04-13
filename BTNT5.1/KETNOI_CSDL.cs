using System.Data;
using System.Data.SqlClient;

public class KETNOI_CSDL
{
    string connStr = @"Data Source=.;Initial Catalog=QUANLY_VETAULUA;Integrated Security=True";

    public SqlConnection GetConnection()
    {
        return new SqlConnection(connStr);
    }

    public DataTable GetData(string sql)
    {
        SqlDataAdapter da = new SqlDataAdapter(sql, GetConnection());
        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public void Execute(string sql)
    {
        SqlConnection conn = GetConnection();
        conn.Open();
        SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
        conn.Close();
    }
}