using Assets.Scripts.Ecs.Components;
using System.Collections;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace Assets.Scripts.Ecs.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(DeathSystem))]
    public partial struct ExpirienceOrbSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PlayerTag>();
            state.RequireForUpdate<PlayerProgression>();
        }

        public void OnUpdate(ref SystemState state)
        {
            var player = SystemAPI.GetSingletonEntity<PlayerTag>();
            float3 playerPosition = SystemAPI.GetComponent<LocalTransform>(player).Position;
            var pickupRadius = SystemAPI.GetComponent<ExpiriencePickupSettings>(player).ExpiriencePickupRadius;

            float radiusPow2 = pickupRadius * pickupRadius;
            EntityCommandBuffer commandBuffer = new(Allocator.Temp);

            foreach((RefRO<LocalTransform> transform, RefRO<ExpirienceOrb> orb, Entity entity) in 
                SystemAPI.Query<RefRO<LocalTransform>, RefRO<ExpirienceOrb>>().WithEntityAccess())
            {
                if (math.distancesq(transform.ValueRO.Position, playerPosition) > radiusPow2)
                {
                    continue;
                }

                ExpirienceExtensions.NotifyCollected(orb.ValueRO.Id);
                AddExpirience(ref state, player, orb.ValueRO.Value);
                commandBuffer.DestroyEntity(entity);
            }

            commandBuffer.Playback(state.EntityManager);
            commandBuffer.Dispose();
        }

        private void AddExpirience(ref SystemState state, Entity player, int amount)
        {
            var progression = state.EntityManager.GetComponentData<PlayerProgression>(player);
            var attack = state.EntityManager.GetComponentData<AttackComponent>(player);
            var health = state.EntityManager.GetComponentData<HealthComponent>(player);
            var moveSpeed = state.EntityManager.GetComponentData<MoveSpeed>(player);
            var settings = state.EntityManager.GetComponentData<ExpiriencePickupSettings>(player);

            progression.Expirience += amount;

            while(progression.Expirience >= progression.ExpirienceToNextLevel)
            {
                progression.Expirience -= progression.ExpirienceToNextLevel;
                progression.Level++;
                progression.ExpirienceToNextLevel += settings.ExpirienceGrowthPerLevel;


                attack.Damage += settings.AttackPerLevel;
                health.Value += settings.HealthPerLevel;
                moveSpeed.Value += settings.SpeedPerLevel;

                Debug.Log("Level Up");
            }

            state.EntityManager.SetComponentData(player, progression);
            state.EntityManager.SetComponentData(player, attack);
            state.EntityManager.SetComponentData(player, health);
            state.EntityManager.SetComponentData(player, moveSpeed);
        }
    }
}