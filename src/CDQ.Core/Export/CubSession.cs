using System;
using System.Globalization;
using System.IO;
using Cdq.Core.Configuration;
using Cdq.Core.Covadis;

namespace Cdq.Core.Export
{
    public sealed class CubOperationLayout
    {
        public CubOperationLayout(
            string directory,
            string drawingFileName,
            string firstPointsFileName,
            string secondPointsFileName,
            string reportBaseName)
        {
            Directory = directory;
            DrawingPath = Path.Combine(directory, drawingFileName);
            FirstPointsPath = Path.Combine(directory, firstPointsFileName);
            SecondPointsPath = Path.Combine(directory, secondPointsFileName);
            ReportBaseName = reportBaseName;
            ReportPath = Path.Combine(directory, reportBaseName + ".txt");
        }

        public string Directory { get; private set; }
        public string DrawingPath { get; private set; }
        public string FirstPointsPath { get; private set; }
        public string SecondPointsPath { get; private set; }
        public string ReportBaseName { get; private set; }
        public string ReportPath { get; private set; }

        /// <summary>
        /// Finds the original COVADIS report whatever extension was chosen
        /// (txt, rtf, xls, csv...). The report is never rewritten.
        /// </summary>
        public string FindReport()
        {
            if (File.Exists(ReportPath))
                return ReportPath;

            if (!System.IO.Directory.Exists(Directory))
                return null;

            string[] candidates = System.IO.Directory.GetFiles(
                Directory, ReportBaseName + ".*");
            if (candidates.Length == 0)
                return null;

            Array.Sort(candidates, StringComparer.OrdinalIgnoreCase);
            return candidates[0];
        }
    }

    /// <summary>
    /// Creates D:\CUB_YYYY-MM-DD_HHMM\ with the EXCAVATION and SABLE
    /// sub-folders. An existing folder is never reused: a numeric suffix
    /// is appended so that previous results are never overwritten.
    /// </summary>
    public sealed class CubSession
    {
        private CubSession(string root, string folderName, string folderPath)
        {
            Root = root;
            FolderName = folderName;
            FolderPath = folderPath;
        }

        public string Root { get; private set; }
        public string FolderName { get; private set; }
        public string FolderPath { get; private set; }
        public CubOperationLayout Excavation { get; private set; }
        public CubOperationLayout Sable { get; private set; }

        public static CubSession Create(
            string root,
            DateTime now,
            CdqOptions options,
            bool createDirectories = true)
        {
            if (options == null)
                throw new ArgumentNullException("options");

            string effectiveRoot = string.IsNullOrWhiteSpace(root)
                ? options.OutputRoot
                : root;

            if (string.IsNullOrWhiteSpace(effectiveRoot))
                effectiveRoot = @"D:\";

            string baseName = "CUB_" +
                now.ToString("yyyy-MM-dd_HHmm", CultureInfo.InvariantCulture);

            string folderPath = UniqueDirectory(effectiveRoot, baseName);
            string folderName = Path.GetFileName(folderPath.TrimEnd(
                Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

            var session = new CubSession(effectiveRoot, folderName, folderPath);

            var excavation = CdqWorkflow.Excavation(options);
            var sable = CdqWorkflow.Sable(options);

            string excavationDir = Path.Combine(folderPath, "EXCAVATION");
            string sableDir = Path.Combine(folderPath, "SABLE");

            session.Excavation = new CubOperationLayout(
                excavationDir,
                excavation.DrawingFileName,
                excavation.FirstPointsFileName,
                excavation.SecondPointsFileName,
                excavation.ReportFileName);

            session.Sable = new CubOperationLayout(
                sableDir,
                sable.DrawingFileName,
                sable.FirstPointsFileName,
                sable.SecondPointsFileName,
                sable.ReportFileName);

            if (createDirectories)
            {
                Directory.CreateDirectory(folderPath);
                Directory.CreateDirectory(excavationDir);
                Directory.CreateDirectory(sableDir);
            }

            return session;
        }

        public CubOperationLayout For(CovadisOperationKind kind)
        {
            return kind == CovadisOperationKind.Excavation ? Excavation : Sable;
        }

        private static string UniqueDirectory(string root, string baseName)
        {
            string candidate = Path.Combine(root, baseName);
            if (!Directory.Exists(candidate))
                return candidate;

            for (int i = 2; i < 10000; i++)
            {
                string next = Path.Combine(root, baseName + "_" + i);
                if (!Directory.Exists(next))
                    return next;
            }

            throw new IOException(
                "Impossible de créer un dossier CUB unique sous « " + root + " ».");
        }
    }
}
