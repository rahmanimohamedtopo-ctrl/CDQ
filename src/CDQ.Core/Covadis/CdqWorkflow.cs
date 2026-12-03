using Cdq.Core.Classification;
using Cdq.Core.Configuration;

namespace Cdq.Core.Covadis
{
    public enum CovadisOperationKind
    {
        Excavation = 1,
        Sable = 2
    }

    public sealed class CovadisOperationDefinition
    {
        public CovadisOperationKind Kind { get; set; }
        public string Name { get; set; }
        public MntDefinition FirstMnt { get; set; }
        public MntDefinition SecondMnt { get; set; }
        public string FirstPointsFileName { get; set; }
        public string SecondPointsFileName { get; set; }
        public string DrawingFileName { get; set; }
        public string ReportFileName { get; set; }
    }

    /// <summary>
    /// EXCAVATION compares UT (first) with BT (second).
    /// SABLE compares SA (first) with BT (second).
    /// The order is part of the specification and must not be inverted.
    /// </summary>
    public static class CdqWorkflow
    {
        public static MntDefinition Ut(CdqOptions options)
        {
            return new MntDefinition(
                options.UtGroupName, options.UtPointsLayer,
                options.UtMntLayer, PointFamily.Ut);
        }

        public static MntDefinition Bt(CdqOptions options)
        {
            return new MntDefinition(
                options.BtGroupName, options.BtPointsLayer,
                options.BtMntLayer, PointFamily.Bt);
        }

        public static MntDefinition Sa(CdqOptions options)
        {
            return new MntDefinition(
                options.SaGroupName, options.SaPointsLayer,
                options.SaMntLayer, PointFamily.Sa);
        }

        public static CovadisOperationDefinition Excavation(CdqOptions options)
        {
            return new CovadisOperationDefinition
            {
                Kind = CovadisOperationKind.Excavation,
                Name = "EXCAVATION",
                FirstMnt = Ut(options),
                SecondMnt = Bt(options),
                FirstPointsFileName = "UT.txt",
                SecondPointsFileName = "BT.txt",
                DrawingFileName = "Dessin_EXCAVATION.dwg",
                ReportFileName = "RAPPORT_COVADIS_EXCAVATION"
            };
        }

        public static CovadisOperationDefinition Sable(CdqOptions options)
        {
            return new CovadisOperationDefinition
            {
                Kind = CovadisOperationKind.Sable,
                Name = "SABLE",
                FirstMnt = Sa(options),
                SecondMnt = Bt(options),
                FirstPointsFileName = "SA.txt",
                SecondPointsFileName = "BT.txt",
                DrawingFileName = "Dessin_SABLE.dwg",
                ReportFileName = "RAPPORT_COVADIS_SABLE"
            };
        }
    }
}
