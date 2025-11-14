using Godot;
using Godot.Collections;

namespace ArenaSurvival.Domain.Data;

public partial class WaveData : Resource
{
    [Export]
    public int WaveNumber { get; set; }

    [Export]
    public Array<CharacterData> EnemiesToSpawn { get; set; }

    [Export]
    public float SpawnInterval { get; set; }
}
