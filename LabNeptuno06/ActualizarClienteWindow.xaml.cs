using Microsoft.Data.SqlClient;
using System.Windows;

namespace LabNeptuno06
{
    public partial class ActualizarClienteWindow : Window
    {
        private Cliente _cliente;

        public ActualizarClienteWindow(Cliente cliente)
        {
            InitializeComponent();
            _cliente = cliente;
            CargarDatos();
        }

        private void CargarDatos()
        {
            txtId.Text = _cliente.IdCliente;
            txtNombre.Text = _cliente.NombreCompania;
            txtContacto.Text = _cliente.NombreContacto;
            txtCargo.Text = _cliente.CargoContacto;
            txtDireccion.Text = _cliente.Direccion;
            txtCiudad.Text = _cliente.Ciudad;
            txtRegion.Text = _cliente.Region;
            txtCodPostal.Text = _cliente.CodPostal;
            txtPais.Text = _cliente.Pais;
            txtTelefono.Text = _cliente.Telefono;
            txtFax.Text = _cliente.Fax;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand("sp_ActualizarCliente", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idCliente", txtId.Text);
                cmd.Parameters.AddWithValue("@NombreCompañia", txtNombre.Text);
                cmd.Parameters.AddWithValue("@NombreContacto", txtContacto.Text);
                cmd.Parameters.AddWithValue("@CargoContacto", txtCargo.Text);
                cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                cmd.Parameters.AddWithValue("@Ciudad", txtCiudad.Text);
                cmd.Parameters.AddWithValue("@Region", txtRegion.Text);
                cmd.Parameters.AddWithValue("@CodPostal", txtCodPostal.Text);
                cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@Fax", txtFax.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cliente actualizado correctamente.");
            this.Close();
        }
    }
}