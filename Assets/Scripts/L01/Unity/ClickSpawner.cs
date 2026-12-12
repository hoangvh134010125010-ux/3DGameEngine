using UnityEngine;
using UnityEngine.InputSystem;
namespace L01
{
    public class ClickSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] _prefabs;
        [SerializeField] private float _spawnDistance = 10f;
        private Camera _camera;
        private void Awake() => _camera = Camera.main;
        private void Update()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            Vector2 mouse = Mouse.current.position.ReadValue();
            Vector3 screen = new(mouse.x, mouse.y, _spawnDistance);
            Vector3 point = _camera.ScreenToWorldPoint(screen);
            var prefab = _prefabs[Random.Range(0, _prefabs.Length)];
            Instantiate(prefab, point, Random.rotation);
        }
    }
}