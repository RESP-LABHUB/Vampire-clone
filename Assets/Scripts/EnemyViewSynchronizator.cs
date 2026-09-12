using System;
using System.Collections.Generic;
using System.Text;
using Unity.Entities;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts
{
    class EnemyViewSynchronizator : MonoBehaviour
    {
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private float _verticalOffset = .5f;
        [SerializeField] private float _navMeshSampleDistance = 2f;

        private readonly Dictionary<Entity, GameObject> _views = new();
        private readonly Stack<GameObject> _pool = new();

        private void OnEnable()
        {
            DeathSystem.OnDied += ReturnToPool;
        }

        private void OnDisable()
        {
            DeathSystem.OnDied -= ReturnToPool;
        }

        public NavMeshAgent CreateEnemyView(Entity enemy, Vector3 position)
        {
            if(_views.TryGetValue(enemy, out GameObject existingView))
            {
                return existingView.GetComponent<NavMeshAgent>();
            }

            var viewPostion = new Vector3(position.x, position.y + _verticalOffset, position.z);

            if(NavMesh.SamplePosition(position, out NavMeshHit hit, _navMeshSampleDistance, NavMesh.AllAreas))
            {
                viewPostion = new Vector3(hit.position.x, hit.position.y + _verticalOffset, hit.position.z);
            }

            var view = GetEnemyView(viewPostion);
            var agent = view.GetComponent<NavMeshAgent>();

            if(agent != null)
            {
                agent.isStopped = false;
            }

            _views.Add(enemy, view);

            return agent;
        }

        private GameObject GetEnemyView(Vector3 position)
        {
            if(_pool.TryPop(out GameObject pooledView))
            {
                pooledView.transform.SetParent(transform);
                pooledView.SetActive(true);
                MoveView(pooledView, position);

                return pooledView;
            }

            return Instantiate(_enemyPrefab, position, Quaternion.identity, transform);
        }

        private static void MoveView(GameObject view, Vector3 position)
        {
            view.transform.rotation = Quaternion.identity;

            var agent = view.GetComponent<NavMeshAgent>();
            

            if(agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.Warp(position);

                return;
            }

            view.transform.position = position;
        }

        private void ReturnToPool(Entity enemy)
        {
            if (!_views.Remove(enemy, out GameObject view))
            {
                return;
            }

            var agent = view.GetComponent<NavMeshAgent>();

            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.ResetPath();
            }

            view.SetActive(false);
            _pool.Push(view);
        }
    }
}
