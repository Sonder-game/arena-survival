using Godot;
using ArenaSurvival.Domain.Data;
using ArenaSurvival.Domain.Entities;

namespace ArenaSurvival.Application.Builders
{
    public static class EnemyBuilder
    {
        public static CharacterBody3D CreateEnemy(CharacterData data)
        {
            var enemyRoot = new EnemyController
            {
                Name = "Enemy",
                Data = data
            };

            var collisionShape = new CollisionShape3D
            {
                Name = "CollisionShape3D",
                Shape = new CapsuleShape3D { Height = 2, Radius = 0.5f }
            };
            enemyRoot.AddChild(collisionShape);

            var synchronizer = new MultiplayerSynchronizer();
            synchronizer.ReplicationConfig.AddProperty("position");
            synchronizer.ReplicationConfig.AddProperty("rotation");
            enemyRoot.AddChild(synchronizer);

            return enemyRoot;
        }
    }
}
