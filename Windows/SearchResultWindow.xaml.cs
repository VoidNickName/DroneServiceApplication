using System.Windows;
using System.Windows.Input;

namespace DroneServiceApplication.Windows
{
    /// <summary>
    /// Additional feature (outside the 6.18 criteria): lists the drones that match a search
    /// and opens the matching Regular, Express or Completed window when one is double-clicked.
    /// </summary>
    public partial class SearchResultWindow : Window
    {
        // Search results mapped to the list they came from ("regular", "express" or "completed").
        private readonly Dictionary<Drone, string> _foundDrones;

        /// <summary>
        /// Fills the results ListBox.
        /// </summary>
        /// <param name="foundDrones">The matching drones and the list each came from.</param>
        public SearchResultWindow(Dictionary<Drone, string> foundDrones)
        {
            _foundDrones = foundDrones;
            InitializeComponent();

            foreach (KeyValuePair<Drone, string> pair in foundDrones)
            {
                SearchResultsListBox.Items.Add(pair.Key);
            }
        }

        /// <summary>
        /// Opens the window for the double-clicked result, then closes the search window.
        /// </summary>
        /// <param name="sender">The results ListBox.</param>
        /// <param name="e">The mouse event data.</param>
        private void SearchResultsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SearchResultsListBox.SelectedItem is not Drone selectedItem)
            {
                return;
            }

            foreach (KeyValuePair<Drone, string> pair in _foundDrones)
            {
                if (pair.Key != selectedItem)
                {
                    continue;
                }

                if (Application.Current.MainWindow is MainWindow mainWindow)
                {
                    if (pair.Value == "regular")
                    {
                        mainWindow.LoadRegularListWindow(pair.Key);
                        Close();
                    }
                    else if (pair.Value == "express")
                    {
                        mainWindow.LoadExpressListWindow(pair.Key);
                        Close();
                    }
                    else if (pair.Value == "completed")
                    {
                        mainWindow.LoadCompletedListWindow(pair.Key);
                        Close();
                    }
                }
            }
        }
    }
}
