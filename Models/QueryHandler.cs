namespace FrutyPack;

using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

public class QueryHandler
{
    
    private static string LoginQuery => "SELECT * FROM Usuarios WHERE Correo = {email} AND Contraseña = {password} ";
    
    public static bool LoginHandler(string email, string password)
    {
        SqlConnection connection = new SqlConnection(ConnectionString);
        connection.Open();
        
        SqlCommand query = new SqlCommand(LoginQuery, connection);
        
        SqlDataReader reader = query.ExecuteReader();
        
        if (!reader.HasRows) { return false; }
        
        reader.Close();
        connection.Close();
        
        return true;
    }
}