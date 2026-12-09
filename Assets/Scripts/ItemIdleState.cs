using UnityEngine;

namespace DefaultNamespace
{
    public class ItemIdleState : ItemBaseState
    {
        public ItemIdleState(Wood wood, ItemStateManager itemStateManager) : base(wood, itemStateManager)
        {
        }

        public override void EnterState()
        {
            Debug.Log("Hello from EnterState");
        }

        public override void UpdateState()
        {
            
        }

        public override void PhysicsUpdate()
        {
        }
    }
}