using System;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>O clarão no ponto em que o tiro bate: cresce, some e avisa que terminou.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Impact : MonoBehaviour
    {
        private const float Duration = 0.2f;
        private const float MaxSize = 0.8f;

        /// <summary>Avisa que o clarão terminou e já pode voltar para o pool.</summary>
        public event Action<Impact> Finished;

        private SpriteRenderer _renderer;
        private float _age;

        private void Awake() => _renderer = GetComponent<SpriteRenderer>();

        public void Play(Vector2 position)
        {
            transform.position = position;
            _age = 0f;
            Draw();
        }

        private void Update()
        {
            _age += Time.deltaTime;
            Draw();

            if (_age >= Duration) Finished?.Invoke(this);
        }

        private void Draw()
        {
            float progress = Mathf.Clamp01(_age / Duration);
            transform.localScale = Vector3.one * Mathf.Lerp(0.2f, MaxSize, progress);

            Color color = _renderer.color;
            color.a = 1f - progress;
            _renderer.color = color;
        }
    }
}
