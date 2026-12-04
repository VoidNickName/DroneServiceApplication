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

namespace DroneServiceApplication.Windows
{
    /// <summary>
    /// Interaction logic for CompletedListWindow.xaml
    /// </summary>
    public partial class CompletedListWindow : Window
    {
        private Drone _drone;

        public CompletedListWindow(Drone drone)
        {
            InitializeComponent();
            _drone = drone;
            ServiceTagLabel.Content = $"Service Tag: {_drone.ServiceTag}";
            ClientNameLabel.Content = $"Client: {_drone.ClientName}";
            DroneModelLabel.Content = $"Drone Model: {_drone.DroneModel}";
            ServiceProblemLabel.Content = $"Service Problem: {_drone.ServiceProblem}";
            ServiceCostLabel.Content = $"Service Cost: ${_drone.ServiceCost:F2}";
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            // Setting DialogResult automatically closes the window
            this.DialogResult = true;
        }
    }
}
