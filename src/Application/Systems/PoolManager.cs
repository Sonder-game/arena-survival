using Godot;
using ArenaSurvival.Domain.Data;
using Godot.Collections;

namespace ArenaSurvival.Application.Systems
{
    public partial class PoolManager : Node
    {
        private Array<AbilityData> _abilityPool = new Array<AbilityData>();
        private Array<ItemData> _itemPool = new Array<ItemData>();

        public override void _Ready()
        {
            LoadResources("res://data/abilities", _abilityPool);
            LoadResources("res://data/items", _itemPool);
        }

        private void LoadResources<[MustBeVariant] T>(string path, Array<T> pool) where T : Resource
        {
            using var dir = DirAccess.Open(path);
            if (dir != null)
            {
                dir.ListDirBegin();
                string fileName = dir.GetNext();
                while (fileName != "")
                {
                    if (!dir.CurrentIsDir() && fileName.EndsWith(".tres"))
                    {
                        var resource = ResourceLoader.Load<T>($"{path}/{fileName}");
                        pool.Add(resource);
                    }
                    fileName = dir.GetNext();
                }
                GD.Print($"Loaded {pool.Count} resources from {path}");
            }
            else
            {
                GD.PrintErr($"Could not open directory: {path}");
            }
        }

        public Array<AbilityData> GetRandomAbilities(int count)
        {
            var randomAbilities = new Array<AbilityData>();
            _abilityPool.Shuffle();
            for (int i = 0; i < count && i < _abilityPool.Count; i++)
            {
                randomAbilities.Add(_abilityPool[i]);
            }
            return randomAbilities;
        }

        public Array<ItemData> GetRandomItems(int count)
        {
            var randomItems = new Array<ItemData>();
            _itemPool.Shuffle();
            for (int i = 0; i < count && i < _itemPool.Count; i++)
            {
                randomItems.Add(_itemPool[i]);
            }
            return randomItems;
        }
    }
}
