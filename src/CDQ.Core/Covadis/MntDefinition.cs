using Cdq.Core.Classification;

namespace Cdq.Core.Covadis
{
    public sealed class MntDefinition
    {
        public MntDefinition(
            string groupName,
            string pointsLayer,
            string mntLayer,
            PointFamily family)
        {
            GroupName = groupName;
            PointsLayer = pointsLayer;
            MntLayer = mntLayer;
            Family = family;
        }

        public string GroupName { get; private set; }
        public string PointsLayer { get; private set; }
        public string MntLayer { get; private set; }
        public PointFamily Family { get; private set; }

        public string DisplayName
        {
            get { return "MNT " + GroupName; }
        }
    }
}
