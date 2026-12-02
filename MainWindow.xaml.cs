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
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddDroneWindow
            {
                Owner = this // Links the dialog to the current parent window
            };

            // Code execution pauses here until the dialog closes
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                // User clicked OK
            }
            else
            {
                // User clicked Cancel or closed the window via the 'X' button
            }
        }
    }
}