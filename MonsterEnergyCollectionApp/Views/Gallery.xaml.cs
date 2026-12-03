using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;

namespace MonsterEnergyCollectionApp
{
    public partial class Gallery : Window
    {
        private readonly ObservableCollection<Monster> _monsters;

        public Gallery(ObservableCollection<Monster> collection)
        {
            InitializeComponent();

            _monsters = collection;
            MonstersListBox.ItemsSource = _monsters;
            _monsters.CollectionChanged += Monsters_CollectionChanged;
            
            Loaded += (s, e) =>
            {
                CountQuantityAndPrices();
            };
        }

        private void Monsters_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            CountQuantityAndPrices();
        }

        private void CountQuantityAndPrices()
        {
            MonstersCountValue.Text = $"{_monsters.Count} шт";

            double prices = 0;

            foreach (Monster monster in _monsters)
            {
                prices += monster.Price;
            }

            MonstersPricesValue.Text = $"{prices} ₽";
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            Hide();

            Application.Current.MainWindow.Show();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }

        private void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {
            MonstersListBox.Items.Refresh();

            CountQuantityAndPrices();
        }
    }
}
