namespace Cdq.Core.Parsing
{
    public enum ParseSeverity
    {
        Warning,
        Error
    }

    public sealed class ParseMessage
    {
        public ParseMessage(ParseSeverity severity, int line, string text)
        {
            Severity = severity;
            Line = line;
            Text = text;
        }

        public ParseSeverity Severity { get; private set; }
        public int Line { get; private set; }
        public string Text { get; private set; }

        public override string ToString()
        {
            string prefix = Severity == ParseSeverity.Error ? "ERREUR" : "AVERTISSEMENT";
            return prefix + " ligne " + Line + " : " + Text;
        }
    }
}
