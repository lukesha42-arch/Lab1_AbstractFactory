namespace Lab1_AbstractFactory.Patterns
{
    public class Reindeer : IHerbivore
    {
        public string Name => "Північний олень";
        public string Graze() => "Північний олень викопує з-під снігу ягель.";
        public string Describe() => "Північний олень — травоїдний мешканець тундри.";
    }
}
