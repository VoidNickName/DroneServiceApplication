using System.Windows;

namespace DroneServiceApplication.Windows
{
    /// <summary>
    /// Criterion 16: shows a finished service item and lets the user remove it from the finished list.
    /// </summary>
    public partial class CompletedListWindow : Window
    {
        private readonly Drone _drone;

        /// <summary>
        /// Displays every attribute of the finished drone.
        /// </summary>
        /// <param name="drone">The finished drone that was double-clicked.</param>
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

        /// <summary>
        /// Criterion 16: confirms removal. MainWindow then deletes the item from FinishedList and the ListBox.
        /// Setting DialogResult closes the window.
        /// </summary>
        /// <param name="sender">The Remove Drone button.</param>
        /// <param name="e">The click event data.</param>
        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
