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
    /// Interaction logic for AddDroneWindow.xaml
    /// </summary>
    public partial class AddDroneWindow : Window
    {
        public AddDroneWindow()
        {
            InitializeComponent();
        }

        private void AddNewItem(object sender, RoutedEventArgs e)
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

            if (Application.Current.MainWindow is MainWindow mainWin)
            {
                if (GetServicePriority() is string serviceType)
                {
                    if (serviceType != "regular" && serviceType != "express")
                    {
                        FeedbackLabel.Content = "*Invalid service type";
                        return;
                    }
                    if (serviceType == "express")
                    {
                        serviceCost *= 1.15; // Increase service cost by 15% for express service
                    }
                    var newDrone = new Drone(clientNameTextBox, droneModelTextBox, serviceProblemTextBox, serviceCost);
                    mainWin.AddDroneToQueue(newDrone, serviceType);
                    this.DialogResult = true; // Close the window after adding the drone
                }
                else
                {
                    FeedbackLabel.Content = "*Service type is required";
                }
            }
        }

        private string? GetServicePriority()
        {
            if (RegularRadioButton.IsChecked == true)
            {
                return "regular";
            }
            else if (ExpressRadioButton.IsChecked == true)
            {
                return "express";
            }
            else
            {
                return null; // No service type selected
            }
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
