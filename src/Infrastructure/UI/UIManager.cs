using Godot;
using ArenaSurvival.Application.Builders;
using ArenaSurvival.Domain.Interfaces;
using ArenaSurvival.Application.Systems;

namespace ArenaSurvival.Infrastructure.UI
{
    public partial class UIManager : Node
    {
        private ShopManager _shopManager = null!;

        public override void _Ready()
        {
            _shopManager = GetNode<ShopManager>("/root/GameManager/ShopManager");
            _shopManager.OnShowShopUI += DisplayShopUI;
        }

        private void DisplayShopUI(Godot.Collections.Array<Domain.Data.AbilityData> offers)
        {
            var shopUI = ShopUIBuilder.CreateShopUI();
            var shopUIScript = new ShopUI();
            shopUI.SetScript(shopUIScript);
            shopUIScript.ShopClosed += () => _shopManager.OnShopUIClosed();

            GetTree().Root.AddChild(shopUI);
        }
    }
}
