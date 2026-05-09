using UnityEngine;

namespace SoulsLike
{
    public enum EnemyState { Idle, Patrol, Chase, Attack, Staggered, Dead }

    [RequireComponent(typeof(EnemyStats), typeof(EnemyCombat))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Detection")] [SerializeField] private float detectionRange = 12f, detectionAngle = 90f, loseAggroRange = 20f;
        [Header("Movement")] [SerializeField] private float walkSpeed = 1.8f, chaseSpeed = 4.5f, rotationSpeed = 8f;
        [Header("Patrol")] [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float waitAtPoint = 2f, patrolReachThreshold = 1.5f;
        [Header("Attack")] [SerializeField] private float attackRange = 2f;

        public EnemyState CurrentState { get; private set; } = EnemyState.Idle;
        public Transform PlayerTarget { get; private set; }

        private EnemyStats stats; private EnemyCombat combat; private CharacterController cc; private Animator anim; private Transform player;
        private int patrolIdx; private float waitTimer, attackCD;
        private static readonly int hSpeed = Animator.StringToHash("Speed"), hAttack = Animator.StringToHash("Attack");

        void Awake()
        {
            stats = GetComponent<EnemyStats>(); combat = GetComponent<EnemyCombat>();
            cc = GetComponent<CharacterController>(); anim = GetComponent<Animator>();
            stats.OnDeath += () => Transition(EnemyState.Dead);
        }

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            Transition(patrolPoints.Length > 0 ? EnemyState.Patrol : EnemyState.Idle);
        }

        void Update()
        {
            if (CurrentState == EnemyState.Dead) return;
            UpdateDetection();
            switch (CurrentState)
            {
                case EnemyState.Idle: break;
                case EnemyState.Patrol: UpdatePatrol(); break;
                case EnemyState.Chase: UpdateChase(); break;
                case EnemyState.Attack: UpdateAttack(); break;
            }
            if (cc.isGrounded) cc.Move(Vector3.down * 2f * Time.deltaTime);
            else cc.Move(Physics.gravity * Time.deltaTime);
        }

        void UpdateDetection()
        {
            if (!player) return;
            float dist = Vector3.Distance(transform.position, player.position);
            if ((CurrentState == EnemyState.Idle || CurrentState == EnemyState.Patrol) && dist <= detectionRange)
            {
                float angle = Vector3.Angle(transform.forward, (player.position - transform.position).normalized);
                if (angle < detectionAngle * 0.5f || dist < 3f) { PlayerTarget = player; Transition(EnemyState.Chase); }
            }
            else if ((CurrentState == EnemyState.Chase || CurrentState == EnemyState.Attack) && dist > loseAggroRange)
            { PlayerTarget = null; Transition(EnemyState.Patrol); }
        }

        void UpdatePatrol()
        {
            if (patrolPoints.Length == 0) return;
            var tp = patrolPoints[patrolIdx]; Vector3 target = tp.position; target.y = transform.position.y;
            float dist = Vector3.Distance(transform.position, target);
            if (dist < patrolReachThreshold)
            {
                anim.SetFloat(hSpeed, 0); waitTimer += Time.deltaTime;
                if (waitTimer >= waitAtPoint) { waitTimer = 0; patrolIdx = (patrolIdx + 1) % patrolPoints.Length; }
            }
            else { Move(target, walkSpeed); anim.SetFloat(hSpeed, 0.5f); }
        }

        void UpdateChase()
        {
            if (!PlayerTarget) return;
            float dist = Vector3.Distance(transform.position, PlayerTarget.position);
            if (dist <= attackRange) Transition(EnemyState.Attack);
            else { Move(PlayerTarget.position, chaseSpeed); anim.SetFloat(hSpeed, 1); }
        }

        void UpdateAttack()
        {
            if (!PlayerTarget) { Transition(EnemyState.Chase); return; }
            FaceTarget(PlayerTarget.position, rotationSpeed * 2f);
            attackCD -= Time.deltaTime;
            if (attackCD <= 0 && combat.TryAttack()) { attackCD = combat.GetAttackInterval(); anim.SetTrigger(hAttack); }
            if (Vector3.Distance(transform.position, PlayerTarget.position) > attackRange * 1.8f) Transition(EnemyState.Chase);
        }

        void Move(Vector3 target, float speed)
        {
            Vector3 d = target - transform.position; d.y = 0;
            if (d.magnitude > 0.01f) FaceTarget(target, rotationSpeed);
            cc.Move(d.normalized * speed * Time.deltaTime);
        }

        void FaceTarget(Vector3 target, float rotSpeed)
        {
            Vector3 d = target - transform.position; d.y = 0;
            if (d.magnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), rotSpeed * Time.deltaTime);
        }

        public void ConfigurePatrolPoints(Transform[] points)
        {
            patrolPoints = points ?? new Transform[0];
            patrolIdx = 0;
        }

        public void ResetAI()
        {
            PlayerTarget = null;
            patrolIdx = 0;
            waitTimer = 0f;
            attackCD = 0f;
            if (!player) player = GameObject.FindGameObjectWithTag("Player")?.transform;
            anim?.SetFloat(hSpeed, 0f);
            CurrentState = patrolPoints.Length > 0 ? EnemyState.Patrol : EnemyState.Idle;
        }

        void Transition(EnemyState s) { if (CurrentState != EnemyState.Dead) CurrentState = s; }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.yellow; Gizmos.DrawRay(transform.position + Vector3.up, Quaternion.AngleAxis(-detectionAngle * 0.5f, Vector3.up) * transform.forward * detectionRange);
            Gizmos.DrawRay(transform.position + Vector3.up, Quaternion.AngleAxis(detectionAngle * 0.5f, Vector3.up) * transform.forward * detectionRange);
            Gizmos.color = Color.cyan; Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
