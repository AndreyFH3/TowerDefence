using System;

namespace Levels.Tower
{
    public  class MainTowerModel
    {
        public System.Action OnDie;
        public System.Action<float> OnDamaged;

        public float Health { get; private set; } = 50;

        public void GetDamage(float damage)
        {
            if (Health <= 0 || damage <= 0)
                return;

            Health = Math.Max(0, Health - damage);
            OnDamaged?.Invoke(Health);
            if (Health == 0)
                OnDie?.Invoke();
        }
    }
}
