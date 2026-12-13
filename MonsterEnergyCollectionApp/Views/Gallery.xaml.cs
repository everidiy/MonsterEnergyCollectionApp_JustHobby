using Dapper;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MonsterEnergyCollectionApp
{
    public partial class Gallery : Window
    {
        private readonly ObservableCollection<Monster> _monsters;

        private readonly string connectionStr;

        public Gallery(ObservableCollection<Monster> collection)
        {
            InitializeComponent();

            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string directoryPath = Path.Combine(baseDirectory, "monstersData");
            string dbPath = Path.Combine(directoryPath, "MonsterEnergy.db");

            connectionStr = $"Data Source={dbPath};";

            _monsters = collection;
            MonstersListBox.ItemsSource = _monsters;
            _monsters.CollectionChanged += Monsters_CollectionChanged;

            Loaded += Gallery_Loaded;
        }

        private async void Gallery_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= Gallery_Loaded;

            if (_monsters.Count == 0)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    await LoadedData();
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
            else
            {
                CountQuantityAndPrices();
            }
        }

        private BitmapImage LoadImg(string path)
        {
            if (string.IsNullOrEmpty(path) || path == "-" || !File.Exists(path))
            {
                return null;
            }

            BitmapImage bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.UriSource = new Uri(Path.GetFullPath(path), UriKind.Absolute);
            bitmap.DecodePixelWidth = 250;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            bitmap.Freeze();

            return bitmap;
        }

        private async Task LoadedData()
        {
            var monsters = await Task.Run(() =>
            {
                using IDbConnection db = new SqliteConnection(connectionStr);

                db.Open();

                return db.Query<Monster>("SELECT * FROM Monsters").ToList();
            });

            foreach (var monster in monsters)
            {
                if (string.IsNullOrEmpty(monster.Image) || monster.Image == "-" || !File.Exists(monster.Image))
                    continue;

                _monsters.Add(monster);

                await Dispatcher.Yield(DispatcherPriority.Background);
            }

            CountQuantityAndPrices();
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
