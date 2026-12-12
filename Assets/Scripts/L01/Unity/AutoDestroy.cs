using UnityEngine;
using System.Collections;
namespace L01
{
    public class AutoDestroy : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 3f;
        [SerializeField] private float _shrinkDuration = 0.5f;
        private void Start() => Invoke(nameof(BeginShrink), _lifeTime);
        private void BeginShrink() => StartCoroutine(ShrinkRoutine());
        private IEnumerator ShrinkRoutine()
        {
            Vector3 baseScale = transform.localScale;
            for (float t = 0; t < _shrinkDuration; t += Time.deltaTime)
            {
                float k = 1f - t / _shrinkDuration;
                transform.localScale = baseScale * k;
                yield return null; 
            }
            Destroy(gameObject);
            
        }
    }
}

