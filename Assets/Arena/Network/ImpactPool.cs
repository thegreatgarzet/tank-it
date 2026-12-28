using UnityEngine;
using UnityEngine.Pool;

namespace Arena.Network
{
    /// <summary>
    /// Fica no prefab do NetworkRunner. Reaproveita os clarões dos tiros, em vez de criar e destruir um por tiro.
    /// </summary>
    public class ImpactPool : MonoBehaviour
    {
        [SerializeField] private Impact _impactPrefab;

        private ObjectPool<Impact> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<Impact>
                (
                    createFunc: CreateImpact,
                    actionOnGet: b => b.gameObject.SetActive(true),
                    actionOnRelease: b => b.gameObject.SetActive(false)
                );
        }

        /// <summary>Mostra um clarão neste ponto.</summary>
        public void Show(Vector2 position)
        {
            Impact impactFromPool = _pool.Get();

            impactFromPool.Play(position);
        }

        private Impact CreateImpact()
        {
            Impact impact = Instantiate(_impactPrefab, transform);

            impact.Finished += _pool.Release;

            return impact;
        }
    }
}
