using ConferenceApp.Database;
using ConferenceApp.Windows;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ConferenceApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Load();

            var directions = ConferenceDBEntities.GetContext().Directions.Select(x => new
            {
                Id = (int?)x.Id,
                Name = x.Name
            }).ToList();

            directions.Insert(0, new
            {
                Id = (int?)null,
                Name = "Все данные"
            });

            ComboBoxDirectionFilter.ItemsSource = directions;
        }

        public void Load()
        {
            DataGridEvents.ItemsSource = ConferenceDBEntities.GetContext().Events.ToList();
        }

        private void ComboBoxDirectionFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void DatePickerDateFilter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var events = ConferenceDBEntities.GetContext().Events.AsQueryable();
            var selectedDirection = ComboBoxDirectionFilter.SelectedItem as dynamic;

            if (selectedDirection?.Id != null)
            {
                events = events.Where(d => d.DirectionId == ComboBoxDirectionFilter.SelectedIndex);
            }

            if (DatePickerDateFilter.SelectedDate != null) 
            {
                var selectedDate = DatePickerDateFilter.SelectedDate.Value;
                events = events.Where(d => d.StartDate == DatePickerDateFilter.SelectedDate);
            }

            DataGridEvents.ItemsSource = events.ToList();
        }

        private void ButtonAuthorization_Click(object sender, RoutedEventArgs e)
        {
            new AuthorizationWindow().Show();
            this.Close();
        }
    }
}
