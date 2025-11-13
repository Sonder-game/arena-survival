using System;
using Godot;

namespace ArenaSurvival.Domain.Interfaces
{
    public interface INetworkManager
    {
        event Action<long> OnPlayerJoined;
        event Action<long> OnPlayerLeft;
        void HostGame(int port);
        void JoinGame(string ip, int port);
    }

    public interface ICamera
    {
        // Add camera-specific methods and properties here if needed.
    }

    public interface IShopUI
    {
        event Action ShopClosed;
    }
}
