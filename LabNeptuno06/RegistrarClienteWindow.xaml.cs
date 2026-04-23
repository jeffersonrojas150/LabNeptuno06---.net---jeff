using Microsoft.Data.SqlClient;
using System.Windows;

namespace LabNeptuno06
{
    public partial class RegistrarClienteWindow : Window
    {
        public RegistrarClienteWindow()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (txtId.Text == "" || txtNombre.Text == "")
            {
                MessageBox.Show("ID y Nombre son obligatorios.");
                return;
            }

            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand("sp_InsertarCliente", con);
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

            MessageBox.Show("Cliente registrado correctamente.");
            this.Close();
        }
    }
}