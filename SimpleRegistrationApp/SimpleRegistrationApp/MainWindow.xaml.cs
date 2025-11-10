using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleRegistrationApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button_register(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxName.Text))
            {
                MessageBox.Show("Введите имя");
                return;
            }
            if (Convert.ToInt32(TextBoxAge.Text) <1 || Convert.ToInt32(TextBoxAge.Text) > 120)
            {
                MessageBox.Show("Введите коректный возраст 1-120");
                return;
            }
            if (TextBoxPass.Password.Length < 6) {
                MessageBox.Show("Пароль слишком мал");
                return;
            }
            MessageBox.Show("Регистрация успешна");
        }

        private void NumberValue(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[0-9]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }
    }
}