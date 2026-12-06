namespace Lab1_AbstractFactory.Patterns
{
    public class Woodpecker : IBird
    {
        public string Name => "Дятел";
        public string Fly() => "Дятел перелітає між деревами хвилястим польотом.";
        public string Describe() => "Дятел — лісовий птах, що видовбує комах з кори.";
    }
}
