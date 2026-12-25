using UnityEngine;
using System.Collections.Generic;
using Unity.Collections;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace LLib.Pixel
{
    [ExecuteAlways,
    RequireComponent(typeof(SpriteRenderer))]
    public class PixelLineRenderer : MonoBehaviour
    {
        [SerializeField] private Transform[] _points;
        [SerializeField] private Color32 _color = new Color32(255, 255, 255, 255);
        [SerializeField, Min(1)] private int _width = 320;
        [SerializeField, Min(1)] private int _height = 180;
        [SerializeField, Min(0.01f)] private float _pixelsPerUnit = 16f;

        private readonly List<Vector2Int> _pixelPoints = new List<Vector2Int>();
        private Texture2D _texture;
        private Sprite _sprite;
        private SpriteRenderer _spriteRenderer;
        private bool _isDirty;

        private void LateUpdate()
        {
            if (_spriteRenderer == null)
            {
                if (!TryGetComponent(out SpriteRenderer spriteRenderer))
                {
                    _spriteRenderer = spriteRenderer;
                    return;
                }
            }

            Prepare(_spriteRenderer);

            if (UpdatePixelPoints() || _isDirty)
            {
                Redraw();
            }
        }

        private void OnDisable()
        {
            Release();
        }

        private void OnValidate()
        {
            _isDirty = true;
    #if UNITY_EDITOR
            EditorApplication.QueuePlayerLoopUpdate();
    #endif
        }


        public void SetPoint(Transform point, int index)
        {
            if (index < 0 || index >= _pixelPoints.Count)
                return;
            
            _points[index] = point;
        }
        
        
        private void Prepare(SpriteRenderer spriteRenderer)
        {
            if (_texture != null && (_texture.width != _width || _texture.height != _height))
            {
                Release();
            }

            if (_sprite != null && _sprite.pixelsPerUnit != _pixelsPerUnit)
            {
                Release();
            }

            if (_texture == null)
            {
                _texture = new Texture2D(_width, _height, TextureFormat.RGBA32, false);
                _texture.filterMode = FilterMode.Point;
                _texture.wrapMode = TextureWrapMode.Clamp;
                _texture.hideFlags = HideFlags.HideAndDontSave;
                _isDirty = true;
            }

            if (_sprite == null)
            {
                Rect rect = new Rect(0, 0, _width, _height);
                Vector2 pivot = new Vector2(0.5f, 0.5f);
                _sprite = Sprite.Create(_texture, rect, pivot, _pixelsPerUnit, 0, SpriteMeshType.FullRect);
                _sprite.hideFlags = HideFlags.HideAndDontSave;
            }

            if (spriteRenderer.sprite != _sprite)
            {
                spriteRenderer.sprite = _sprite;
            }
        }

        private void Release()
        {
            if (TryGetComponent(out SpriteRenderer spriteRenderer) && spriteRenderer.sprite == _sprite)
            {
                spriteRenderer.sprite = null;
            }

            DestroyTarget(_sprite);
            DestroyTarget(_texture);
            _sprite = null;
            _texture = null;
        }

        private void DestroyTarget(Object target)
        {
            if (target == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }

        private bool UpdatePixelPoints()
        {
            bool changed = false;
            int count = 0;

            if (_points != null)
            {
                foreach (Transform point in _points)
                {
                    if (point == null)
                    {
                        continue;
                    }

                    Vector3 local = transform.InverseTransformPoint(point.position);
                    Vector2Int pixel = new Vector2Int(
                        Mathf.FloorToInt(local.x * _pixelsPerUnit + _width * 0.5f),
                        Mathf.FloorToInt(local.y * _pixelsPerUnit + _height * 0.5f));

                    if (count == _pixelPoints.Count)
                    {
                        _pixelPoints.Add(pixel);
                        changed = true;
                    }
                    else if (_pixelPoints[count] != pixel)
                    {
                        _pixelPoints[count] = pixel;
                        changed = true;
                    }

                    count++;
                }
            }

            if (_pixelPoints.Count > count)
            {
                _pixelPoints.RemoveRange(count, _pixelPoints.Count - count);
                changed = true;
            }

            return changed;
        }

        private void Redraw()
        {
            NativeArray<Color32> pixels = _texture.GetRawTextureData<Color32>();

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = default;
            }

            for (int i = 1; i < _pixelPoints.Count; i++)
            {
                DrawLine(pixels, _pixelPoints[i - 1], _pixelPoints[i]);
            }

            _texture.Apply(false);
            _isDirty = false;
        }

        private void DrawLine(NativeArray<Color32> pixels, Vector2Int from, Vector2Int to)
        {
            int x = from.x;
            int y = from.y;
            int dx = Mathf.Abs(to.x - x);
            int dy = -Mathf.Abs(to.y - y);
            int sx = x < to.x ? 1 : -1;
            int sy = y < to.y ? 1 : -1;
            int error = dx + dy;

            while (true)
            {
                if (x >= 0 && x < _width && y >= 0 && y < _height)
                {
                    pixels[y * _width + x] = _color;
                }

                if (x == to.x && y == to.y)
                {
                    break;
                }

                int doubled = error * 2;

                if (doubled >= dy)
                {
                    error += dy;
                    x += sx;
                }

                if (doubled <= dx)
                {
                    error += dx;
                    y += sy;
                }
            }
        }
    }
}
