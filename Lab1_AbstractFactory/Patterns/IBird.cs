namespace Lab1_AbstractFactory.Patterns
{
    /// <summary>Птах.</summary>
    public interface IBird
    {
        string Name { get; }
        string Fly();
        string Describe();
    }
}
