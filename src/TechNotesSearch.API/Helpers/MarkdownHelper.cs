using System.Text.RegularExpressions;

namespace TechNotesSearch.API.Helpers;

public static class MarkdownHelper
{
    private static readonly Regex HashTagRegex = new(
        @"#([\w\-]+)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    public static List<string> ExtractTags(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return [];
        }

        return HashTagRegex
            .Matches(markdown)
            .Select(m => m.Groups[1].Value.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();
    }

    public static List<string> MergeTags(IEnumerable<string> requestTags, string content)
    {
        var fromContent = ExtractTags(content);

        return requestTags
            .Concat(fromContent)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();
    }

    public static int CalculateReadTime(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return 0;
        }

        var wordCount = content
            .Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Length;

        double avgReadingSpeed = 200.0;
        return Math.Max(1, (int)Math.Ceiling(wordCount / avgReadingSpeed));
    }
}
