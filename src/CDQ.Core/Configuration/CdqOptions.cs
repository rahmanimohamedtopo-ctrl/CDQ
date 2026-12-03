namespace Cdq.Core.Configuration
{
    /// <summary>
    /// Default CDQ settings. Values can be overridden by the user in
    /// %APPDATA%\CDQ\cdq.config.json (see the AutoCAD project).
    /// </summary>
    public sealed class CdqOptions
    {
        public string OutputRoot { get; set; }
        public double StartStation { get; set; }

        public string UtPointsLayer { get; set; }
        public string BtPointsLayer { get; set; }
        public string SaPointsLayer { get; set; }

        public string UtMntLayer { get; set; }
        public string BtMntLayer { get; set; }
        public string SaMntLayer { get; set; }

        public short UtColorIndex { get; set; }
        public short BtColorIndex { get; set; }
        public short SaColorIndex { get; set; }

        public string UtGroupName { get; set; }
        public string BtGroupName { get; set; }
        public string SaGroupName { get; set; }

        public string PointBlockName { get; set; }
        public string CovadisMode { get; set; }
        public bool CreatePointLabels { get; set; }
        public string PointLabelLayer { get; set; }

        public CdqOptions()
        {
            OutputRoot = @"D:\";
            StartStation = 0.0;

            UtPointsLayer = "CDQ_UT";
            BtPointsLayer = "CDQ_BT";
            SaPointsLayer = "CDQ_SA";

            UtMntLayer = "CDQ_MNT_UT";
            BtMntLayer = "CDQ_MNT_BT";
            SaMntLayer = "CDQ_MNT_SA";

            UtColorIndex = 3;   // green
            BtColorIndex = 1;   // red
            SaColorIndex = 2;   // yellow

            UtGroupName = "UT";
            BtGroupName = "BT";
            SaGroupName = "SA";

            PointBlockName = "CDQ_POINT";
            PointLabelLayer = "CDQ_ETIQUETTES";
            CreatePointLabels = false;
            CovadisMode = "Manual";
        }

        public bool IsScriptedCovadis
        {
            get
            {
                return string.Equals(
                    CovadisMode, "Scripted", System.StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
