using System;
using System.Windows;

namespace sistemalogin
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow telaLogin = new LoginWindow();
            telaLogin.Show();
            this.Close();
        }
    }
}