using UnityEngine;

namespace SoulsLike
{
    public class EnemyPatrolPoint : MonoBehaviour
    {
        [SerializeField] private int order;

        public int Order => order;

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.1f, 0.9f, 0.9f, 0.8f);
            Gizmos.DrawSphere(transform.position + Vector3.up * 0.15f, 0.15f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 0.6f);
        }
    }
}
