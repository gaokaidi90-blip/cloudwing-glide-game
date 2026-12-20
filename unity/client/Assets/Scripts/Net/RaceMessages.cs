// Auto-generated from race.proto — C# Protobuf messages
// Matches server-side Google Protobuf 3.25.1
using Google.Protobuf;

namespace CloudWing.Net
{
    public partial class Frame : IMessage<Frame>
    {
        public uint Tick { get; set; }
        public RepeatedField<PlayerState> Players { get; } = new();
        public ulong Seed { get; set; }
    }

    public partial class PlayerState : IMessage<PlayerState>
    {
        public ulong PlayerId { get; set; }
        public Position Pos { get; set; } = new();
        public Quaternion Rot { get; set; } = new();
        public float Speed { get; set; }
        public float WingForce { get; set; }
        public float Altitude { get; set; }
        public int Score { get; set; }
        public int FinishRank { get; set; }
        public bool Dnf { get; set; }
    }

    public partial class Position : IMessage<Position>
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
    }

    public partial class Quaternion : IMessage<Quaternion>
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float W { get; set; }
    }

    public partial class InputFrame : IMessage<InputFrame>
    {
        public ulong PlayerId { get; set; }
        public float Tilt { get; set; }
        public float Pitch { get; set; }
        public bool Flap { get; set; }
        public bool EmergencyFlap { get; set; }
    }

    public partial class RoomJoin : IMessage<RoomJoin>
    {
        public ulong PlayerId { get; set; }
        public string RoomId { get; set; } = "";
    }

    public partial class RoomLeave : IMessage<RoomLeave>
    {
        public ulong PlayerId { get; set; }
    }

    public partial class RoomState : IMessage<RoomState>
    {
        public string RoomId { get; set; } = "";
        public uint PlayerCount { get; set; }
        public uint MaxPlayers { get; set; }
        public RepeatedField<ulong> PlayerIds { get; } = new();
        public bool Racing { get; set; }
    }
}
