using Godot;
using ArenaSurvival.Application.Builders;
using ArenaSurvival.Infrastructure.UI;

namespace ArenaSurvival.Application.Systems
{
    public partial class ShopManager : Node
    {
        public event System.Action ShopPhaseEnded;

        private PoolManager _poolManager;

        public override void _Ready()
        {
            // In a real project, the PoolManager would be accessed via a singleton or DI.
            // For now, we assume it's a sibling of the ShopManager.
            _poolManager = GetNode<PoolManager>("../PoolManager");
        }

        public void StartShopPhase()
        {
            if (Multiplayer.IsServer())
            {
                var abilityOffers = _poolManager.GetRandomAbilities(3);
                // In a real implementation, this would be sent over RPC to clients.
                Rpc(nameof(DisplayShopUI), abilityOffers);
            }
        }

        [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true)]
        private void DisplayShopUI(Godot.Collections.Array<Domain.Data.AbilityData> offers)
        {
            var shopUI = ShopUIBuilder.CreateShopUI();
            var shopUIScript = new ShopUI();
            shopUI.SetScript(shopUIScript);
            shopUIScript.ShopClosed += OnShopUIClosed;

            // Add the UI to the scene. This assumes the GameManager is the root of the main scene.
            GetTree().Root.AddChild(shopUI);
        }

        private void OnShopUIClosed()
        {
            if (Multiplayer.IsServer())
            {
                ShopPhaseEnded?.Invoke();
            }
        }
    }
}
