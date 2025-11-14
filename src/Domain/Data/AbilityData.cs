using Godot;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class AbilityData : Resource
    {
        [Export]
        public string Name { get; set; } = "";

        [Export]
        public string Description { get; set; } = "";

        [Export]
        public Texture2D Icon { get; set; } = null!;

        [Export]
        public float BaseValue { get; set; }

        [Export]
        public float BaseCooldown { get; set; }

        [Export]
        public float LevelModifiers { get; set; }

        [Export]
        public Archetype Type { get; set; }

        [Export]
        public string BehaviorScriptPath { get; set; } = "";
    }
}
