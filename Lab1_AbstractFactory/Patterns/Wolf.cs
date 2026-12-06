namespace Lab1_AbstractFactory.Patterns
{
    public class Wolf : IPredator
    {
        public string Name => "Вовк";
        public string Hunt(IHerbivore prey) => $"Вовча зграя переслідує тварину «{prey.Name}».";
        public string Describe() => "Вовк — зграйний хижак лісів і степів.";
    }
}
