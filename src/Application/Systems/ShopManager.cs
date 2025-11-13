using Godot;
using Godot.Collections;
using System;

namespace ArenaSurvival.Application.Systems
{
    public partial class ShopManager : Node
    {
        public event Action<Array<Domain.Data.AbilityData>> OnShowShopUI = null!;

        public event Action ShopPhaseEnded = null!;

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
                OnShowShopUI?.Invoke(abilityOffers);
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
