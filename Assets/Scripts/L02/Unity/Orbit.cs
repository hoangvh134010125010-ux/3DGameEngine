using Unity.VisualScripting;
using UnityEngine;
namespace L02
{
    public class Orbit : MonoBehaviour
    {
        [SerializeField] private Transform _center;
        [SerializeField] private Transform _lockTarget;
        [SerializeField] private float _orbitSpeed = 20f;
        [SerializeField] private float _spinSpeed = 60f;
        private void Update()
        {
            float dt = Time.deltaTime;
            transform.Rotate(0f, _spinSpeed * dt, 0f, Space.Self);
            if (_center != null)
            {
                Vector3 pivot = _center.position;
                float angle = _orbitSpeed * dt;
                transform.RotateAround(pivot, Vector3.up, angle);
            }
            if (_lockTarget != null) transform.LookAt(_lockTarget);
        }
    }
}

