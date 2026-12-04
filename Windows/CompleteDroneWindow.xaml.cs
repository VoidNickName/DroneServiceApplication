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
    /// Interaction logic for CompleteDroneWindow.xaml
    /// </summary>
    public partial class CompleteDroneWindow : Window
    {
        public CompleteDroneWindow(Drone drone)
        {
            InitializeComponent();
            ConfirmationLabel.Text = $"Are you sure you want to complete the drone: {drone.Display()}?";
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Setting DialogResult automatically closes the window
            this.DialogResult = true;
        }
    }
}
