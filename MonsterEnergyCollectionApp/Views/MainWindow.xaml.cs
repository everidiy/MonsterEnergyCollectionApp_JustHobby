using Dapper;
using Microsoft.Data.Sqlite;
using MonsterEnergyCollectionApp.Views;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace MonsterEnergyCollectionApp
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Monster> MonstersCollection { get; set; }

        public Add addWindow;
        public Edit editWindow;
        public Gallery galleryWindow;
        public RatingTable ratingTable;
        public TypesCollection typesCollection;

        private readonly string connectionStr;

        public enum Types
        {
            // Big Types
            Classic,
            Ultra,
            Juiced,
            Punch,
            Java,
            Rehab,

            // Small Types (Current)
            Nitro,
            Reserve,
            Hydro,
            DragonTea,
            KillerBrew,
            TourWater,
            Import,

            // Small Types (Discontinued / Archive)
            Maxx,
            ExtraStrength,
            Muscle,
            Mutant,
            Shots,
            Unleaded,

            // Unknown Type
            Unknown
        }

        public MainWindow()
        {
            InitializeComponent();

            MonstersCollection = new ObservableCollection<Monster>();

            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string directoryPath = Path.Combine(baseDirectory, "monstersData");

            Directory.CreateDirectory(directoryPath);

            string dbPath = Path.Combine(directoryPath, "MonsterEnergy.db");
            connectionStr = $"Data Source={dbPath};";

            LoadData();

            ratingTable = new RatingTable(MonstersCollection);
            addWindow = new Add(MonstersCollection, this);
            galleryWindow = new Gallery(MonstersCollection);
            typesCollection = new TypesCollection(MonstersCollection);

            ContentGrid.Visibility = MonstersCollection.Count == 0 ? Visibility.Collapsed : Visibility.Visible;

            MonstersCollection.CollectionChanged += (s, e) =>
            {
                ContentGrid.Visibility = MonstersCollection.Count == 0 ? Visibility.Collapsed : Visibility.Visible;

                CountTastySimpleYukyMonsters();
                MonsterVault_Main.Text = MonstersCollection.Count.ToString();
                GetLastMonsterFromCollection();
            };

            MonsterVault_Main.Text = MonstersCollection.Count.ToString();

            CountTastySimpleYukyMonsters();
            GetLastMonsterFromCollection();
        }

        private void LoadData()
        {
            using IDbConnection db = new SqliteConnection(connectionStr);

            db.Open();

            string createTableQuery = """
                CREATE TABLE IF NOT EXISTS Monsters
                (
                    MonsterId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Image TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    Number INT NOT NULL,
                    Type TEXT NOT NULL,
                    Price NUMERIC NOT NULL CHECK (Price >= 0),
                    Taste TEXT NOT NULL,
                    Mark INT NOT NULL CHECK (Mark > 0 AND Mark < 11),
                    Date DATE NOT NULL
                );
                """;

            db.Execute(createTableQuery);

            var monsters = db.Query<Monster>("SELECT * FROM Monsters ORDER BY MonsterId").ToList();
            MonstersCollection.Clear();
            foreach (Monster monster in monsters)
            {
                MonstersCollection.Add(monster);
            }
        }

        private void ReloadBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadData();

                MonsterVault_Main.Text = MonstersCollection.Count.ToString();

                CountTastySimpleYukyMonsters();
                GetLastMonsterFromCollection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GetLastMonsterFromCollection()
        {
            Monster zero = new Monster()
            {
                Image = "-",
                Name = "-",
                Type = Types.Unknown,
                Price = 0,
                Taste = "-",
                Mark = 0,
                Date = "-"
            };

            Monster monster = MonstersCollection.Count > 0 ? 
                MonstersCollection[MonstersCollection.Count - 1] : zero;

            LastMonsterMark_Value.Text = monster.Mark + " / 10";
            LastMonsterName_Value.Text = monster.Name;
            LastMonsterPrice_Value.Text = monster.Price.ToString() + " ₽";
            LastMonsterTaste_Value.Text = monster.Taste;
            LastMonsterType_Value.Text = monster.Type.ToString();
            LastMonsterDate_Value.Text = monster.Date;

            try
            {
                if (!string.IsNullOrEmpty(monster.Image) && monster.Image != "-" && File.Exists(monster.Image))
                {
                    BitmapImage bitmap = new BitmapImage(new Uri(monster.Image, UriKind.Absolute));
                    LastMonsterImage.ImageSource = bitmap;
                }
                else
                {
                    LastMonsterImage.ImageSource = null;
                }

                TestImg.Text = string.Empty;
                ImageNumber_Value.Text = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка декодирования картинки: {ex.Message}");
                LastMonsterImage.ImageSource = null;
                MessageBox.Show($"Ошибка сохранения в БД: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void CountTastySimpleYukyMonsters()
        {
            int tasty = 0;
            int simple = 0;
            int yukky = 0;

            foreach (Monster monster in MonstersCollection)
            {
                if (monster.Taste == "Вкусный")
                {
                    tasty += 1;
                }
                else if (monster.Taste == "Обычный")
                {
                    simple += 1;
                }
                else
                {
                    yukky += 1;
                }
            }

            TastyMonsters_Count.Text = tasty.ToString();
            SimpleMonsters_Count.Text = simple.ToString();
            YukkyMonsters_Count.Text = yukky.ToString();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            addWindow.Show();

            this.Hide();
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            editWindow = new Edit(MonstersCollection[MonstersCollection.Count - 1], MonstersCollection, this);
            editWindow.Show();

            this.Hide();
        }

        private void GalleryBtn_Click(object sender, RoutedEventArgs e)
        {
            galleryWindow.Show();

            this.Hide();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }

        private void RatingBtn_Click(object sender, RoutedEventArgs e)
        {
            ratingTable.Show();

            this.Hide();
        }

        private void CollectionBtn_Click(object sender, RoutedEventArgs e)
        {
            typesCollection.Show();

            this.Hide();
        }
    }
}
