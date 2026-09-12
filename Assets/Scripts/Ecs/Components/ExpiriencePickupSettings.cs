using System.Collections;
using Unity.Entities;
using UnityEngine;

namespace Assets.Scripts.Ecs.Components
{
    public struct ExpiriencePickupSettings: IComponentData
    {
        public float ExpiriencePickupRadius;
        public int AttackPerLevel;
        public int HealthPerLevel;
        public float SpeedPerLevel;
        public int BaseExpirienceToNextLevel;
        public int ExpirienceGrowthPerLevel;
    }
}