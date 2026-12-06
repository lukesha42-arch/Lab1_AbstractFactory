namespace Lab1_AbstractFactory.Patterns
{
    /// <summary>Травоїдна тварина.</summary>
    public interface IHerbivore
    {
        string Name { get; }
        string Graze();
        string Describe();
    }
}
