using Godot;
using ArenaSurvival.Domain.Data;

namespace ArenaSurvival.Domain.Entities
{
    public partial class EnemyController : CharacterBody3D
    {
        [Export]
        public CharacterData Data { get; set; } = null!;

        public override void _PhysicsProcess(double delta)
        {
            // Basic AI will be added later. For now, enemies are static.
            MoveAndSlide();
        }
    }
}
