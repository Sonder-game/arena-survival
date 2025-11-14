using Godot;
using ArenaSurvival.Domain.Data;
using Godot.Collections;
using System;

namespace ArenaSurvival.Domain.Entities
{
    public partial class InventoryComponent : Node
    {
        public event Action StatsChanged = null!;

        private Array<ItemData> _items = new();

        public void AddItem(ItemData item)
        {
            _items.Add(item);
            StatsChanged?.Invoke();
        }

        public Array<ItemData> GetItems()
        {
            return _items;
        }
    }
}
