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
    public partial class Edit : Window
    {
        private readonly Monster _monster;
        private readonly ObservableCollection<Monster> _monsters;
        private readonly Window window;

        private string tempImgStr = string.Empty;

        private readonly string connectionStr;

        public Edit(Monster monster, ObservableCollection<Monster> monsters, Window window)
        {
            InitializeComponent();

            _monster = monster ?? throw new ArgumentNullException(nameof(monster));
            _monsters = monsters;
            this.window = window;

            string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "monstersData");

            Directory.CreateDirectory(directoryPath);

            string dbPath = Path.Combine(directoryPath, "MonsterEnergy.db");

            connectionStr = $"Data Source={dbPath};";

            Loaded += Edit_Loaded;
        }

        private void Edit_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= Edit_Loaded;
            LoadMonsterData();
        }

        private void LoadMonsterData()
        {
            EditNameValue.Text = _monster.Name;

            EditPriceValue.Text = _monster.Price.ToString(CultureInfo.InvariantCulture);

            EditTypesValue.Text = _monster.Type.ToString();

            EditMonsterDateValue.SelectedDate =
                DateTime.TryParseExact(
                    _monster.Date, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date)
                    ? date : null;

            SelectComboBoxItem(EditMarksValue, _monster.Mark.ToString());

            if (!string.IsNullOrWhiteSpace(_monster.Image) && File.Exists(_monster.Image))
            {
                ShowImage(_monster.Image);
            }
        }

        private void SelectComboBoxItem(ComboBox comboBox, string value)
        {
            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Content?.ToString() == value)
                {
                    comboBox.SelectedItem = item;
                    return;
                }
            }

            comboBox.SelectedIndex = -1;
        }

        private void ShowImage(string path)
        {
            try
            {
                Image imgElement = EditImageBtn.Template.FindName("SelectedMonsterImage", EditImageBtn) as Image;

                StackPanel promptElement = EditImageBtn.Template.FindName("UploadPrompt", EditImageBtn) as StackPanel;

                if (imgElement == null || promptElement == null)
                    return;

                if (!File.Exists(path))
                    return;

                BitmapImage bitmap = new BitmapImage();

                bitmap.BeginInit();
                bitmap.UriSource = new Uri(Path.GetFullPath(path));
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                imgElement.Source = bitmap;
                promptElement.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить изображение: {ex.Message}");
            }
        }

        private void EditImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.heic)|*.jpg;*.jpeg;*.png;*.bmp;*.heic|Все файлы (*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    tempImgStr = openFileDialog.FileName;

                    if (sender is Button btn)
                    {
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
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                }
            }
        }


        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            string name = EditNameValue.Text.Trim();
            string type = EditTypesValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название монстра.");
                return;
            }

            if (!Enum.TryParse(type, out Types monsterType) ||
                monsterType == Types.Unknown)
            {
                MessageBox.Show("Выберите корректный тип монстра.");
                return;
            }

            if (!double.TryParse(
                EditPriceValue.Text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out double price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену.");
                return;
            }

            if (EditMarksValue.SelectedItem is not ComboBoxItem selectedMark ||
                !int.TryParse(selectedMark.Content?.ToString(), out int mark) ||
                mark < 1 || mark > 10)
            {
                MessageBox.Show("Выберите оценку от 1 до 10.");
                return;
            }

            string taste = mark > 7 ? "Вкусный" :
                           mark > 4 ? "Обычный" : "Ужасный";

            string date = EditMonsterDateValue.SelectedDate?
                .ToString("dd.MM.yyyy") ?? "—";

            string savedImagePath = _monster.Image;

            // Сохраняем новое изображение, если оно выбрано
            if (!string.IsNullOrWhiteSpace(tempImgStr))
            {
                try
                {
                    string targetFolder = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, "Images");

                    Directory.CreateDirectory(targetFolder);

                    string extension = Path.GetExtension(tempImgStr);
                    string fileName = Guid.NewGuid() + extension;

                    savedImagePath = Path.Combine(targetFolder, fileName);

                    File.Copy(tempImgStr, savedImagePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось сохранить изображение: {ex.Message}");
                    return;
                }
            }

            // Формируем список изменённых полей
            var updates = new List<string>();
            var parameters = new DynamicParameters();

            parameters.Add("MonsterId", _monster.MonsterId);

            if (_monster.Name != name)
            {
                updates.Add("Name = @Name");
                parameters.Add("Name", name);
            }

            if (_monster.Type != monsterType)
            {
                updates.Add("Type = @Type");
                parameters.Add("Type", monsterType.ToString());
            }

            if (_monster.Price != price)
            {
                updates.Add("Price = @Price");
                parameters.Add("Price", price);
            }

            if (_monster.Mark != mark)
            {
                updates.Add("Mark = @Mark");
                parameters.Add("Mark", mark);
            }

            if (_monster.Taste != taste)
            {
                updates.Add("Taste = @Taste");
                parameters.Add("Taste", taste);
            }

            if (_monster.Date != date)
            {
                updates.Add("Date = @Date");
                parameters.Add("Date", date);
            }

            if (savedImagePath != _monster.Image)
            {
                updates.Add("Image = @Image");
                parameters.Add("Image", savedImagePath);
            }

            // Если изменений нет
            if (updates.Count == 0)
            {
                MessageBox.Show("Изменений не обнаружено.");
                return;
            }

            string query = $"""
                UPDATE Monsters
                SET {string.Join(", ", updates)}
                WHERE MonsterId = @MonsterId;
                """;

            try
            {
                using IDbConnection db = new SqliteConnection(connectionStr);

                int rowsAffected = db.Execute(query, parameters);

                if (rowsAffected == 0)
                {
                    MessageBox.Show("Монстр не найден в базе данных.");
                    return;
                }

                // Обновляем объект после успешного запроса
                _monster.Name = name;
                _monster.Type = monsterType;
                _monster.Price = price;
                _monster.Mark = mark;
                _monster.Taste = taste;
                _monster.Date = date;
                _monster.Image = savedImagePath;

                Hide();
                window.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка обновления SQLite:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            Hide();
            window.Show();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
