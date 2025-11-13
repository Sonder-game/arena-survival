using Godot;

namespace ArenaSurvival.Domain.Data
{
    [GlobalClass]
    public partial class EnemySpawnInfo : Resource
    {
        [Export]
        public CharacterData EnemyData { get; set; }

        [Export]
        public int Count { get; set; }
    }
}
