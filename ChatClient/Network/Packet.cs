using System.Collections.Generic;
using System.Text.Json;

public enum PacketType { 
    LobbyConnect = 1, 
    RoomList, 
    CreateRoom, 
    EnterRoom, 
    LeaveRoom, 
    ChatMessage 
}

public class Packet
{
    public PacketType Type { get; set; }
    public string Sender { get; set; }
    public string Data { get; set; }
    public List<string> RoomList { get; set; }

    public string ToJson() => JsonSerializer.Serialize(this);
    public static Packet FromJson(string json) => JsonSerializer.Deserialize<Packet>(json);
}