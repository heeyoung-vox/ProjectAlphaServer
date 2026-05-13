using LiteNetLib;
using LiteNetLib.Utils;



var listener = new EventBasedNetListener();
var server   = new NetManager(listener);
var players  = new Dictionary<int, Player>();
const float  Speed = 5f;

listener.ConnectionRequestEvent += req => req.AcceptIfKey("demo");

listener.PeerConnectedEvent += peer =>
{
    players[peer.Id] = new Player(peer);
    Console.WriteLine($"[+] Client connected (id={peer.Id})");
};

listener.PeerDisconnectedEvent += (peer, info) =>
{
    players.Remove(peer.Id);
    Console.WriteLine($"[-] Client disconnected ({info.Reason})");
};

listener.NetworkReceiveEvent += (peer, reader, channel, method) =>
{
    var type = (PacketType)reader.GetByte();

    if (type == PacketType.Input && players.TryGetValue(peer.Id, out var player))
    {
        player.MoveX         = reader.GetFloat();   // horizontal axis (-1 to 1)
        player.MoveY         = reader.GetFloat();   // vertical axis   (-1 to 1)
        player.DeltaTime     = reader.GetFloat();
        player.LastInputTick = reader.GetUInt();
    }

    reader.Recycle();
};

server.Start(7777);
Console.WriteLine("Server listening on port 7777...\n");

while (true)
{
    server.PollEvents();

    foreach (var player in players.Values)
    {
        var moveX = player.MoveX;
        var moveY = player.MoveY;

        // Only move if there is input
        if (moveX != 0f || moveY != 0f)
        {
            // Rotate to face move direction
            // atan2 gives the angle from the input vector
            player.RotY = MathF.Atan2(moveX, moveY) * (180f / MathF.PI);

            // Move in the direction the player is facing
            var rad = player.RotY * (MathF.PI / 180f);
            player.X += MathF.Sin(rad) * Speed * player.DeltaTime;
            player.Z += MathF.Cos(rad) * Speed * player.DeltaTime;
        }

        // Send state back — always, every tick
        var writer = new NetDataWriter();
        writer.Put((byte)PacketType.State);
        writer.Put(player.X);
        writer.Put(player.Y);
        writer.Put(player.Z);
        writer.Put(player.RotY);
        writer.Put(player.LastInputTick);

        player.Peer.Send(writer, DeliveryMethod.Unreliable);
    }

    Thread.Sleep(15);
}