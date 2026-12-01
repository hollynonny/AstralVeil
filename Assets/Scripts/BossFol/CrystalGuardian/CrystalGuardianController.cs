using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

namespace BossFol.CrystalGuardian
{
    public class CrystalGuardianController : BossController
    {
        public static readonly int IdleHash = Animator.StringToHash("Idle");
        public static readonly int IsJumpingHash = Animator.StringToHash("IsJumping");
        public static readonly int ChillHash = Animator.StringToHash("Chill");
        public static readonly int HandAttackHash = Animator.StringToHash("HandAttack");
        public static readonly int LazerHash = Animator.StringToHash("Lazer");
    
        public CrystalGuardianStates States { get; private set; }

        [SerializeField] private Transform leftWallPos;
        [SerializeField] private Transform rightWallPos;
        
        [SerializeField] private GameObject handHitBox;

        [SerializeField] private Laser laser;
        public Laser Laser => laser;
        
        public float MinJumpHeight { get; } = 2.0f;
        public float MaxJumpHeight { get; } = 10.0f;
        
        private const float MaxJumpDistance = 12.0f;
        private const float JumpDuration = 1.0f;

        protected override BossState CreateStates()
        {
            States = new CrystalGuardianStates(this);
            return States.Idle;
        }

        protected override void OnDeath()
        {
            StateManager.ChangeState(States.Death);
        }

        protected override void OnPhaseChanged(int phase)
        {
            if (phase == 0 || phases.Length == 0) return;
            
            PhaseSettings s = CurrentPhase;
            MoveSpeedMultiplier = s.moveSpeedMultiplier;
            Animator.speed = s.moveSpeedMultiplier;
            
            States.HandAttack.GetSpeedMultipliers(s.attackSpeedMultiplier);
        }

        public BossState PickNextMove()
        {
            float roll = Random.Range(0.0f, 1.0f);
            if (roll <= 0.6f) return PickNextAttack();

            return PickWeighted(new (BossState state, float weight)[]
            {
               (States.Move, 50.0f),
               (States.Jump, 50.0f)
            }) ?? States.Idle;
        }

        public BossState PickNextAttack()
        {
            PhaseSettings s = CurrentPhase;
            return PickWeighted(new (BossState state, float weight)[]
            {
                (States.HandAttack, s.GetWeight("handWeight")),
                (States.Lazer, s.GetWeight("lazerWeight"))
            }) ?? States.Idle;
        }

        private BossState PickWeighted((BossState state, float weight)[] pool)
        {
            float total = 0.0f;
            foreach(var p in pool) total += Mathf.Max(0.0f, p.weight);
            if(total <= 0.0f) return null;
            
            float roll = Random.Range(0.0f, total);
            foreach (var p in pool)
            {
                if (p.weight <= 0.0f) continue;
                roll -= p.weight;
                if (roll <= 0.0f) return p.state;
            }

            return null;
        }

        public void ActivateHandHitBox() => SetHandHitBox(true);
        public void DeactiveHandHitBox() => SetHandHitBox(false);
        
        private void SetHandHitBox(bool enableBox)
        {
            handHitBox.SetActive(enableBox);
        }

        public float ChooseJumpTarget()
        {
            float pos = transform.position.x;
            float min = Mathf.Max(leftWallPos.position.x, pos - MaxJumpDistance);
            float max = Mathf.Min(rightWallPos.position.x, pos + MaxJumpDistance);
            return Random.Range(min, max);
        }

        public void Jump(Vector2 target, float height)
        {
            StartAction();
            StartCoroutine(Jump(target, height, JumpDuration));
        }

        private IEnumerator Jump(Vector2 target, float height, float duration)
        {
            Vector2 startPos = transform.position;
            float elapsed = 0.0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float elapsedPercent = Mathf.Min(elapsed / duration, 1.0f);
                
                Vector2 currentPos = Vector2.Lerp(startPos, target, elapsedPercent);
                
                float heightOffset = 4 * height * elapsedPercent * (1.0f - elapsedPercent);
                currentPos.y += heightOffset;
                
                transform.position = currentPos;

                yield return null;
            }
            
            transform.position = target;
            
            FinishAction();
            StateManager.ChangeState(States.Idle);
        }

        public Vector2 DirToPlayer()
        {
            return HasPlayer
                ? ((Vector2)Player.position - (Vector2)laser.transform.position).normalized
                : new Vector2(FacingDirection, 0.0f);
        }
    }
}
