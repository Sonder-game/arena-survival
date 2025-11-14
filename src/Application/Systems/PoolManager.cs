using Godot;
using Godot.Collections;
using System.IO;

namespace ArenaSurvival.Application.Systems;

public partial class PoolManager : Node
{
    public Dictionary<string, Resource> AllData { get; private set; } = new();

    public override void _Ready()
    {
        GD.Print("PoolManager initializing...");
        LoadAllDataFromDisk();
    }

    private void LoadAllDataFromDisk()
    {
        string dataPath = "res://data";
        string globalPath = ProjectSettings.GlobalizePath(dataPath);

        if (!Directory.Exists(globalPath))
        {
            GD.PrintErr($"Data directory not found at {dataPath}. Did you run the DataSeeder script?");
            return;
        }

        using var dir = DirAccess.Open(dataPath);
        if (dir != null)
        {
            dir.ListDirBegin();
            string fileName = dir.GetNext();
            while (fileName != "")
            {
                if (!dir.CurrentIsDir() && fileName.EndsWith(".tres"))
                {
                    string fullPath = Path.Combine(dataPath, fileName);
                    var resource = ResourceLoader.Load(fullPath);
                    if (resource != null)
                    {
                        string resourceName = Path.GetFileNameWithoutExtension(fileName);
                        AllData[resourceName] = resource;
                        GD.Print($"Loaded data: {resourceName} from {fullPath}");
                    }
                    else
                    {
                        GD.PrintErr($"Failed to load resource at {fullPath}");
                    }
                }
                fileName = dir.GetNext();
            }
        }
        else
        {
            GD.PrintErr("Failed to open data directory.");
        }

        GD.Print($"PoolManager loaded {AllData.Count} data assets.");
    }

    public T GetData<T>(string key) where T : Resource
    {
        if (AllData.TryGetValue(key, out var resource) && resource is T typedResource)
        {
            return typedResource;
        }
        GD.PrintErr($"Data with key '{key}' of type '{typeof(T)}' not found in PoolManager.");
        return null;
    }
}
