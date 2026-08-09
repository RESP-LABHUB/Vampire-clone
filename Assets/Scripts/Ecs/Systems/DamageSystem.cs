
using NUnit.Framework;
using Unity.Entities;
using UnityEngine;

namespace Assets.Scripts.Ecs
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(AttackSystem))]
    public partial struct DamageSystem: ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<DamageRequest>();
            state.RequireForUpdate<HealthComponent>();
        }

        public void OnUpdate(ref SystemState state)
        {
            foreach((DynamicBuffer<DamageRequest> damage, RefRW<HealthComponent> health) in 
                SystemAPI.Query<DynamicBuffer<DamageRequest>, RefRW<HealthComponent>>())
            {
                for(int i = 0; i < damage.Length; i++)
                {
                    health.ValueRW.Value -= damage[i].Amount;
                }

                damage.Clear();
            }
        }
    }
}
