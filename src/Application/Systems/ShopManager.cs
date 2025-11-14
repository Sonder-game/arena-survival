using Godot;

namespace ArenaSurvival.Application.Systems;

public partial class ShopManager : Node
{
    // Example RPC method as specified in Part 6.3
    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void BuyItem(string itemName)
    {
        if (!Multiplayer.IsServer())
        {
            GD.Print($"Client requesting to buy {itemName}");
            // The client would typically validate if it has enough gold locally for immediate feedback,
            // but the server has the final say.
        }

        if (Multiplayer.IsServer())
        {
            GD.Print($"Server is processing the purchase of {itemName}");
            // Server-side logic:
            // 1. Verify the player has enough gold.
            // 2. Subtract the gold.
            // 3. Add the item to the player's inventory.
            // 4. Send an RPC back to the client to confirm the purchase.
        }
    }
}
