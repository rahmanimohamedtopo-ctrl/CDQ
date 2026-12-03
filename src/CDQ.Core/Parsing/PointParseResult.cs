using System.Collections.Generic;

namespace Cdq.Core.Parsing
{
    public sealed class PointParseResult
    {
        public PointParseResult()
        {
            Points = new List<PointRecord>();
            Messages = new List<ParseMessage>();
            LineCount = 0;
        }

        public List<PointRecord> Points { get; private set; }
        public List<ParseMessage> Messages { get; private set; }
        public int LineCount { get; set; }

        public int ErrorCount
        {
            get
            {
                int count = 0;
                foreach (ParseMessage message in Messages)
                {
                    if (message.Severity == ParseSeverity.Error)
                        count++;
                }
                return count;
            }
        }

        public int WarningCount
        {
            get
            {
                int count = 0;
                foreach (ParseMessage message in Messages)
                {
                    if (message.Severity == ParseSeverity.Warning)
                        count++;
                }
                return count;
            }
        }

        public bool HasErrors
        {
            get { return ErrorCount > 0; }
        }
    }
}
