using System;
using System.Collections.Generic;
using System.Text;

namespace Cdq.Core.Export
{
    /// <summary>
    /// Remembers exactly what the current CDQ operation created so that the
    /// cleanup can erase those elements only. Original drawing entities are
    /// never added to this registry and are therefore never touched.
    /// </summary>
    public sealed class CreatedEntityRegistry
    {
        public CreatedEntityRegistry()
        {
            EntityHandles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Layers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            BlockNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        public HashSet<string> EntityHandles { get; private set; }
        public HashSet<string> Layers { get; private set; }
        public HashSet<string> BlockNames { get; private set; }

        public void AddEntity(string handle)
        {
            if (!string.IsNullOrWhiteSpace(handle))
                EntityHandles.Add(handle.Trim());
        }

        public void AddLayer(string layerName)
        {
            if (!string.IsNullOrWhiteSpace(layerName))
                Layers.Add(layerName.Trim());
        }

        public void AddBlock(string blockName)
        {
            if (!string.IsNullOrWhiteSpace(blockName))
                BlockNames.Add(blockName.Trim());
        }

        public bool ContainsEntity(string handle)
        {
            return !string.IsNullOrWhiteSpace(handle) &&
                   EntityHandles.Contains(handle.Trim());
        }

        public bool ContainsLayer(string layerName)
        {
            return !string.IsNullOrWhiteSpace(layerName) &&
                   Layers.Contains(layerName.Trim());
        }

        public string ToLogString()
        {
            var builder = new StringBuilder();
            builder.AppendLine("Entités créées : " + EntityHandles.Count);
            builder.AppendLine("Calques créés   : " + Layers.Count);
            foreach (string layer in Layers)
                builder.AppendLine("  - " + layer);
            return builder.ToString();
        }
    }
}
