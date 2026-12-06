namespace Lab1_AbstractFactory.Patterns
{
    public class PolarBear : IPredator
    {
        public string Name => "Білий ведмідь";
        public string Hunt(IHerbivore prey) => $"Білий ведмідь вистежує тварину «{prey.Name}» по снігу.";
        public string Describe() => "Білий ведмідь — найбільший наземний хижак Арктики.";
    }
}
