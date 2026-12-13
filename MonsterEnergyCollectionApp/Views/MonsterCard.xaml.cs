using Microsoft.Data.Sqlite;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MonsterEnergyCollectionApp
{
    /// <summary>
    /// Логика взаимодействия для MonsterCard.xaml
    /// </summary>
    public partial class MonsterCard : UserControl
    {
        public Edit editWindow;

        public MonsterCard()
        {
            InitializeComponent();
            DataContextChanged += MonsterCard_DataContextChanged;
        }

        private async void MonsterCard_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is not Monster monster || string.IsNullOrWhiteSpace(monster.Image) || monster.Image == "-")
            {
                CardImage.Source = null;
                return;
            }

            string path = monster.Image;

            BitmapImage? bitmap = await Task.Run(() =>
            {
                string fullPath = Path.GetFullPath(path);
                if (!File.Exists(fullPath))
                    return null;

                try
                {
                    var img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri(fullPath, UriKind.Absolute);
                    img.DecodePixelWidth = 250;
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.EndInit();
                    img.Freeze();
                    return img;
                }
                catch
                {
                    return null;
                }
            });

            if (DataContext == monster)
            {
                CardImage.Source = bitmap;
            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainWin = Application.Current.MainWindow as MainWindow;

            if (mainWin == null) return;

            if (this.DataContext is Monster currentMonster)
            {
                Window currentWindow = Window.GetWindow(this);

                editWindow = new Edit(currentMonster, mainWin.MonstersCollection, currentWindow);
                editWindow.Show();

                currentWindow?.Hide();
            }
        }
    }
}
