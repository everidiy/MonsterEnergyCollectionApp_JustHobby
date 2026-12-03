using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using static MonsterEnergyCollectionApp.MainWindow;

namespace MonsterEnergyCollectionApp.Views
{
    /// <summary>
    /// Логика взаимодействия для SeriesCard.xaml
    /// </summary>
    public partial class SeriesCard : UserControl
    {
        public SeriesCard(Types type, int monstersCount)
        {
            InitializeComponent();

            TypeTextBlock.Text = type.ToString();
            CollectedCansTextBlock.Text = $"Собрано: {monstersCount} шт";

            string imageName = type switch
            {
                // Big Types
                Types.Juiced => "Juiced.png",
                Types.Classic => "Classic.png",
                //Types.Java => "Java.png",
                Types.Punch => "Punch.png",
                //Types.Rehab => "Rehab.png",
                Types.Ultra => "Ultra.png",

                // Small Types
                Types.Nitro => "Nitro.png",
                //Types.Reserve => "Reserve.png",
                //Types.Hydro => "Hydro.png",
                //Types.DragonTea => "DragonTea.png",
                //Types.KillerBrew => "KillerBrew.png",
                //Types.TourWater => "TourWater.png",
                //Types.Import => "Import.png",

                // Discontinued / Archive Types
                //Types.Maxx => "Maxx.png",
                //Types.ExtraStrength => "ExtraStrength.png",
                //Types.Muscle => "Muscle.png",
                //Types.Mutant => "Mutant.png",
                //Types.Shots => "Shots.png",
                //Types.Unleaded => "Unleaded.png",

                _ => null

            };

            if (imageName != null)
            {
                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TypeAvatars", imageName);

                TypeImage.Source = new BitmapImage(new Uri(imagePath));
            }
        }
    }
}
