using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 
using System.Windows;

namespace sistemalogin
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, RoutedEventArgs e)
        {
            // Pega o texto digitado nos campos
            string usuario = txtUsuario.Text;
            string senha = txtSenha.Password;

            // Verifica
            if (usuario == "admin" && senha == "123")
            {
                // Login correto
                MainWindow telaHome = new MainWindow();
                telaHome.Show();

                this.Close();
            }
            else
            {
                // Login incorreto 
                txtErro.Text = "Usuário ou senha incorretos!";
                txtErro.Visibility = Visibility.Visible;

                // Limpa
                txtUsuario.Clear();
                txtSenha.Clear();

                txtUsuario.Focus();
            }
        }
    }
}