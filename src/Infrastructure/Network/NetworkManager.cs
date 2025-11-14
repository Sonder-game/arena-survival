using Godot;
using System;

namespace ArenaSurvival.Infrastructure.Network;

public partial class NetworkManager : Node
{
    public event Action OnServerCreated;
    public event Action OnConnectedToServer;
    public event Action<long> OnPlayerJoined;
    public event Action<long> OnPlayerLeft;

    private const int Port = 7777;
    private const string Address = "127.0.0.1";

    public override void _Ready()
    {
        Multiplayer.PeerConnected += OnPeerConnected;
        Multiplayer.PeerDisconnected += OnPeerDisconnected;
        Multiplayer.ConnectedToServer += OnConnected;
        Multiplayer.ConnectionFailed += OnConnectionFailed;
        Multiplayer.ServerDisconnected += OnServerDisconnected;
    }

    public void HostGame()
    {
        var peer = new ENetMultiplayerPeer();
        var error = peer.CreateServer(Port);
        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to create server: {error}");
            return;
        }
        Multiplayer.MultiplayerPeer = peer;
        GD.Print("Server created successfully.");
        OnServerCreated?.Invoke();
        OnPlayerJoined?.Invoke(1); // The server is player 1
    }

    public void JoinGame()
    {
        var peer = new ENetMultiplayerPeer();
        var error = peer.CreateClient(Address, Port);
        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to create client: {error}");
            return;
        }
        Multiplayer.MultiplayerPeer = peer;
    }

    private void OnPeerConnected(long id)
    {
        GD.Print($"Player connected: {id}");
        OnPlayerJoined?.Invoke(id);
    }

    private void OnPeerDisconnected(long id)
    {
        GD.Print($"Player disconnected: {id}");
        OnPlayerLeft?.Invoke(id);
    }

    private void OnConnected()
    {
        GD.Print("Successfully connected to the server.");
        OnConnectedToServer?.Invoke();
    }

    private void OnConnectionFailed()
    {
        GD.PrintErr("Failed to connect to the server.");
    }

    private void OnServerDisconnected()
    {
        GD.Print("Disconnected from the server.");
    }
}
