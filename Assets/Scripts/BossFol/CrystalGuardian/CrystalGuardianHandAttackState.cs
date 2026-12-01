using UnityEngine;

namespace BossFol.CrystalGuardian
{
    public class CrystalGuardianHandAttackState : BossAttackState<CrystalGuardianController>
    {
        protected override int AnimationBoolHash => CrystalGuardianController.HandAttackHash;
        protected override BossState NextState => Controller.States.Idle;

        private const float AttackTime = 1.0f;
        private float _attackTimeMultiplier = 1.0f;
        private float _attackTimer;
        
        public CrystalGuardianHandAttackState(CrystalGuardianController controller) : base(controller)
        {}
        
        public override void Enter()
        {
            Animator.SetBool(AnimationBoolHash, true);
            Controller.StartAction();

            Controller.FacePlayer();
            
            Controller.ActivateHandHitBox();

            _attackTimer = AttackTime * _attackTimeMultiplier;
        }

        public override void LogicUpdate()
        {
            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0)
            {
                StateManager.ChangeState(Controller.States.Idle);
                return;
            }
        }

        public override void PhysicsUpdate()
        { }

        public override void Exit()
        {
            Animator.SetBool(AnimationBoolHash, false);
            Controller.FinishAction();
            
            Controller.DeactiveHandHitBox();

            Controller.AttackCombo++;
        }

        public void GetSpeedMultipliers(float attackTimeMultiplier)
        {
            _attackTimeMultiplier = attackTimeMultiplier;
        }
    }
}
