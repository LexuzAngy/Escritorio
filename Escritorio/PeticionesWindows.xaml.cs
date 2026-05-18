using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Escritorio
{
    /// <summary>
    /// Lógica de interacción para PeticionesWindows.xaml
    /// </summary>
    public partial class PeticionesWindows : Window
    {
        public PeticionesWindows()
        {
            InitializeComponent();
        }

        private void btnHistorialpeticiones_Click(object sender, RoutedEventArgs e)
        {
            HistorialpeticionesWindow ventanaHistorialpeticiones = new HistorialpeticionesWindow();
            ventanaHistorialpeticiones.Show();
            this.Hide();
        }
    }
}
