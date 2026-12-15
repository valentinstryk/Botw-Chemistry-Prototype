using UnityEngine;

namespace DefaultNamespace
{
    public class ItemBaseState : MonoBehaviour
    {
        public MaterialDesc material;
        public ItemStateManager itemStateManager;

        public ItemBaseState(MaterialDesc material, ItemStateManager itemStateManager)
        {
            this.material = material;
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