namespace Lab1_AbstractFactory.Patterns
{
    public class Deer : IHerbivore
    {
        public string Name => "Козуля";
        public string Graze() => "Козуля об'їдає молоді пагони на узліссі.";
        public string Describe() => "Козуля — невеликий лісовий олень.";
    }
}
