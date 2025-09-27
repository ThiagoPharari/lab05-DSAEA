using System;
using System.Collections.Generic;
using System.Windows;
using System.Data.SqlClient;
using System.Configuration;

namespace crudsql
{
    public partial class ListarClientes : Window
    {
        string cn = ConfigurationManager.ConnectionStrings["cnNeptuno"].ConnectionString;

        public ListarClientes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            var lista = new List<Cliente>();

            using (var con = new SqlConnection(cn))
            using (var cmd = new SqlCommand("USP_ListarClientes", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var cliente = new Cliente
                        {
                            idCliente = reader["idCliente"].ToString(),
                            NombreCompañia = reader["NombreCompañia"].ToString(),
                            NombreContacto = reader["NombreContacto"].ToString(),
                            CargoContacto = reader["CargoContacto"].ToString(),
                            Direccion = reader["Direccion"].ToString(),
                            Ciudad = reader["Ciudad"].ToString(),
                            Region = reader["Region"].ToString(),
                            CodPostal = reader["CodPostal"].ToString(),
                            Pais = reader["Pais"].ToString(),
                            Telefono = reader["Telefono"].ToString(),
                            Fax = reader["Fax"].ToString()
                        };
                        lista.Add(cliente);
                    }
                }
            }

            dgClientes.ItemsSource = lista;
        }
    }

    // Clase Cliente con los campos tal cual existen en la BD
    public class Cliente
    {
        public string idCliente { get; set; }
        public string NombreCompañia { get; set; }
        public string NombreContacto { get; set; }
        public string CargoContacto { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Region { get; set; }
        public string CodPostal { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
    }
}
