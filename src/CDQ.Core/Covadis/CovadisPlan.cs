using System.Collections.Generic;

namespace Cdq.Core.Covadis
{
    public enum CovadisStepKind
    {
        /// <summary>Run an AutoCAD/COVADIS command line string.</summary>
        SendCommand,
        /// <summary>Ask the operator to perform a COVADIS dialog, then verify.</summary>
        WaitForUser,
        /// <summary>Verify that a layer exists in the current drawing.</summary>
        VerifyLayerExists,
        /// <summary>Verify that the COVADIS report file exists.</summary>
        VerifyFileExists
    }

    public sealed class CovadisStep
    {
        public CovadisStepKind Kind { get; set; }
        public string Title { get; set; }
        public string Command { get; set; }
        public string Instruction { get; set; }
        public string ExpectedLayer { get; set; }
        public string ExpectedFile { get; set; }
        public bool Required { get; set; }

        public CovadisStep()
        {
            Required = true;
        }
    }

    public sealed class CovadisPlan
    {
        public CovadisPlan()
        {
            Steps = new List<CovadisStep>();
        }

        public string Title { get; set; }
        public List<CovadisStep> Steps { get; private set; }
    }
}
