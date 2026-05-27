using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Anketa
{
    /// <summary>
    /// Логика взаимодействия для Result.xaml
    /// </summary>
    public partial class Result : Window
    {
        public Result(UserData userData)
        {
            InitializeComponent();
            DisplayUserData(userData);
        }
        private void DisplayUserData(UserData userData)
        {
            txtLastName.Text = $"Фамилия: {userData.LastName}";
            txtFirstName.Text = $"Имя: {userData.FirstName}";
            txtMiddleName.Text = $"Отчество: {(string.IsNullOrEmpty(userData.MiddleName) ? "не указано" : userData.MiddleName)}";
            txtAge.Text = $"Возраст: {userData.Age} лет";
            txtGender.Text = $"Пол: {userData.Gender}";
            txtCity.Text = $"Город: {userData.City}";
            txtColor.Text = $"Любимый цвет: {userData.FavoriteColor}";
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
