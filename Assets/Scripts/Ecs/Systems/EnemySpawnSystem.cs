using Assets.Scripts.Ecs.Components;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using Random = Unity.Mathematics.Random;

namespace Assets.Scripts.Ecs
{
	[UpdateInGroup(typeof(SimulationSystemGroup))]
	[UpdateAfter(typeof(PlayerMoveSystem))]
	public partial struct EnemySpawnSystem: ISystem
	{
		private EntityQuery _enemyQuery;
		private EntityArchetype _enemyArchetype;

		public void OnCreate(ref SystemState systemState)
		{
			_enemyQuery = systemState.GetEntityQuery(ComponentType.ReadOnly<EnemyTag>());
			_enemyArchetype = systemState.EntityManager.CreateArchetype(
                typeof(EnemyTag),
                typeof(MoveSpeed),
                typeof(LocalTransform),
                typeof(HealthComponent),
                typeof(AttackComponent),
				typeof(ExpirienceDrop),
				typeof(DamageRequest)
                );


            systemState.RequireForUpdate<PlayerTag>();
			systemState.RequireForUpdate<EnemySpawnConfigComponent>();
			systemState.RequireForUpdate<EnemySpawnStateComponent>();
		}

		public void OnUpdate(ref SystemState state)
		{
			RefRW<EnemySpawnStateComponent> spawnState = SystemAPI.GetSingletonRW<EnemySpawnStateComponent>();

			spawnState.ValueRW.TimeToNextSpawn -= SystemAPI.Time.DeltaTime;

			if(spawnState.ValueRO.TimeToNextSpawn > 0f)
			{
				return;
			}

			var config = SystemAPI.GetSingleton<EnemySpawnConfigComponent>();
			spawnState.ValueRW.TimeToNextSpawn = config.Interval;

			if(_enemyQuery.CalculateEntityCount() >= config.MaxEnemies)
			{
				return;
			}

			float3 playerPosition = GetPlayerPosition(ref state);
			float3 spawnPosition = GetSpawnPosition(ref spawnState.ValueRW, playerPosition, config.SpawnRadius);
			CreateEnemy(ref state, spawnPosition, config);
        }

		private float3 GetPlayerPosition(ref SystemState state)
		{
			var player = SystemAPI.GetSingletonEntity<PlayerTag>();
			var transform = SystemAPI.GetComponent<LocalTransform>(player);

			return transform.Position;
		}

		private static float3 GetSpawnPosition(ref EnemySpawnStateComponent enemySpawnState, float3 playerPosition, float spawnRadius)
		{
            var random = new Random(enemySpawnState.RandomState);
			float angle = random.NextFloat(0f, math.PI * 2f);
			enemySpawnState.RandomState = random.state;

			float3 direction = new(math.cos(angle), 0, math.sin(angle));

			return playerPosition + direction * spawnRadius;
		}

		private void CreateEnemy(ref SystemState state, float3 positon, EnemySpawnConfigComponent config)
		{
			Entity enemy = state.EntityManager.CreateEntity(_enemyArchetype);

            state.EntityManager.SetComponentData(enemy, new MoveSpeed() { Value = config.EnemySpeed });
			state.EntityManager.SetComponentData(enemy, LocalTransform.FromPosition(positon));
			state.EntityManager.SetComponentData(enemy, new HealthComponent() { Value = config.EnemyHealth });
			state.EntityManager.SetComponentData(enemy, new ExpirienceDrop() { Value = 1});
			state.EntityManager.SetComponentData(enemy, new AttackComponent()
			{
				Damage = config.EnemyAttack,
				Interval = config.EnemyAttackInterval,
				Range = config.EnemyRange,
			});
		}
	}
}