namespace DefaultNamespace
{
    public class ItemStateManager
    {
        public ItemBaseState CurrentItemState { get; private set; }

        public void Initialize(ItemBaseState itemStateManager)
        {
            CurrentItemState = itemStateManager;
            CurrentItemState.EnterState();
        }
    }
}