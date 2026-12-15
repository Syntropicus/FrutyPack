using CoreWCF;
using Microsoft.Data.SqlClient;

namespace CRUD.SoapServer;

public class QueryService : IQueryService {
    
    private static string ConnectionString =>
        "Server=db86921.public.databaseasp.net;" +
        "Database=db86921;" +
        "User Id=db86921;" +
        "Password=z-5QK2p_@tF6;" +
        "Encrypt=True;" +
        "TrustServerCertificate=True;" +
        "MultipleActiveResultSets=True;";
    
    private static string LoginQuery => "SELECT * FROM Usuarios WHERE Correo = {email} AND Contraseña = {password} ";
    
    public bool LoginHandler(string email, string password)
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