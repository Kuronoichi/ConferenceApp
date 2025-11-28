using ConferenceApp.Database;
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
    /// Логика взаимодействия для PlayerWindow.xaml
    /// </summary>
    public partial class PlayerWindow : Window
    {
        public PlayerWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            var players = ConferenceDBEntities.GetContext().
                Users.Where(n => n.RoleId == 1).ToList();

            DataGridPlayers.ItemsSource = players;
        }

        private void ButtonExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
            new OrganizerWindow().Show();
        }
    }
}
