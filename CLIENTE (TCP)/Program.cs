using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

class Cliente
{
    static void Main()
    {
        TcpClient cliente = new TcpClient("192.168.100.110", 5005);
        NetworkStream stream = cliente.GetStream();

        var usuario = new Usuario();

        Console.Write("Nombre: ");
        usuario.Nombre = Console.ReadLine();

        Console.Write("Edad: ");
        usuario.Edad = int.Parse(Console.ReadLine());

        Console.Write("Correo: ");
        usuario.Correo = Console.ReadLine();

        Console.Write("Ciudad: ");
        usuario.Ciudad = Console.ReadLine();

        Console.Write("Teléfono: ");
        usuario.Telefono = Console.ReadLine();

        string json = JsonSerializer.Serialize(usuario);

        byte[] data = Encoding.UTF8.GetBytes(json);
        stream.Write(data, 0, data.Length);

        // respuesta del servidor
        byte[] buffer = new byte[1024];
        int bytes = stream.Read(buffer, 0, buffer.Length);

        string respuesta = Encoding.UTF8.GetString(buffer, 0, bytes);
        Console.WriteLine("Servidor: " + respuesta);

        stream.Close();
        cliente.Close();
    }
}


public class Usuario
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Correo { get; set; }
    public string Ciudad { get; set; }
    public string Telefono { get; set; }
}