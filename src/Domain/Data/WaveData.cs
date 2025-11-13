using Godot;
using Godot.Collections;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class WaveData : Resource
    {
        [Export]
        public Array<EnemySpawnInfo> Spawns { get; set; } = new();
    }
}
