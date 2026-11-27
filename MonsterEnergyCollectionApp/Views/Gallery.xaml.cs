using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace MonsterEnergyCollectionApp
{

    public partial class Gallery : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient 
        { 
            BaseAddress = new Uri("https://localhost:7240/") 
        };

        private ObservableCollection<Monster> _monsters = new ObservableCollection<Monster>();

        public Gallery()
        {
            InitializeComponent();

            MonstersListBox.ItemsSource = _monsters;
            _monsters.CollectionChanged += Monsters_CollectionChanged;

            this.Loaded += Gallery_Loaded;
        }

        private async void Gallery_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= Gallery_Loaded;
            await LoadMonstersFromApiAsync();
        }

        private async Task LoadMonstersFromApiAsync()
        {
            try
            {
                var list = await _httpClient.GetFromJsonAsync<List<Monster>>("api/monsters");

                if (list != null)
                {
                    _monsters.Clear();
                    foreach (var monster in list)
                    {
                        _monsters.Add(monster);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading monsters: {ex.Message}");
            }
        }

        private async void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {
            await LoadMonstersFromApiAsync();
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
