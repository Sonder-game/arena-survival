using Godot;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class ItemData : Resource
    {
        [Export]
        public string Name { get; set; } = "";

        [Export]
        public StatModifier Modifiers { get; set; } = null!;

        [Export]
        public Archetype Type { get; set; }
    }
}
