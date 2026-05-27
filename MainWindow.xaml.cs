using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Anketa
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private UserData currentUserData;
        public MainWindow()
        {
            InitializeComponent();
            InitializeControls();
        }
        private void InitializeControls()
        {
            cmbCity.Items.Add("Кострома");
            cmbCity.Items.Add("Кадый");
            cmbCity.Items.Add("Москва");
            cmbCity.Items.Add("Санкт-Петербург");
            cmbCity.Items.Add("Новосибирск");
            cmbCity.Items.Add("Екатеринбург");
            cmbCity.Items.Add("Казань");

            lstColor.Items.Add("Красный");
            lstColor.Items.Add("Синий");
            lstColor.Items.Add("Зеленый");
            lstColor.Items.Add("Желтый");
            lstColor.Items.Add("Черный");
            lstColor.SelectionMode = SelectionMode.Single;
        }
        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Пожалуйста, введите фамилию!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Пожалуйста, введите имя!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Пожалуйста, введите возраст!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(txtAge.Text, out int age) || age < 0 || age > 150)
            {
                MessageBox.Show("Пожалуйста, введите корректный возраст (0-150)!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!rbMale.IsChecked.Value && !rbFemale.IsChecked.Value)
            {
                MessageBox.Show("Пожалуйста, выберите пол!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbCity.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите город!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (lstColor.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите любимый цвет!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData())
                return;

            currentUserData = new UserData
            {
                LastName = txtLastName.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                Age = int.Parse(txtAge.Text),
                Gender = rbMale.IsChecked.Value ? "Мужской" : "Женский",
                City = cmbCity.SelectedItem.ToString(),
                FavoriteColor = lstColor.SelectedItem.ToString()
            };

            MessageBox.Show("Анкета успешно сохранена!", "Успех",MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnShow_Click(object sender, RoutedEventArgs e)
        {
            if (currentUserData == null)
            {
                MessageBox.Show("Сначала сохраните анкету!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Result result = new Result(currentUserData);
            result.ShowDialog();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите очистить все поля?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                txtLastName.Clear();
                txtFirstName.Clear();
                txtMiddleName.Clear();
                txtAge.Clear();
                rbMale.IsChecked = false;
                rbFemale.IsChecked = false;
                cmbCity.SelectedIndex = -1;
                lstColor.SelectedIndex = -1;
                currentUserData = null;
            }
        }

        private void Close_Click(object sender, CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы точно хотите закрыть приложение?", "Подтверждение закрытия", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}