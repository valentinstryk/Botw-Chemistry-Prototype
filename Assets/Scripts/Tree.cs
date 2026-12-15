namespace DefaultNamespace
{
    public class Tree : Wood
    {
        private void Start()
        {
            StateMachine.Initialize(IdleState);
        }

        void Update()
        {
            StateMachine.CurrentItemState.UpdateState();
        }
    }
}