using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace up_23_1_
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Request> requests;
        private List<Request> originalRequests;
        private List<Request> updatedRequests;

        public MainWindow()
        {
            InitializeComponent();

            // Пример начальных данных
            requests = new List<Request>
            {
                new Request { Number = "1", Time = "1 час", Area = "Общая", Tariff = "Стандарт", Description = "Стандартный ПК, обычное кресло, 120р/ч", Client = "Клиент 1", Status = "Занят" },
                new Request { Number = "2", Time = "1 час", Area = "Vip", Tariff = "Мажор", Description = "Мощный ПК, премиальное кресло, 500р/ч", Client = "Клиент 2", Status = "Занят" }
            };

            DataGrid.ItemsSource = requests;

            originalRequests = new List<Request>(requests);
            updatedRequests = new List<Request>(requests);
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Логика добавления заявки
            requests.Add(new Request {Number = "Новый", Time = "1 час", Area = "Общая", Tariff = "Укажите тариф", Description = "Укажите описание", Client = "Новый клиент", Status = "Свободен" });

            DataGrid.Items.Refresh();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataGrid.SelectedItem != null)
            {
                MessageBoxResult result = MessageBox.Show("Удалить запись?", "Подтверждение действия", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    {
                        var selectedRequest = DataGrid.SelectedItem as Request;
                        requests.Remove(selectedRequest);
                        DataGrid.Items.Refresh();
                    }
                }
                else if (result == MessageBoxResult.No)
                {
                }
            }
            else if (DataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись!", "Ошибка");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Логика сохранения заявок
            for (int i = 0; i < requests.Count; i++)
            {
                if (!IsEqual(requests[i], updatedRequests[i]))
                {
                    // Здесь вы можете выполнить любую логику для сохранения обновленных заявок
                    // Например, обновление данных в базе данных или отправка запроса на сервер

                    // В данном примере мы просто обновляем копию исходной заявки массива updatedRequests
                    updatedRequests[i] = requests[i];
                }
            }

            MessageBox.Show("Заявки сохранены.");
        }

        private bool IsEqual(Request request1, Request request2)
        {
            return request1.Number == request2.Number &&
                   request1.Time == request2.Time &&
                   request1.Area == request2.Area &&
                   request1.Tariff == request2.Tariff &&
                   request1.Description == request2.Description &&
                   request1.Client == request2.Client &&
                   request1.Status == request2.Status;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(); 
            loginWindow.Show(); 
            this.Close(); 
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchWindow searchWindow = new SearchWindow();
            searchWindow.Show();
        }
    }

    public class Request
    {
        public string Number { get; set; }
        public string Time { get; set; }
        public string Area { get; set; }
        public string Tariff { get; set; }
        public string Description { get; set; }
        public string Client { get; set; }
        public string Status { get; set; }
    }
}
