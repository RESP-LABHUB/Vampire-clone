using Assets.Scripts.Ecs;
using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

[UpdateInGroup(typeof(SimulationSystemGroup))]
[UpdateAfter(typeof(DamageSystem))]
public partial struct DeathSystem : ISystem
{
    public static event Action<Entity> OnDied;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<HealthComponent>();
    }

    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer commandBuffer = new EntityCommandBuffer(Allocator.Temp);

        foreach((RefRO<HealthComponent> health, Entity entity) in SystemAPI.Query<RefRO<HealthComponent>>().WithEntityAccess())
        {
            if(health.ValueRO.Value <= 0f)
            {
                OnDied?.Invoke(entity);
                commandBuffer.DestroyEntity(entity);
            }
        }

        commandBuffer.Playback(state.EntityManager);
        commandBuffer.Dispose();
    }
}
