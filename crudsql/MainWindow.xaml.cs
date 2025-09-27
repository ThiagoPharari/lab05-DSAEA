using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace crudsql
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnListar_Click(object sender, RoutedEventArgs e)
        {
            ListarClientes frm = new ListarClientes();
            frm.ShowDialog();
        }

        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            RegistrarCliente frm = new RegistrarCliente();
            frm.ShowDialog();
        }
    }
}
