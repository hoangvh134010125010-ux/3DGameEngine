using UnityEngine;
using UnityEngine.InputSystem;
namespace L01
{
    public class CreatDropper : MonoBehaviour
    {
        [SerializeField] private GameObject _prefab;
        [SerializeField] private float _lifeTime = 3f;
        private void Update()
        {
            if (!Keyboard.current.spaceKey.wasPressedThisFrame) return;
            Vector3 pos = transform.position;
            var crate = Instantiate(_prefab, pos, Quaternion.identity);
            Destroy (crate, _lifeTime);
        }
    }
}

