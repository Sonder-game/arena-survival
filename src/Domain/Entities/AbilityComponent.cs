using Godot;
using ArenaSurvival.Domain.Data;
using System.Collections.Generic;

namespace ArenaSurvival.Domain.Entities
{
    public partial class AbilityComponent : Node
    {
        private Dictionary<AbilityData, int> _abilities = new Dictionary<AbilityData, int>();
        private Dictionary<AbilityData, double> _cooldowns = new Dictionary<AbilityData, double>();

        public void AddAbility(AbilityData ability, int level = 1)
        {
            if (_abilities.ContainsKey(ability))
            {
                _abilities[ability]++;
            }
            else
            {
                _abilities.Add(ability, level);
                _cooldowns.Add(ability, 0);
            }
        }

        public override void _Process(double delta)
        {
            foreach (var ability in _abilities.Keys)
            {
                _cooldowns[ability] -= delta;
                if (_cooldowns[ability] <= 0)
                {
                    // In a real implementation, this would dynamically instantiate and call a method
                    // from the script specified in ability.BehaviorScriptPath.
                    GD.Print($"Activating ability: {ability.Name}");
                    _cooldowns[ability] = ability.BaseCooldown;
                }
            }
        }
    }
}
