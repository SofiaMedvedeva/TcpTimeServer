using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TcpTimeServer
{
    class Program
    {
        private const int Port = 5000;

        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, Port);
            listener.Start();

            Console.WriteLine($"[Сервер] Запущен на порту {Port}. Ожидание подключений...");
            Console.WriteLine("[Сервер] Нажмите Ctrl+C для завершения.\n");

            while (true)
            {
                try
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();
                    Console.WriteLine($"[Сервер] Подключён клиент: {client.Client.RemoteEndPoint}");

                    NetworkStream stream = client.GetStream();
                    string greeting = $"Привет! Текущее время сервера: {DateTime.Now:HH:mm:ss dd.MM.yyyy}\n";
                    byte[] bytes = Encoding.UTF8.GetBytes(greeting);

                    await stream.WriteAsync(bytes, 0, bytes.Length);
                    Console.WriteLine($"[Сервер] Отправлено: \"{greeting.Trim()}\"");

                    client.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Сервер] Ошибка: {ex.Message}");
                }
            }
        }
    }
}