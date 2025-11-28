using ConferenceApp.Clasess;
using ConferenceApp.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ConferenceApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        int EnterCount = 0;
        public AuthorizationWindow()
        {
            InitializeComponent();
            Captcha.CreateCaptcha(EasyCaptcha.Wpf.Captcha.LetterOption.Alphanumeric, 4);
        }

        private async void ButtonAuthorization_Click(object sender, RoutedEventArgs e)
        {
            if (EnterCount != 3)
            {
                try
                {
                    int id = 0;
                    StringBuilder err = new StringBuilder();

                    if (!int.TryParse(TextBoxId.Text, out id) &&
                        TextBoxId.Text == string.Empty)
                        err.Append("Введите корректное значение номера пользователя\n");
                    if (TextBoxPassword.Text == string.Empty)
                        err.Append("Введите корректное значение пароля\n");
                    if (!(Captcha.CaptchaText == TextBoxCaptcha.Text))
                        err.Append("Капча не пройдена, попробуйте снова\n");
                    if (ConferenceDBEntities.GetContext().
                        Users.FirstOrDefault(u => u.Id == id &&
                        u.Password == TextBoxPassword.Text) == null)
                        err.Append("Аккаунт не найден");

                    if (err.Length > 0)
                    {
                        EnterCount++;
                        MessageBox.Show(err.ToString(), "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        err.Clear();
                    }
                    else
                    {
                        EnterCount = 0;
                        err.Clear();
                        Account.acc = ConferenceDBEntities.GetContext().
                            Users.FirstOrDefault(u => u.Id == id &&
                            u.Password == TextBoxPassword.Text);
                        MessageBox.Show("Добро пожаловать!","Успешный вход!",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        if (Account.acc.RoleId == 1)
                            new PlayerWindow().Show();
                        if (Account.acc.RoleId == 2)
                            new ModeratorWindow().Show();
                        if (Account.acc.RoleId == 3)
                            new OrganizerWindow().Show();
                        if (Account.acc.RoleId == 4)
                            new JuryWindow().Show();
                        Close();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK);
                }
            }
            else
            {
                ButtonAuthorization.IsEnabled = false;
                await Task.Delay(10000);
                ButtonAuthorization.IsEnabled = true;
                EnterCount = 0;
            }
        }
    }
}
