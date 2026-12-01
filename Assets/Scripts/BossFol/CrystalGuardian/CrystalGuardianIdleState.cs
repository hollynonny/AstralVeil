using UnityEngine;

namespace BossFol.CrystalGuardian
{
    public class CrystalGuardianIdleState : BossState<CrystalGuardianController>
    {
        private const float MiniChillTime = 0.5f;
        private float _miniChillTimer;
        
        public CrystalGuardianIdleState(CrystalGuardianController controller) : base(controller)
        {}

        public override void Enter()
        {
            Animator.SetBool(CrystalGuardianController.IdleHash, true);
            _miniChillTimer = MiniChillTime;
        }

        public override void LogicUpdate()
        {
            Controller.FacePlayer();

            _miniChillTimer -= Time.deltaTime;
            if (_miniChillTimer > 0) return;
            
            if (Controller.AttackCombo >= Controller.MaxAttackCombo)
                Controller.StateManager.ChangeState(Controller.States.Chill);
            else
                Controller.StateManager.ChangeState(Controller.PickNextMove());
        }

        public override void PhysicsUpdate()
        {
        }

        public override void Exit()
        {
            Animator.SetBool(CrystalGuardianController.IdleHash, false);
        }
    }
}
