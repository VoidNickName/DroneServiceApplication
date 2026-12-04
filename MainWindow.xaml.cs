using System.Drawing.Printing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DroneServiceApplication
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Queue<Drone> RegularService = new Queue<Drone>();

        Queue<Drone> ExpressService = new Queue<Drone>();

        List<Drone> FinishedList = new List<Drone>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddDroneButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Windows.AddDroneWindow
            {
                Owner = this // Links the dialog to the current parent window
            };

            // Code execution pauses here until the dialog closes
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                // User clicked OK
                FeedbackLabel.Content = "Drone added successfully!";
            }
            else
            {
                // User clicked Cancel or closed the window via the 'X' button
                FeedbackLabel.Content = "Drone addition cancelled.";
            }
        }

        private void RegularButton_Click(object sender, RoutedEventArgs e)
        {
            if (RegularService.Count == 0)
            {
                FeedbackLabel.Content = "No drones in the regular queue.";
                return;
            }

            var dialog = new Windows.CompleteDroneWindow(RegularService.First())
            {
                Owner = this // Links the dialog to the current parent window
            };

            // Code execution pauses here until the dialog closes
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                // User clicked OK
                CompleteRegular();
                FeedbackLabel.Content = "Regular drone completed successfully!";
            }
            else
            {
                // User clicked Cancel or closed the window via the 'X' button
                FeedbackLabel.Content = "Regular drone completion cancelled.";
            }
        }

        private void ExpressButton_Click(object sender, RoutedEventArgs e)
        {
            if (ExpressService.Count == 0)
            {
                FeedbackLabel.Content = "No drones in the express queue.";
                return;
            }

            var dialog = new Windows.CompleteDroneWindow(ExpressService.First())
            {
                Owner = this // Links the dialog to the current parent window
            };

            // Code execution pauses here until the dialog closes
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                // User clicked OK
                CompleteExpress();
                FeedbackLabel.Content = "Express drone completed successfully!";
            }
            else
            {
                // User clicked Cancel or closed the window via the 'X' button
                FeedbackLabel.Content = "Express drone completion cancelled.";
            }
        }

        private void RegularListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (RegularListView.SelectedItem is Drone drone)
            {
                LoadRegularListWindow(drone);
            }
        }

        private void ExpressListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ExpressListView.SelectedItem is Drone drone)
            {
                LoadExpressListWindow(drone);
            }
        }

        private void CompleteListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CompleteListBox.SelectedItem is string droneDisplay)
            {
                // Find the corresponding Drone object based on the display string
                var drone = FinishedList.FirstOrDefault(d => d.Display() == droneDisplay);
                if (drone != null)
                {
                    LoadCompletedListWindow(drone);
                }
            }
        }

        public void AddDroneToQueue(Drone drone, string serviceType)
        {
            if (serviceType == "regular")
            {
                RegularService.Enqueue(drone);
                updateRegularQueueDisplay();
            }
            else if (serviceType == "express")
            {
                ExpressService.Enqueue(drone);
                updateExpressQueueDisplay();
            }
        }

        public void CompleteRegular()
        {
            Drone drone = RegularService.Dequeue(); // Remove the drone from the regular queue
            FinishedList.Add(drone);
            updateRegularQueueDisplay();
            updateCompleteListDisplay();
        }

        public void CompleteExpress()
        {
            Drone drone = ExpressService.Dequeue(); // Remove the drone from the express queue
            FinishedList.Add(drone);
            updateExpressQueueDisplay();
            updateCompleteListDisplay();
        }

        private void updateRegularQueueDisplay()
        {
            RegularListView.Items.Clear();
            foreach (var drone in RegularService)
            {
                RegularListView.Items.Add(drone);
            }
        }

        private void updateExpressQueueDisplay()
        {
            ExpressListView.Items.Clear();
            foreach (var drone in ExpressService)
            {
                ExpressListView.Items.Add(drone);
            }
        }

        private void updateCompleteListDisplay()
        {
            CompleteListBox.Items.Clear();
            foreach (var drone in FinishedList)
            {
                CompleteListBox.Items.Add(drone.Display());
            }
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string searchTerm = SearchTextBox.Text.Trim().ToLower();
                Search(searchTerm);
            }
        }
        private void SearchButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            string searchTerm = SearchTextBox.Text.Trim().ToLower();
            Search(searchTerm);
        }

        private void SearchResetButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
        }

        private void Search(string searchTerm)
        {
            Dictionary<Drone, string> foundDrones = new Dictionary<Drone, string>();
            foreach(var drone in RegularService)
            {
                if (drone.ClientName.ToLower().Contains(searchTerm) || drone.DroneModel.ToLower().Contains(searchTerm) || drone.ServiceProblem.ToLower().Contains(searchTerm))
                {
                    foundDrones.Add(drone, "regular");
                }
            }
            foreach(var drone in ExpressService)
            {
                if (drone.ClientName.ToLower().Contains(searchTerm) || drone.DroneModel.ToLower().Contains(searchTerm) || drone.ServiceProblem.ToLower().Contains(searchTerm))
                {
                    foundDrones.Add(drone, "express");
                }
            }
            foreach(var drone in FinishedList)
            {
                if (drone.ClientName.ToLower().Contains(searchTerm) || drone.DroneModel.ToLower().Contains(searchTerm) || drone.ServiceProblem.ToLower().Contains(searchTerm))
                {
                    foundDrones.Add(drone, "completed");
                }
            }
            if (foundDrones.Any())
            {
                // Display the found drone's details
                var dialog = new Windows.SearchResultWindow(foundDrones);
                dialog.Show();
                FeedbackLabel.Content = $"{foundDrones.Count} drone(s) found matching the search criteria.";
            }
            else
            {
                FeedbackLabel.Content = "No drones found matching the search criteria.";
            }
            SearchTextBox.Text = string.Empty;
        }

        public void LoadRegularListWindow(Drone drone)
        {
            var dialog = new Windows.RegularListWindow(drone)
            {
                Owner = this // Links the dialog to the current parent window
            };
            dialog.ShowDialog();

            if (dialog.DialogResult == true)
            {
                // Update the drone in the queue
                updateRegularQueueDisplay();
                FeedbackLabel.Content = "Regular drone details updated successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Regular drone detail update cancelled.";
            }
        }

        public void LoadExpressListWindow(Drone drone)
        {
            var dialog = new Windows.ExpressListWindow(drone)
            {
                Owner = this // Links the dialog to the current parent window
            };
            dialog.ShowDialog();
            if (dialog.DialogResult == true)
            {
                // Update the drone in the queue
                updateExpressQueueDisplay();
                FeedbackLabel.Content = "Express drone details updated successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Express drone detail update cancelled.";
            }
        }

        public void LoadCompletedListWindow(Drone drone)
        {
            var dialog = new Windows.CompletedListWindow(drone)
            {
                Owner = this // Links the dialog to the current parent window
            };
            dialog.ShowDialog();
            if (dialog.DialogResult == true)
            {
                // Remove the drone from the complete list
                FinishedList.Remove(drone);
                updateCompleteListDisplay();
                FeedbackLabel.Content = "Completed drone removed successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Completed drone removal cancelled.";
            }
        }
    }
}