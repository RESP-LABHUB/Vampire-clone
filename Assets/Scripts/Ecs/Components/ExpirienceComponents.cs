using System;
using System.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.Ecs.Components
{
    public struct ExpirienceDrop : IComponentData
    {
        public int Value;
    }

    public struct ExpirienceOrb : IComponentData
    {
        public int Id;
        public int Value;
    }

    public struct PlayerProgression : IComponentData
    {
        public int Level;
        public int Expirience;
        public int ExpirienceToNextLevel;
    }

    public static class ExpirienceExtensions
    {
        public static event Action<int, float3> OnDropped;
        public static event Action<int> OnCollected;

        public static void NotifyDropped(int orbId, float3 position) => OnDropped?.Invoke(orbId, position);
        public static void NotifyCollected(int orbId) => OnCollected?.Invoke(orbId);
    }
}