using Godot;
using ArenaSurvival.Domain.Entities;

namespace ArenaSurvival.Application.Systems;

public partial class GameScene : Node3D
{
    public override void _Input(InputEvent @event)
    {
        // Handle right-click for player movement
        if (@event is InputEventMouseButton mouseButtonEvent &&
            mouseButtonEvent.ButtonIndex == MouseButton.Right &&
            mouseButtonEvent.Pressed)
        {
            var camera = GetViewport().GetCamera3D();
            var from = camera.ProjectRayOrigin(mouseButtonEvent.Position);
            var to = from + camera.ProjectRayNormal(mouseButtonEvent.Position) * 1000;

            var spaceState = GetWorld3D().DirectSpaceState;
            var query = PhysicsRayQueryParameters3D.Create(from, to);
            var result = spaceState.IntersectRay(query);

            if (result.Count > 0)
            {
                Vector3 targetPosition = (Vector3)result["position"];

                // Find the locally controlled player and issue the command
                foreach (var child in GetTree().GetNodesInGroup("players"))
                {
                    if (child is Node3D playerNode && playerNode.IsMultiplayerAuthority())
                    {
                        // --- "No-GetNode" COMPLIANT VERSION ---
                        // Iterate through children to find the controller by type, not by name.
                        PlayerController controller = null;
                        foreach (var node in playerNode.GetChildren())
                        {
                            if (node is PlayerController playerController)
                            {
                                controller = playerController;
                                break;
                            }
                        }

                        controller?.SetTargetPosition(targetPosition);
                        break;
                    }
                }
            }
        }
    }
}
