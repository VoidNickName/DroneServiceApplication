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
            var serviceTagValue = ServiceTagNumeric.Value;

            var clientNameTextBox = ClientNameTextBox.Text.Trim();
            
            var droneModelTextBox = DroneModelTextBox.Text.Trim();
            
            var serviceProblemTextBox = ServiceProblemTextBox.Text.Trim();
            
            var serviceCostTextBox = ServiceCostTextBox.Text.Trim();

            if (serviceTagValue == null)
            {
                FeedbackLabel.Content = "*Service Tag is required";
                return;
            }

            if (serviceTagValue < 100 || serviceTagValue > 900)
            {
                FeedbackLabel.Content = "*Service Tag must be between 100 and 900";
                return;
            }

            if (serviceTagValue % 10 != 0)
            {
                FeedbackLabel.Content = "*Service Tag must be a multiple of 10";
                return;
            }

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
                    try
                    {
                        var generatedServiceTag = Drone.GenerateNextServiceTag();
                        var newDrone = new Drone(clientNameTextBox, droneModelTextBox, serviceProblemTextBox, serviceCost, generatedServiceTag);
                        mainWin.AddDroneToQueue(newDrone, serviceType);
                        ClearFields(sender, e);
                        FeedbackLabel.Content = "Successfully added drone to queue.";
                    }
                    catch (InvalidOperationException ex)
                    {
                        FeedbackLabel.Content = $"*Error: {ex.Message}";
                    }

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

        private void ClearFields(object sender, RoutedEventArgs e)
        {
            ServiceTagNumeric.Value = 100;
            ClientNameTextBox.Clear();
            DroneModelTextBox.Clear();
            ServiceProblemTextBox.Clear();
            ServiceCostTextBox.Clear();
        }
    }
}
