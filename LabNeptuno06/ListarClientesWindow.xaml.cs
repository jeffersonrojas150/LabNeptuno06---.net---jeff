using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Windows;

namespace LabNeptuno06
{
    public partial class ListarClientesWindow : Window
    {
        public ListarClientesWindow()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            var lista = new List<Cliente>();

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand("sp_ListarClientes", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Cliente
                    {
                        IdCliente = reader["idCliente"].ToString(),
                        NombreCompania = reader["NombreCompañia"].ToString(),
                        NombreContacto = reader["NombreContacto"].ToString(),
                        CargoContacto = reader["CargoContacto"].ToString(),
                        Direccion = reader["Direccion"].ToString(),
                        Ciudad = reader["Ciudad"].ToString(),
                        Region = reader["Region"].ToString(),
                        CodPostal = reader["CodPostal"].ToString(),
                        Pais = reader["Pais"].ToString(),
                        Telefono = reader["Telefono"].ToString(),
                        Fax = reader["Fax"].ToString()
                    });
                }
            }

            dgClientes.ItemsSource = lista;
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var cliente = dgClientes.SelectedItem as Cliente;
            if (cliente == null)
            {
                MessageBox.Show("Selecciona un cliente primero.");
                return;
            }

            var confirm = MessageBox.Show($"¿Eliminar a {cliente.NombreCompania}?",
                          "Confirmar", MessageBoxButton.YesNo);
            if (confirm != MessageBoxResult.Yes) return;

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand("sp_EliminarCliente", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCliente", cliente.IdCliente);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cliente eliminado correctamente.");
            CargarClientes();
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            var cliente = dgClientes.SelectedItem as Cliente;
            if (cliente == null)
            {
                MessageBox.Show("Selecciona un cliente primero.");
                return;
            }

            var ventana = new ActualizarClienteWindow(cliente);
            ventana.ShowDialog();
            CargarClientes();
        }
    }
}