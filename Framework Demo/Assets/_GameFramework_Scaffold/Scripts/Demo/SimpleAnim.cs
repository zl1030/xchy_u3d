using UnityEngine;

namespace GameFramework.Demo
{
    public class SimpleAnim : MonoBehaviour
    {
        public float Speed = 2.0f;
        public float ScaleAmount = 0.1f;
        private Vector3 _baseScale;

        private void Start()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            // 模拟呼吸
            float scale = 1.0f + Mathf.Sin(Time.time * Speed) * ScaleAmount;
            transform.localScale = _baseScale * scale;

            // 模拟旋转
            transform.Rotate(Vector3.up, 30 * Time.deltaTime);
        }
    }
}