using Godot;
using System;
using ArenaSurvival.Domain.Interfaces;

namespace ArenaSurvival.Infrastructure.Network
{
    public partial class NetworkManager : Node, INetworkManager
    {
        public event Action<long> OnPlayerJoined = null!;
        public event Action<long> OnPlayerLeft = null!;

        public override void _Ready()
        {
            Multiplayer.PeerConnected += OnPeerConnected;
            Multiplayer.PeerDisconnected += OnPeerDisconnected;
        }

        public void HostGame(int port)
        {
            var peer = new ENetMultiplayerPeer();
            var error = peer.CreateServer(port);
            if (error != Error.Ok)
            {
                GD.PrintErr($"Failed to create server: {error}");
                return;
            }
            Multiplayer.MultiplayerPeer = peer;
            GD.Print($"Server started on port {port}.");
        }

        public void JoinGame(string ip, int port)
        {
            var peer = new ENetMultiplayerPeer();
            var error = peer.CreateClient(ip, port);
            if (error != Error.Ok)
            {
                GD.PrintErr($"Failed to create client: {error}");
                return;
            }
            Multiplayer.MultiplayerPeer = peer;
            GD.Print($"Joining game at {ip}:{port}.");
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
    }
}
