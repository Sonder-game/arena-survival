using Godot;
using ArenaSurvival.Domain.Data;
using ArenaSurvival.Domain.Entities;

namespace ArenaSurvival.Application.Builders
{
    public static class PlayerBuilder
    {
        public static CharacterBody3D CreatePlayer(CharacterData data)
        {
            var playerRoot = new PlayerController
            {
                Name = "Player",
                Data = data
            };

            var collisionShape = new CollisionShape3D
            {
                Name = "CollisionShape3D",
                Shape = new CapsuleShape3D { Height = 2, Radius = 0.5f }
            };
            playerRoot.AddChild(collisionShape);

            var navAgent = new NavigationAgent3D { Name = "NavigationAgent3D" };
            playerRoot.AddChild(navAgent);

            var abilityComponent = new AbilityComponent { Name = "AbilityComponent" };
            playerRoot.AddChild(abilityComponent);

            var inventoryComponent = new InventoryComponent { Name = "InventoryComponent" };
            playerRoot.AddChild(inventoryComponent);

            var synchronizer = new MultiplayerSynchronizer();
            synchronizer.ReplicationConfig.AddProperty("position");
            synchronizer.ReplicationConfig.AddProperty("rotation");
            playerRoot.AddChild(synchronizer);

            return playerRoot;
        }
    }
}
