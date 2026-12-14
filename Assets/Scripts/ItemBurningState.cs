using Unity.VisualScripting;
using UnityEngine;

namespace DefaultNamespace
{
    public class ItemBurningState : ItemBaseState
    {
        private GameObject _firePrefab;
        private bool stopFire = false;

        public ItemBurningState(Wood wood, ItemStateManager itemStateManager) : base(wood, itemStateManager)
        {
        }

        public override void EnterState()
        {
            _firePrefab = Instantiate(wood.Desc.ChemistryPrefab, wood.transform.position, Quaternion.identity);
            wood.transform.GetComponentInChildren<SphereCollider>().isTrigger = true;
            if (wood.GetComponent<Fire>() != null) return;
            wood.AddComponent<Fire>();
        }

        public override void UpdateState()
        {
            if (!wood.isBurning)
            {
                Destroy(_firePrefab);
                wood.StateMachine.SwitchState(wood.IdleState);
            }
        }


        public override void PhysicsUpdate()
        {
        }
    }
}