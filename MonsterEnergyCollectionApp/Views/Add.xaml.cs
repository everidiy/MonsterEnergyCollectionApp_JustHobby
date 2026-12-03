using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using static MonsterEnergyCollectionApp.MainWindow;

namespace MonsterEnergyCollectionApp
{
    public partial class Add : Window
    {
        private Window window;

        private ObservableCollection<Monster> _monsters = new ObservableCollection<Monster>();

        private readonly string connectionStr;

        private string tempImgStr = string.Empty;

        public Add(ObservableCollection<Monster> collection, Window window)
        {
            InitializeComponent();

            this.window = window;
            _monsters = collection;

            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string directoryPath = Path.Combine(baseDirectory, "monstersData");

            Directory.CreateDirectory(directoryPath);

            string dbPath = Path.Combine(directoryPath, "MonsterEnergy.db");
            connectionStr = $"Data Source={dbPath};";
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            Hide();
            window.Show();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Environment.Exit(0);
        }

        [STAThread]
        private void AddImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "C:\\",
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.heic)|*.jpg;*.jpeg;*.png;*.bmp;*.heic|Все файлы (*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                tempImgStr = openFileDialog.FileName;

                try
                {
                    Button btn = (Button)sender;

                    Image imgElement = btn.Template.FindName("SelectedMonsterImage", btn) as Image;

                    StackPanel promptElement = btn.Template.FindName("UploadPrompt", btn) as StackPanel;

                    if (imgElement != null && promptElement != null)
                    {
                        BitmapImage bitmap = new BitmapImage();

                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(tempImgStr);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();

                        imgElement.Source = bitmap;
                        promptElement.Visibility = Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                }
            }
        }

        private void AddNewMonster_Click(object sender, RoutedEventArgs e)
        {
            // Проверка названия
            string name = NameValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название монстра!");
                return;
            }

            // Проверка типа
            string type = TypesValue.Text.Trim();

            if (!Enum.TryParse(type, out Types monsterType) || monsterType == Types.Unknown)
            {
                MessageBox.Show("Выберите корректный тип монстра!");
                return;
            }

            // Проверка оценки
            if (MarksValue.SelectedItem is not ComboBoxItem selectedMark ||
                !int.TryParse(selectedMark.Content.ToString(), out int mark) ||
                mark < 1 || mark > 10)
            {
                MessageBox.Show("Выберите оценку от 1 до 10!");
                return;
            }

            // Проверка цены
            string priceText = PriceValue.Text.Trim().Replace(',', '.');

            if (!double.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out double price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!");
                return;
            }

            // Определение вкуса
            string taste;

            if (mark > 7)
            {
                taste = "Вкусный";
            }
            else if (mark > 4)
            {
                taste = "Обычный";
            }
            else
            {
                taste = "Ужасный";
            }

            // Сохранение изображения
            string savedImagePath = "-";

            if (!string.IsNullOrEmpty(tempImgStr) && File.Exists(tempImgStr))
            {
                try
                {
                    string targetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                    Directory.CreateDirectory(targetFolder);

                    string extension = Path.GetExtension(tempImgStr);
                    string uniqueFileName = Guid.NewGuid() + extension;

                    string finalPath = Path.Combine(targetFolder, uniqueFileName);

                    File.Copy(tempImgStr, finalPath);

                    savedImagePath = finalPath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось сохранить изображение: {ex.Message}");
                    return;
                }
            }

            Monster newMonster = new Monster()
            {
                Image = savedImagePath,
                Number = _monsters.Count + 1,
                Name = $"Monster Energy {type} {name}",
                Type = monsterType,
                Taste = taste,
                Price = price,
                Mark = mark,
                Date = MonsterDateValue.SelectedDate?.ToString("dd.MM.yyyy") ?? "—"
            };

            try
            {
                using IDbConnection db = new SqliteConnection(connectionStr);

                db.Open();

                string insertQuery = """
                    INSERT INTO Monsters
                    (Image, Name, Number, Type, Price, Taste, Mark, Date, Design)
                    VALUES
                    (@Image, @Name, @Number, @Type, @Price, @Taste, @Mark, @Date, @Design);

                    SELECT last_insert_rowid();
                    """;

                long monsterId = db.ExecuteScalar<long>(insertQuery,
                    new
                    {
                        newMonster.Image,
                        newMonster.Name,
                        newMonster.Number,
                        Type = newMonster.Type.ToString(),
                        newMonster.Price,
                        newMonster.Taste,
                        newMonster.Mark,
                        newMonster.Date
                    });

                newMonster.MonsterId = (int)monsterId;

                _monsters.Add(newMonster);

                // Обновление рейтинга
                if (window is RatingTable ratingTableWindow)
                {
                    ratingTableWindow.AddObjectToTier(newMonster);
                }
                else if (window is MainWindow mainWindow)
                {
                    mainWindow.ratingTable.AddObjectToTier(newMonster);
                }

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения в SQLite: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearFields()
        {
            PriceValue.Text = string.Empty;
            NameValue.Text = string.Empty;

            TypesValue.SelectedIndex = -1;
            MarksValue.SelectedIndex = -1;

            MonsterDateValue.SelectedDate = null;

            tempImgStr = string.Empty;

            Image imgElement = AddImageBtn.Template.FindName("SelectedMonsterImage", AddImageBtn) as Image;

            StackPanel promptElement = AddImageBtn.Template.FindName("UploadPrompt", AddImageBtn) as StackPanel;

            if (imgElement != null && promptElement != null)
            {
                imgElement.Source = null;
                promptElement.Visibility = Visibility.Visible;
            }
        }
    }
}
