using System.Collections.Generic;
using UnityEngine;

namespace SoulsLike
{
    public class LockOnTarget : MonoBehaviour
    {
        [SerializeField] private float maxLockDistance = 15f;
        [SerializeField] private float angleThreshold = 60f;
        [SerializeField] private LayerMask enemyMask = -1;

        public Transform CurrentTarget { get; private set; }
        public bool HasTarget => CurrentTarget != null;
        private PlayerInput input;
        private List<Transform> targets = new();
        private Camera cam;

        void Awake() { input = GetComponent<PlayerInput>(); cam = Camera.main; }

        void Update()
        {
            if (input.LockOnPressed) { if (HasTarget) Unlock(); else TryLock(); }
            if (!HasTarget) return;
            if (input.SwitchTargetLeft) Switch(-1);
            if (input.SwitchTargetRight) Switch(1);
            if (Vector3.Distance(transform.position, CurrentTarget.position) > maxLockDistance) Unlock();
        }

        void TryLock()
        {
            Refresh();
            if (targets.Count == 0) return;
            Transform best = null; float bestScore = float.MaxValue;
            Vector3 sc = new Vector3(Screen.width / 2f, Screen.height / 2f);
            foreach (var t in targets)
            {
                var sp = cam.WorldToScreenPoint(t.position);
                if (sp.z <= 0) continue;
                float score = Vector2.Distance(new Vector2(sp.x, sp.y), sc) * 0.5f + Vector3.Distance(transform.position, t.position) * 0.5f;
                if (score < bestScore) { bestScore = score; best = t; }
            }
            if (best) CurrentTarget = best;
        }

        public void Unlock() => CurrentTarget = null;

        void Switch(int dir)
        {
            Refresh();
            if (targets.Count < 2) return;
            targets.Sort((a, b) => cam.WorldToScreenPoint(a.position).x.CompareTo(cam.WorldToScreenPoint(b.position).x));
            int i = targets.IndexOf(CurrentTarget);
            if (i < 0) { CurrentTarget = targets[0]; return; }
            i += dir;
            if (i < 0) i = targets.Count - 1;
            if (i >= targets.Count) i = 0;
            CurrentTarget = targets[i];
        }

        void Refresh()
        {
            targets.Clear();
            foreach (var c in Physics.OverlapSphere(transform.position, maxLockDistance, enemyMask))
                if (c.TryGetComponent<IDamageable>(out var d) && !d.IsDead() && Vector3.Angle(transform.forward, (c.transform.position - transform.position).normalized) < angleThreshold)
                    targets.Add(c.transform);
        }

        void OnDrawGizmosSelected() { Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, maxLockDistance); }
    }
}
