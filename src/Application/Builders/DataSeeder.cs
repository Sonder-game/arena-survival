using Godot;
using ArenaSurvival.Domain.Data;
using Godot.Collections;

namespace ArenaSurvival.Application.Builders
{
    [Tool]
    public partial class DataSeeder : Node
    {
        // This method can be called from a custom editor plugin or by attaching this script
        // to a node in a temporary scene and running a function from the editor.
        public void GenerateData()
        {
            GD.Print("Starting data seeding...");

            CreateDirectories();
            CreateAbilities();
            CreateItems();
            CreateCharacters();
            CreateWaves();

            GD.Print("Data seeding finished.");
        }

        private void CreateDirectories()
        {
            DirAccess.MakeDirAbsolute("res://data/abilities");
            DirAccess.MakeDirAbsolute("res://data/items");
            DirAccess.MakeDirAbsolute("res://data/characters");
            DirAccess.MakeDirAbsolute("res://data/waves");
        }

        private void CreateAbilities()
        {
            var fireball = new AbilityData
            {
                Name = "Fireball",
                Description = "Launches a fiery projectile.",
                BaseValue = 10,
                BaseCooldown = 5.0f,
                LevelModifiers = 1.2f,
                Type = Archetype.Spell,
                BehaviorScriptPath = "res://src/Application/Abilities/FireballBehavior.cs"
            };
            ResourceSaver.Save(fireball, "res://data/abilities/fireball.tres");
        }

        private void CreateItems()
        {
            var boots = new ItemData
            {
                Name = "Boots of Speed",
                Modifiers = new StatModifier { StatName = "MoveSpeed", Value = 0.1f },
                Type = Archetype.Buffer
            };
            ResourceSaver.Save(boots, "res://data/items/boots_of_speed.tres");
        }

        private void CreateCharacters()
        {
             var genericEnemy = new CharacterData
            {
                Name = "Goblin",
                BaseHealth = 20,
                BaseMoveSpeed = 3,
                StartingAbility = null
            };
            ResourceSaver.Save(genericEnemy, "res://data/characters/goblin.tres");
        }

        private void CreateWaves()
        {
            var wave1 = new WaveData
            {
                Spawns = new Array<EnemySpawnInfo>
                {
                    new EnemySpawnInfo
                    {
                        EnemyData = ResourceLoader.Load<CharacterData>("res://data/characters/goblin.tres"),
                        Count = 10
                    }
                }
            };
            ResourceSaver.Save(wave1, "res://data/waves/wave_1.tres");
        }
    }
}
