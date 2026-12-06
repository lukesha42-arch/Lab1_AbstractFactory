namespace Lab1_AbstractFactory.Patterns
{
    /// <summary>Хижак.</summary>
    public interface IPredator
    {
        string Name { get; }
        string Hunt(IHerbivore prey);
        string Describe();
    }
}
