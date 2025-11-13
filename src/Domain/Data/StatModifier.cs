using Godot;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class StatModifier : Resource
    {
        // This will be expanded later. For now, it serves as a placeholder.
        [Export]
        public string StatName { get; set; }

        [Export]
        public float Value { get; set; }
    }
}
