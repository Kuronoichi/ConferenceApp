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
    /// Логика взаимодействия для ProfileWindow.xaml
    /// </summary>
    public partial class ProfileWindow : Window
    {
        public ProfileWindow()
        {
            InitializeComponent();
            TextBlockSNP.Text = Account.acc.SNP;
            TextBlockRole.Text = Account.acc.RoleName;
            TextBlockBirth.Text = Account.acc.BirthdayToString;
            TextBlockCountry.Text = Account.acc.CountryCode;
            TextBlockEmail.Text = Account.acc.Email;
            TextBlockGender.Text = Account.acc.GenderName;
            TextBlockPhone.Text = Account.acc.Phone;
        }

        private void ButtonExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
