using System.Text;

namespace DroneServiceApplication
{
    /// <summary>
    /// Programming Criterion 1: holds the data items for a single drone service item.
    /// All attributes are private; each is exposed through a public accessor (getter and setter).
    /// Client Name and Drone Model are returned in Title case, Service Problem in Sentence case.
    /// </summary>
    public class Drone
    {
        // Service tag limits (the tag is a multiple of 10 between 100 and 900).
        private const int MinServiceTag = 100;
        private const int MaxServiceTag = 900;
        private const int ServiceTagIncrement = 10;

        // Shared counter used to generate the next service tag (Criterion 11).
        private static int _currentServiceTag = MinServiceTag - ServiceTagIncrement;

        // Private attributes (Criterion 1).
        private int _serviceTag;
        private string? _clientName;
        private string? _droneModel;
        private string? _serviceProblem;
        private double _serviceCost;

        /// <summary>
        /// Criterion 1: public accessor for the service tag.
        /// The setter rejects values outside 100-900 and values that are not a multiple of 10.
        /// </summary>
        public int ServiceTag
        {
            get { return _serviceTag; }
            set
            {
                if (value < MinServiceTag || value > MaxServiceTag)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), $"Service tag must be between {MinServiceTag} and {MaxServiceTag}.");
                }

                if (value % ServiceTagIncrement != 0)
                {
                    throw new ArgumentException("Service tag must be a multiple of 10.", nameof(value));
                }

                _serviceTag = value;
            }
        }

        /// <summary>
        /// Criterion 1: public accessor for the client name.
        /// The getter formats the stored value as Title case.
        /// </summary>
        public string? ClientName
        {
            get { return ToTitleCase(_clientName ?? string.Empty); }
            set { _clientName = value; }
        }

        /// <summary>
        /// Criterion 1: public accessor for the drone model.
        /// The getter formats the stored value as Title case.
        /// </summary>
        public string? DroneModel
        {
            get { return ToTitleCase(_droneModel ?? string.Empty); }
            set { _droneModel = value; }
        }

        /// <summary>
        /// Criterion 1: public accessor for the service problem.
        /// The getter formats the stored value as Sentence case.
        /// </summary>
        public string? ServiceProblem
        {
            get { return ToSentenceCase(_serviceProblem ?? string.Empty); }
            set { _serviceProblem = value; }
        }

        /// <summary>
        /// Criterion 1: public accessor for the service cost.
        /// The setter rejects negative values and rounds to two decimal places.
        /// </summary>
        public double ServiceCost
        {
            get { return _serviceCost; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Service cost cannot be negative.");
                }

                _serviceCost = Math.Round(value, 2);
            }
        }

        /// <summary>
        /// Criterion 1: display text for the finished-items ListBox (GUI feature: Client Name and Service Cost).
        /// Used as the ListBox DisplayMemberPath.
        /// </summary>
        public string DisplayText => Display();

        /// <summary>
        /// Initialises a new drone service item.
        /// </summary>
        /// <param name="clientName">The client's name.</param>
        /// <param name="droneModel">The drone model.</param>
        /// <param name="serviceProblem">The description of the problem.</param>
        /// <param name="serviceCost">The service cost.</param>
        /// <param name="serviceTag">The service tag (100-900, multiple of 10).</param>
        public Drone(string clientName, string droneModel, string serviceProblem, double serviceCost, int serviceTag)
        {
            ClientName = clientName;
            DroneModel = droneModel;
            ServiceProblem = serviceProblem;
            ServiceCost = serviceCost;
            ServiceTag = serviceTag;
        }

        /// <summary>
        /// Criterion 1: display method that returns a string containing the Client Name and Service Cost.
        /// </summary>
        /// <returns>The text "Client Name - Service Cost" with the cost to two decimal places.</returns>
        public string Display()
        {
            return $"{ClientName} - {ServiceCost:F2}";
        }

        /// <summary>
        /// Criterion 11: generates the next service tag by incrementing the previous tag by 10.
        /// Called inside AddNewItem before the new service item is added to a queue.
        /// </summary>
        /// <returns>The next service tag.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the maximum tag (900) has been used.</exception>
        public static int GenerateNextServiceTag()
        {
            int nextServiceTag = Interlocked.Add(ref _currentServiceTag, ServiceTagIncrement);

            if (nextServiceTag > MaxServiceTag)
            {
                // Undo the increment so the counter stays at the last valid tag.
                Interlocked.Add(ref _currentServiceTag, -ServiceTagIncrement);
                throw new InvalidOperationException($"Cannot create Drone: maximum service tag limit ({MaxServiceTag}) reached.");
            }

            return nextServiceTag;
        }

        /// <summary>
        /// Criterion 1: converts text to Title case (first letter of every word in capitals).
        /// </summary>
        /// <param name="input">The text to format.</param>
        /// <returns>The Title case text, or an empty string if the input is blank.</returns>
        private static string ToTitleCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();

            foreach (string word in input.Split(' '))
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    builder.Append(char.ToUpper(word[0]) + word.Substring(1).ToLower() + " ");
                }
            }

            return builder.ToString().Trim();
        }

        /// <summary>
        /// Criterion 1: converts text to Sentence case (first letter in capitals, the rest in lower case).
        /// </summary>
        /// <param name="input">The text to format.</param>
        /// <returns>The Sentence case text, or an empty string if the input is blank.</returns>
        private static string ToSentenceCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
    }
}
