using Godot;
using ArenaSurvival.Application.Systems;

namespace ArenaSurvival.Application.Builders;

public class GameSceneBuilder
{
    public Node3D Build()
    {
        var root = new GameScene();

        // Create a floor
        var floor = new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(40, 40) },
            Name = "Floor"
        };
        root.AddChild(floor);

        // Create lighting
        var light = new DirectionalLight3D
        {
            Position = new Vector3(0, 10, 0),
            Name = "DirectionalLight"
        };
        light.LookAt(Vector3.Zero);
        root.AddChild(light);

        // Create a camera
        var camera = new Camera3D
        {
            Position = new Vector3(0, 15, 10),
            Name = "Camera"
        };
        camera.LookAt(Vector3.Zero);
        root.AddChild(camera);

        return root;
    }
}
