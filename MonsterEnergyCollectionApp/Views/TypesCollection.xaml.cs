using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using static MonsterEnergyCollectionApp.MainWindow;

namespace MonsterEnergyCollectionApp.Views
{
    /// <summary>
    /// Логика взаимодействия для TypesCollection.xaml
    /// </summary>
    public partial class TypesCollection : Window
    {
        private ObservableCollection<Monster> _monsters = new ObservableCollection<Monster>();

        private ObservableCollection<SeriesCard> _seriesCards = new ObservableCollection<SeriesCard>();

        public TypesCollection(ObservableCollection<Monster> monsters)
        {
            InitializeComponent();

            _monsters = monsters;
            TypesListBox.ItemsSource = _seriesCards;

            _monsters.CollectionChanged += TypesCollection_CollectionChanged;

            CountTypesOfMonsters();
        }

        private void TypesCollection_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            CountTypesOfMonsters();
        }

        private void CountTypesOfMonsters()
        {
            var types = GetUniqueTypes();

            TypesCountValue.Text = $"{types.Count} шт";

            _seriesCards.Clear();
            foreach (var type in types)
            {
                var seriesCard = new SeriesCard(type, CountMonstersOfType(type));
                _seriesCards.Add(seriesCard);
            }
        }

        private int CountMonstersOfType(Types type)
        {
            int count = 0;
            foreach (var monster in _monsters)
            {
                if (monster.Type == type)
                {
                    count++;
                }
            }
            return count;
        }

        private HashSet<Types> GetUniqueTypes()
        {
            var types = new HashSet<Types>();

            foreach (var monster in _monsters)
            {
                if (monster.Type is Types type)
                {
                    types.Add(type);
                }
            }

            return types;
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();

            Application.Current.MainWindow.Show();
        }

        private void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {
            CountTypesOfMonsters();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
