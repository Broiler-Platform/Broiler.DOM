using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// The names of tags, attributes and DOCTYPEs keep every letter that is not an ASCII one: the tokenizer
/// lower-cases an "ASCII upper alpha" and nothing else (HTML §13.2.5).
/// </summary>
/// <remarks>
/// <para>
/// All letters used to be lower-cased, and U+212A KELVIN SIGN became an ASCII <c>k</c>. A filter that looked at
/// the markup first saw an unknown attribute and an unknown element, as a browser does. What the parser made
/// of them was an <c>onclick</c> and a <c>link</c>.
/// </para>
/// <para>
/// <c>É</c> stands for the letters whose lower case is not in ASCII either. <c>É</c> and <c>é</c> are two names.
/// </para>
/// </remarks>
public sealed class NonAsciiNameTests
{
    private static readonly HtmlParseOptions Reporting = new() { ReportParseErrors = true };

    private static string Parse(string html) => HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument(html).Document.DocumentElement!);

    private static string InBody(string content) => $"<html><head></head><body>{content}</body></html>";

    [Theory(Timeout = 600000)]
    [InlineData("<p onclic\u212A=f()>x</p>", "<p onclic\u212A=\"f()\">x</p>")]
    [InlineData("<lin\u212A rel=stylesheet href=x>y", "<lin\u212A rel=\"stylesheet\" href=\"x\">y</lin\u212A>")]
    [InlineData("<LIN\u212A REL=x>y", "<lin\u212A rel=\"x\">y</lin\u212A>")]
    [InlineData("<p \u00C9=1>", "<p \u00C9=\"1\"></p>")]
    [InlineData("<p \u00C9=1 \u00E9=2>", "<p \u00C9=\"1\" \u00E9=\"2\"></p>")]
    [InlineData("<p A=1 a=2>", "<p a=\"1\"></p>")]
    public void A_Parsed_Name_Has_Only_Its_Ascii_Letters_In_Lower_Case(string html, string body) =>
        Assert.Equal(InBody(body), Parse(html));

    [Theory(Timeout = 600000)]
    [InlineData("<X-\u00C9>a</x-\u00C9>b", "<x-\u00C9>a</x-\u00C9>b")]
    [InlineData("<x-\u00C9>a</x-\u00E9>b</x-\u00C9>c", "<x-\u00C9>ab</x-\u00C9>c")]
    [InlineData("<svg><a\u00C9>x</a\u00E9>y</A\u00C9>z</svg>", "<svg><a\u00C9>xy</a\u00C9>z</svg>")]
    [InlineData("<svg><foreignObject></FOREIGNOBJECT><g></g></svg>", "<svg><foreignObject></foreignObject><g></g></svg>")]
    public void An_End_Tag_Closes_An_Element_Of_Its_Name_In_Any_Ascii_Case(string html, string body) =>
        Assert.Equal(InBody(body), Parse(html));

    [Theory(Timeout = 600000)]
    [InlineData("<p \u00C9=1 \u00E9=2></p>")]
    [InlineData("<p onclick=1 onclic\u212A=2></p>")]
    [InlineData("<p A=1 a=2></p>", "duplicate-attribute")]
    [InlineData("<x-\u00C9></X-\u00C9>")]
    [InlineData("<x-\u00C9></x-\u00E9></x-\u00C9>", "unexpected-end-tag")]
    public void Two_Names_Are_Not_Reported_As_One(string html, params string[] codes) =>
        Assert.Equal(codes, HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html, null, Reporting).Diagnostics.Select(error => error.Code));

    [Fact(Timeout = 600000)]
    public void A_Token_Finds_An_Attribute_In_Any_Ascii_Case_And_In_No_Other()
    {
        var token = HtmlTokenizer.Tokenize("<LIN\u212A HREF=a ONCLIC\u212A=b \u00C9=c>").First();

        Assert.Equal("lin\u212A", token.Name);
        Assert.Equal(["href", "onclic\u212A", "\u00C9"], token.Attributes.Keys);
        Assert.Equal("a", token.Attributes["HREF"]);
        Assert.False(token.Attributes.ContainsKey("onclick"));
        Assert.False(token.Attributes.ContainsKey("\u00E9"));

        // The map of a token that was made without one follows the same rule.
        var attributes = new HtmlToken(TokenType.StartTag, "a").Attributes;
        attributes.Add("href", "a");
        attributes.Add("\u00C9", "b");
        Assert.Equal((true, false), (attributes.ContainsKey("HREF"), attributes.ContainsKey("\u00E9")));
    }

    [Fact(Timeout = 600000)]
    public void A_Doctype_Name_Has_Only_Its_Ascii_Letters_In_Lower_Case() =>
        Assert.Equal("htm\u212A", HtmlTokenizer.Tokenize("<!DOCTYPE HTM\u212A>").First().Name);

    /// <summary>A <c>link</c> is void, so it hosts no fragment and has no end tag. An unknown element does.</summary>
    [Fact(Timeout = 600000)]
    public void An_Unknown_Name_Is_Not_Taken_For_A_Void_Element()
    {
        Assert.Equal("lin\u212A", HtmlFragmentParsing.NormalizeContextTag(" LIN\u212A "));
        Assert.Equal((true, false), (HtmlFragmentParsing.CanHostFragment("LIN\u212A"), HtmlFragmentParsing.CanHostFragment("LINK")));
        Assert.Equal("<b>x</b>", HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment("<b>x</b>", "LIN\u212A").Fragment));

        var element = new DomDocument().CreateElement(DomName.CreateLocal(DomNamespaces.Html, "LIN\u212A"));
        Assert.Equal("<lin\u212A></lin\u212A>", HtmlSerializer.Serialize(element));
    }

    [Fact(Timeout = 600000)]
    public void A_Table_Section_Is_Found_By_Its_Name_In_Any_Ascii_Case_Only()
    {
        var table = new DomDocument().CreateElement("table");
        var section = HtmlTableOperations.CreateSection(table, "X-\u00C9");

        Assert.Equal("x-\u00C9", section.LocalName);
        Assert.Same(section, HtmlTableOperations.CreateSection(table, "x-\u00C9"));
        Assert.Null(HtmlTableOperations.GetSection(table, "x-\u00E9"));
    }

    /// <summary>A tag in the markup and <c>createElement</c> give a name the same case, whatever character is in it.</summary>
    [Fact(Timeout = 600000)]
    public void The_Tokenizer_And_The_Dom_Agree_On_Every_Character()
    {
        var document = new DomDocument();
        for (var c = '\u0001'; c < char.MaxValue; c++)
        {
            // These end the name of a tag.
            if (c is '\t' or '\n' or '\f' or '\r' or ' ' or '/' or '>')
                continue;

            var name = $"X{c}";
            var expected = c is >= 'A' and <= 'Z' ? $"x{(char)(c + 32)}" : $"x{c}";
            Assert.Equal((expected, expected), (HtmlTokenizer.Tokenize($"<{name}>").First().Name, document.CreateElement(name).LocalName));
        }
    }
}
