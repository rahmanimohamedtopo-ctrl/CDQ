using System;
using System.Collections.Generic;

namespace Cdq.Core.Covadis
{
    /// <summary>
    /// Builds the COVADIS operation plans.
    ///
    /// IMPORTANT: COVADIS has no public automation API. The menu paths below
    /// come from the COVADIS documentation. Dialog-driven operations are
    /// therefore executed by the operator in COVADIS (WaitForUser) and CDQ
    /// verifies the result (MNT layer, original report file). CDQ never
    /// re-implements the cubature and never fabricates a report.
    ///
    /// A "Scripted" mode exists for sites that have validated their own
    /// COVADIS command-line sequence; commands are then supplied by
    /// configuration and are never invented by CDQ.
    /// </summary>
    public static class CovadisPlanFactory
    {
        public const string MntMenuPath =
            "COVADIS 3D > ANCIENS MODULES > CALCUL DE M.N.T. > CALCUL ET DESSIN DE M.N.T.";

        public const string ClipMenuPath =
            "COVADIS 3D > ANALYSE DU RELIEF > DÉCOUPAGE DE MNT (CLIPPING)";

        public const string CubatureMenuPath =
            "COVADIS 3D > CUBATURES PAR PRISMES > 2 MNT";

        public static CovadisPlan CreateMntPlan(
            MntDefinition mnt,
            bool scripted,
            IDictionary<string, string> commands)
        {
            if (mnt == null)
                throw new ArgumentNullException("mnt");

            var plan = new CovadisPlan
            {
                Title = "Création du " + mnt.DisplayName
            };

            if (scripted)
            {
                string command = GetCommand(commands, "CreateMnt:" + mnt.GroupName);
                plan.Steps.Add(new CovadisStep
                {
                    Kind = CovadisStepKind.SendCommand,
                    Title = "Calcul du MNT " + mnt.GroupName,
                    Command = command,
                    Instruction =
                        "Commande COVADIS validée sur ce poste pour le calque " +
                        mnt.PointsLayer + " -> " + mnt.MntLayer + "."
                });
            }
            else
            {
                plan.Steps.Add(new CovadisStep
                {
                    Kind = CovadisStepKind.WaitForUser,
                    Title = "Calcul du MNT " + mnt.GroupName,
                    Instruction =
                        "Dans AutoCAD, lancez : " + MntMenuPath + ".\r\n" +
                        "• Points à prendre en compte : uniquement le calque « " +
                        mnt.PointsLayer + " ».\r\n" +
                        "• Décochez tous les autres calques et blocs points.\r\n" +
                        "• Cliquez sur OK, puis sur CALCULER.\r\n" +
                        "• Le MNT doit être créé sur le calque « " + mnt.MntLayer +
                        " » (renommez-le si COVADIS propose un autre nom).\r\n" +
                        "Cliquez ensuite sur « Étape terminée »."
                });
            }

            plan.Steps.Add(new CovadisStep
            {
                Kind = CovadisStepKind.VerifyLayerExists,
                Title = "Vérification du calque MNT",
                ExpectedLayer = mnt.MntLayer,
                Instruction =
                    "Le calque « " + mnt.MntLayer + " » doit exister dans le dessin."
            });

            return plan;
        }

        public static CovadisPlan CreateClipPlan(MntDefinition mnt)
        {
            if (mnt == null)
                throw new ArgumentNullException("mnt");

            var plan = new CovadisPlan
            {
                Title = "Découpage du " + mnt.DisplayName
            };

            plan.Steps.Add(new CovadisStep
            {
                Kind = CovadisStepKind.WaitForUser,
                Title = "Découpage du MNT " + mnt.GroupName,
                Instruction =
                    "Dans AutoCAD, lancez : " + ClipMenuPath + ".\r\n" +
                    "• Sélectionnez le MNT du calque « " + mnt.MntLayer + " ».\r\n" +
                    "• Sélectionnez le contour d'emprise fourni par CDQ.\r\n" +
                    "• Conservez le résultat sur le même calque « " + mnt.MntLayer +
                    " » afin que la cubature porte uniquement sur la zone demandée.\r\n" +
                    "Cliquez ensuite sur « Étape terminée »."
            });

            plan.Steps.Add(new CovadisStep
            {
                Kind = CovadisStepKind.VerifyLayerExists,
                Title = "Vérification du MNT découpé",
                ExpectedLayer = mnt.MntLayer,
                Instruction =
                    "Le calque « " + mnt.MntLayer + " » doit toujours exister après le découpage."
            });

            return plan;
        }

        public static CovadisPlan CreateCubaturePlan(
            CovadisOperationDefinition operation,
            string reportPath,
            bool scripted,
            IDictionary<string, string> commands)
        {
            if (operation == null)
                throw new ArgumentNullException("operation");
            if (string.IsNullOrWhiteSpace(reportPath))
                throw new ArgumentException("Le chemin du rapport est obligatoire.", "reportPath");

            var plan = new CovadisPlan
            {
                Title = "Cubature " + operation.Name + " (COVADIS)"
            };

            if (scripted)
            {
                string command = GetCommand(commands, "Cubature:" + operation.Name);
                plan.Steps.Add(new CovadisStep
                {
                    Kind = CovadisStepKind.SendCommand,
                    Title = "Cubature " + operation.Name,
                    Command = command,
                    Instruction =
                        "Commande COVADIS validée : " + operation.FirstMnt.MntLayer +
                        " puis " + operation.SecondMnt.MntLayer + "."
                });
            }
            else
            {
                plan.Steps.Add(new CovadisStep
                {
                    Kind = CovadisStepKind.WaitForUser,
                    Title = "Cubature " + operation.Name,
                    Instruction =
                        "Dans AutoCAD, lancez : " + CubatureMenuPath + ".\r\n" +
                        "• Ordre obligatoire : d'abord « " + operation.FirstMnt.MntLayer +
                        " » (" + operation.FirstMnt.GroupName + "), puis « " +
                        operation.SecondMnt.MntLayer + " » (" +
                        operation.SecondMnt.GroupName + ").\r\n" +
                        "• Cochez « ÉCRIRE UN FICHIER RÉCAPITULATIF ».\r\n" +
                        "• Choisissez exactement ce fichier :\r\n   " + reportPath + "\r\n" +
                        "• Validez le calcul et laissez COVADIS produire son rapport.\r\n" +
                        "Cliquez ensuite sur « Étape terminée »."
                });
            }

            plan.Steps.Add(new CovadisStep
            {
                Kind = CovadisStepKind.VerifyFileExists,
                Title = "Vérification du rapport COVADIS",
                ExpectedFile = reportPath,
                Instruction =
                    "Le rapport original COVADIS doit exister à l'emplacement indiqué."
            });

            return plan;
        }

        private static string GetCommand(
            IDictionary<string, string> commands,
            string key)
        {
            string command;
            if (commands == null ||
                !commands.TryGetValue(key, out command) ||
                string.IsNullOrWhiteSpace(command))
            {
                throw new InvalidOperationException(
                    "Mode Scripted : aucune commande COVADIS validée n'est " +
                    "configurée pour « " + key + " ». CDQ n'invente aucune " +
                    "commande. Utilisez le mode Manual ou ajoutez la commande " +
                    "dans la configuration après l'avoir vérifiée sur votre poste.");
            }

            return command;
        }
    }
}
