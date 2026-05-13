using LiteNetLib;
using LiteNetLib.Utils;


enum PacketType : byte
{
    Input = 1,   // client → server
    State = 2,   // server → client
}

class Player
{
    public NetPeer Peer;

    // Latest input
    public float MoveX;         // -1 to 1  (A/D)
    public float MoveY;         // -1 to 1  (W/S)
    public float DeltaTime;
    public uint  LastInputTick;

    // Authoritative state
    public float X, Y = 0f, Z;
    public float RotY;          // facing direction in degrees

    public Player(NetPeer peer) => Peer = peer;
}