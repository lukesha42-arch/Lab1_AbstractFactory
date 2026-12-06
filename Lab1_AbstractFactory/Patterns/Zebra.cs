namespace Lab1_AbstractFactory.Patterns
{
    public class Zebra : IHerbivore
    {
        public string Name => "Зебра";
        public string Graze() => "Зебра пасеться в савані та щипає суху траву.";
        public string Describe() => "Зебра — смугастий травоїдний ссавець африканської савани.";
    }
}
