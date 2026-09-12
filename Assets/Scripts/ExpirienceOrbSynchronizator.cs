using Assets.Scripts.Ecs.Components;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts
{
    public class ExpirienceOrbSynchronizator : MonoBehaviour
    {
        [SerializeField] private GameObject _expirienceOrbPrefab;
        [SerializeField] private float _verticalOffset = .5f;

        private readonly Dictionary<int, GameObject> _views = new();
        private readonly Stack<GameObject> _pool = new();

        private void OnEnable()
        {
            ExpirienceExtensions.OnDropped += CreateOrbView;
            ExpirienceExtensions.OnCollected += ReturnToPool;
        }

        private void OnDisable()
        {
            ExpirienceExtensions.OnDropped -= CreateOrbView;
            ExpirienceExtensions.OnCollected -= ReturnToPool;
        }

        private void CreateOrbView(int orbId, float3 position)
        {
            var viewPositon = new Vector3(position.x, position.y + _verticalOffset, position.z);
            var view = GetOrbView(viewPositon);
            _views.Add(orbId, view);
        }

        private GameObject GetOrbView(Vector3 position)
        {
            if (_pool.TryPop(out GameObject pooledView))
            {
                pooledView.transform.SetParent(transform);
                pooledView.SetActive(true);

                return pooledView;
            }

            return Instantiate(_expirienceOrbPrefab, position, Quaternion.identity, transform);
        }

        private void ReturnToPool(int orbId)
        {
            if (!_views.Remove(orbId, out GameObject view))
            {
                return;
            }

            view.SetActive(false);
            _pool.Push(view);
        }
    }
}