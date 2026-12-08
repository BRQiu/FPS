using System;
using System.Collections.Generic;
using UnityEngine;

namespace SixTargets
{
    public interface IAnalysisTextureCache
    {
        Texture2D GetOrCreate(string key, Func<Texture2D> factory);
        bool Contains(Texture2D texture);
    }

    /// <summary>
    /// Reuses chart textures across record/direction switches.
    /// Kept intentionally small and free of UI dependencies.
    /// </summary>
    public sealed class AnalysisTextureCache : IAnalysisTextureCache
    {
        private readonly Dictionary<string, Texture2D> _textures =
            new Dictionary<string, Texture2D>();
        private readonly Queue<string> _order = new Queue<string>();
        private readonly int _capacity;

        public AnalysisTextureCache(int capacity = 64)
        {
            _capacity = Mathf.Max(4, capacity);
        }

        public Texture2D GetOrCreate(string key, Func<Texture2D> factory)
        {
            if (string.IsNullOrEmpty(key) || factory == null) return null;
            if (_textures.TryGetValue(key, out var cached) && cached != null)
                return cached;

            var texture = factory();
            if (texture == null) return null;
            _textures[key] = texture;
            _order.Enqueue(key);
            Trim();
            return texture;
        }

        public bool Contains(Texture2D texture)
        {
            if (texture == null) return false;
            foreach (var pair in _textures)
            {
                if (pair.Value == texture) return true;
            }

            return false;
        }

        private void Trim()
        {
            while (_order.Count > _capacity)
            {
                var key = _order.Dequeue();
                if (!_textures.TryGetValue(key, out var texture)) continue;
                // Do not destroy here. The texture may still be assigned to a
                // visible RawImage; destroying it produces white panels when a
                // different chart evicts the cache.
                _textures.Remove(key);
            }
        }
    }
}
