using Godot;
using ArenaSurvival.Application;
using ArenaSurvival.Domain.Data;
using ArenaSurvival.Infrastructure.UI;

namespace ArenaSurvival.Application.Builders
{
    public static class GameSceneBuilder
    {
        public static Node3D CreateGameWorld()
        {
            var world = new GameWorld { Name = "GameWorld" };

            // Create the ground plane
            var ground = new StaticBody3D() { Name = "Ground" };
            var groundShape = new CollisionShape3D
            {
                Shape = new BoxShape3D { Size = new Vector3(100, 1, 100) }
            };
            ground.AddChild(groundShape);
            world.AddChild(ground);

            // Create the navigation region
            var navRegion = new NavigationRegion3D
            {
                NavigationMesh = new NavigationMesh(),
                Name = "NavigationRegion"
            };
            world.AddChild(navRegion);

            // Create a light source
            var light = new DirectionalLight3D
            {
                Name = "DirectionalLight",
                Position = new Vector3(0, 10, 0),
                Rotation = new Vector3(-0.8f, -0.6f, 0)
            };
            world.AddChild(light);

            // Add the RTS Camera
            var camera = new RTSCamera
            {
                Name = "RTSCamera",
                Position = new Vector3(0, 20, 10),
                RotationDegrees = new Vector3(-60, 0, 0)
            };
            world.AddChild(camera);

            // Create a default character for testing
            var characterData = new CharacterData { BaseMoveSpeed = 5 };
            var player = PlayerBuilder.CreatePlayer(characterData);
            world.AddChild(player);

            // Initialize the GameWorld script
            world.Initialize(player, camera);

            GD.Print("GameWorld programmatically created.");

            return world;
        }
    }
}
