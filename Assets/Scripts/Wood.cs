namespace DefaultNamespace
{
    public abstract class Wood : IChemistry

    {
        public bool Burnable { get; set; } = true;
        public bool Electrical { get; set; } = false;
        
    }
}