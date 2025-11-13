using Godot;

public partial class Main : Node
{
    public override void _Ready()
    {
        // This script will be configured as the main entry point in the project settings.
        // It will be responsible for initializing the GameManager and adding it to the scene tree.
        // For now, it serves as a placeholder to ensure the project can run without a .tscn file.
        GD.Print("Project running in Code-Only mode.");

        // In a later step, this will be replaced with:
        // var gameManager = new GameManager();
        // AddChild(gameManager);
    }
}
