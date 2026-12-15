using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FrutyPack.Models;

public class MailSender { 
    
    public static async Task SendMessage(string correo, string mensaje) {
        
        string host = "127.0.0.1";
        int port = 8080;
        var now = DateTime.Now;
        var info = new {
            correo = $"{correo}",
            mensaje = $"{mensaje}",
            fecha = now.ToString("yyyy-MM-dd"),
            hora = now.ToString("HH:mm:ss")
        };
        
        string textoMensaje = JsonSerializer.Serialize(info) + "\n";
        byte[] mensajeBytes = Encoding.UTF8.GetBytes(textoMensaje);

        using var client = new TcpClient();
        await client.ConnectAsync(host, port);
        
        await using NetworkStream stream = client.GetStream();
        await stream.WriteAsync(mensajeBytes);
        await stream.FlushAsync();
    }
}