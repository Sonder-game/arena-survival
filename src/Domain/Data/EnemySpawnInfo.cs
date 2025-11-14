using Godot;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class EnemySpawnInfo : Resource
    {
        [Export]
        public CharacterData EnemyData { get; set; } = null!;

        [Export]
        public int Count { get; set; }
    }
}
