using System.Linq;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// Character references by name and by number (HTML §13.2.5.77 to §13.2.5.84), with and without a semicolon.
/// The ones in attribute values are in <see cref="HtmlTokenizerAttributeReferenceTests"/>.
/// </summary>
/// <remarks>
/// Only those with a semicolon used to be decoded, by the platform as a whole. Old pages leave it out, and
/// write the characters of Windows-1252 by their numbers there: <c>It&amp;#146;s</c> lost its apostrophe.
/// Each expected text is the one that browsers show, unless the test says otherwise.
/// </remarks>
public sealed class CharacterReferenceTests
{
    private static string Text(string html) =>
        string.Concat(new HtmlTokenizer().Tokenize(html).Where(token => token.Type == TokenType.Character).Select(token => token.Data));

    [Theory(Timeout = 600000)]
    [InlineData("&copy 2026 M&uumlller &amp S&oumlhne", "\u00A9 2026 M\u00FCller & S\u00F6hne")]
    [InlineData("a&nbsp&nbsp;b&nbsp", "a\u00A0\u00A0b\u00A0")]
    [InlineData("1&lt2 &gt &quot&frac12&sup2", "1<2 > \"\u00BD\u00B2")]
    [InlineData("&AMP&LT;&GT &QUOT;&COPY &REG;", "&<> \"\u00A9 \u00AE")]
    [InlineData("&lt<b>&eacute</b>", "<\u00E9")]
    [InlineData("?a=1&copy=2&copy2", "?a=1\u00A9=2\u00A92")]
    public void A_Name_Of_An_Old_Character_Needs_No_Semicolon(string html, string text) =>
        Assert.Equal(text, Text(html));

    /// <summary>The longest name that is there counts, which can be the beginning of a word.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("&notin; &notit; &noti", "\u2209 \u00ACit; \u00ACi")]
    [InlineData("&copyright; &sup11 &ampamp;", "\u00A9right; \u00B91 &amp;")]
    [InlineData("&times; &timesx &thetasym;", "\u00D7 \u00D7x \u03D1")]
    public void The_Longest_Name_Counts(string html, string text) =>
        Assert.Equal(text, Text(html));

    [Theory(Timeout = 600000)]
    // The names of all other characters need the semicolon, and so does &apos;, which is not of HTML 4.
    [InlineData("&euro 5 &hellip &rsquo &chi &apos")]
    [InlineData("fish & chips, R&D, AT&T &c. &; &")]
    [InlineData("&foo; &Copy &NBSP;")]
    // A browser knows these. The platform does not, and there is no table of them here (DOM-IP-003). If it
    // learns &half; one day, the decoder must not take it for a name that needs no semicolon.
    [InlineData("&check; &NewLine; &half;")]
    public void Anything_Else_Stays_As_It_Is(string text) =>
        Assert.Equal(text, Text(text));

    [Theory(Timeout = 600000)]
    [InlineData("&#169 &#169; &#xA9 &#XA9; &#x000a9x", "\u00A9 \u00A9 \u00A9 \u00A9 \u00A9x")]
    [InlineData("&#65a &#x41g &#x1F600;&#128512", "Aa Ag \U0001F600\U0001F600")]
    [InlineData("&#13;&#10&#1;", "\r\n\u0001")]
    public void A_Number_Needs_No_Semicolon_Either(string html, string text) =>
        Assert.Equal(text, Text(html));

    [Theory(Timeout = 600000)]
    [InlineData("It&#146;s an &#147;old&#148 page &#150; from 1999&#133;", "It\u2019s an \u201Cold\u201D page \u2013 from 1999\u2026")]
    [InlineData("&#128;&#x80 &#159;", "\u20AC\u20AC \u0178")]
    // Windows-1252 has no characters for these five.
    [InlineData("&#129;&#141;&#143;&#144;&#157;", "\u0081\u008D\u008F\u0090\u009D")]
    [InlineData("&#127;&#160;", "\u007F\u00A0")]
    public void The_Numbers_From_128_To_159_Are_Those_Of_Windows_1252(string html, string text) =>
        Assert.Equal(text, Text(html));

    [Fact(Timeout = 600000)]
    public void A_Number_That_Is_No_Character_Is_A_Replacement_Character()
    {
        Assert.Equal("\uFFFD\uFFFD\uFFFD\uFFFD", Text("&#0;&#xD800;&#xDFFF;&#x110000;"));
        Assert.Equal("\uFFFD.", Text("&#" + new string('9', 100_000) + "."));
        Assert.Equal("\uFFFD.", Text("&#x1" + new string('0', 100_000) + ";."));
    }

    [Theory(Timeout = 600000)]
    [InlineData("&#; &#x; &#xg &# &#")]
    [InlineData("&# 65; &#+65; &#-65; &#x 41;")]
    public void A_Number_Without_Digits_Stays_As_It_Is(string text) =>
        Assert.Equal(text, Text(text));

    /// <summary>The platform has the characters of HTML 4 for these two, U+2329 and U+232A.</summary>
    [Fact(Timeout = 600000)]
    public void The_Angle_Brackets_Are_The_Mathematical_Ones() =>
        Assert.Equal("\u27E8x\u27E9", Text("&lang;x&rang;"));

    [Fact(Timeout = 600000)]
    public void Only_Text_That_Has_References_Is_Decoded()
    {
        Assert.Equal("\u00A9 \u2019", Text("<title>&copy &#146</title>"));
        Assert.Equal("\u00A9 \u2019", Text("<textarea>&copy &#146</textarea>"));
        Assert.Equal("&copy &#146", Text("<style>&copy &#146</style>"));
        Assert.Equal("&copy &#146", Text("<script>&copy &#146</script>"));
        Assert.Equal("&lt;", Text("&amp;lt;"));
    }
}
