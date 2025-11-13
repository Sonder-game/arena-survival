using Godot;
using System;
using ArenaSurvival.Domain.Interfaces;
using ArenaSurvival.Application.Builders;
using ArenaSurvival.Domain.Data;

namespace ArenaSurvival.Application.Systems
{
    public partial class GameManager : Node
    {
        private SceneManager _sceneManager = null!;
        private WaveManager _waveManager = null!;
        private ShopManager _shopManager = null!;
        private PoolManager _poolManager = null!;
        private MultiplayerSpawner _playerSpawner = null!;
        private INetworkManager _networkManager = null!;

        public enum GameState
        {
            Lobby,
            WaveInProgress,
            ShopPhase,
            BossFight,
            GameEnd
        }

        private GameState _currentState;

        public override void _Ready()
        {
            _sceneManager = new SceneManager();
            AddChild(_sceneManager);

            _poolManager = new PoolManager();
            AddChild(_poolManager);

            _waveManager = new WaveManager();
            _waveManager.WaveCompleted += () => TransitionToState(GameState.ShopPhase);
            AddChild(_waveManager);

            _shopManager = new ShopManager();
            _shopManager.ShopPhaseEnded += () => TransitionToState(GameState.WaveInProgress);
            AddChild(_shopManager);

            _playerSpawner = new MultiplayerSpawner { SpawnPath = GetPath() };
            AddChild(_playerSpawner);

            _networkManager = GetNode<INetworkManager>("/root/NetworkManager");
            _networkManager.OnPlayerJoined += SpawnPlayer;

            _currentState = GameState.Lobby;
            GD.Print("GameManager initialized. Current state: Lobby");
        }

        private void SpawnPlayer(long peerId)
        {
            if (!Multiplayer.IsServer()) return;

            var characterData = new CharacterData { BaseMoveSpeed = 5 };
            var newPlayer = PlayerBuilder.CreatePlayer(characterData);
            newPlayer.Name = peerId.ToString();
            newPlayer.SetMultiplayerAuthority((int)peerId);
            _playerSpawner.AddChild(newPlayer);
        }

        public void TransitionToState(GameState newState)
        {
            if (_currentState == newState) return;

            GD.Print($"Transitioning from {_currentState} to {newState}");
            _currentState = newState;

            switch (_currentState)
            {
                case GameState.Lobby:
                    TransitionToState(GameState.WaveInProgress);
                    break;
                case GameState.WaveInProgress:
                    _sceneManager.LoadGameWorld();
                    _waveManager.StartWave(1);
                    break;
                case GameState.ShopPhase:
                    _shopManager.StartShopPhase();
                    break;
                case GameState.BossFight:
                    break;
                case GameState.GameEnd:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
