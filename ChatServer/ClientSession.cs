using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

// 클라이언트 세션 관리 (멀티스레드 대응)
namespace ChatServer
{
    public class ClientSession
    {
        private Socket _socket;
        public string UserName { get; private set; }
        public Room CurrentRoom { get; set; }

        public ClientSession(Socket socket) => _socket = socket;

        public async Task ProcessAsync()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (true)
                {
                    int n = await _socket.ReceiveAsync(new ArraySegment<byte>(buffer), SocketFlags.None);
                    if (n == 0) break; // 연결 종료

                    string json = Encoding.UTF8.GetString(buffer, 0, n);
                    var packet = Packet.FromJson(json);
                    HandlePacket(packet);
                }
            }
            catch { /* 연결 강제 종료 처리 */ }
            finally { 
                Close(); 
            }
        }

        private void HandlePacket(Packet packet)
        {
            switch (packet.Type)
            {
                case PacketType.LobbyConnect:
                    this.UserName = packet.Sender;
                    Console.WriteLine($"{UserName} 로비 접속");
                    SendRoomList();
                    break;

                case PacketType.CreateRoom:
                case PacketType.EnterRoom:
                    CurrentRoom?.Leave(this);
                    CurrentRoom = RoomManager.Instance.CreateOrGetRoom(packet.Data);
                    CurrentRoom.Enter(this);
                    break;

                case PacketType.ChatMessage:
                    CurrentRoom?.Broadcast(packet);
                    break;

                case PacketType.LeaveRoom:
                    CurrentRoom?.Leave(this);
                    CurrentRoom = null;
                    SendRoomList();
                    break;
            }
        }

        public void Send(byte[] data) => _socket.Send(data);

        private void SendRoomList()
        {
            var packet = new Packet { Type = PacketType.RoomList, RoomList = RoomManager.Instance.GetRoomNames() };
            Send(Encoding.UTF8.GetBytes(packet.ToJson()));
        }

        private void Close()
        {
            CurrentRoom?.Leave(this);
            _socket.Close();
            Console.WriteLine($"{UserName ?? "Unknown"} 연결 종료");
        }
    }
}
