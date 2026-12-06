using Lab1_AbstractFactory.Patterns;

namespace Lab1_AbstractFactory
{
    public partial class MainForm : Form
    {
        private readonly Dictionary<string, IAnimalFactory> _factories = new Dictionary<string, IAnimalFactory>
        {
            ["Африка"] = new AfricaFactory(),
            ["Арктика"] = new ArcticFactory(),
            ["Ліс"] = new ForestFactory(),
        };

        private Zoo _zoo;

        public MainForm()
        {
            InitializeComponent();
            cbRegion.Items.AddRange(_factories.Keys.ToArray());
            cbRegion.SelectedIndex = 0;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Клієнт обирає конкретну фабрику, але далі працює лише з абстракціями
            IAnimalFactory factory = _factories[(string)cbRegion.SelectedItem];
            _zoo = new Zoo(factory);
            lbLog.Items.Clear();
            foreach (string line in _zoo.ShowAnimals())
                lbLog.Items.Add(line);
            btnDay.Enabled = true;
        }

        private void btnDay_Click(object sender, EventArgs e)
        {
            lbLog.Items.Add("--- Новий день ---");
            foreach (string line in _zoo.LiveOneDay())
                lbLog.Items.Add(line);
        }
    }
}
