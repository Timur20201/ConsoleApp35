using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static DateTime startTime;

    static void Main()
    {
        startTime = DateTime.Now;

        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();

        Console.WriteLine("Server started on port 5000");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected");

            Thread thread = new Thread(HandleClient);
            thread.Start(client);
        }
    }

    static void HandleClient(object obj)
    {
        TcpClient client = (TcpClient)obj;

        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        while (true)
        {
            int size;

            try
            {
                size = stream.Read(buffer, 0, buffer.Length);
                if (size == 0) break;
            }
            catch
            {
                break;
            }

            string command = Encoding.UTF8.GetString(buffer, 0, size).Trim();
            string response = Process(command);

            byte[] data = Encoding.UTF8.GetBytes(response);
            stream.Write(data, 0, data.Length);
        }

        client.Close();
        Console.WriteLine("Client disconnected");
    }

    static string Process(string cmd)
    {
        if (cmd == "PING") return "PONG";

        if (cmd == "DATETIME")
            return DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

        if (cmd == "RANDOM")
            return new Random().Next(1, 1000).ToString();

        if (cmd == "UPTIME")
            return (DateTime.Now - startTime).ToString(@"hh\:mm\:ss");

        return "UNKNOWN COMMAND";
    }
}