using UnityEngine;

namespace SoulsLike
{
    public interface IDamageable
    {
        void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDirection);
        Transform GetTransform();
        bool IsDead();
    }
}
