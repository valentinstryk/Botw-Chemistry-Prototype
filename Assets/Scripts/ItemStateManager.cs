using UnityEngine;

namespace DefaultNamespace
{
    public class ItemStateManager : MonoBehaviour
    {
        public ItemBaseState CurrentItemState { get; private set; }

        public void Initialize(ItemBaseState state)
        {
            CurrentItemState = state;
            CurrentItemState.EnterState();
        }

        public void SwitchState(ItemBaseState state)
        {
            CurrentItemState = state;
            CurrentItemState.EnterState();
        }
    }
}