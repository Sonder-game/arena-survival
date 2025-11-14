using Godot;
using ArenaSurvival.Domain.Data;
using System.IO;
using Godot.Collections;

namespace ArenaSurvival.Application.Builders;

[Tool]
public partial class DataSeeder : EditorScript
{
    public override void _Run()
    {
        GD.Print("Starting data seeding...");

        string dataPath = "res://data";
        if (!Directory.Exists(ProjectSettings.GlobalizePath(dataPath)))
        {
            GD.Print($"Creating data directory: {dataPath}");
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(dataPath));
        }

        SeedAbilityData(dataPath);
        SeedCharacterData(dataPath);
        SeedItemData(dataPath);
        SeedWaveData(dataPath); // Depends on CharacterData being seeded first

        GD.Print("Data seeding complete.");
    }

    private void SeedAbilityData(string basePath)
    {
        GD.Print("Seeding AbilityData...");
        var fireball = new AbilityData
        {
            Name = "Fireball",
            Description = "Launches a fiery projectile.",
            Cooldown = 2.5f
        };

        SaveResource(fireball, Path.Combine(basePath, "fireball.tres"));
    }

    private void SeedCharacterData(string basePath)
    {
        GD.Print("Seeding CharacterData...");
        var player = new CharacterData
        {
            Name = "Player",
            MaxHealth = 100,
            MoveSpeed = 5.0f
        };
        SaveResource(player, Path.Combine(basePath, "player_char.tres"));

        var goblin = new CharacterData
        {
            Name = "Goblin",
            MaxHealth = 30,
            MoveSpeed = 4.0f
        };
        SaveResource(goblin, Path.Combine(basePath, "goblin_char.tres"));
    }

    private void SeedItemData(string basePath)
    {
        GD.Print("Seeding ItemData...");
        var healthPotion = new ItemData
        {
            Name = "Health Potion",
            Description = "Restores 25 health."
        };
        SaveResource(healthPotion, Path.Combine(basePath, "health_potion.tres"));
    }

    private void SeedWaveData(string basePath)
    {
        GD.Print("Seeding WaveData...");

        // Note: This relies on the goblin CharacterData already being created and loaded.
        // When running the seeder, Godot's ResourceLoader might not see the newly created
        // .tres files until a restart. For a seeder script, it's safer to create and
        // link resources programmatically if they are not already saved to disk.
        var goblinResource = GD.Load<CharacterData>("res://data/goblin_char.tres");
        if (goblinResource == null)
        {
            GD.PrintErr("Could not load goblin_char.tres. WaveData seeding might fail. Please run the seeder again after a restart.");
            return;
        }

        var wave1 = new WaveData
        {
            WaveNumber = 1,
            SpawnInterval = 1.5f,
            EnemiesToSpawn = new Array<CharacterData> { goblinResource, goblinResource, goblinResource }
        };
        SaveResource(wave1, Path.Combine(basePath, "wave_1.tres"));
    }

    private void SaveResource(Resource resource, string path)
    {
        Error error = ResourceSaver.Save(resource, path);
        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to save resource at {path}. Error: {error}");
        }
        else
        {
            GD.Print($"Successfully saved resource at {path}");
        }
    }
}
