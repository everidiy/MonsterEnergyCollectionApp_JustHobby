using Dapper;
using Microsoft.Data.Sqlite;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace MonsterEnergyCollectionApp
{
    public partial class RatingTable : Window
    {
        public Add addWindow;

        public ObservableCollection<TierRow> TierRows { get; set; }

        public ObservableCollection<Monster> MonstersCollection { get; set; }

        private readonly string connectionStr;

        public RatingTable(ObservableCollection<Monster> collection)
        {
            InitializeComponent();

            MonstersCollection = collection;
            TierRows = new ObservableCollection<TierRow>();

            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string directoryPath = Path.Combine(baseDirectory, "monstersData");
            string dbPath = Path.Combine(directoryPath, "MonsterEnergy.db");

            connectionStr = $"Data Source={dbPath};";

            string[] colors =
            {
                "#10B981",
                "#34D399",
                "#6EE7B7",
                "#A3E635",
                "#D9F064",
                "#FDE047",
                "#FBBF24",
                "#FB923C",
                "#F87171",
                "#EF4444"
            };

            for (int i = 10; i >= 1; i--)
            {
                TierRows.Add(new TierRow
                {
                    RatingName = i.ToString(),
                    BackgroundColor = colors[10 - i]
                });
            }

            DataContext = this;

            Loaded += RatingTable_Loaded;
        }

        private async void RatingTable_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= RatingTable_Loaded;

            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                await GetDataFromDb();
                CountQuantityAndPrices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        private void CountQuantityAndPrices()
        {
            MonstersCountValue.Text = MonstersCollection.Count + " шт";

            double prices = 0;

            foreach (Monster monster in MonstersCollection)
            {
                prices += monster.Price;
            }

            MonstersPricesValue.Text = prices + " ₽";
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
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            bitmap.Freeze();

            return bitmap;
        }

        private async Task GetDataFromDb()
        {
            var monsters = await Task.Run(() =>
            {
                using IDbConnection db = new SqliteConnection(connectionStr);

                db.Open();

                return db.Query<Monster>("SELECT * FROM Monsters").ToList();
            });

            foreach (var row in TierRows) row.Monsters.Clear();

            foreach (Monster monster in monsters)
            {
                int rating = monster.Mark;

                if (rating < 1 || rating > 10)
                    continue;

                BitmapImage bitmap = LoadImg(monster.Image);

                if (bitmap == null)
                    continue;

                var row = TierRows.FirstOrDefault(
                    r => r.RatingName == rating.ToString()
                );

                row?.Monsters.Add(new TierMonsterItem
                {
                    Monster = monster,
                    Image = bitmap
                });

                await Dispatcher.Yield(DispatcherPriority.Background);
            }

            CountQuantityAndPrices();
        }

        public void AddObjectToTier(Monster monster)
        {
            if (monster == null)
                return;

            int rating = monster.Mark;

            if (rating < 1 || rating > 10)
                return;

            var row = TierRows.FirstOrDefault(r => r.RatingName == rating.ToString());

            if (row != null)
            {
                BitmapImage bitmap = LoadImg(monster.Image);

                if (bitmap != null)
                {
                    row.Monsters.Add(new TierMonsterItem
                    {
                        Monster = monster,
                        Image = bitmap
                    });
                }
            }

            CountQuantityAndPrices();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            Hide();

            Application.Current.MainWindow.Show();
        }

        private void AddMonster_Click(object sender, RoutedEventArgs e)
        {
            addWindow = new Add(MonstersCollection, this);

            addWindow.Show();

            Hide();
        }

        private async void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                await GetDataFromDb();
                CountQuantityAndPrices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reloading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }
    }
}
