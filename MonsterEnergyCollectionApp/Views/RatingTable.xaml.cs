using Dapper;
using Microsoft.Data.Sqlite;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace MonsterEnergyCollectionApp
{
    public partial class RatingTable : Window
    {
        public Add addWindow;

        public ObservableCollection<TierRow> TierRows { get; set; }

        public ObservableCollection<Monster> MonstersCollection { get; set; }

        public RatingTable(ObservableCollection<Monster> collection)
        {
            InitializeComponent();

            MonstersCollection = collection;
            TierRows = new ObservableCollection<TierRow>();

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

            this.Loaded += RatingTable_Loaded;
            this.Loaded += (s, e) => CountQuantityAndPrices();
        }

        private async void RatingTable_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= RatingTable_Loaded;
            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                await GetDataFromDb();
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
            MonstersCountValue.Text = MonstersCollection.Count.ToString() + " шт";

            double prices = 0;
            foreach (Monster monster in MonstersCollection)
            {
                prices += monster.Price;
            }

            MonstersPricesValue.Text = prices.ToString() + " ₽";
        }

        private BitmapImage LoadImgAsync(string path)
        {
            if (string.IsNullOrEmpty(path) || path == "-" || !File.Exists(path)) return null;

            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;

            bitmap.EndInit();
            bitmap.Freeze();

            return bitmap;
        }

        private async Task GetDataFromDb()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string directoryPath = Path.Combine(baseDirectory, "monstersData");
            string dbPath = Path.Combine(directoryPath, "MonsterEnergy.db");
            string connectionStr = $"Data Source={dbPath};";

            IProgress<(string Mark, BitmapImage Image)> progress = 
                new Progress<(string Mark, BitmapImage Image)>(item =>
            {
                var row = TierRows.FirstOrDefault(r => r.RatingName == item.Mark);
                row?.Images.Add(item.Image);
            });

            await Task.Run(() =>
            {
                using IDbConnection db = new SqliteConnection(connectionStr);
                db.Open();
                var monsters = db.Query<Monster>("SELECT * FROM Monsters").ToList();

                foreach (var item in monsters)
                {
                    if (!string.IsNullOrEmpty(item.Image))
                    {
                        BitmapImage bitmap = LoadImgAsync(item.Image);

                        if (bitmap != null)
                        {
                            progress.Report((item.Mark.ToString(), bitmap));
                        }
                    }
                }
            });
        }

        public void AddObjectToTier(Monster monster)
        {
            int rating = monster.Mark;

            if (rating < 1 || rating > 10) return;

            var row = TierRows.FirstOrDefault(r => r.RatingName == rating.ToString());

            if (row != null)
            {
                BitmapImage bitmap = LoadImgAsync(monster.Image);
                if (bitmap != null)
                {
                    row.Images.Add(bitmap);
                }
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();

            Application.Current.MainWindow.Show();
        }

        private void AddMonster_Click(object sender, RoutedEventArgs e)
        {
            addWindow = new Add(MonstersCollection, this);
            addWindow.Show();

            this.Hide();
        }

        private void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in TierRows)
            {
                row.Images.Clear();
            }

            GetDataFromDb();
        }
    }
}
