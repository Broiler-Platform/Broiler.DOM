namespace Broiler.Dom.Tests;

/// <summary>Names are lower-cased and compared by their ASCII letters alone (Infra §4.7).</summary>
public sealed class DomNameComparerTests
{
    private static readonly DomNameComparer Comparer = DomNameComparer.AsciiIgnoreCase;

    [Fact(Timeout = 600000)]
    public void Only_The_Ascii_Capitals_Of_All_Characters_Change()
    {
        const string capitals = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var changed = Enumerable.Range(0, char.MaxValue + 1).Select(c => (char)c)
            .Where(c => DomNameComparer.ToAsciiLower($"x{c}") != $"x{c}");

        Assert.Equal(capitals, string.Concat(changed));
        Assert.Equal("abcdefghijklmnopqrstuvwxyz", DomNameComparer.ToAsciiLower(capitals));
    }

    [Theory(Timeout = 600000)]
    [InlineData("")]
    [InlineData("onclick")]
    [InlineData("onclic\u212A")]
    [InlineData("\u00C9")]
    public void A_Name_Without_Ascii_Capitals_Is_Returned_Itself(string name) =>
        Assert.Same(name, DomNameComparer.ToAsciiLower(name));

    [Theory(Timeout = 600000)]
    [InlineData("onclick", "ONCLICK", true)]
    [InlineData("viewBox", "viewbox", true)]
    [InlineData("\u00C9A", "\u00C9a", true)]
    [InlineData(null, null, true)]
    [InlineData("onclick", "onclic\u212A", false)]
    [InlineData("\u00C9", "\u00E9", false)]
    [InlineData("a@[", "a`{", false)] // as far apart as a letter and its capital
    [InlineData("a", "ab", false)]
    [InlineData("a", null, false)]
    public void Two_Names_Are_Equal_In_Any_Ascii_Case_And_In_No_Other(string? name, string? other, bool equal)
    {
        Assert.Equal((equal, equal), (Comparer.Equals(name, other), Comparer.Equals(other, name)));
        if (equal && name is not null)
            Assert.Equal(Comparer.GetHashCode(name), Comparer.GetHashCode(other!));
    }

    /// <summary>
    /// With <see cref="StringComparer.OrdinalIgnoreCase"/> these 1024 names have one hash. They are all
    /// different, so a tag that has them as attributes would take time quadratic in its length.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void Names_That_Differ_Only_Outside_Ascii_Do_Not_Share_A_Hash()
    {
        var names = Enumerable.Range(0, 1024)
            .Select(n => string.Concat(Enumerable.Range(0, 10).Select(bit => (n >> bit & 1) == 0 ? '\u00C9' : '\u00E9')))
            .ToArray();

        Assert.Equal(1024, names.Distinct(Comparer).Count());
        Assert.InRange(names.Select(Comparer.GetHashCode).Distinct().Count(), 1000, 1024);
    }
}
