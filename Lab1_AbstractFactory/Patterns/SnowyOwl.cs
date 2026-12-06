namespace Lab1_AbstractFactory.Patterns
{
    public class SnowyOwl : IBird
    {
        public string Name => "Біла сова";
        public string Fly() => "Біла сова безшумно ширяє над тундрою.";
        public string Describe() => "Біла сова — полярний хижий птах з білим оперенням.";
    }
}
