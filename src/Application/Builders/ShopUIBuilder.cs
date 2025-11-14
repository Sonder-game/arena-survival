using Godot;
using ArenaSurvival.Application.Systems;

namespace ArenaSurvival.Application.Builders
{
    public static class ShopUIBuilder
    {
        public static Control CreateShopUI()
        {
            var shopUI = new VBoxContainer { Name = "ShopUI" };
            shopUI.AddChild(new Label { Text = "Shop - Press 'C' to continue" });

            // In a real implementation, this would dynamically generate buttons
            // based on the offers received from the ShopManager.

            return shopUI;
        }
    }
}
