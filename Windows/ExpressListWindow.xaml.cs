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
    /// Interaction logic for ExpressListWindow.xaml
    /// </summary>
    public partial class ExpressListWindow : Window
    {
        private Drone drone;
        public ExpressListWindow(Drone drone)
        {
            InitializeComponent();

            this.drone = drone;
            ClientNameTextBox.Text = drone.ClientName;
            DroneModelTextBox.Text = drone.DroneModel;
            ServiceProblemTextBox.Text = drone.ServiceProblem;
            ServiceCostTextBox.Text = drone.ServiceCost.ToString();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            var clientNameTextBox = ClientNameTextBox.Text.Trim();

            var droneModelTextBox = DroneModelTextBox.Text.Trim();

            var serviceProblemTextBox = ServiceProblemTextBox.Text.Trim();

            var serviceCostTextBox = ServiceCostTextBox.Text.Trim();

            if (string.IsNullOrEmpty(clientNameTextBox) || string.IsNullOrEmpty(droneModelTextBox) || string.IsNullOrEmpty(serviceProblemTextBox) || string.IsNullOrEmpty(serviceCostTextBox))
            {
                FeedbackLabel.Content = "*All fields are required";
                return;
            }

            if (!double.TryParse(serviceCostTextBox, out double serviceCost))
            {
                FeedbackLabel.Content = "*Service Cost must be a valid number";
                return;
            }

            if (serviceCost < 0)
            {
                FeedbackLabel.Content = "*Service Cost cannot be negative";
                return;
            }

            if (!HasMaxTwoDecimalPlaces(serviceCost))
            {
                FeedbackLabel.Content = "*Service Cost cannot have more than 2 decimal places";
                return;
            }

            drone.ClientName = clientNameTextBox;
            drone.DroneModel = droneModelTextBox;
            drone.ServiceProblem = serviceProblemTextBox;
            drone.ServiceCost = serviceCost;

            this.DialogResult = true; // Close the window and indicate success
        }

        private bool HasMaxTwoDecimalPlaces(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return false;
            }

            // Round to 2 decimal places and check if it equals the original value
            return Math.Abs(Math.Round(value, 2) - value) < 1e-9;
        }
    }
}
