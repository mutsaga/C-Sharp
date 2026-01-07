using System;
using System.Collections.Generic;
using System.Text;

namespace ChatServer
{
    public class Room
    {
        public string RoomName { get; }
        private List<ClientSession> _users = new List<ClientSession>();
        private readonly object _lock = new object();

        public Room(string name) => RoomName = name;

        public void Enter(ClientSession user)
        {
            lock (_lock) { _users.Add(user); }
            Broadcast(new Packet { Type = PacketType.ChatMessage, Data = $"{user.UserName}님이 입장하셨습니다." });
        }

        public void Leave(ClientSession user)
        {
            lock (_lock) { _users.Remove(user); }
            Broadcast(new Packet { Type = PacketType.ChatMessage, Data = $"{user.UserName}님이 퇴장하셨습니다." });
        }

        public void Broadcast(Packet packet)
        {
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(packet.ToJson());
            lock (_lock)
            {
                foreach (var user in _users) user.Send(buffer);
            }
        }
    }
}
