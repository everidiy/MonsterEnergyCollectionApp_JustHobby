using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Net.Http;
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

        public TypesCollection(ObservableCollection<Monster> monsters)
        {
            InitializeComponent();

            _monsters = monsters;
            TypesListBox.ItemsSource = _monsters;

            _monsters.CollectionChanged += TypesCollection_CollectionChanged;
        }

        private void TypesCollection_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            CountTypesOfMonsters();
        }

        private void CountTypesOfMonsters()
        {
            var types = new HashSet<Types>();

            foreach (var monster in _monsters)
            {
                if (monster.Type is Types type)
                {
                    types.Add(type);
                }
            }

            TypesCountValue.Text = types.Count.ToString();
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();

            Application.Current.MainWindow.Show();
        }

        private void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
