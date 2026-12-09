using System.Globalization;
using System.Text.RegularExpressions;

namespace LogHound.Core;

public static class LogParser
{
    private const string DateFormat = "dd/MMM/yyyy:HH:mm:ss zzz";

    private static readonly Regex LogLinePattern = new(
        """^(?<ip>\S+)\s+-\s+-\s+\[(?<time>[^\]]+)\]\s+"(?<method>\S+)\s+(?<path>\S+)\s+(?<protocol>\S+)"\s+(?<status>\d+)\s+(?<size>\S+)$""",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool TryParse(string line, out LogEntry entry)
    {
        entry = null!;

        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        try
        {
            Match match = LogLinePattern.Match(line);
            if (!match.Success)
            {
                return false;
            }

            string timeText = match.Groups["time"].Value;
            if (timeText.Length < 5 || timeText[^5] is not ('+' or '-'))
            {
                return false;
            }

            timeText = timeText.Insert(timeText.Length - 2, ":");
            if (!DateTimeOffset.TryParseExact(
                    timeText,
                    DateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTimeOffset time))
            {
                return false;
            }

            if (!int.TryParse(match.Groups["status"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int status))
            {
                return false;
            }

            entry = new LogEntry
            {
                Ip = match.Groups["ip"].Value,
                Time = time,
                Method = match.Groups["method"].Value,
                Path = match.Groups["path"].Value,
                Status = status
            };

            return true;
        }
        catch (Exception)
        {
            entry = null!;
            return false;
        }
    }
}
