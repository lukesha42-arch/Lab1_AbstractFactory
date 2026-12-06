namespace Lab1_AbstractFactory.Patterns
{
    public class ForestFactory : IAnimalFactory
    {
        public string RegionName => "Ліс";
        public IHerbivore CreateHerbivore() => new Deer();
        public IPredator CreatePredator() => new Wolf();
        public IBird CreateBird() => new Woodpecker();
    }
}
