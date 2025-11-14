using Godot;
using ArenaSurvival.Application.Builders;
using ArenaSurvival.Infrastructure.Network;

namespace ArenaSurvival.Application.Systems;

public partial class GameManager : Node
{
    public enum GameState
    {
        Idle,
        Initializing,
        Lobby,
        WaveInProgress,
        WaveComplete,
        GameOver
    }

    private GameState _currentState = GameState.Idle;

    // --- MultiplayerSpawner Integration ---
    private MultiplayerSpawner _multiplayerSpawner;
    private NetworkManager _networkManager;

    public override void _Ready()
    {
        // --- MultiplayerSpawner Integration ---
        _networkManager = GetNode<NetworkManager>("/root/NetworkManager");
        _networkManager.OnPlayerJoined += OnPlayerJoined;

        // Autoloads are not guaranteed to be ready in any specific order.
        // We defer the state transition to the next frame to ensure all autoloads are available.
        Callable.From(() => TransitionToState(GameState.Initializing)).CallDeferred();
    }

    public void TransitionToState(GameState newState)
    {
        if (_currentState == newState) return;

        GD.Print($"Transitioning from {_currentState} to {newState}");
        _currentState = newState;

        switch (newState)
        {
            case GameState.Initializing:
                // --- MultiplayerSpawner Integration ---
                // For demonstration, we'll just host immediately. A real UI would call this.
                _networkManager.HostGame();

                // The spawner is created, but player spawning is now deferred to OnPlayerJoined
                // which is triggered for the host immediately on server creation.
                break;
            case GameState.Lobby:
                // Handle lobby UI, player readiness, etc.
                break;
            case GameState.WaveInProgress:
                GD.Print("Game starting! Building the world...");
                var gameSceneBuilder = new GameSceneBuilder();
                var gameScene = gameSceneBuilder.Build();
                GetTree().Root.AddChild(gameScene);

                // The MultiplayerSpawner must be a child of the scene it's spawning into.
                _multiplayerSpawner = new MultiplayerSpawner
                {
                    Name = "MultiplayerSpawner",
                    SpawnPath = gameScene.GetPath() // Spawn players into the main game scene
                };
                gameScene.AddChild(_multiplayerSpawner);

                break;
            case GameState.WaveComplete:
                // Show rewards, upgrade shop etc.
                break;
            case GameState.GameOver:
                // Show game over screen, high scores etc.
                break;
            case GameState.Idle:
                break;
        }
    }

    // --- AUTHORITATIVE SPAWN FLOW ---
    private void OnPlayerJoined(long networkId)
    {
        GD.Print($"GameManager received OnPlayerJoined for ID: {networkId}");

        // The game world is created for the first player (the host).
        if (_currentState != GameState.WaveInProgress)
        {
            TransitionToState(GameState.WaveInProgress);
        }

        SpawnPlayer(networkId);
    }

    private void SpawnPlayer(long networkId)
    {
        var playerBuilder = new PlayerBuilder();
        var playerNode = playerBuilder.CreatePlayer(networkId);

        // --- CRITICAL PRE-SPAWN STEP ---
        // Set the multiplayer authority on the node *before* adding it to the spawner.
        // This ensures the node's state is correct before it gets replicated.
        playerNode.SetMultiplayerAuthority((int)networkId);

        // The MultiplayerSpawner will now handle replicating this node to all clients.
        _multiplayerSpawner.AddChild(playerNode);
        GD.Print($"Player node for {networkId} added to MultiplayerSpawner.");
    }
}
