using UnityEngine;
using UnityEngine.InputSystem;
namespace L02
{
    public class ObjectViewer : MonoBehaviour
    {
        [SerializeField] private Transform _camera;
        [SerializeField] private InputActionReference _move;
        [SerializeField] private float _moveSpeed = 5f;
         [SerializeField] private float _turnSpeed = 0.3f;
        [SerializeField] private float _zoomSpeed = 0.01f;
        private void Update()
        {
            Vector2 input = _move.action.ReadValue<Vector2>();
            Vector3 dir = new(input.x, 0f, input.y);
            Vector3 step = dir * (_moveSpeed * Time.deltaTime);
            transform.position += step;
            Mouse mouse = Mouse.current;
            float dx = mouse.delta.ReadValue().x * _turnSpeed;
            Vector3 center = transform.position;
            if (mouse.rightButton.isPressed)
            _camera.RotateAround(center, Vector3.up, dx);
            if (mouse.leftButton.isPressed)
            transform.RotateAround(center,Vector3.up, dx );
            float zoom = mouse.scroll.ReadValue().y * _zoomSpeed;
            float y = _camera.position.y;
            _camera.Translate(0f, 0f, zoom);
        }
    }
}


