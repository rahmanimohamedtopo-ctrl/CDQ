using System;
using System.Collections.Generic;
using Cdq.Core.Configuration;
using Cdq.Core.Covadis;
using Xunit;

namespace Cdq.Core.Tests
{
    public class CovadisPlanTests
    {
        [Fact]
        public void ExcavationComparesUtFirstThenBt()
        {
            var options = new CdqOptions();
            CovadisOperationDefinition definition = CdqWorkflow.Excavation(options);

            Assert.Equal("UT", definition.FirstMnt.GroupName);
            Assert.Equal("BT", definition.SecondMnt.GroupName);
            Assert.Equal("UT.txt", definition.FirstPointsFileName);
            Assert.Equal("BT.txt", definition.SecondPointsFileName);
        }

        [Fact]
        public void SableComparesSaFirstThenBt()
        {
            var options = new CdqOptions();
            CovadisOperationDefinition definition = CdqWorkflow.Sable(options);

            Assert.Equal("SA", definition.FirstMnt.GroupName);
            Assert.Equal("BT", definition.SecondMnt.GroupName);
            Assert.Equal("SA.txt", definition.FirstPointsFileName);
            Assert.Equal("BT.txt", definition.SecondPointsFileName);
        }

        [Fact]
        public void ManualMntPlanVerifiesDedicatedLayer()
        {
            var options = new CdqOptions();
            CovadisPlan plan = CovadisPlanFactory.CreateMntPlan(
                CdqWorkflow.Ut(options), false, null);

            Assert.Contains(plan.Steps, s =>
                s.Kind == CovadisStepKind.WaitForUser);
            Assert.Contains(plan.Steps, s =>
                s.Kind == CovadisStepKind.VerifyLayerExists &&
                s.ExpectedLayer == options.UtMntLayer);
        }

        [Fact]
        public void ManualCubaturePlanVerifiesOriginalReport()
        {
            var options = new CdqOptions();
            CovadisPlan plan = CovadisPlanFactory.CreateCubaturePlan(
                CdqWorkflow.Excavation(options),
                @"D:\CUB\EXCAVATION\RAPPORT_COVADIS_EXCAVATION.txt",
                false,
                null);

            Assert.Contains(plan.Steps, s =>
                s.Kind == CovadisStepKind.VerifyFileExists &&
                s.ExpectedFile.EndsWith("RAPPORT_COVADIS_EXCAVATION.txt"));
            Assert.Contains(plan.Steps, s =>
                s.Instruction != null &&
                s.Instruction.Contains("d'abord"));
        }

        [Fact]
        public void ScriptedModeRefusesToInventCommands()
        {
            var options = new CdqOptions();
            Assert.Throws<InvalidOperationException>(() =>
                CovadisPlanFactory.CreateMntPlan(
                    CdqWorkflow.Ut(options),
                    true,
                    new Dictionary<string, string>()));
        }

        [Fact]
        public void ScriptedModeUsesConfiguredCommand()
        {
            var options = new CdqOptions();
            var commands = new Dictionary<string, string>
            {
                { "CreateMnt:UT", "_CovaMNT" }
            };

            CovadisPlan plan = CovadisPlanFactory.CreateMntPlan(
                CdqWorkflow.Ut(options), true, commands);

            Assert.Contains(plan.Steps, s =>
                s.Kind == CovadisStepKind.SendCommand &&
                s.Command == "_CovaMNT");
        }
    }
}
