using System;
using System.Collections.Generic;
using System.Text;

namespace DroneServiceApplication
{
    public class Drone
    {
        private const int _minServiceTag = 100;
        private const int _maxServiceTag = 900;
        private static int _currentServiceTag = _minServiceTag - 10;

        private int _serviceTag;
        public int ServiceTag
        {
            get { return _serviceTag; }
            set
            {
                if (value < _minServiceTag || value > _maxServiceTag)
                    throw new ArgumentOutOfRangeException(nameof(value), $"Service tag must be between {_minServiceTag} and {_maxServiceTag}.");
                if (value % 10 != 0)
                    throw new ArgumentException("Service tag must be a multiple of 10.", nameof(value));
                _serviceTag = value;
            }
        }

        private string? _clientName;
        public string? ClientName
        {
            get
            {
                return ToTitleCase(_clientName ?? string.Empty);
            }
            set { _clientName = value; }
        }

        private string? _droneModel;
        public string? DroneModel
        {
            get
            {
                return ToTitleCase(_droneModel ?? string.Empty);
            }
            set { _droneModel = value; }
        }

        private string? _serviceProblem;
        public string? ServiceProblem
        {
            get
            {
                return ToSentenceCase(_serviceProblem ?? string.Empty);
            }
            set { _serviceProblem = value; }
        }

        private double _serviceCost;
        public double ServiceCost
        {
            get { return _serviceCost; }
            set {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Service cost cannot be negative.");
                _serviceCost = Math.Round(value, 2);
            }
        }

        public Drone(string clientName, string droneModel, string serviceProblem, double serviceCost, int serviceTag)
        {
            ClientName = clientName;
            DroneModel = droneModel;
            ServiceProblem = serviceProblem;
            ServiceCost = serviceCost;
            // Assign a unique service tag to the drone
            ServiceTag = serviceTag;
        }

        public string Display()
        {
            return $"{ClientName} - {ServiceCost:F2}";
        }

        public string DisplayText => Display();

        public static int GenerateNextServiceTag()
        {
            int nextServiceTag = Interlocked.Add(ref _currentServiceTag, 10);

            if (nextServiceTag > _maxServiceTag)
            {
                Interlocked.Add(ref _currentServiceTag, -10);
                throw new InvalidOperationException($"Cannot create Drone: maximum service tag limit ({_maxServiceTag}) reached.");
            }

            return nextServiceTag;
        }

        private static string ToTitleCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            StringBuilder sb = new StringBuilder();
            foreach (var word in input.Split(' '))
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    sb.Append(char.ToUpper(word[0]) + word.Substring(1).ToLower() + " ");
                }
            }
            return sb.ToString().Trim();
        }

        private static string ToSentenceCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
    }
}
