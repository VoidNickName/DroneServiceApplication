using System.Windows;

namespace DroneServiceApplication.Windows
{
    /// <summary>
    /// Data-entry window for a new service item.
    /// GUI features: numeric Service Tag control (100-900, step 10), Regular/Express radio buttons
    /// in one GroupName, and a multi-line Service Problem textbox (see AddDroneWindow.xaml).
    /// </summary>
    public partial class AddDroneWindow : Window
    {
        // Service tag limits shown on the numeric control.
        private const int MinServiceTag = 100;
        private const int MaxServiceTag = 900;
        private const int ServiceTagIncrement = 10;

        // Criterion 6: express service cost is increased by 15%.
        private const double ExpressSurchargeMultiplier = 1.15;

        // Priority values returned by GetServicePriority.
        private const string RegularPriority = "regular";
        private const string ExpressPriority = "express";

        /// <summary>
        /// Initialises the window and its controls.
        /// </summary>
        public AddDroneWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Criterion 5: button method that adds a new service item to the Regular or Express queue.
        /// Criterion 6: increases the service cost by 15% before an Express item is queued.
        /// Criterion 7: calls GetServicePriority before the item is added to a queue.
        /// Criterion 10: calls HasMaxTwoDecimalPlaces to validate the service cost.
        /// Criterion 11: generates the next service tag before the item is added to a queue.
        /// Criterion 17: calls ClearFields after the item has been added.
        /// </summary>
        /// <param name="sender">The Add New Item button.</param>
        /// <param name="e">The click event data.</param>
        private void AddNewItem(object sender, RoutedEventArgs e)
        {
            int? serviceTagValue = ServiceTagNumeric.Value;
            string clientName = ClientNameTextBox.Text.Trim();
            string droneModel = DroneModelTextBox.Text.Trim();
            string serviceProblem = ServiceProblemTextBox.Text.Trim();
            string serviceCostText = ServiceCostTextBox.Text.Trim();

            // Validate the numeric service tag control.
            if (serviceTagValue == null)
            {
                FeedbackLabel.Content = "*Service Tag is required";
                return;
            }

            if (serviceTagValue < MinServiceTag || serviceTagValue > MaxServiceTag)
            {
                FeedbackLabel.Content = "*Service Tag must be between 100 and 900";
                return;
            }

            if (serviceTagValue % ServiceTagIncrement != 0)
            {
                FeedbackLabel.Content = "*Service Tag must be a multiple of 10";
                return;
            }

            // Validate the textboxes.
            if (string.IsNullOrEmpty(clientName) || string.IsNullOrEmpty(droneModel) || string.IsNullOrEmpty(serviceProblem) || string.IsNullOrEmpty(serviceCostText))
            {
                FeedbackLabel.Content = "*All fields are required";
                return;
            }

            if (!double.TryParse(serviceCostText, out double serviceCost))
            {
                FeedbackLabel.Content = "*Service Cost must be a valid number";
                return;
            }

            if (serviceCost < 0)
            {
                FeedbackLabel.Content = "*Service Cost cannot be negative";
                return;
            }

            // Criterion 10: the cost may have two decimal places at most.
            if (!HasMaxTwoDecimalPlaces(serviceCost))
            {
                FeedbackLabel.Content = "*Service Cost cannot have more than 2 decimal places";
                return;
            }

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                // Criterion 7: read the priority radio group before queuing the item.
                if (GetServicePriority() is string serviceType)
                {
                    // Criterion 6: Express items cost 15% more.
                    if (serviceType == ExpressPriority)
                    {
                        serviceCost *= ExpressSurchargeMultiplier;
                    }

                    try
                    {
                        // Criterion 11: increment the service tag before the item is queued.
                        int generatedServiceTag = Drone.GenerateNextServiceTag();

                        Drone newDrone = new Drone(clientName, droneModel, serviceProblem, serviceCost, generatedServiceTag);

                        // Criterion 5: add the item to the queue that matches the priority.
                        mainWindow.AddDroneToQueue(newDrone, serviceType);

                        // Criterion 17: clear the inputs, then confirm the add.
                        ClearFields();
                        FeedbackLabel.Content = "Successfully added drone to queue.";
                    }
                    catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
                    {
                        // ArgumentException covers invalid values; InvalidOperationException covers "no tags left".
                        FeedbackLabel.Content = $"*Error: {ex.Message}";
                    }
                }
                else
                {
                    FeedbackLabel.Content = "*Service type is required";
                }
            }
        }

        /// <summary>
        /// Criterion 7: custom method that returns the value of the priority radio group.
        /// The priority is not stored in the Drone class.
        /// </summary>
        /// <returns>"regular", "express", or null when neither radio button is selected.</returns>
        private string? GetServicePriority()
        {
            if (RegularRadioButton.IsChecked == true)
            {
                return RegularPriority;
            }

            if (ExpressRadioButton.IsChecked == true)
            {
                return ExpressPriority;
            }

            // No priority selected.
            return null;
        }

        /// <summary>
        /// Criterion 10: custom method that checks a service cost has no more than two decimal places.
        /// </summary>
        /// <param name="value">The parsed service cost.</param>
        /// <returns>True when the value is a real number with at most two decimal places.</returns>
        private bool HasMaxTwoDecimalPlaces(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return false;
            }

            // Round to two decimal places and compare with the original value.
            return Math.Abs(Math.Round(value, 2) - value) < 1e-9;
        }

        /// <summary>
        /// Criterion 17: custom method that clears all the inputs after a service item has been added.
        /// </summary>
        private void ClearFields()
        {
            ServiceTagNumeric.Value = MinServiceTag;
            ClientNameTextBox.Clear();
            DroneModelTextBox.Clear();
            ServiceProblemTextBox.Clear();
            ServiceCostTextBox.Clear();
        }
    }
}
