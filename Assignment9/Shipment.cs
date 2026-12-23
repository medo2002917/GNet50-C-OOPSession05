namespace Assignment9
{
    public abstract partial class Shipment
    {
        private static int TotalShipmentsCreated;

        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Tracking code cannot be null or whitespace");
                }

                _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description,
                        decimal weight, decimal deliveryFee,
                        DeliveryAddress? destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public abstract void PrintShipment();

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        // MemberwiseClone() does not call a constructor,
        // so copies do not increment the shipment counter.
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = Destination.Copy();
            return copy;
        }

        // Implementation of the partial method declared in Shipment.Tracking.cs
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
