using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Configuration;

namespace crudsql
{
    public partial class RegistrarCliente : Window
    {
        // Cadena de conexión desde App.config
        string cn = ConfigurationManager.ConnectionStrings["cnNeptuno"].ConnectionString;

        public RegistrarCliente()
        {
            InitializeComponent();
        }

        // Evento para manejar la lógica de placeholder en los TextBox
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Buscar el TextBlock "placeholder" dentro del mismo Grid padre
                var grid = (Grid)textBox.Parent;
                var placeholder = grid.Children.OfType<TextBlock>().FirstOrDefault();

                if (placeholder != null)
                {
                    placeholder.Visibility = string.IsNullOrEmpty(textBox.Text)
                        ? Visibility.Visible
                        : Visibility.Collapsed;
                }
            }
        }

        // Botón Guardar
        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var con = new SqlConnection(cn))
                using (var cmd = new SqlCommand("USP_InsertarCliente", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idCliente", txtIdCliente.Text);
                    cmd.Parameters.AddWithValue("@NombreCompañia", txtNombreCompañia.Text);
                    cmd.Parameters.AddWithValue("@NombreContacto", txtNombreContacto.Text);
                    cmd.Parameters.AddWithValue("@CargoContacto", txtCargoContacto.Text);
                    cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@Ciudad", txtCiudad.Text);
                    cmd.Parameters.AddWithValue("@Region", txtRegion.Text);
                    cmd.Parameters.AddWithValue("@CodPostal", txtCodPostal.Text);
                    cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                    cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@Fax", txtFax.Text);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Cliente registrado correctamente ✅");
                    else
                        MessageBox.Show("No se pudo registrar el cliente ❌");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cliente: " + ex.Message);
            }
        }
    }
}
