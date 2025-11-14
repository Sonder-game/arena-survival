using Godot;

namespace ArenaSurvival.Domain.Entities;

public partial class PlayerController : Node
{
    private NavigationAgent3D _navAgent;
    private CharacterBody3D _characterBody;

    // Called by the PlayerBuilder to inject the dependency
    public void Initialize(NavigationAgent3D navAgent)
    {
        _navAgent = navAgent;
    }

    public override void _Ready()
    {
        // We get the parent once and store it. This is allowed as it's a direct parent,
        // not a string-based path search across the scene tree.
        _characterBody = GetParent<CharacterBody3D>();

        // Ensure multiplayer authority is respected
        if (!IsMultiplayerAuthority())
        {
            return;
        }

        // Example: Set initial target
        // SetTargetPosition(new Vector3(5, 0, 5));
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsMultiplayerAuthority())
        {
            return;
        }

        if (_navAgent.IsNavigationFinished())
        {
            _characterBody.Velocity = Vector3.Zero;
            return;
        }

        Vector3 currentPosition = _characterBody.GlobalTransform.Origin;
        Vector3 nextPathPosition = _navAgent.GetNextPathPosition();
        Vector3 newVelocity = (nextPathPosition - currentPosition).Normalized() * 5.0f; // 5.0f is speed

        _characterBody.Velocity = newVelocity;
        _characterBody.MoveAndSlide();
    }

    public void SetTargetPosition(Vector3 targetPosition)
    {
        if (IsMultiplayerAuthority())
        {
            _navAgent.TargetPosition = targetPosition;
        }
    }
}
