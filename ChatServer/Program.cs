// 메인 서버 실행부
using ChatServer;
using System.Net;
using System.Net.Sockets;

class Program
{
    static async Task Main(string[] args)
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Server Started on Port 5000...");

        while (true)
        {
            Socket clientSocket = await listener.AcceptSocketAsync();
            ClientSession session = new ClientSession(clientSocket);
            _ = Task.Run(() => session.ProcessAsync()); // 새 스레드(Task)에서 세션 시작
        }
    }
}
