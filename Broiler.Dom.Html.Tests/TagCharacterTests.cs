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
            if (c is not '=')
                Assert.Equal(isSpace || c == '/' ? ["x=a", "y="] : c == '>' ? ["x=a"] : ["x=a", $"{lowered}y="], Attributes($"<p x='a'{c}y>"));
        }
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

    /// <summary>A document that is not in quirks mode after it was written and read again would be another one.</summary>
    [Fact(Timeout = 600000)]
    public void A_Doctype_Called_By_Another_Space_Stays_What_It_Is()
    {
        var result = HtmlDocumentParser.ParseDocument("<!DOCTYPE \u00A0><p>t");

        Assert.Equal((true, "\u00A0"), (result.IsQuirksMode, result.Document.DocumentType?.Name));
        Assert.StartsWith("<!DOCTYPE \u00A0><html>", HtmlSerializer.Serialize(result.Document));
    }
}
