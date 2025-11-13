using Godot;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class CharacterData : Resource
    {
        [Export]
        public string Name { get; set; } = "";

        [Export]
        public float BaseHealth { get; set; }

        [Export]
        public float BaseMoveSpeed { get; set; }

        [Export]
        public AbilityData StartingAbility { get; set; } = null!;
    }
}
