using System.Windows;

namespace DroneServiceApplication.Windows
{
    /// <summary>
    /// Confirmation dialog shown before a drone is dequeued and moved to the finished list
    /// (Criteria 14 and 15).
    /// </summary>
    public partial class CompleteDroneWindow : Window
    {
        /// <summary>
        /// Criteria 14 and 15: shows the Client Name and Service Cost of the drone about to be completed.
        /// </summary>
        /// <param name="drone">The drone at the front of the queue.</param>
        public CompleteDroneWindow(Drone drone)
        {
            InitializeComponent();
            ConfirmationLabel.Text = $"Are you sure you want to complete the drone: {drone.Display()}?";
        }

        /// <summary>
        /// Confirms the completion. Setting DialogResult closes the window.
        /// The No button uses IsCancel, which closes the window with DialogResult false.
        /// </summary>
        /// <param name="sender">The Yes button.</param>
        /// <param name="e">The click event data.</param>
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
