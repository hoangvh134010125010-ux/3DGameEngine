using UnityEngine;
namespace L01
{
    public class LifecycleLogger : MonoBehaviour
    {
        private bool _logged;
        private void Awake() => Debug.Log("1 Awake");
        private void OnEnable() => Debug.Log("2 OnEnable");
        private void Start() => Debug.Log("3 Start");
        private void FixedUpdate() => Debug.Log("4 FixedUpdate");
        private void Update() => Debug.Log("8 Update");
        private void LateUpdate()
        {
            LogOnce("0 Lateupdate");
            _logged = true;
        }
        private void OnDisable() => Debug.Log("13 OnDisable");
        private void OnDestroy() => Debug.Log("14 OnDestroy");

        private void LogOnce(string msg)
        {
            if (!_logged) Debug.Log("msg");
        }
    }
}
