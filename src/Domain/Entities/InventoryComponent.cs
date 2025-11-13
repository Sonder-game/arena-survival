using Godot;
using ArenaSurvival.Domain.Data;
using Godot.Collections;

namespace ArenaSurvival.Domain.Entities
{
    public partial class InventoryComponent : Node
    {
        [Signal]
        public delegate void StatsChangedEventHandler();

        private Array<ItemData> _items = new Array<ItemData>();

        public void AddItem(ItemData item)
        {
            _items.Add(item);
            EmitSignal(SignalName.StatsChanged);
        }

        public Array<ItemData> GetItems()
        {
            return _items;
        }
    }
}
