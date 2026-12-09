using LogHound.Core;

namespace LogHound.Tests;

public class LogParserTests
{
    [Fact]
    public void TryParse_ValidLine_ReturnsEntry()
    {
        const string line = "192.168.1.5 - - [01/Dec/2026:10:15:32 +0300] \"GET /index.html HTTP/1.1\" 200 1024";

        bool result = LogParser.TryParse(line, out LogEntry entry);

        Assert.True(result);
        Assert.Equal("192.168.1.5", entry.Ip);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 10, 15, 32, TimeSpan.FromHours(3)), entry.Time);
        Assert.Equal("GET", entry.Method);
        Assert.Equal("/index.html", entry.Path);
        Assert.Equal(200, entry.Status);
    }

    [Fact]
    public void TryParse_ValidLineWithNonNumericSize_ReturnsEntry()
    {
        const string line = "192.168.1.5 - - [01/Dec/2026:10:15:32 +0300] \"GET /index.html HTTP/1.1\" 200 -";

        bool result = LogParser.TryParse(line, out LogEntry entry);

        Assert.True(result);
        Assert.Equal(200, entry.Status);
        Assert.Equal("/index.html", entry.Path);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not a log line")]
    [InlineData("192.168.1.5 - - [01/Dec/2026:10:15:32 +0300] \"GET /index.html HTTP/1.1\" 200")]
    [InlineData("192.168.1.5 - - [invalid] \"GET /index.html HTTP/1.1\" 200 1024")]
    public void TryParse_InvalidLine_ReturnsFalse(string? line)
    {
        bool result = LogParser.TryParse(line!, out LogEntry entry);

        Assert.False(result);
        Assert.Null(entry);
    }
}
