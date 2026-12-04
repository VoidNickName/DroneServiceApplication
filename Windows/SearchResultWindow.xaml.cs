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
    /// Interaction logic for SearchResultWindow.xaml
    /// </summary>
    public partial class SearchResultWindow : Window
    {
        Dictionary<Drone, string> foundDrones;
        public SearchResultWindow(Dictionary<Drone, string> foundDrones)
        {
            this.foundDrones = foundDrones;
            InitializeComponent();
            foreach (var kvp in foundDrones)
            {
                SearchResultsListBox.Items.Add(kvp.Key.Display());
            }
        }

        private void SearchResultsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SearchResultsListBox.SelectedItem is Drone drone) {
                foreach (var kvp in foundDrones)
                {
                    if (kvp.Key == drone)
                    {
                        if (Application.Current.MainWindow is MainWindow mainWin)
                        {
                            if (kvp.Value == "regular")
                            {
                                mainWin.LoadRegularListWindow(kvp.Key);
                                this.Close();
                            }
                            else if (kvp.Value == "express")
                            {
                                mainWin.LoadExpressListWindow(kvp.Key);
                                this.Close();
                            }
                            else if (kvp.Value == "completed")
                            {
                                mainWin.LoadCompletedListWindow(kvp.Key);
                                this.Close();
                            }
                        }
                    }
                }
            }
        }
    }
}
