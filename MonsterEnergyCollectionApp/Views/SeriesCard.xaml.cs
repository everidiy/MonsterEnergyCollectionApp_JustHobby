using System.Windows.Controls;
using static MonsterEnergyCollectionApp.MainWindow;

namespace MonsterEnergyCollectionApp.Views
{
    /// <summary>
    /// Логика взаимодействия для SeriesCard.xaml
    /// </summary>
    public partial class SeriesCard : UserControl
    {
        public SeriesCard(Types type, int monstersCount)
        {
            InitializeComponent();

            TypeTextBlock.Text = type.ToString();
            CollectedCansTextBlock.Text = $"Собрано: {monstersCount} шт";
        }
    }
}
