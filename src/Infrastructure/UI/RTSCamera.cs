using Godot;
using ArenaSurvival.Domain.Interfaces;

namespace ArenaSurvival.Infrastructure.UI
{
    public partial class RTSCamera : Camera3D, ICamera
    {
        [Export]
        public float PanSpeed { get; set; } = 10.0f;
        [Export]
        public float ZoomSpeed { get; set; } = 0.5f;
        [Export]
        public float RotationSpeed { get; set; } = 0.5f;

        private Vector3 _target = Vector3.Zero;

        public override void _Process(double delta)
        {
            // Panning with WASD
            var inputDir = Vector3.Zero;
            if (Input.IsActionPressed("move_right")) inputDir.X += 1;
            if (Input.IsActionPressed("move_left")) inputDir.X -= 1;
            if (Input.IsActionPressed("move_back")) inputDir.Z += 1;
            if (Input.IsActionPressed("move_forward")) inputDir.Z -= 1;

            Position += inputDir.Normalized() * PanSpeed * (float)delta;
        }

        public override void _Input(InputEvent @event)
        {
            // Zoom with mouse wheel
            if (@event is InputEventMouseButton mouseButtonEvent)
            {
                if (mouseButtonEvent.ButtonIndex == MouseButton.WheelUp)
                {
                    Position -= Vector3.Forward * ZoomSpeed;
                }
                if (mouseButtonEvent.ButtonIndex == MouseButton.WheelDown)
                {
                    Position += Vector3.Forward * ZoomSpeed;
                }
            }

            // Rotation with middle mouse button
            if (@event is InputEventMouseMotion mouseMotionEvent && Input.IsActionPressed("middle_mouse"))
            {
                 RotateY(Mathf.DegToRad(-mouseMotionEvent.Relative.X * RotationSpeed));
                 RotateObjectLocal(Vector3.Right, Mathf.DegToRad(-mouseMotionEvent.Relative.Y * RotationSpeed));
            }
        }
    }
}
