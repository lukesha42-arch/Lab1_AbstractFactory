namespace Lab1_AbstractFactory.Patterns
{
    /// <summary>Зоопарк-клієнт: працює лише з абстракціями і не знає конкретних класів тварин.</summary>
    public class Zoo
    {
        private readonly IHerbivore _herbivore;
        private readonly IPredator _predator;
        private readonly IBird _bird;

        public string Region { get; }

        public Zoo(IAnimalFactory factory)
        {
            Region = factory.RegionName;
            _herbivore = factory.CreateHerbivore();
            _predator = factory.CreatePredator();
            _bird = factory.CreateBird();
        }

        public IEnumerable<string> ShowAnimals()
        {
            yield return $"Вольєр «{Region}»:";
            yield return " • " + _herbivore.Describe();
            yield return " • " + _predator.Describe();
            yield return " • " + _bird.Describe();
        }

        public IEnumerable<string> LiveOneDay()
        {
            yield return _herbivore.Graze();
            yield return _predator.Hunt(_herbivore);
            yield return _bird.Fly();
        }
    }
}
