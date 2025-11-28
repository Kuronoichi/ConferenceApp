using ConferenceApp.Clasess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ConferenceApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrganizerWindow.xaml
    /// </summary>
    public partial class OrganizerWindow : Window
    {
        public OrganizerWindow()
        {
            InitializeComponent();

            if (Account.acc.GenderId == 1)
                LabelSNP.Content = "Мистер " + Account.acc.SNP;
            else
                LabelSNP.Content = "Mисс " + Account.acc.SNP;

            if (DateTime.Now.Hour >= 9 && DateTime.Now.Hour < 11)
                LabelMeetPhrase.Content = "Доброе утро!";
            if (DateTime.Now.Hour >= 11 && DateTime.Now.Hour < 18)
                LabelMeetPhrase.Content = "Добрый день!";
            if (DateTime.Now.Hour >= 18 && DateTime.Now.Hour < 24)
                LabelMeetPhrase.Content = "Добрый вечер!";
            if (DateTime.Now.Hour >= 0 && DateTime.Now.Hour < 9)
                LabelMeetPhrase.Content = "Доброй ночи!";

            var imageUri = new Uri($"pack://application:,,,/Images/Users/{Account.acc.Image}");
            var bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.UriSource = imageUri;
            bitmap.EndInit();

            ImageProfile.Source = bitmap;
        }

        private void ButtonEvents_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("В разработке","Просим прощения",
                MessageBoxButton.OK
                ,MessageBoxImage.Warning);
        }

        private void ButtonProfile_Click(object sender, RoutedEventArgs e)
        {
            new ProfileWindow().ShowDialog();
        }

        private void ButtonJuries_Click(object sender, RoutedEventArgs e)
        {
            new JuryWindow().Show();
            Close();
        }

        private void ButtonPlayers_Click(object sender, RoutedEventArgs e)
        {
            new PlayerWindow().Show();
            Close();
        }
    }
}
