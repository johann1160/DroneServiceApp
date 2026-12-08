using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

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
            DataObject.AddPastingHandler(txtServiceCost, TxtServiceCost_Pasting); //6.10 blocks pasting in the service cost box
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
            try
            {
                string newText = txtServiceCost.Text.Insert(txtServiceCost.CaretIndex, e.Text);

                if (!IsValidServiceCost(newText))
                {
                    e.Handled = true; //blocks the key
                    txtStatus.Foreground = Brushes.Red;
                    txtStatus.Text = "Service cost can only be a number with up to 2 decimal places.";
                }
            }
            catch (Exception ex)
            {
                e.Handled = true;
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error checking the service cost: " + ex.Message;
            }
        }

        //6.10 blocks the space bar in the service cost box
        private void TxtServiceCost_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true; //blocks the space
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Spaces are not allowed in the service cost box.";
            }
        }

        //6.10 blocks pasting into the service cost box
        private void TxtServiceCost_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            e.CancelCommand(); //blocks the paste
            txtStatus.Foreground = Brushes.Red;
            txtStatus.Text = "Pasting is not allowed in the service cost box. Please type the cost.";
        }

        //6.11 adds 10 to the service tag for the next drone
        private void IncrementServiceTag()
        {
            numServiceTag.Value = numServiceTag.Value + 10;
        }

        //6.17 clears all the textboxes after a service item has been added
        private void ClearTextBoxes()
        {
            txtClientName.Clear();
            txtDroneModel.Clear();
            txtServiceProblem.Clear();
            txtServiceCost.Clear();
        }

        //6.8 displays all the drones in the RegularService queue
        private void DisplayRegularQueue()
        {
            lvRegular.Items.Clear();
            foreach (Drone drone in RegularService)
            {
                lvRegular.Items.Add(new
                {
                    ServiceTag = drone.GetServiceTag(),
                    ClientName = drone.GetClientName(),
                    DroneModel = drone.GetDroneModel(),
                    ServiceProblem = drone.GetServiceProblem(),
                    ServiceCost = "$" + drone.GetServiceCost().ToString("0.00")
                });
            }
        }

        //6.9 displays all the drones in the ExpressService queue
        private void DisplayExpressQueue()
        {
            lvExpress.Items.Clear();
            foreach (Drone drone in ExpressService)
            {
                lvExpress.Items.Add(new
                {
                    ServiceTag = drone.GetServiceTag(),
                    ClientName = drone.GetClientName(),
                    DroneModel = drone.GetDroneModel(),
                    ServiceProblem = drone.GetServiceProblem(),
                    ServiceCost = "$" + drone.GetServiceCost().ToString("0.00")
                });
            }
        }

        //6.5 Button action adding drone info to its q
        private void AddNewItem(object sender, RoutedEventArgs e)
        {
            try
            {
                //check all the boxes are filled
                if (txtClientName.Text == "" || txtDroneModel.Text == "" || txtServiceProblem.Text == "" || txtServiceCost.Text == "")
                {
                    txtStatus.Foreground = Brushes.Red;
                    txtStatus.Text = "Please fill in the boxes before adding.";
                    return;
                }

                //check the cost box is filled with a number
                double serviceCost;
                if (!double.TryParse(txtServiceCost.Text, out serviceCost))
                {
                    txtStatus.Foreground = Brushes.Red;
                    txtStatus.Text = "Service cost must be a number upto 2 decimals";
                    return;
                }

                int serviceTag = (int)numServiceTag.Value;

                //6.7 check which q to join
                string priority = GetServicePriority();

                Drone newDrone = new Drone(txtClientName.Text, txtDroneModel.Text, txtServiceProblem.Text, serviceCost, serviceTag);

                //6.11 increment the service tag before adding to a q
                IncrementServiceTag();

                if (priority == "Express")
                {
                    //6.6 add express increase of 15% 
                    newDrone.SetServiceCost(serviceCost * 1.15);
                    ExpressService.Enqueue(newDrone);
                    DisplayExpressQueue();
                }
                else
                {
                    //add to normal q without increasing cost
                    RegularService.Enqueue(newDrone);
                    DisplayRegularQueue();
                }

                //6.17 clear the textboxes
                ClearTextBoxes();

                txtStatus.Foreground = Brushes.Black;
                txtStatus.Text = newDrone.GetClientName() + " added to the " + priority + " queue.";
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error adding the item: " + ex.Message;
            }
        }

        //6.12 clicking the regular ListView shows the name and problem in the text boxes
        private void LvRegular_MouseClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int index = lvRegular.SelectedIndex;
                if (index == -1)
                {
                    return; //clicked on nothing
                }

                Drone drone = RegularService.ElementAt(index);
                txtClientName.Text = drone.GetClientName();
                txtServiceProblem.Text = drone.GetServiceProblem();

                txtStatus.Foreground = Brushes.Black;
                txtStatus.Text = "Showing " + drone.GetClientName() + " from the regular queue.";
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error showing the item: " + ex.Message;
            }
        }

        //6.13 clicking the express ListView shows the name and problem in the text boxes
        private void LvExpress_MouseClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int index = lvExpress.SelectedIndex;
                if (index == -1)
                {
                    return; //clicked on nothing
                }

                Drone drone = ExpressService.ElementAt(index);
                txtClientName.Text = drone.GetClientName();
                txtServiceProblem.Text = drone.GetServiceProblem();

                txtStatus.Foreground = Brushes.Black;
                txtStatus.Text = "Showing " + drone.GetClientName() + " from the express queue.";
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error showing the item: " + ex.Message;
            }
        }

        //display for the finsishedlist
        private void DisplayFinishedList()
        {
            lstFinished.Items.Clear();
            foreach (Drone drone in FinishedList)
            {
                lstFinished.Items.Add(drone.Display());
            }
        }

        //6.14 moves drone from regular to finshed list
        private void BtnFinishRegular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (RegularService.Count == 0)
                {
                    txtStatus.Foreground = Brushes.Red;
                    txtStatus.Text = "There are no drones in the regular queue.";
                    return;
                }

                Drone finished = RegularService.Dequeue();
                FinishedList.Add(finished);
                DisplayRegularQueue();
                DisplayFinishedList();

                txtStatus.Foreground = Brushes.Black;
                txtStatus.Text = finished.GetClientName() + " finished";
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error finishing the regular service: " + ex.Message;
            }
        }

        //6.15 moves drone from express to finished list
        private void BtnFinishExpress_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ExpressService.Count == 0)
                {
                    txtStatus.Foreground = Brushes.Red;
                    txtStatus.Text = "There are no drones in the express queue.";
                    return;
                }

                Drone finished = ExpressService.Dequeue();
                FinishedList.Add(finished);
                DisplayExpressQueue();
                DisplayFinishedList();

                txtStatus.Foreground = Brushes.Black;
                txtStatus.Text = finished.GetClientName() + " finished";
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error finishing the express service: " + ex.Message;
            }
        }

        //6.16 double clicking a finished drone removes it from the ListBox and from FinishedList
        private void LstFinished_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int index = lstFinished.SelectedIndex;
                if (index == -1)
                {
                    txtStatus.Foreground = Brushes.Red;
                    txtStatus.Text = "Please double click on a finished item to remove it.";
                    return;
                }

                Drone collected = FinishedList[index];
                FinishedList.RemoveAt(index);
                DisplayFinishedList();

                txtStatus.Foreground = Brushes.Black;
                txtStatus.Text = collected.GetClientName() + " has paid and collected their drone.";
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error removing the item: " + ex.Message;
            }
        }

        //clear button clears all the textboxes
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearTextBoxes();
                txtStatus.Foreground = Brushes.Black;
                txtStatus.Text = "Textboxes cleared.";
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = Brushes.Red;
                txtStatus.Text = "Error clearing the textboxes: " + ex.Message;
            }
        }
    }
}
