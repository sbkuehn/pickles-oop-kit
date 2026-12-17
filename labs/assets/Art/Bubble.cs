using System.Text;

// Drop-in helper for the labs: draws a speech bubble around text.
// You don't need to understand this file yet. Lab 14 suggests you come back and read it.
public static class Bubble
{
    public static string Wrap(string message, int maxWidth = 38)
    {
        var lines = WrapText(message, maxWidth);
        var width = lines.Max(l => l.Length);
        var sb = new StringBuilder();

        sb.AppendLine("  " + new string('_', width + 2));
        if (lines.Count == 1)
        {
            sb.AppendLine($" < {lines[0].PadRight(width)} >");
        }
        else
        {
            for (var i = 0; i < lines.Count; i++)
            {
                var (left, right) = i == 0 ? ('/', '\\')
                    : i == lines.Count - 1 ? ('\\', '/')
                    : ('|', '|');
                sb.AppendLine($" {left} {lines[i].PadRight(width)} {right}");
            }
        }
        sb.Append("  " + new string('-', width + 2));
        return sb.ToString();
    }

    private static List<string> WrapText(string message, int maxWidth)
    {
        var lines = new List<string>();
        var current = new StringBuilder();
        foreach (var word in message.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.Length > 0 && current.Length + 1 + word.Length > maxWidth)
            {
                lines.Add(current.ToString());
                current.Clear();
            }
            if (current.Length > 0)
            {
                current.Append(' ');
            }
            current.Append(word);
        }
        if (current.Length > 0 || lines.Count == 0)
        {
            lines.Add(current.ToString());
        }
        return lines;
    }
}
