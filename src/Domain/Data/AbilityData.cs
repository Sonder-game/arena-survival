using Godot;

namespace ArenaSurvival.Domain.Data;

public partial class AbilityData : Resource
{
    [Export]
    public string Name { get; set; }

    [Export]
    public string Description { get; set; }

    [Export]
    public float Cooldown { get; set; }
}
