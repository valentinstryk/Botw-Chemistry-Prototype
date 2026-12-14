namespace DefaultNamespace
{
    public class Grass : Wood
    {
        void Start()
        {
            StateMachine.Initialize(IdleState);
        }

        void Update()
        {
            StateMachine.CurrentItemState.UpdateState();
        }
    }
}