using System.Windows;
using System.Windows.Input;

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

        //6.10 checks the service cost is a valid and upto 2 decimals
        private bool IsValidServiceCost(string text)
        {
            //only numbers and dots allowed
            foreach (char character in text)
            {
                if (!char.IsDigit(character) && character != '.')
                {
                    return false;
                }
            }

            //only one dot allowed
            if (text.Split('.').Length > 2)
            {
                return false;
            }

            //no more than 2 numbers after the dot
            int dot = text.IndexOf('.');
            //checks for dot place. length-dot location -1 = >2 means less than 2 deciamls
            if (dot >= 0 && text.Length - dot - 1 > 2)
            {
                return false;
            }

            return true;
        }

        //6.10 stops the key if it would make the service cost invalid
        private void TxtServiceCost_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string newText = txtServiceCost.Text.Insert(txtServiceCost.CaretIndex, e.Text);

            if (!IsValidServiceCost(newText))
            {
                e.Handled = true; //blocks the key
                txtStatus.Text = "Service cost can only be a number with up to 2 decimal places.";
            }
        }

        //6.11 adds 10 to the service tag for the next drone
        private void IncrementServiceTag()
        {
            numServiceTag.Value = numServiceTag.Value + 10;
        }
    }
}
