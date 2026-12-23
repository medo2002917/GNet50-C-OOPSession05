namespace Assignment9
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; protected set; } = "Pending";

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        // Declaration only. The implementation is in Shipment.cs
        partial void OnTrackingStatusChanged(string newStatus);
    }
}
