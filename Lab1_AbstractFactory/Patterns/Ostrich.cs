namespace Lab1_AbstractFactory.Patterns
{
    public class Ostrich : IBird
    {
        public string Name => "Страус";
        public string Fly() => "Страус не літає, але бігає зі швидкістю до 70 км/год.";
        public string Describe() => "Страус — найбільший птах планети.";
    }
}
