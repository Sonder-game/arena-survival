using Godot;
using ArenaSurvival.Application.Builders;

namespace ArenaSurvival.Application.Systems
{
    public partial class SceneManager : Node
    {
        private Node _currentScene = null!;

        public void LoadGameWorld()
        {
            if (_currentScene != null)
            {
                _currentScene.QueueFree();
            }

            var newWorldNode = GameSceneBuilder.CreateGameWorld();
            _currentScene = newWorldNode;
            GetTree().Root.AddChild(newWorldNode);

            GD.Print("GameWorld loaded into the scene tree.");
        }
    }
}
