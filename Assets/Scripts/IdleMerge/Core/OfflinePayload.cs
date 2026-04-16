namespace IdleMerge.Core
{
    public class OfflinePayload
    {
        public double PointsEarned { get; }
        public double HoursAway { get; }

        public OfflinePayload(double pointsEarned, double hoursAway)
        {
            PointsEarned = pointsEarned;
            HoursAway = hoursAway;
        }
    }
}