using System;
using System.IO;
using Cdq.Core.Configuration;
using Cdq.Core.Export;
using Cdq.Core.Parsing;
using Xunit;

namespace Cdq.Core.Tests
{
    public class ExportTests
    {
        [Fact]
        public void CreatesExpectedFolderAndSubfolders()
        {
            string root = TempRoot();
            var options = new CdqOptions();
            var when = new DateTime(2026, 12, 3, 9, 7, 0);

            CubSession session = CubSession.Create(root, when, options);

            Assert.Equal("CUB_2026-12-03_0907", session.FolderName);
            Assert.True(Directory.Exists(session.Excavation.Directory));
            Assert.True(Directory.Exists(session.Sable.Directory));
            Assert.EndsWith("Dessin_EXCAVATION.dwg", session.Excavation.DrawingPath);
            Assert.EndsWith("UT.txt", session.Excavation.FirstPointsPath);
            Assert.EndsWith("BT.txt", session.Excavation.SecondPointsPath);
            Assert.EndsWith("Dessin_SABLE.dwg", session.Sable.DrawingPath);
            Assert.EndsWith("SA.txt", session.Sable.FirstPointsPath);
        }

        [Fact]
        public void NeverReusesAnExistingCubFolder()
        {
            string root = TempRoot();
            var options = new CdqOptions();
            var when = new DateTime(2026, 12, 3, 9, 7, 0);

            CubSession first = CubSession.Create(root, when, options);
            CubSession second = CubSession.Create(root, when, options);

            Assert.NotEqual(first.FolderPath, second.FolderPath);
            Assert.EndsWith("_2", second.FolderName);
        }

        [Fact]
        public void WritesOriginalNameAndCoordinateTokens()
        {
            string path = Path.Combine(TempRoot(), "UT.txt");
            PointTxtWriter.Write(path, new[]
            {
                new PointRecord
                {
                    Name = "UT.2", X = 101.25, Y = 201.75, Z = 11.5,
                    RawX = "101,25", RawY = "201,75", RawZ = "11,5"
                }
            });

            string text = File.ReadAllText(path);
            Assert.Equal("UT.2 101,25 201,75 11,5\r\n", text);
        }

        [Fact]
        public void UniquePathDoesNotOverwrite()
        {
            string root = TempRoot();
            string path = Path.Combine(root, "report.txt");
            File.WriteAllText(path, "original");

            string next = SafeFile.UniquePath(path);
            Assert.NotEqual(path, next);
            Assert.Equal("report_2.txt", Path.GetFileName(next));
        }

        private static string TempRoot()
        {
            string path = Path.Combine(
                Path.GetTempPath(), "cdq-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }
    }
}
