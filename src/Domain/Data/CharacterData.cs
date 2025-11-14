using Godot;

namespace ArenaSurvival.Domain.Data;

public partial class CharacterData : Resource
{
    [Export]
    public string Name { get; set; }

    [Export]
    public float MaxHealth { get; set; }

    [Export]
    public float MoveSpeed { get; set; }
}
