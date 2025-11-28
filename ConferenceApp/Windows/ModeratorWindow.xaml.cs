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
    /// Логика взаимодействия для ModeratorWindow.xaml
    /// </summary>
    public partial class ModeratorWindow : Window
    {
        public ModeratorWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            var Moderators = ConferenceDBEntities.GetContext().
                Users.Where(n => n.RoleId == 2);
            DataGridModerators.ItemsSource = Moderators;
        }

        private void ButtonNewUser_Click(object sender, RoutedEventArgs e)
        {
            new JuryModeratorRegistrationWindow().ShowDialog();
            Load();
        }

        private void ButtonExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
            new OrganizerWindow().Show();
        }
    }
}

