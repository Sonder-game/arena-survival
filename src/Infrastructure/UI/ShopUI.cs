using Godot;
using ArenaSurvival.Domain.Interfaces;
using System;

namespace ArenaSurvival.Infrastructure.UI
{
    public partial class ShopUI : Control, IShopUI
    {
        public event Action ShopClosed = null!;

        public override void _Input(InputEvent @event)
        {
            if (@event.IsActionPressed("ui_cancel")) // Typically the Escape key
            {
                ShopClosed?.Invoke();
                QueueFree();
            }
        }
    }
}
