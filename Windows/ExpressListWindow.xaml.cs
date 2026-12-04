using System.Windows;

namespace DroneServiceApplication.Windows
{
    /// <summary>
    /// Criterion 13: shows the Client Name and Service Problem (and the other details) of a express queue item
    /// in textboxes, and lets the user edit them.
    /// </summary>
    public partial class ExpressListWindow : Window
    {
        private readonly Drone _drone;

        /// <summary>
        /// Criterion 13: displays the Client Name and Service Problem of the selected drone in the textboxes.
        /// </summary>
        /// <param name="drone">The drone selected in the express ListView.</param>
        public ExpressListWindow(Drone drone)
        {
            InitializeComponent();

            _drone = drone;
            ClientNameTextBox.Text = drone.ClientName;
            DroneModelTextBox.Text = drone.DroneModel;
            ServiceProblemTextBox.Text = drone.ServiceProblem;
            ServiceCostTextBox.Text = drone.ServiceCost.ToString("F2");
        }

        /// <summary>
        /// Validates the edited values and saves them to the drone. Nothing is changed unless every value is valid.
        /// Criterion 10: calls HasMaxTwoDecimalPlaces to validate the service cost.
        /// </summary>
        /// <param name="sender">The Edit button.</param>
        /// <param name="e">The click event data.</param>
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            string clientName = ClientNameTextBox.Text.Trim();
            string droneModel = DroneModelTextBox.Text.Trim();
            string serviceProblem = ServiceProblemTextBox.Text.Trim();
            string serviceCostText = ServiceCostTextBox.Text.Trim();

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

            if (!HasMaxTwoDecimalPlaces(serviceCost))
            {
                FeedbackLabel.Content = "*Service Cost cannot have more than 2 decimal places";
                return;
            }

            // All values are valid, so update the drone.
            _drone.ClientName = clientName;
            _drone.DroneModel = droneModel;
            _drone.ServiceProblem = serviceProblem;
            _drone.ServiceCost = serviceCost;

            // Setting DialogResult closes the window and signals success.
            DialogResult = true;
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
    }
}
