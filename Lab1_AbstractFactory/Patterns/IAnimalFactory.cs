namespace Lab1_AbstractFactory.Patterns
{
    /// <summary>Абстрактна фабрика тварин: створює сімейство тварин одного природного регіону.</summary>
    public interface IAnimalFactory
    {
        string RegionName { get; }
        IHerbivore CreateHerbivore();
        IPredator CreatePredator();
        IBird CreateBird();
    }
}
