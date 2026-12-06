namespace Lab1_AbstractFactory.Patterns
{
    public class Lion : IPredator
    {
        public string Name => "Лев";
        public string Hunt(IHerbivore prey) => $"Лев полює зграєю на тварину «{prey.Name}».";
        public string Describe() => "Лев — великий хижак, «цар звірів» савани.";
    }
}
