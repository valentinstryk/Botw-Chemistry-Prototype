using UnityEngine;

namespace DefaultNamespace
{
    public class ItemBaseState : MonoBehaviour
    {
        public Wood wood;
        public ItemStateManager itemStateManager;

        public ItemBaseState(Wood wood, ItemStateManager itemStateManager)
        {
            this.wood = wood;
            this.itemStateManager = itemStateManager;
        }

        public virtual void EnterState()
        {
        }

        public virtual void UpdateState()
        {
        }

        public virtual void PhysicsUpdate()
        {
        }
    }
}