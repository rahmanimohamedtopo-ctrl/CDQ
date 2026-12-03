using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cdq.Core.Parsing;

namespace Cdq.Core.Export
{
    /// <summary>
    /// Writes the point files used by the COVADIS workflow.
    /// The original name and the original coordinate tokens are reused, so
    /// a point is never rounded or reformatted by CDQ.
    /// </summary>
    public static class PointTxtWriter
    {
        public static void Write(string path, IEnumerable<PointRecord> points)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Chemin TXT vide.", "path");

            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var builder = new StringBuilder();
            if (points != null)
            {
                foreach (PointRecord point in points)
                {
                    if (point == null)
                        continue;

                    builder.Append(point.Name).Append(' ')
                           .Append(Token(point.RawX, point.X)).Append(' ')
                           .Append(Token(point.RawY, point.Y)).Append(' ')
                           .Append(Token(point.RawZ, point.Z))
                           .Append("\r\n");
                }
            }

            File.WriteAllText(path, builder.ToString(), new UTF8Encoding(false));
        }

        private static string Token(string raw, double value)
        {
            if (!string.IsNullOrWhiteSpace(raw))
                return raw.Trim();

            return value.ToString("0.############", CultureInfo.InvariantCulture);
        }
    }
}
