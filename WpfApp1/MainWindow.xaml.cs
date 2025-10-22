using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace laba7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddToDoButton_Click(object sender, RoutedEventArgs e)
        {
            string todoText = TodoInput.Text.Trim();

            if (!string.IsNullOrEmpty(todoText))
            {
                TextBlock todoItem = new TextBlock
                {
                    Text = "• " + todoText,
                    Margin = new Thickness(8, 5, 8, 5),
                    FontSize = 14,
                    Foreground = new SolidColorBrush(Colors.Black),
                    TextWrapping = TextWrapping.Wrap
                };

                TodoList.Children.Add(todoItem);
                TodoInput.Clear();
            }
            else
            {
                MessageBox.Show("Введите текст задачи!", "Пустая задача", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
