using System.Windows;

namespace DroneServiceApp
{
    /// <summary>
    /// The main window for the drone service application (the GUI).
    /// </summary>
    public partial class MainWindow : Window
    {
        //6.2 global List of finished drones
        private List<Drone> FinishedList = new List<Drone>();

        //6.3 global Queue for regular services
        private Queue<Drone> RegularService = new Queue<Drone>();

        //6.4 global Queue for express services
        private Queue<Drone> ExpressService = new Queue<Drone>();

        /// <summary>
        /// Builds the main window.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        //6.7 returns whether the radio button is express or regular.
        private string GetServicePriority()
        {
            if (rbExpress.IsChecked == true)
            {
                return "Express";
            }
            else
            {
                return "Regular";
            }
        }
    }
}
