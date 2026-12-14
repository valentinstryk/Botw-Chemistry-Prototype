namespace DefaultNamespace
{
    public class Tree : Wood
    {
        private void Start()
        {
            StateMachine.Initialize(IdleState);
        }

        private void Update()
        {
            StateMachine.CurrentItemState.UpdateState();
        }
    }
}