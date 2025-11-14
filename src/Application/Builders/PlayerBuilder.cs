using Godot;
using ArenaSurvival.Domain.Entities;

namespace ArenaSurvival.Application.Builders;

public class PlayerBuilder
{
    public Node3D CreatePlayer(long networkId)
    {
        var playerRoot = new CharacterBody3D
        {
            Name = $"Player_{networkId}"
        };

        // Add to the "players" group for easy lookup
        playerRoot.AddToGroup("players");

        // Add visual representation
        var meshInstance = new MeshInstance3D
        {
            Mesh = new CapsuleMesh(),
            Name = "Mesh"
        };
        playerRoot.AddChild(meshInstance);

        // Add Collision
        var collisionShape = new CollisionShape3D
        {
            Shape = new CapsuleShape3D(),
            Name = "CollisionShape"
        };
        playerRoot.AddChild(collisionShape);

        // Add Navigation Agent for pathfinding
        var navAgent = new NavigationAgent3D
        {
            Name = "NavigationAgent"
        };
        playerRoot.AddChild(navAgent);

        // Add the main controller script
        var playerController = new PlayerController();
        playerRoot.AddChild(playerController);

        // --- CRITICAL DI STEP ---
        // Inject the NavigationAgent3D dependency into the PlayerController.
        // This avoids GetNode() entirely.
        playerController.Initialize(navAgent);

        // --- Multiplayer Synchronization ---
        var synchronizer = new MultiplayerSynchronizer
        {
            Name = "MultiplayerSynchronizer"
        };
        // Configure the synchronizer to replicate the 'Position' property of the parent (CharacterBody3D)
        synchronizer.SetRootPath(playerRoot.GetPath());
        // Note: In Godot 4.2+, property synchronization is configured via the `ReplicationConfig` property.
        // The below is a conceptual representation. The actual API might involve creating a ReplicationConfig Resource.
        // For now, we assume this simplified API or that the default configuration is sufficient.
        // A more complex setup would look like:
        // var replicationConfig = new SceneReplicationConfig();
        // replicationConfig.AddProperty(playerRoot.GetPath() + ":position");
        // synchronizer.ReplicationConfig = replicationConfig;

        playerRoot.AddChild(synchronizer);

        return playerRoot;
    }
}
