using UnityEngine;

namespace BossFol.CrystalGuardian
{
    public class CrystalGuardianLazerState : BossAttackState<CrystalGuardianController>
    {
        protected override int AnimationBoolHash => CrystalGuardianController.LazerHash;
        protected override BossState NextState => Controller.States.Idle;

        private const float TelegraphTime = 0.8f;
        private const float StopLaserTime = TelegraphTime + 0.25f;
        private const float EndTime = StopLaserTime + 1.2f;

        private float _timer;
        private bool _fired;

        public CrystalGuardianLazerState(CrystalGuardianController controller) : base(controller)
        {}

        public override void Enter()
        {
            Animator.SetBool(AnimationBoolHash, true);
            Controller.StartAction();
            
            Controller.FacePlayer();

            _timer = 0.0f;
            _fired = false;
        }

        public override void LogicUpdate()
        {
            _timer += Time.deltaTime;

            if (_timer < TelegraphTime)
            {
                Controller.Laser.Aim(Controller.DirToPlayer());
            }
            else if (_timer < StopLaserTime)
            {
            }
            else if (_timer < EndTime)
            {
                if (_fired) return;
                _fired = true;
                Controller.Laser.Fire();
            }
            else
            {
                Controller.AttackCombo++;
                StateManager.ChangeState(Controller.States.Idle);
            }
        }

        public override void PhysicsUpdate()
        {
        }

        public override void Exit()
        {
            Animator.SetBool(AnimationBoolHash, false);
            Controller.Laser.Hide();
            Controller.FinishAction();
        }
    }
}
