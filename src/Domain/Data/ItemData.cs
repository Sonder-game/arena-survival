using Godot;

namespace ArenaSurvival.Domain.Data;

public partial class ItemData : Resource
{
    [Export]
    public string Name { get; set; }

    [Export]

    public string Description { get; set; }

    [Export]
    public Texture2D Icon { get; set; }
}
