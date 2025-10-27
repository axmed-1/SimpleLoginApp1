using System.Windows;
using System.Windows.Controls;

namespace SimpleLoginApp
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = GetUsername();
            string password = PasswordBox.Password;

            if (username == "student" && password == "pass123")
            {
                MessageBox.Show($"Добро пожаловать, {username}!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                UsernameTextBox.Text = ""; 
                PasswordBox.Password = ""; 
            }
            else
            {
                MessageBox.Show("Неверные данные", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private string GetUsername()
        {
            return UsernameTextBox.Text;
        }

        private TextBox GetUsernameTextBox()
        {
            return UsernameTextBox;
        }
    }
}