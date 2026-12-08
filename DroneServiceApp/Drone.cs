using System.Globalization;

namespace DroneServiceApp
{
    //6.1 Separate class that holds the data for one drone.
    //The attributes are private and the get and set methods are separate and public.
    public class Drone
    {
        //6.1 attributes
        private string clientName;
        private string droneModel;
        private string serviceProblem;
        private double serviceCost;
        private int serviceTag;

        //empty constructor
        public Drone()
        {
        }

        //constructor that fills in all five attributes
        public Drone(string clientName, string droneModel, string serviceProblem, double serviceCost, int serviceTag)
        {
            SetClientName(clientName);
            SetDroneModel(droneModel);
            SetServiceProblem(serviceProblem);
            SetServiceCost(serviceCost);
            SetServiceTag(serviceTag);
        }

        public string GetClientName()
        {
            return clientName;
        }

        //6.1 Client Name saved in Title Case 
        public void SetClientName(string newClientName)
        {
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            clientName = textInfo.ToTitleCase(newClientName.ToLower());
        }

        public string GetDroneModel()
        {
            return droneModel;
        }

        public void SetDroneModel(string newDroneModel)
        {
            droneModel = newDroneModel;
        }

        public string GetServiceProblem()
        {
            return serviceProblem;
        }

        //6.1 Service Problem saved in Sentence case
        public void SetServiceProblem(string newServiceProblem)
        {
            if (newServiceProblem.Length > 0)
            {
                //first letter upper case, the rest lower case
                serviceProblem = newServiceProblem.Substring(0, 1).ToUpper() + newServiceProblem.Substring(1).ToLower();
            }
            else
            {
                serviceProblem = newServiceProblem;
            }
        }

        public double GetServiceCost()
        {
            return serviceCost;
        }

        public void SetServiceCost(double newServiceCost)
        {
            serviceCost = newServiceCost;
        }

        public int GetServiceTag()
        {
            return serviceTag;
        }

        public void SetServiceTag(int newServiceTag)
        {
            serviceTag = newServiceTag;
        }

        //6.1 display that returns the Client Name and Service Cost
        public string Display()
        {
            return clientName + " - $" + serviceCost.ToString("0.00");
        }
    }
}
