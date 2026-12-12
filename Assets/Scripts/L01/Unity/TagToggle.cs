using System.Collections.Generic;
using UnityEngine;

namespace L01
{
    public class TagToggle : MonoBehaviour
    {
        [SerializeField] string _taggetTag = "Creat";
        private readonly List<GameObject> _hidden = new();
        public void Toggle()
        {
            if (_hidden.Count > 0)
            {
                foreach (var target in _hidden) target.SetActive(true);
                _hidden.Clear();
                return;
            }
            var found = GameObject.FindGameObjectsWithTag(_taggetTag);
            foreach (var target in found) target.SetActive(false);
            _hidden.AddRange(found);
        }
    }
}
