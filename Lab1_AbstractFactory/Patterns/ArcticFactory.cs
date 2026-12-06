namespace Lab1_AbstractFactory.Patterns
{
    public class ArcticFactory : IAnimalFactory
    {
        public string RegionName => "Арктика";
        public IHerbivore CreateHerbivore() => new Reindeer();
        public IPredator CreatePredator() => new PolarBear();
        public IBird CreateBird() => new SnowyOwl();
    }
}
