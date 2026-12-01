using UnityEngine;

namespace BossFol.CrystalGuardian
{
    public class CrystalGuardianMoveState : BossState<CrystalGuardianController>
    {
        private const float MoveTime = 0.5f;
        private float _moveTimer;
        
        public CrystalGuardianMoveState(CrystalGuardianController controller) : base(controller)
        {
            
        }

        public override void Enter()
        {
            Animator.SetBool(BossController.MovesTowardsPlayerHash, true);
            
            Controller.StartAction();
            
            _moveTimer = MoveTime;
        }

        public override void LogicUpdate()
        {
            Controller.FacePlayer();
            
            _moveTimer -= Time.deltaTime;
            if (_moveTimer <= 0f)
            {
                Controller.StateManager.ChangeState(Controller.States.Idle);
                return;
            }
        }

        public override void PhysicsUpdate()
        {
            Controller.MoveTowardsPlayer();
        }

        public override void Exit()
        {
            Animator.SetBool(BossController.MovesTowardsPlayerHash, false);
            
            Controller.StopMovement();
            
            Controller.FinishAction();
        }
    }
}
