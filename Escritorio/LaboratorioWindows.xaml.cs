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
    /// Lógica de interacción para LaboratorioWindows.xaml
    /// </summary>
    public partial class LaboratorioWindows : Window
    {
        public LaboratorioWindows()
        {
            InitializeComponent();
        }

        private void btnNuevolaboratorio_Click(object sender, RoutedEventArgs e)
        {
            NuevolaboratorioWindow ventanaNuevolaboratorio = new NuevolaboratorioWindow();
            ventanaNuevolaboratorio.Show();
            this.Hide();
        }
    }
}
