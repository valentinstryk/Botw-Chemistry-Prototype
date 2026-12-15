using UnityEngine;

namespace DefaultNamespace
{
    public class ItemIdleState : ItemBaseState
    {
        public ItemIdleState(MaterialDesc material, ItemStateManager itemStateManager) : base(material,
            itemStateManager)
        {
        }

        public override void EnterState()
        {
        }

        public override void UpdateState()
        {
            if (material.IsMaterialBurning())
            {
                Debug.Log("FireStarted");
                material.StateMachine.SwitchState(material.BurningState);
            }
        }


        public override void PhysicsUpdate()
        {
        }
    }
}