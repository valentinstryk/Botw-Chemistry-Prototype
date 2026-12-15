using Unity.VisualScripting;
using UnityEngine;

namespace DefaultNamespace
{
    public class ItemBurningState : ItemBaseState
    {
        private GameObject _firePrefab;
        private bool stopFire = false;

        public ItemBurningState(MaterialDesc material, ItemStateManager itemStateManager) : base(material,
            itemStateManager)
        {
        }

        public override void EnterState()
        {
            if (!material.IsMaterialBurning()) return;
            _firePrefab = Instantiate(material.Desc.ChemistryPrefab, material.transform.position, Quaternion.identity);
            material.transform.GetComponentInChildren<SphereCollider>().isTrigger = true;
        }

        public override void UpdateState()
        {
            if (material.IsMaterialBurning()) return;

            Destroy(_firePrefab);
            material.StateMachine.SwitchState(material.IdleState);
        }


        public override void PhysicsUpdate()
        {
        }
    }
}