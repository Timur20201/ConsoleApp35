using System;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Client started");

        while (true)
        {
            Console.Write("\nEnter command (PING, DATETIME, RANDOM, UPTIME, EXIT): ");
            string command = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(command))
                continue;

            if (command == "EXIT")
                break;

            try
            {
                TcpClient client = new TcpClient("127.0.0.1", 5000);

                NetworkStream stream = client.GetStream();

                byte[] data = Encoding.UTF8.GetBytes(command);
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int size = stream.Read(buffer, 0, buffer.Length);

                string response = Encoding.UTF8.GetString(buffer, 0, size);

                Console.WriteLine("Server: " + response);

                client.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}