using System.Windows;
using System.Windows.Input;

namespace DroneServiceApplication
{
    /// <summary>
    /// Main window of the Drone Service Application.
    ///
    /// Criteria map (Programming Criteria 1-18 and GUI features):
    ///   1  Drone class ..................... Drone.cs
    ///   2  FinishedList .................... Field below
    ///   3  RegularService .................. Field below
    ///   4  ExpressService .................. Field below
    ///   5  AddNewItem ...................... AddDroneWindow.xaml.cs (AddNewItem), queued by AddDroneToQueue
    ///   6  15% express surcharge ........... AddDroneWindow.xaml.cs (AddNewItem)
    ///   7  GetServicePriority .............. AddDroneWindow.xaml.cs
    ///   8  Regular ListView display ........ UpdateRegularQueueDisplay
    ///   9  Express ListView display ........ UpdateExpressQueueDisplay
    ///   10 Two-decimal cost check .......... AddDroneWindow.xaml.cs (HasMaxTwoDecimalPlaces)
    ///   11 Service tag increment ........... Drone.GenerateNextServiceTag, called in AddNewItem
    ///   12 Regular ListView click .......... RegularListView_MouseDoubleClick
    ///   13 Express ListView click .......... ExpressListView_MouseDoubleClick
    ///   14 Complete regular drone .......... RegularButton_Click, CompleteRegular
    ///   15 Complete express drone .......... ExpressButton_Click, CompleteExpress
    ///   16 Delete finished drone ........... CompleteListBox_MouseDoubleClick, LoadCompletedListWindow
    ///   17 Clear textboxes ................. AddDroneWindow.xaml.cs (ClearFields)
    ///   18 Comments and CITEMS standards ... All files
    /// </summary>
    public partial class MainWindow : Window
    {
        // Criterion 3: global queue of regular service items.
        private Queue<Drone> RegularService = new Queue<Drone>();

        // Criterion 4: global queue of express service items.
        private Queue<Drone> ExpressService = new Queue<Drone>();

        // Criterion 2: global list of finished service items.
        private List<Drone> FinishedList = new List<Drone>();

        /// <summary>
        /// Initialises the main window.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Criterion 5: opens the window used to enter a new service item.
        /// The new item is queued by AddNewItem in AddDroneWindow.
        /// </summary>
        /// <param name="sender">The Add Drone button.</param>
        /// <param name="e">The click event data.</param>
        private void AddDroneButton_Click(object sender, RoutedEventArgs e)
        {
            Windows.AddDroneWindow dialog = new Windows.AddDroneWindow
            {
                Owner = this
            };

            // Execution pauses here until the dialog closes.
            dialog.ShowDialog();
        }

        /// <summary>
        /// Criterion 14: after confirmation, dequeues the regular queue, adds the drone to FinishedList
        /// and updates the regular ListView and the finished ListBox.
        /// </summary>
        /// <param name="sender">The Regular Next button.</param>
        /// <param name="e">The click event data.</param>
        private void RegularButton_Click(object sender, RoutedEventArgs e)
        {
            if (RegularService.Count == 0)
            {
                FeedbackLabel.Content = "No drones in the regular queue.";
                return;
            }

            Windows.CompleteDroneWindow dialog = new Windows.CompleteDroneWindow(RegularService.Peek())
            {
                Owner = this
            };

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                CompleteRegular();
                FeedbackLabel.Content = "Regular drone completed successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Regular drone completion cancelled.";
            }
        }

        /// <summary>
        /// Criterion 15: after confirmation, dequeues the express queue, adds the drone to FinishedList
        /// and updates the express ListView and the finished ListBox.
        /// </summary>
        /// <param name="sender">The Express Next button.</param>
        /// <param name="e">The click event data.</param>
        private void ExpressButton_Click(object sender, RoutedEventArgs e)
        {
            if (ExpressService.Count == 0)
            {
                FeedbackLabel.Content = "No drones in the express queue.";
                return;
            }

            Windows.CompleteDroneWindow dialog = new Windows.CompleteDroneWindow(ExpressService.Peek())
            {
                Owner = this
            };

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                CompleteExpress();
                FeedbackLabel.Content = "Express drone completed successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Express drone completion cancelled.";
            }
        }

        /// <summary>
        /// Criterion 12: mouse method for the regular ListView. Opens a window that displays the
        /// Client Name and Service Problem of the selected drone in textboxes.
        /// </summary>
        /// <param name="sender">The regular ListView.</param>
        /// <param name="e">The mouse event data.</param>
        private void RegularListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (RegularListView.SelectedItem is Drone drone)
            {
                LoadRegularListWindow(drone);
            }
        }

        /// <summary>
        /// Criterion 13: mouse method for the express ListView. Opens a window that displays the
        /// Client Name and Service Problem of the selected drone in textboxes.
        /// </summary>
        /// <param name="sender">The express ListView.</param>
        /// <param name="e">The mouse event data.</param>
        private void ExpressListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ExpressListView.SelectedItem is Drone drone)
            {
                LoadExpressListWindow(drone);
            }
        }

        /// <summary>
        /// Criterion 16: double mouse click method for the finished ListBox. Opens the window
        /// that lets the user delete the selected finished item.
        /// </summary>
        /// <param name="sender">The finished ListBox.</param>
        /// <param name="e">The mouse event data.</param>
        private void CompleteListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CompleteListBox.SelectedItem is Drone drone)
            {
                LoadCompletedListWindow(drone);
            }
        }

        /// <summary>
        /// Criterion 5: adds a new service item to the Regular or Express queue based on its priority,
        /// then refreshes the matching ListView (Criteria 8 and 9).
        /// Called by AddNewItem in AddDroneWindow.
        /// </summary>
        /// <param name="drone">The new service item.</param>
        /// <param name="serviceType">The priority: "regular" or "express".</param>
        public void AddDroneToQueue(Drone drone, string serviceType)
        {
            if (serviceType == "regular")
            {
                RegularService.Enqueue(drone);
                UpdateRegularQueueDisplay();
            }
            else if (serviceType == "express")
            {
                ExpressService.Enqueue(drone);
                UpdateExpressQueueDisplay();
            }
        }

        /// <summary>
        /// Criterion 14: dequeues the regular queue, adds the drone to FinishedList,
        /// and refreshes the regular ListView and the finished ListBox.
        /// </summary>
        public void CompleteRegular()
        {
            Drone drone = RegularService.Dequeue();
            FinishedList.Add(drone);
            UpdateRegularQueueDisplay();
            UpdateCompleteListDisplay();
        }

        /// <summary>
        /// Criterion 15: dequeues the express queue, adds the drone to FinishedList,
        /// and refreshes the express ListView and the finished ListBox.
        /// </summary>
        public void CompleteExpress()
        {
            Drone drone = ExpressService.Dequeue();
            FinishedList.Add(drone);
            UpdateExpressQueueDisplay();
            UpdateCompleteListDisplay();
        }

        /// <summary>
        /// Criterion 8: custom method that displays all the elements in the RegularService queue
        /// in the regular ListView (columns are defined in MainWindow.xaml).
        /// </summary>
        private void UpdateRegularQueueDisplay()
        {
            RegularListView.Items.Clear();

            foreach (Drone drone in RegularService)
            {
                RegularListView.Items.Add(drone);
            }
        }

        /// <summary>
        /// Criterion 9: custom method that displays all the elements in the ExpressService queue
        /// in the express ListView (columns are defined in MainWindow.xaml).
        /// </summary>
        private void UpdateExpressQueueDisplay()
        {
            ExpressListView.Items.Clear();

            foreach (Drone drone in ExpressService)
            {
                ExpressListView.Items.Add(drone);
            }
        }

        /// <summary>
        /// GUI feature: displays the finished items in the ListBox (Client Name and Service Cost).
        /// Used by Criteria 14, 15 and 16 to keep the ListBox in step with FinishedList.
        /// </summary>
        private void UpdateCompleteListDisplay()
        {
            CompleteListBox.Items.Clear();

            foreach (Drone drone in FinishedList)
            {
                CompleteListBox.Items.Add(drone);
            }
        }

        /// <summary>
        /// Additional feature (outside the 6.18 criteria): runs the search when Enter is pressed.
        /// </summary>
        /// <param name="sender">The search textbox.</param>
        /// <param name="e">The key event data.</param>
        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Search(SearchTextBox.Text.Trim().ToLower());
            }
        }

        /// <summary>
        /// Additional feature (outside the 6.18 criteria): runs the search from the search icon button.
        /// </summary>
        /// <param name="sender">The search button.</param>
        /// <param name="e">The click event data.</param>
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            Search(SearchTextBox.Text.Trim().ToLower());
        }

        /// <summary>
        /// Additional feature (outside the 6.18 criteria): clears the search textbox.
        /// </summary>
        /// <param name="sender">The reset button.</param>
        /// <param name="e">The click event data.</param>
        private void SearchResetButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
        }

        /// <summary>
        /// Additional feature (outside the 6.18 criteria): finds drones in every list whose
        /// Client Name, Drone Model or Service Problem contains the search term.
        /// </summary>
        /// <param name="searchTerm">The lower-case search text.</param>
        private void Search(string searchTerm)
        {
            Dictionary<Drone, string> foundDrones = new Dictionary<Drone, string>();

            foreach (Drone drone in RegularService)
            {
                if (IsMatch(drone, searchTerm))
                {
                    foundDrones.Add(drone, "regular");
                }
            }

            foreach (Drone drone in ExpressService)
            {
                if (IsMatch(drone, searchTerm))
                {
                    foundDrones.Add(drone, "express");
                }
            }

            foreach (Drone drone in FinishedList)
            {
                if (IsMatch(drone, searchTerm))
                {
                    foundDrones.Add(drone, "completed");
                }
            }

            if (foundDrones.Any())
            {
                Windows.SearchResultWindow dialog = new Windows.SearchResultWindow(foundDrones);
                dialog.Show();
                FeedbackLabel.Content = $"{foundDrones.Count} drone(s) found matching the search criteria.";
            }
            else
            {
                FeedbackLabel.Content = "No drones found matching the search criteria.";
            }

            SearchTextBox.Text = string.Empty;
        }

        /// <summary>
        /// Additional feature (outside the 6.18 criteria): tests whether a drone matches a search term.
        /// </summary>
        /// <param name="drone">The drone to test.</param>
        /// <param name="searchTerm">The lower-case search text.</param>
        /// <returns>True when the Client Name, Drone Model or Service Problem contains the term.</returns>
        private static bool IsMatch(Drone drone, string searchTerm)
        {
            return drone.ClientName.ToLower().Contains(searchTerm)
                || drone.DroneModel.ToLower().Contains(searchTerm)
                || drone.ServiceProblem.ToLower().Contains(searchTerm);
        }

        /// <summary>
        /// Criterion 12: displays the Client Name and Service Problem of a regular drone in textboxes
        /// (RegularListWindow) and saves any edits.
        /// </summary>
        /// <param name="drone">The selected regular drone.</param>
        public void LoadRegularListWindow(Drone drone)
        {
            Windows.RegularListWindow dialog = new Windows.RegularListWindow(drone)
            {
                Owner = this
            };

            dialog.ShowDialog();

            if (dialog.DialogResult == true)
            {
                UpdateRegularQueueDisplay();
                FeedbackLabel.Content = "Regular drone details updated successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Regular drone detail update cancelled.";
            }
        }

        /// <summary>
        /// Criterion 13: displays the Client Name and Service Problem of an express drone in textboxes
        /// (ExpressListWindow) and saves any edits.
        /// </summary>
        /// <param name="drone">The selected express drone.</param>
        public void LoadExpressListWindow(Drone drone)
        {
            Windows.ExpressListWindow dialog = new Windows.ExpressListWindow(drone)
            {
                Owner = this
            };

            dialog.ShowDialog();

            if (dialog.DialogResult == true)
            {
                UpdateExpressQueueDisplay();
                FeedbackLabel.Content = "Express drone details updated successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Express drone detail update cancelled.";
            }
        }

        /// <summary>
        /// Criterion 16: after confirmation, removes the finished drone from FinishedList
        /// and from the finished ListBox.
        /// </summary>
        /// <param name="drone">The selected finished drone.</param>
        public void LoadCompletedListWindow(Drone drone)
        {
            Windows.CompletedListWindow dialog = new Windows.CompletedListWindow(drone)
            {
                Owner = this
            };

            dialog.ShowDialog();

            if (dialog.DialogResult == true)
            {
                FinishedList.Remove(drone);
                UpdateCompleteListDisplay();
                FeedbackLabel.Content = "Completed drone removed successfully!";
            }
            else
            {
                FeedbackLabel.Content = "Completed drone removal cancelled.";
            }
        }
    }
}
