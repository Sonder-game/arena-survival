using Godot;
using ArenaSurvival.Domain.Data;

namespace ArenaSurvival.Domain.Entities
{
    public partial class PlayerController : CharacterBody3D
    {
        [Export]
        public CharacterData Data { get; set; } = null!;

        private NavigationAgent3D _navAgent = null!;

        public override void _Ready()
        {
            _navAgent = GetNode<NavigationAgent3D>("NavigationAgent3D");
        }

        public void MoveTo(Vector3 position)
        {
            _navAgent.TargetPosition = position;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (_navAgent.IsNavigationFinished())
            {
                Velocity = Vector3.Zero;
                return;
            }

            Vector3 nextPos = _navAgent.GetNextPathPosition();
            Velocity = GlobalPosition.DirectionTo(nextPos) * (float)Data.BaseMoveSpeed;
            MoveAndSlide();
        }
    }
}
