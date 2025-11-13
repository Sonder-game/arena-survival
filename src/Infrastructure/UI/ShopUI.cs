using Godot;

namespace ArenaSurvival.Infrastructure.UI
{
    public partial class ShopUI : Control
    {
        [Signal]
        public delegate void ShopClosedEventHandler();

        public override void _Input(InputEvent @event)
        {
            if (@event.IsActionPressed("ui_cancel")) // Typically the Escape key
            {
                EmitSignal(SignalName.ShopClosed);
                QueueFree();
            }
        }
    }
}
