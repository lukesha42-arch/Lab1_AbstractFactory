namespace Lab1_AbstractFactory.Patterns
{
    public class AfricaFactory : IAnimalFactory
    {
        public string RegionName => "Африка";
        public IHerbivore CreateHerbivore() => new Zebra();
        public IPredator CreatePredator() => new Lion();
        public IBird CreateBird() => new Ostrich();
    }
}
