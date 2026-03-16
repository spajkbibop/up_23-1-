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
using System.Windows.Shapes;

namespace up_23_1_
{
    /// <summary>
    /// Логика взаимодействия для ManagerWindow.xaml
    /// </summary>
    public partial class ManagerWindow : Window,
        INotifyPropertyChanged
    {
        private List<Request> requests;
        private List<Request> originalRequests;
        private List<Request> updatedRequests;

        private int completedRecords;
        public int CompletedRecords
        {
            get { return completedRecords; }
            set
            {
                completedRecords = value;
                OnPropertyChanged("CompletedRecords");
            }
        }

        private string averageRecordTime;
        public string AverageRecordTime
        {
            get { return averageRecordTime; }
            set
            {
                averageRecordTime = value;
                OnPropertyChanged("AverageRecordTime");
            }
        }

        private ObservableCollection<string> tariffsStatistics;
        public ObservableCollection<string> TariffsStatistics
        {
            get { return tariffsStatistics; }
            set
            {
                tariffsStatistics = value;
                OnPropertyChanged("TariffsStatistics");
            }
        }

        public ManagerWindow()
        {
            InitializeComponent();
            DataContext = this;

            // Загрузка данных
            LoadData();

            requests = new List<Request>
            {
                new Request { Number = "1", Time = "1 час", Area = "Общая", Tariff = "Стандарт", Description = "Стандартный ПК, обычное кресло, 120р/ч", Client = "Клиент 1", Status = "Занят" },
                new Request { Number = "2", Time = "1 час", Area = "Vip", Tariff = "Мажор", Description = "Мощный ПК, премиальное кресло, 500р/ч", Client = "Клиент 2", Status = "Занят" }
            };

            ManagerDataGrid.ItemsSource = requests;

            originalRequests = new List<Request>(requests);
            updatedRequests = new List<Request>(requests);
        }

        private void LoadData()
        {
            // Загрузка данных из базы данных или другого источника

            // Пример загрузки данных
            CompletedRecords = 2;
            AverageRecordTime = "1 час";

            TariffsStatistics = new ObservableCollection<string>
            {
                "Эконом - 0",
                "Стандарт - 1",
                "Мажор - 1"
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Логика добавления заявки
            requests.Add(new Request { Number = "Новый", Time = "1 час", Area = "Общая", Tariff = "Укажите тариф", Description = "Укажите описание", Client = "Новый клиент", Status = "Свободен" });

            ManagerDataGrid.Items.Refresh();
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
}
