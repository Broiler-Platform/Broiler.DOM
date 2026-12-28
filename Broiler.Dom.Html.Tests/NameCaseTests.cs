using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// The names of elements and attributes go to lower case for the letters A to Z only (HTML §13.2.5, "ASCII
/// upper alpha"). Every other character in them stays what it is.
/// </summary>
/// <remarks>
/// They went through <see cref="char.ToLowerInvariant(char)"/>, which also makes a k of U+212A KELVIN SIGN. So an
/// attribute that means nothing to a browser became onclick, and an element became link, after a filter
/// had let them pass.
/// </remarks>
public sealed class NameCaseTests
{
    [Theory(Timeout = 600000)]
    [InlineData("<p ONCLIC\u212A=f()>x</p>", "<p onclic\u212A=\"f()\">x</p>")]
    [InlineData("<LIN\u212A REL=stylesheet>x</lin\u212A>y", "<lin\u212A rel=\"stylesheet\">x</lin\u212A>y")]
    [InlineData("<B\u00C9 \u00C9=1 \u0130=2>x</b\u00C9>y", "<b\u00C9 \u00C9=\"1\" \u0130=\"2\">x</b\u00C9>y")]
    [InlineData("<svg><MAS\u212A MAR\u212AERWIDTH=1></svg>", "<svg><mas\u212A mar\u212Aerwidth=\"1\"></mas\u212A></svg>")]
    public void The_Parser_Changes_No_Letter_Outside_Ascii(string html, string body) =>
        Assert.Equal($"<body>{body}</body>", HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument(html).Document.Body!));

    [Fact(Timeout = 600000)]
    public void Only_The_Letters_A_To_Z_Change()
    {
        // Without what ends a name, and the null character, which has a rule of its own.
        var characters = Enumerable.Range(1, char.MaxValue).Select(static c => (char)c)
            .Where(static c => !char.IsWhiteSpace(c) && c is not ('/' or '>' or '=')).ToArray();
        var tags = HtmlTokenizer.Tokenize(string.Concat(characters.Select(static c => $"<a{c} b{c}=1>")))
            .Where(static token => token.Type == TokenType.StartTag).ToArray();

        Assert.Equal(characters.Length, tags.Length);
        foreach (var (c, tag) in characters.Zip(tags))
        {
            var lowered = c is >= 'A' and <= 'Z' ? (char)(c + 32) : c;
            Assert.Equal((c, $"a{lowered}", $"b{lowered}"), (c, tag.Name, Assert.Single(tag.Attributes).Key));
            Assert.Equal((c, $"a{lowered}b"), (c, HtmlFragmentParsing.NormalizeContextTag($"a{c}b")));
            Assert.Equal((c, $"a{lowered}b"), (c, HtmlFragmentParsing.NormalizeContextTag($"A{c}b")));
        }
    }

    [Theory(Timeout = 600000)]
    [InlineData(1)]
    [InlineData(100)]
    public void A_Name_Of_Any_Length_Is_Lowered(int length)
    {
        var tag = HtmlTokenizer.Tokenize($"<{new string('K', length)}\u212A>").First();

        Assert.Equal(new string('k', length) + "\u212A", tag.Name);
    }

    [Fact(Timeout = 600000)]
    public void A_Doctype_Named_With_A_Kelvin_Sign_Is_Not_One_Without()
    {
        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE LIN\u212A><p>x").Document;

        Assert.Equal("lin\u212A", document.ChildNodes.OfType<DomDocumentType>().Single().Name);
    }

    /// <summary>A link element is empty, and a fragment for one as well.</summary>
    [Fact(Timeout = 600000)]
    public void The_Context_Of_A_Fragment_Keeps_Its_Name()
    {
        Assert.Equal("lin\u212A", HtmlFragmentParsing.NormalizeContextTag(" LIN\u212A "));
        Assert.Single(HtmlDocumentParser.ParseFragment("<b>x</b>", "LIN\u212A").Fragment.ChildNodes);
        Assert.Empty(HtmlDocumentParser.ParseFragment("<b>x</b>", "LINK").Fragment.ChildNodes);
    }

    /// <summary>What a script has named that way does not become a link in the markup, which may be parsed again.</summary>
    [Fact(Timeout = 600000)]
    public void The_Serializer_Writes_The_Name_As_It_Is()
    {
        var document = new DomDocument();
        var element = document.CreateElementNS(DomNamespaces.Html, "LIN\u212A");
        element.AppendChild(document.CreateTextNode("x"));

        Assert.Equal("<lin\u212A>x</lin\u212A>", HtmlSerializer.Serialize(element));
    }
}
