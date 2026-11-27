using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;

namespace MonsterEnergyCollectionApp
{

    public partial class Gallery : Window
    {
        private ObservableCollection<Monster> _monsters = new ObservableCollection<Monster>();

        public Gallery(ObservableCollection<Monster> collection)
        {
            InitializeComponent();

            _monsters = collection;
            MonstersListBox.ItemsSource = _monsters;

            _monsters.CollectionChanged += Monsters_CollectionChanged;
            this.Loaded += (s, e) => CountQuantityAndPrices();
        }

        private void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {
            MonstersListBox.Items.Refresh();

            CountQuantityAndPrices();
        }

        private void Monsters_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            CountQuantityAndPrices();
        }

        private void CountQuantityAndPrices()
        {
            MonstersCountValue.Text = _monsters.Count.ToString() + " шт";   

            double prices = 0;
            foreach (Monster monster in _monsters)
            {
                prices += monster.Price;
            }

            MonstersPricesValue.Text = prices.ToString() + " ₽";
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();

            Application.Current.MainWindow.Show();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
