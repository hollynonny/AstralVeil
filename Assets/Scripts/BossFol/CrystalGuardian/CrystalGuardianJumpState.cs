using UnityEngine;

namespace BossFol.CrystalGuardian
{
    public class CrystalGuardianJumpState : BossState<CrystalGuardianController>
    {
        public CrystalGuardianJumpState(CrystalGuardianController controller) : base(controller)
        {}

        public override void Enter()
        {
            Animator.SetBool(CrystalGuardianController.IsJumpingHash, true);
            
            Vector2 randJumpPos = new Vector2(Controller.ChooseJumpTarget(), Controller.transform.position.y);
            float jumpHeight = Random.Range(Controller.MinJumpHeight, Controller.MaxJumpHeight);

            float dx = randJumpPos.x - Controller.transform.position.x;
            Controller.FaceDirection((int)Mathf.Sign(dx));
            
            Controller.Jump(randJumpPos, jumpHeight);
        }

        public override void LogicUpdate()
        {
            
        }

        public override void PhysicsUpdate()
        {
            
        }
        
        public override void Exit()
        {
            Animator.SetBool(CrystalGuardianController.IsJumpingHash, false);
            Controller.FinishAction();
        }
    }
}
