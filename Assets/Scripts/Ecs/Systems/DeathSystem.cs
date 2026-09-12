using Assets.Scripts.Ecs;
using Assets.Scripts.Ecs.Components;
using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

[UpdateInGroup(typeof(SimulationSystemGroup))]
[UpdateAfter(typeof(DamageSystem))]
public partial struct DeathSystem : ISystem
{
    public static event Action<Entity> OnDied;

    private int _nextOrbId;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<HealthComponent>();
    }

    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer commandBuffer = new EntityCommandBuffer(Allocator.Temp);

        foreach((RefRO<HealthComponent> health, RefRO<LocalTransform> transform, RefRO<ExpirienceDrop> expirienceDrop, Entity entity) in 
            SystemAPI.Query<RefRO<HealthComponent>, RefRO<LocalTransform>, RefRO<ExpirienceDrop>>().WithAll<EnemyTag>().WithEntityAccess())
        {
            if(health.ValueRO.Value <= 0f)
            {
                OnDied?.Invoke(entity);
                int orbId = ++_nextOrbId;
                Entity orb = commandBuffer.CreateEntity();

                commandBuffer.AddComponent(orb, new ExpirienceOrb
                {
                    Id = orbId,
                    Value = expirienceDrop.ValueRO.Value
                });

                commandBuffer.AddComponent(orb, transform.ValueRO);
                ExpirienceExtensions.NotifyDropped(orbId, transform.ValueRO.Position);
                commandBuffer.DestroyEntity(entity);
            }
        }

        commandBuffer.Playback(state.EntityManager);
        commandBuffer.Dispose();
    }
}
