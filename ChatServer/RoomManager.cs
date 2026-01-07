using System;
using System.Collections.Generic;
using System.Text;

namespace ChatServer
{
    public class RoomManager
    {
        public static RoomManager Instance { get; } = new RoomManager();
        private Dictionary<string, Room> _rooms = new Dictionary<string, Room>();

        public List<string> GetRoomNames() => _rooms.Keys.ToList();

        public Room CreateOrGetRoom(string name)
        {
            lock (_rooms)
            {
                if (!_rooms.ContainsKey(name)) _rooms[name] = new Room(name);
                return _rooms[name];
            }
        }
    }
}
