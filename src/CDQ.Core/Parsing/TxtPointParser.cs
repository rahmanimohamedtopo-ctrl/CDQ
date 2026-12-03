using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Cdq.Core.Parsing
{
    /// <summary>
    /// Reads the single "Name X Y Z" TXT file used by CDQ.
    /// Lines are never modified, merged or rewritten: every valid line
    /// becomes one PointRecord and duplicate names are only reported.
    /// </summary>
    public static class TxtPointParser
    {
        private static readonly char[] FieldSeparators = { ' ', '\t', ';' };
        private static readonly char[] AllSeparators = { ' ', '\t', ',', ';' };
        private const double PlanWarningLimit = 1000000d;
        private const double AltitudeWarningLimit = 10000d;

        public static PointParseResult ParseFile(string filePath)
        {
            return ParseFile(filePath, Encoding.UTF8);
        }

        public static PointParseResult ParseFile(string filePath, Encoding encoding)
        {
            if (filePath == null)
                throw new ArgumentNullException("filePath");

            string[] lines;
            try
            {
                lines = File.ReadAllLines(filePath, encoding ?? Encoding.UTF8);
            }
            catch (Exception ex)
            {
                var failed = new PointParseResult();
                failed.Messages.Add(new ParseMessage(
                    ParseSeverity.Error, 0,
                    "Impossible de lire le fichier : " + ex.Message));
                return failed;
            }

            return ParseLines(lines);
        }

        public static PointParseResult ParseLines(IEnumerable<string> lines)
        {
            var result = new PointParseResult();
            if (lines == null)
            {
                result.Messages.Add(new ParseMessage(
                    ParseSeverity.Error, 0, "Aucune ligne à analyser."));
                return result;
            }

            var names = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var coordinates = new Dictionary<string, int>(StringComparer.Ordinal);
            int lineNumber = 0;

            foreach (string rawLine in lines)
            {
                lineNumber++;
                result.LineCount = lineNumber;

                string line = (rawLine ?? string.Empty).Trim();
                if (line.Length == 0)
                    continue;

                if (line.StartsWith("#", StringComparison.Ordinal) ||
                    line.StartsWith("//", StringComparison.Ordinal))
                {
                    continue;
                }

                // Prefer whitespace/semicolon splitting so that a decimal
                // comma ("101,25") is kept inside its coordinate token.
                string[] parts = line.Split(
                    FieldSeparators, StringSplitOptions.RemoveEmptyEntries);

                // Fall back to full CSV splitting only when needed.
                if (parts.Length != 4)
                {
                    parts = line.Split(
                        AllSeparators, StringSplitOptions.RemoveEmptyEntries);
                }

                if (parts.Length != 4)
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Error, lineNumber,
                        "Format invalide : 4 champs attendus (Nom X Y Z), " +
                        parts.Length + " trouvé(s)."));
                    continue;
                }

                string name = parts[0].Trim();
                if (name.Length == 0)
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Error, lineNumber, "Nom de point vide."));
                    continue;
                }

                double x, y, z;
                bool valid = true;

                if (!TryParseCoordinate(parts[1], out x))
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Error, lineNumber,
                        "Coordonnée X non numérique : « " + parts[1] + " »."));
                    valid = false;
                }
                if (!TryParseCoordinate(parts[2], out y))
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Error, lineNumber,
                        "Coordonnée Y non numérique : « " + parts[2] + " »."));
                    valid = false;
                }
                if (!TryParseCoordinate(parts[3], out z))
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Error, lineNumber,
                        "Coordonnée Z non numérique : « " + parts[3] + " »."));
                    valid = false;
                }

                if (!valid)
                    continue;

                var point = new PointRecord
                {
                    Name = name,
                    X = x,
                    Y = y,
                    Z = z,
                    RawX = parts[1].Trim(),
                    RawY = parts[2].Trim(),
                    RawZ = parts[3].Trim(),
                    SourceLine = lineNumber
                };

                int firstLine;
                if (names.TryGetValue(name, out firstLine))
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Warning, lineNumber,
                        "Nom de point dupliqué : « " + name +
                        " » (déjà défini ligne " + firstLine + ")."));
                }
                else
                {
                    names[name] = lineNumber;
                }

                string key = x.ToString("R", CultureInfo.InvariantCulture) + "|" +
                             y.ToString("R", CultureInfo.InvariantCulture) + "|" +
                             z.ToString("R", CultureInfo.InvariantCulture);
                if (coordinates.TryGetValue(key, out firstLine))
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Warning, lineNumber,
                        "Coordonnées identiques à celles de la ligne " + firstLine + "."));
                }
                else
                {
                    coordinates[key] = lineNumber;
                }

                if (Math.Abs(x) > PlanWarningLimit || Math.Abs(y) > PlanWarningLimit)
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Warning, lineNumber,
                        "Coordonnée plan inhabituelle."));
                }
                if (Math.Abs(z) > AltitudeWarningLimit)
                {
                    result.Messages.Add(new ParseMessage(
                        ParseSeverity.Warning, lineNumber,
                        "Altitude inhabituelle."));
                }

                result.Points.Add(point);
            }

            if (result.Points.Count == 0 && !result.HasErrors)
            {
                result.Messages.Add(new ParseMessage(
                    ParseSeverity.Error, 0, "Aucun point valide dans le fichier."));
            }

            return result;
        }

        private static bool TryParseCoordinate(string token, out double value)
        {
            value = 0;
            string candidate = token == null ? string.Empty : token.Trim();

            // Accept a French decimal comma without treating it as a field
            // separator: "101,25" -> "101.25".
            if (candidate.IndexOf(',') >= 0 && candidate.IndexOf('.') < 0)
                candidate = candidate.Replace(',', '.');

            if (!double.TryParse(
                    candidate,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value))
            {
                return false;
            }

            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
