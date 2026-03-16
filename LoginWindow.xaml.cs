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

namespace up_23_1_
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void btnВойти_Click(object sender, RoutedEventArgs e)
        {
            // Проверка логина и пароля
            string логин = txtЛогин.Text;
            string пароль = txtПароль.Password;

            if (логин == "admin" && пароль == "123") 
            {
                // Открыть окно MainWindow
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();

                // Закрыть текущее окно
                Window.GetWindow(this).Close();
            }
            else if (логин == "manager" && пароль == "123")
            {
                // Открыть окно MainWindow
                ManagerWindow managerWindow = new ManagerWindow();
                managerWindow.Show();

                Window.GetWindow(this).Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void btnВыйти_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы точно хотите закрыть приложение?", "Предупреждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }            
        }
    }
}
