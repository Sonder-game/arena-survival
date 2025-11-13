using Godot;
using Godot.Collections;

namespace ArenaSurvival.Application.Systems
{
    public partial class ShopManager : Node
    {
        [Signal]
        public delegate void OnShowShopUIEventHandler(Array<Domain.Data.AbilityData> offers);

        public event System.Action ShopPhaseEnded = null!;

        private PoolManager _poolManager = null!;

        public override void _Ready()
        {
            _poolManager = GetNode<PoolManager>("../PoolManager");
        }

        public void StartShopPhase()
        {
            if (Multiplayer.IsServer())
            {
                var abilityOffers = _poolManager.GetRandomAbilities(3);
                EmitSignal(SignalName.OnShowShopUI, abilityOffers);
            }
        }

        public void OnShopUIClosed()
        {
            if (Multiplayer.IsServer())
            {
                ShopPhaseEnded?.Invoke();
            }
        }
    }
}
