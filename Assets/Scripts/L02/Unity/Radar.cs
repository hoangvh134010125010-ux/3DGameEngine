using UnityEngine;
namespace L02
{
    public class Radar : MonoBehaviour
    {
        [SerializeField] private Transform[] _targets;
        [SerializeField] private float _range = 8f;
        [SerializeField] private float _fov = 30f;
        private void Update()
        {
            foreach (var target in _targets) Scan(target);
        }
        private void Scan(Transform target)
        {
            Vector3 ToTarget = target.position - transform.position;
            float angle = Vector3.Angle(transform.forward, ToTarget);
            bool seen = ToTarget.magnitude < _range && angle < _fov;
            var render = target.GetComponentInChildren<Renderer>();
            render.material.color = seen ? Color.red : Color.white;
            if (seen) Debug.DrawRay(transform.position, ToTarget);
        }
    }
}

