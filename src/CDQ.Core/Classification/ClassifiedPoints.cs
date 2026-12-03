using System.Collections.Generic;
using Cdq.Core.Parsing;

namespace Cdq.Core.Classification
{
    public sealed class ClassifiedPoints
    {
        public ClassifiedPoints(IEnumerable<PointRecord> points)
        {
            Ut = new List<PointRecord>();
            Bt = new List<PointRecord>();
            Sa = new List<PointRecord>();
            Other = new List<PointRecord>();

            if (points == null)
                return;

            foreach (PointRecord point in points)
            {
                if (point == null)
                    continue;

                switch (PointClassifier.Classify(point.Name))
                {
                    case PointFamily.Ut:
                        Ut.Add(point);
                        break;
                    case PointFamily.Bt:
                        Bt.Add(point);
                        break;
                    case PointFamily.Sa:
                        Sa.Add(point);
                        break;
                    default:
                        Other.Add(point);
                        break;
                }
            }
        }

        public List<PointRecord> Ut { get; private set; }
        public List<PointRecord> Bt { get; private set; }
        public List<PointRecord> Sa { get; private set; }
        public List<PointRecord> Other { get; private set; }

        public int TotalCount
        {
            get { return Ut.Count + Bt.Count + Sa.Count + Other.Count; }
        }

        public List<PointRecord> ForFamily(PointFamily family)
        {
            switch (family)
            {
                case PointFamily.Ut: return Ut;
                case PointFamily.Bt: return Bt;
                case PointFamily.Sa: return Sa;
                default: return Other;
            }
        }
    }
}
