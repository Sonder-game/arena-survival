using Godot;
using ArenaSurvival.Domain.Entities;

namespace ArenaSurvival.Application
{
    public partial class GameWorld : Node3D
    {
        private PlayerController _player = null!;
        private Camera3D _camera = null!;

        public void Initialize(PlayerController player, Camera3D camera)
        {
            _player = player;
            _camera = camera;
        }

        public override void _Input(InputEvent @event)
        {
            if (@event.IsActionPressed("right_click"))
            {
                var spaceState = GetWorld3D().DirectSpaceState;
                var mousePos = GetViewport().GetMousePosition();

                var from = _camera.ProjectRayOrigin(mousePos);
                var to = from + _camera.ProjectRayNormal(mousePos) * 1000;

                var query = PhysicsRayQueryParameters3D.Create(from, to);
                var result = spaceState.IntersectRay(query);

                if (result.Count > 0)
                {
                    _player.MoveTo((Vector3)result["position"]);
                }
            }
        }
    }
}
