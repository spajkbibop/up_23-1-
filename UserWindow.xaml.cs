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
    /// Логика взаимодействия для ExeWindow.xaml
    /// </summary>
    public partial class ExeWindow : Window
    {
        private List<Request> requests;
        private List<Request> originalRequests;
        private List<Request> updatedRequests;
        public ExeWindow()
        {
            InitializeComponent();

            // Пример начальных данных
            requests = new List<Request>
            {
                new Request { Number = "1", Date = "01/01/2021", Equipment = "Оборудование 1", FaultType = "Тип 1", Comment = "Описание 1", Executor = "Исполнитель 1", Stage = "Статус 1" },
                new Request { Number = "2", Date = "02/01/2021", Equipment = "Оборудование 2", FaultType = "Тип 2", Comment = "Описание 2", Executor = "Исполнитель 2", Stage = "Статус 2" }
            };

            ExeDataGrid.ItemsSource = requests;

            originalRequests = new List<Request>(requests);
            updatedRequests = new List<Request>(requests);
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
                   request1.Date == request2.Date &&
                   request1.Equipment == request2.Equipment &&
                   request1.FaultType == request2.FaultType &&
                   request1.Comment == request2.Comment &&
                   request1.Executor == request2.Executor &&
                   request1.Stage == request2.Stage;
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
        public class Request
        {
            public string Number { get; set; }
            public string Date { get; set; }
            public string Equipment { get; set; }
            public string FaultType { get; set; }
            public string Comment { get; set; }
            public string Executor { get; set; }
            public string Stage { get; set; }
        }
    }
}

