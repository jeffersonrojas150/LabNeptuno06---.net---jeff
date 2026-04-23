using System.Windows;

namespace LabNeptuno06
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            new ListarClientesWindow().Show();
        }

        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            new RegistrarClienteWindow().Show();
        }
    }
}