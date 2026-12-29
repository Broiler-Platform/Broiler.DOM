using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// Only tab, line feed, form feed and space are white space in a tag and in a DOCTYPE, and only the letters A to
/// Z begin a tag (HTML §13.2.5). Any other character belongs to the name, the value or the text that it is in.
/// </summary>
/// <remarks>
/// The tokenizer went by <see cref="char.IsWhiteSpace(char)"/> and <see cref="char.IsLetter(char)"/>, which take
/// many more. A title that had a no-break space and <c>onclick=f()</c> in it became a title and a handler, and the
/// text <c>&lt;é onclick=f()&gt;</c> an element with a handler. A filter that reads markup as a browser does
/// had found nothing to remove in either.
/// </remarks>
public sealed class TagCharacterTests
{
    private static string Parse(string html) => HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument(html).Document.DocumentElement!);

    private static HtmlToken First(string html) => HtmlTokenizer.Tokenize(html).First();

    private static string[] Attributes(string tag) => [.. First(tag).Attributes.Select(static attribute => $"{attribute.Key}={attribute.Value}")];

    [Theory(Timeout = 600000)]
    [InlineData("<p title=x\u00A0onclick=f()>t</p>", "<p title=\"x&#160;onclick=f()\">t</p>")]
    [InlineData("<p title=\"x\"\u00A0onclick=f()>t</p>", "<p title=\"x\" \u00A0onclick=\"f()\">t</p>")]
    [InlineData("<p title=\u00A0\"x\"onclick=f()>t</p>", "<p title=\"&#160;&quot;x&quot;onclick=f()\">t</p>")]
    [InlineData("<p x\u00A0onclick=f()>t</p>", "<p x\u00A0onclick=\"f()\">t</p>")]
    [InlineData("<p x\u2028onclick=f()>t</p>", "<p x\u2028onclick=\"f()\">t</p>")]
    [InlineData("<b\u00A0onclick=f()>t</b\u00A0onclick=f()>", "<b\u00A0onclick=f()>t</b\u00A0onclick=f()>")]
    [InlineData("<\u00E9 onclick=f()>t", "&lt;&#233; onclick=f()&gt;t")]
    [InlineData("s</\u00E9 x>t", "s<!--\u00E9 x-->t")]
    [InlineData("<p>s</p\u00A0>t", "<p>st</p>")]
    public void Another_Space_Separates_Nothing_And_Another_Letter_Begins_Nothing(string html, string body) =>
        Assert.Equal($"<html><head></head><body>{body}</body></html>", Parse(html));

    [Fact(Timeout = 600000)]
    public void Every_Character_Is_Read_By_Its_Ascii_Class()
    {
        // The null character has a rule of its own.
        for (var c = '\u0001'; c < char.MaxValue; c++)
        {
            var isSpace = c is '\t' or '\n' or '\f' or '\r' or ' ';
            var isLetter = char.IsAsciiLetter(c);
            var lowered = isLetter ? char.ToLowerInvariant(c) : c;

            Assert.Equal((c, isLetter), (c, First($"<{c}x>").Type == TokenType.StartTag));
            Assert.Equal((c, isLetter), (c, First($"</{c}x>").Type == TokenType.EndTag));
            Assert.Equal((c, isSpace || c is '/' or '>' ? "p" : $"p{lowered}x"), (c, First($"<p{c}x>").Name));
            Assert.Equal((c, isSpace), (c, First($"<!DOCTYPE{c}html{c}>").Name == "html"));

            Assert.Equal(isSpace || c == '/' ? ["x=", "y="] : c == '=' ? ["x=y"] : c == '>' ? ["x="] : [$"x{lowered}y="], Attributes($"<p x{c}y>"));
            Assert.Equal(isSpace ? ["x=a", "y="] : c == '>' ? ["x=a"] : [$"x=a{c}y"], Attributes($"<p x=a{c}y>"));
            Assert.Equal(isSpace || c == '/' ? ["x=a", "y="] : c == '>' ? ["x=a"] : ["x=a", $"{lowered}y="], Attributes($"<p x='a'{c}y>"));
        }
    }

    /// <summary>
    /// An equals sign where the name of an attribute begins is its first character (HTML §13.2.5.32). It was dropped,
    /// and what follows it was taken for a value. So <c>="a"onclick=f()</c> was a value in quotes and then a handler,
    /// where a browser reads <c>="a"onclick</c> as one name.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<p =\"a\"onclick=f()>", "=\"a\"onclick", "f()")]
    [InlineData("<p ='a'onclick=f()>", "='a'onclick", "f()")]
    [InlineData("<p a=\"b\"=\"c\"onclick=f()>", "a", "b", "=\"c\"onclick", "f()")]
    [InlineData("<p a/=\"b\"onclick=f()>", "a", "", "=\"b\"onclick", "f()")]
    [InlineData("<p =A onclick=f()>", "=a", "", "onclick", "f()")]
    [InlineData("<p =>", "=", "")]
    [InlineData("<p ==x>", "=", "x")]
    [InlineData("<p = x>", "=", "", "x", "")]
    [InlineData("<p = =x>", "=", "x")]
    [InlineData("<p =a=b>", "=a", "b")]
    [InlineData("<p a = b>", "a", "b")]
    public void An_Equals_Sign_Without_A_Name_Begins_One(string tag, params string[] namesAndValues)
    {
        Assert.Equal(namesAndValues, First(tag).Attributes.SelectMany(static attribute => new[] { attribute.Key, attribute.Value }));

        // What is written is read the same again.
        var page = Parse(tag + "t");
        Assert.Equal(page, Parse(page));
    }

    /// <summary>
    /// So a quote after such an equals sign quotes nothing, and the tag ends at the next greater-than sign. What follows
    /// is text after a start tag, and markup that was hidden in a value after an end tag.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Quote_After_Such_An_Equals_Sign_Hides_No_Greater_Than_Sign()
    {
        var start = HtmlTokenizer.Tokenize("<p =\">\" onclick=f()>x").ToArray();
        Assert.Equal([TokenType.StartTag, TokenType.Character, TokenType.EndOfFile], start.Select(static token => token.Type));
        Assert.Equal(["=\"="], Attributes("<p =\">\" onclick=f()>x"));
        Assert.Equal("\" onclick=f()>x", start[1].Data);
        Assert.Equal("<html><head></head><body><p =\"=\"\">&quot; onclick=f()&gt;x</p></body></html>", Parse("<p =\">\" onclick=f()>x"));

        var end = HtmlTokenizer.Tokenize("</p =\"><img src=x onerror=f()>\">").ToArray();
        Assert.Equal([TokenType.EndTag, TokenType.StartTag, TokenType.Character, TokenType.EndOfFile], end.Select(static token => token.Type));
        Assert.Equal(("img", "f()"), (end[1].Name, end[1].Attributes["onerror"]));
        Assert.Equal("<html><head></head><body><p>x</p><img src=\"x\" onerror=\"f()\">&quot;&gt;</body></html>", Parse("<p>x</p =\"><img src=x onerror=f()>\">"));
    }

    /// <summary>Text that is copied into a tag brings such spaces along, and one can stand on its own there.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("\u00A0")]
    [InlineData("\u000B")]
    [InlineData("\u0085")]
    [InlineData("\u2003\u3000")]
    public void A_Name_Can_Consist_Of_Other_Spaces(string name)
    {
        var page = $"<html {name}=\"1\"><head></head><body {name}=\"\"><p a=\"\" {name}=\"2\" b=\"\">t</p></body></html>";

        Assert.Equal(page, Parse($"<html {name}=1><body {name}><p a {name}=2 b>t"));
        Assert.Equal(page, Parse(page));
    }

    /// <summary>
    /// A tag can make an element that is called svg and a no-break space. That is an unknown one, also as the context
    /// that markup is parsed for.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("svg")]
    [InlineData("br")]
    [InlineData("textarea")]
    public void A_Context_With_Another_Space_In_Its_Name_Is_An_Unknown_Element(string name)
    {
        var context = HtmlDocumentParser.ParseDocument($"<{name}\u00A0>").Document.Body!.FirstElementChild!;

        Assert.True(HtmlFragmentParsing.TryBuildFragment(context, "<style><b></style><i>x</i>", out var fragment));
        Assert.Equal("<style><b></style><i>x</i>", HtmlSerializer.Serialize(fragment));
        Assert.Equal($"{name}\u00A0", HtmlFragmentParsing.NormalizeContextTag($" {name}\u00A0\n"));
    }

    /// <summary>The scans of the source that a host makes, which build no tree, read the same tags.</summary>
    [Fact(Timeout = 600000)]
    public void A_Scan_Of_The_Source_Reads_Tags_The_Same_Way()
    {
        static string? Src(string html) => Assert.Single(HtmlScriptScanner.EnumerateScripts(html)).Attributes.GetValueOrDefault("src");

        Assert.Equal("a.js", Src("<script a\tsrc=a.js></script>"));
        Assert.Null(Src("<script a\u00A0src=a.js></script>"));
        Assert.Empty(HtmlScriptScanner.EnumerateScripts("<script\u00A0src=a.js></script>"));

        Assert.Equal("0", HtmlMetaScanner.FindMetaRefreshContent("<meta http-equiv=refresh\tcontent=0>"));
        Assert.Null(HtmlMetaScanner.FindMetaRefreshContent("<meta http-equiv=refresh\u00A0content=0>"));

        Assert.Equal("x", HtmlDocumentQueries.GetEffectiveBaseHref("<base a\thref=x>"));
        Assert.Null(HtmlDocumentQueries.GetEffectiveBaseHref("<base a\u00A0href=x>"));
    }

    /// <summary>A document that is not in quirks mode after it was written and read again would be another one.</summary>
    [Fact(Timeout = 600000)]
    public void A_Doctype_Called_By_Another_Space_Stays_What_It_Is()
    {
        var result = HtmlDocumentParser.ParseDocument("<!DOCTYPE \u00A0><p>t");

        Assert.Equal((true, "\u00A0"), (result.IsQuirksMode, result.Document.DocumentType?.Name));
        Assert.StartsWith("<!DOCTYPE \u00A0><html>", HtmlSerializer.Serialize(result.Document));
    }
}
