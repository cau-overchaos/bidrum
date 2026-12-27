using System.Collections.Generic;
using UnityEngine;

namespace BidrumStar.Playing
{
    /// <summary>Reuses the views that are placed again every frame.</summary>
    internal class ViewPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly List<T> _views = new();
        private int _usedCount;

        public ViewPool(T prefab, Transform parent)
        {
            _prefab = prefab;
            _parent = parent;
        }

        /// <summary>Starts a new frame.</summary>
        public void Begin()
        {
            _usedCount = 0;
        }

        public T Next()
        {
            if (_usedCount == _views.Count)
            {
                _views.Add(Object.Instantiate(_prefab, _parent, false));
            }

            var view = _views[_usedCount++];
            view.gameObject.SetActive(true);
            return view;
        }

        /// <summary>Hides the views which aren't used in this frame.</summary>
        public void End()
        {
            for (var i = _usedCount; i < _views.Count; i++)
            {
                _views[i].gameObject.SetActive(false);
            }
        }
    }
}
