using ConferenceApp.Database;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для JuryModeratorRegistrationWindow.xaml
    /// </summary>
    public partial class JuryModeratorRegistrationWindow : Window
    {
        public JuryModeratorRegistrationWindow()
        {
            InitializeComponent();
            int idd = ConferenceDBEntities.GetContext().Users.ToList().Last().Id + 1;
            TextboxId.Text = Convert.ToString(idd);
            ComboboxRole.ItemsSource = ConferenceDBEntities.GetContext().
                Roles.Where(n => n.Name == "Жюри" || n.Name == "Модератор").ToList();
            ComboboxGender.ItemsSource = ConferenceDBEntities.GetContext().
                Genders.ToList();
            ComboboxDirection.ItemsSource = ConferenceDBEntities.GetContext().
                Directions.ToList();
            ComboboxEvent.ItemsSource = ConferenceDBEntities.GetContext().
                Events.ToList();
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {
            var err = new StringBuilder();
            string pattern = @"^\+7\(\d{3}\)-\d{3}-\d{2}-\d{2}$";
            string specialsymbols = "!@#$%^&*()_+=-~";

            if (TextboxPhone.Text == string.Empty ||
                TextboxSNP.Text == string.Empty ||
                TextboxId.Text == string.Empty ||
                TextboxEmail.Text == string.Empty ||
                (TextBoxPassword.Text == string.Empty &&
                PasswordBoxPassword.Password == string.Empty))
                err.AppendLine("Заполните все поля, пожалуйста\n");

            if (!Regex.IsMatch(TextboxPhone.Text, pattern))
            {
                err.Append("Напишите номер в соответствии с шаблоном\n");
                TextboxPhone.Text = "+7(___)-___-__-__";
            }

            try
            {
                MailAddress mail = new MailAddress(TextboxEmail.Text);
            }
            catch
            {
                err.Append("Исправьте адрес электронной почты\n");
            }

            bool HasDigit(string str)
            {
                foreach (char n in str)
                {
                    if (char.IsDigit(n))
                        return true;
                }
                return false;
            }

            bool HasUpper(string str)
            {
                foreach (char n in str)
                {
                    if (char.IsUpper(n))
                        return true;
                }
                return false;
            }

            bool HasLower(string str)
            {
                foreach (char n in str)
                {
                    if (char.IsLower(n))
                        return true;
                }
                return false;
            }

            bool HasSpecialSymbol(string str)
            {
                foreach (char n in str)
                {
                    foreach (char c in specialsymbols)
                        if (c == n)
                            return true;
                }
                return false;
            }

            string password = CheckBoxVisibilityPassword.IsChecked == true
            ? TextBoxPassword.Text
            : PasswordBoxPassword.Password;

            if (password.Length < 6)
                err.Append("Пароль должен быть не менее 6 символов\n");
            if (!HasDigit(password))
                err.Append("Пароль должен содержать цифры\n");
            if (!HasUpper(password))
                err.Append("Пароль должен содержать заглавные буквы\n");
            if (!HasLower(password))
                err.Append("Пароль должен содержать строчные буквы\n");
            if (!HasSpecialSymbol(password))
                err.Append("Пароль должен содержать специальные символы\n");

            if (password != PasswordBoxRepeatPassword.Password)
                err.Append("Неправильно повторён пароль\n");

            if (ComboboxGender.SelectedItem == null)
                err.Append("Выберите пол\n");
            if (ComboboxRole.SelectedItem == null)
                err.Append("Выберите роль\n");
            if (ComboboxDirection.SelectedItem == null)
                err.Append("Выберите направление\n");

            if (err.Length > 0)
                MessageBox.Show(err.ToString(), "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            else
            {
                try
                {
                    string imageFileName = null;
                    if (!string.IsNullOrEmpty(TextBoxImage.Text) && System.IO.File.Exists(TextBoxImage.Text))
                    {
                        imageFileName = CopyImageToFolder(TextBoxImage.Text);
                        if (imageFileName == null)
                        {
                            MessageBox.Show("Не удалось сохранить изображение", "Ошибка");
                            return;
                        }
                    }
                    var selecteddirection = (Directions)ComboboxDirection.SelectedItem;
                    var selectedrole = (Roles)ComboboxRole.SelectedItem;
                    var newuser = new Users()
                    {
                        SNP = TextboxSNP.Text,
                        GenderId = ((Genders)ComboboxGender.SelectedItem).Id,
                        RoleId = selectedrole.Id,
                        Email = TextboxEmail.Text,
                        Phone = TextboxPhone.Text,
                        DirectionId = selecteddirection.Id,
                        Birthday = DateTime.Now,
                        CountryCode = "RU",
                        CountryCode2 = 643
                    };

                    newuser.Image = imageFileName;
                    if (!(bool)CheckBoxVisibilityPassword.IsChecked)
                        newuser.Password = PasswordBoxPassword.Password;
                    else
                        newuser.Password = TextBoxPassword.Text;

                    ConferenceDBEntities.GetContext().Users.Add(newuser);
                    ConferenceDBEntities.GetContext().SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    Console.WriteLine(ex.Message);
                }

            }
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            new JuryWindow().Show();
            Close();
        }

        private void CheckBoxVisibilityPassword_Checked(object sender, RoutedEventArgs e)
        {
            if (CheckBoxVisibilityPassword.IsChecked == true)
            {
                TextBoxPassword.Text = PasswordBoxPassword.Password;
                PasswordBoxPassword.Visibility = Visibility.Hidden;
                TextBoxPassword.Visibility = Visibility.Visible;
            }
            else
            {
                PasswordBoxPassword.Password = TextBoxPassword.Text;
                PasswordBoxPassword.Visibility = Visibility.Visible;
                TextBoxPassword.Visibility = Visibility.Hidden;
            }
        }

        private void CheckBoxEvent_Checked(object sender, RoutedEventArgs e)
        {
            ComboboxEvent.Visibility = Visibility.Visible;
        }

        private void CheckBoxEvent_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboboxEvent.SelectedItem = null;
            ComboboxEvent.Visibility = Visibility.Hidden;
        }

        private void ButtonImageProfile_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "Изображения (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Все файлы (*.*)|*.*";

            bool? result = ofd.ShowDialog();
            if (result == true)
            {
                string selectedFilePath = ofd.FileName;
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(selectedFilePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    ImageProfile.Source = bitmap;
                    ImageProfile.Visibility = Visibility.Visible;
                    ButtonImageProfile.Visibility = Visibility.Collapsed;
                    TextBoxImage.Text = selectedFilePath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка");
                }
            }
        }

        private string CopyImageToFolder(string sourceImagePath)
        {
            try
            {
                string extension = System.IO.Path.GetExtension(sourceImagePath);

                string fileName = $"user_{DateTime.Now:yyyyMMddHHmmssfff}{extension}";

                string destinationFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Users");

                if (!System.IO.Directory.Exists(destinationFolder))
                {
                    System.IO.Directory.CreateDirectory(destinationFolder);
                }

                string destinationPath = System.IO.Path.Combine(destinationFolder, fileName);

                System.IO.File.Copy(sourceImagePath, destinationPath, true);

                return fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}", "Ошибка");
                return null;
            }
        }
    }
}
