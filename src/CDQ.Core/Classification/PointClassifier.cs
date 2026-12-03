using System;
using System.Collections.Generic;
using Cdq.Core.Parsing;

namespace Cdq.Core.Classification
{
    /// <summary>
    /// Classifies a point by the beginning of its name, case-insensitively.
    /// UT -> UT, BT -> BT, SA -> SA. Any other prefix is excluded.
    /// A prefix must be followed by end-of-name, a digit or a separator
    /// ('.', '_', '-', space) so that a name such as "UTILE" is not
    /// silently treated as a UT point.
    /// </summary>
    public static class PointClassifier
    {
        public static PointFamily Classify(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return PointFamily.Other;

            string value = name.Trim();
            if (HasPrefix(value, "UT")) return PointFamily.Ut;
            if (HasPrefix(value, "BT")) return PointFamily.Bt;
            if (HasPrefix(value, "SA")) return PointFamily.Sa;
            return PointFamily.Other;
        }

        public static ClassifiedPoints Classify(IEnumerable<PointRecord> points)
        {
            return new ClassifiedPoints(points);
        }

        private static bool HasPrefix(string name, string prefix)
        {
            if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return false;

            if (name.Length == prefix.Length)
                return true;

            char next = name[prefix.Length];
            if (char.IsLetter(next))
                return false;

            return char.IsDigit(next) ||
                   next == '.' || next == '_' || next == '-' ||
                   char.IsWhiteSpace(next);
        }
    }
}
