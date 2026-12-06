using UnityEngine;
using UnityEngine.UI;

namespace Levels.Enemies
{
    public class EnemyView : MonoBehaviour
    {
        [SerializeField] private Slider _healthLine;
        [SerializeField] private Animator _animator;
        [SerializeField, Min(0)] private float _deathDisplayTime = 0.25f;

        public void SetHealth(float value) => _healthLine.value = value;

        public void SetWalkingAnimation()
        {
            _animator.SetTrigger("WALK");
        }

        public void SetDieAnimation()
        {
            _animator.SetTrigger("DIE");
            Destroy(gameObject, _deathDisplayTime);
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void Dispose()
        {
            Destroy(gameObject);
        }

    }
}
