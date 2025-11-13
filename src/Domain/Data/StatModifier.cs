using Godot;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class StatModifier : Resource
    {
        [Export]
        public string StatName { get; set; } = "";

        [Export]
        public float Value { get; set; }
    }
}
