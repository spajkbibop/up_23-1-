using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для SearchWindow.xaml
    /// </summary>
    public partial class SearchWindow : Window
    {
        public ObservableCollection<SearchResult> SearchResults { get; set; }
        public SearchWindow()
        {
            InitializeComponent();

            SearchResults = new ObservableCollection<SearchResult>();
            dgResults.DataContext = this;
        }

        private void SearchByRequestNumber_Click(object sender, RoutedEventArgs e)
        {
            string requestNumber = txtRequestNumber.Text;

            // Выполнение операций поиска по номеру заявки
            // и добавление результатов в SearchResults

            // Пример кода добавления результата поиска в коллекцию SearchResults:
            SearchResults.Add(new SearchResult { RequestNumber = requestNumber });
        }

        private void SearchByParameters_Click(object sender, RoutedEventArgs e)
        {
            string parameter1 = txtParameter1.Text;
            string parameter2 = txtParameter2.Text;

            // Выполнение операций поиска по параметрам
            // и добавление результатов в SearchResults

            // Пример кода добавления результата поиска в коллекцию SearchResults:
            SearchResults.Add(new SearchResult { Parameter1 = parameter1, Parameter2 = parameter2 });
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
                this.Close();
        }
    }

    public class SearchResult
    {
        public string RequestNumber { get; set; }
        public string Parameter1 { get; set; }
        public string Parameter2 { get; set; }
    }
}

