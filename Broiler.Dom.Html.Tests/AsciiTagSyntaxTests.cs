using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A tag begins at an ASCII letter, and only tab, line feed, form feed and space divide it (HTML §13.2.5). Any
/// other letter after a <c>&lt;</c> is text, and any other white space, such as U+00A0, belongs to the name or the
/// value that it is in.
/// </summary>
/// <remarks>
/// <para>
/// Any letter used to begin a tag, and all that <c>char.IsWhiteSpace</c> knows used to divide it. A filter that had
/// read the markup by the Standard before had seen text in <c>&lt;é onclick=f()&gt;</c>, and where a U+00A0 is between
/// an <c>a</c> and an <c>onclick=f()</c>, one attribute that means nothing. The parser made a handler of both.
/// </para>
/// <para>
/// A stray U+00A0 in a tag is an attribute of that name now, as in a browser. No part of the parser may refuse the
/// name, or take it for no name at all.
/// </para>
/// </remarks>
public sealed class AsciiTagSyntaxTests
{
    private static readonly HtmlParseOptions Reporting = new() { ReportParseErrors = true };

    private static string[] Tokens(string html) => [.. HtmlTokenizer.Tokenize(html).Select(Describe)];

    private static string Describe(HtmlToken token) => token.Type switch
    {
        TokenType.Character or TokenType.Comment => $"{token.Type}:{token.Data}",
        TokenType.EndOfFile => "EndOfFile",
        _ => $"{token.Type}:{token.Name}" + string.Concat(token.Attributes.Select(attribute => $" [{attribute.Key}={attribute.Value}]")),
    };

    private static DomElement Body(string html) => HtmlDocumentParser.ParseDocument(html).Document.Body!;

    private static string InnerHtml(DomElement element) => string.Concat(element.ChildNodes.Select(node => HtmlSerializer.Serialize(node)));

    // ───────────────────────────────── the first letter ─────────────────────────────────

    // Tag open state (§13.2.5.6): the '<' is a character, and so is all that follows. The letters are é and É,
    // KELVIN SIGN, whose lower case is an ASCII k, LATIN SMALL LETTER LONG S, whose upper case is an ASCII S,
    // a fullwidth p, and a letter that has no case.
    [Theory(Timeout = 600000)]
    [InlineData("<\u00E9 onclick=f()>x")]
    [InlineData("<\u00C9 onclick=f()>x")]
    [InlineData("<\u212A onclick=f()>x")]
    [InlineData("<\u017Fcript>x")]
    [InlineData("<\uFF50 onclick=f()>x")]
    [InlineData("<\u4E2D/>x")]
    public void A_Letter_Outside_Ascii_Begins_No_Tag(string html) =>
        Assert.Equal(["Character:" + html, "EndOfFile"], Tokens(html));

    // End tag open state (§13.2.5.7): what would have been the end tag is a bogus comment.
    [Theory(Timeout = 600000)]
    [InlineData("</\u00E9>x", "\u00E9")]
    [InlineData("</\u00C9 onclick=f()>x", "\u00C9 onclick=f()")]
    [InlineData("</\u212A/>x", "\u212A/")]
    public void After_A_Solidus_It_Begins_A_Comment(string html, string comment) =>
        Assert.Equal(["Comment:" + comment, "Character:x", "EndOfFile"], Tokens(html));

    // Only the first letter has to be an ASCII one. After it, any other is a part of the name (§13.2.5.8).
    [Theory(Timeout = 600000)]
    [InlineData("<p onclick=f()>x</p>", "StartTag:p [onclick=f()]", "EndTag:p")]
    [InlineData("<P>x</P>", "StartTag:p", "EndTag:p")]
    [InlineData("<a\u00E9>x</a\u00E9>", "StartTag:a\u00E9", "EndTag:a\u00E9")]
    [InlineData("<z\u00A0>x</z\u00A0>", "StartTag:z\u00A0", "EndTag:z\u00A0")]
    public void An_Ascii_Letter_Begins_A_Tag(string html, string start, string end) =>
        Assert.Equal([start, "Character:x", end, "EndOfFile"], Tokens(html));

    [Fact(Timeout = 600000)]
    public void In_The_Tree_Such_A_Tag_Is_Text_Or_A_Comment()
    {
        const string html = "a<\u00E9 onclick=f()>b</\u00E9>c";
        foreach (var parent in new DomNode[] { Body(html), HtmlDocumentParser.ParseFragment(html, "div").Fragment })
        {
            Assert.Collection(parent.ChildNodes,
                node => Assert.Equal("a<\u00E9 onclick=f()>b", Assert.IsType<DomText>(node).Data),
                node => Assert.Equal("\u00E9", Assert.IsType<DomComment>(node).Data),
                node => Assert.Equal("c", Assert.IsType<DomText>(node).Data));
        }
    }

    // The comment closes nothing, and the text does not have to be closed.
    [Fact(Timeout = 600000)]
    public void In_The_Tree_Such_A_Tag_Opens_And_Closes_Nothing() =>
        Assert.Equal("<p>&lt;&#233;&gt;a<b><!--\u00E9-->b</b></p>", InnerHtml(Body("<p><\u00E9>a<b></\u00E9>b")));

    // ───────────────────────────────── the white space ─────────────────────────────────

    // '~' stands for white space in the markup. After it, what is read when that is ASCII white space, and what is
    // read when it is any other.
    public static TheoryData<string, string, string> Places => new()
    {
        { "<p a~onclick=f()>", "StartTag:p [a=] [onclick=f()]", "StartTag:p [a~onclick=f()]" },
        { "<p~onclick=f()>", "StartTag:p [onclick=f()]", "StartTag:p~onclick=f()" },
        { "<p ~onclick=f()>", "StartTag:p [onclick=f()]", "StartTag:p [~onclick=f()]" },
        { "<p a=1~onclick=f()>", "StartTag:p [a=1] [onclick=f()]", "StartTag:p [a=1~onclick=f()]" },
        { "<p a=\"1\"~onclick=f()>", "StartTag:p [a=1] [onclick=f()]", "StartTag:p [a=1] [~onclick=f()]" },
        { "<p a='1'~>", "StartTag:p [a=1]", "StartTag:p [a=1] [~=]" },
        { "<p a~=1>", "StartTag:p [a=1]", "StartTag:p [a~=1]" },
        { "<p a =~1>", "StartTag:p [a=1]", "StartTag:p [a=~1]" },
        { "<p a =~\"1\">", "StartTag:p [a=1]", "StartTag:p [a=~\"1\"]" },
        { "<p ~>", "StartTag:p", "StartTag:p [~=]" },
        { "<p /~>", "StartTag:p", "StartTag:p [~=]" },
        { "</p~>", "EndTag:p", "EndTag:p~" },
        { "<!DOCTYPE~html>", "Doctype:html", "Doctype:~html" },
        { "<!DOCTYPE html~>", "Doctype:html", "Doctype:html~" },
    };

    // The controls. A CR is an LF by the time a tag is read: input stream preprocessing replaces it (§13.2.3.5).
    [Theory(Timeout = 600000)]
    [MemberData(nameof(Places))]
    public void Ascii_White_Space_Divides_A_Tag(string html, string divided, string _)
    {
        foreach (var space in new[] { "\t", "\n", "\f", " ", "\r", "\r\n", " \t\n\f\r " })
            Assert.Equal([divided, "EndOfFile"], Tokens(html.Replace("~", space)));
    }

    [Theory(Timeout = 600000)]
    [MemberData(nameof(Places))]
    public void Other_White_Space_Belongs_To_The_Name_Or_Value_It_Is_In(string html, string _, string whole)
    {
        foreach (var space in new[] { "\u00A0", "\v", "\u0085", "\u1680", "\u2003", "\u2028", "\u2029", "\u202F", "\u205F", "\u3000", "\u00A0\v" })
            Assert.Equal([whole.Replace("~", space), "EndOfFile"], Tokens(html.Replace("~", space)));
    }

    /// <summary>The same for every character there is, so that none is left out above.</summary>
    [Fact(Timeout = 600000)]
    public void No_Other_Character_Begins_Or_Divides_A_Tag()
    {
        static HtmlToken First(string html) => HtmlTokenizer.Tokenize(html).First();

        for (var code = 1; code <= char.MaxValue; code++)
        {
            var c = (char)code;
            var isLetter = c is >= 'a' and <= 'z' or >= 'A' and <= 'Z';
            var isSpace = c is '\t' or '\n' or '\f' or '\r' or ' ';
            var inName = c is >= 'A' and <= 'Z' ? (char)(c + 0x20) : c;

            Assert.Equal((code, isLetter), (code, First($"<{c}>").Type == TokenType.StartTag));
            Assert.Equal((code, isLetter), (code, First($"</{c}>").Type == TokenType.EndTag));
            Assert.Equal(
                (code, isSpace || c == '/' ? "a,b" : c is '>' or '=' ? "a" : $"a{inName}b"),
                (code, string.Join(',', First($"<p a{c}b>").Attributes.Keys)));
            Assert.Equal(
                (code, isSpace || c == '>' ? "1" : $"1{c}b"),
                (code, First($"<p a=1{c}b>").Attributes["a"]));
            Assert.Equal(
                (code, isSpace ? "html" : c == '>' ? "" : $"{inName}html"),
                (code, First($"<!DOCTYPE{c}html>").Name));
        }
    }

    // The rows that expect a handler are the controls.
    [Theory(Timeout = 600000)]
    [InlineData("<p a\u00A0onclick=f()>x</p>", "<p a\u00A0onclick=\"f()\">x</p>", false)]
    [InlineData("<p a=1\vonclick=f()>x</p>", "<p a=\"1\vonclick=f()\">x</p>", false)]
    [InlineData("<p a='1'\u3000onclick=f()>x</p>", "<p a=\"1\" \u3000onclick=\"f()\">x</p>", false)]
    [InlineData("<p\u00A0onclick=f()>x", "<p\u00A0onclick=f()>x</p\u00A0onclick=f()>", false)]
    [InlineData("<svg><g a\u00A0onclick=f()></g></svg>", "<svg><g a\u00A0onclick=\"f()\"></g></svg>", false)]
    [InlineData("<p a\tonclick=f()>x</p>", "<p a=\"\" onclick=\"f()\">x</p>", true)]
    [InlineData("<p a\nonclick=f()>x</p>", "<p a=\"\" onclick=\"f()\">x</p>", true)]
    [InlineData("<p a\fonclick=f()>x</p>", "<p a=\"\" onclick=\"f()\">x</p>", true)]
    [InlineData("<p a onclick=f()>x</p>", "<p a=\"\" onclick=\"f()\">x</p>", true)]
    public void In_The_Tree_Only_Ascii_White_Space_Makes_A_Handler_Of_It(string html, string expected, bool handler)
    {
        var body = Body(html);

        Assert.Equal(expected, InnerHtml(body));
        Assert.Equal(handler, body.Descendants().OfType<DomElement>().Any(element => element.HasAttribute("onclick")));
        Assert.Equal(expected, HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment(html, "div").Fragment));

        // What is written is read back as it was.
        Assert.Equal(expected, InnerHtml(Body(expected)));
    }

    // ───────────────────────────────── what follows from it ─────────────────────────────────

    // An attribute, on elements that get theirs in different ways. DomName used to refuse such a name.
    [Theory(Timeout = 600000)]
    [InlineData("<html \u00A0><head \u00A0><body \u00A0=1>x", "<html \u00A0=\"\"><head \u00A0=\"\"></head><body \u00A0=\"1\">x</body></html>")]
    [InlineData("<p \u00A0 \v=1 \u2003\u3000=2>x</p>", "<html><head></head><body><p \u00A0=\"\" \v=\"1\" \u2003\u3000=\"2\">x</p></body></html>")]
    [InlineData("<svg \u00A0><g \u00A0=1 /></svg>", "<html><head></head><body><svg \u00A0=\"\"><g \u00A0=\"1\"></g></svg></body></html>")]
    [InlineData("<b \u00A0><p>x", "<html><head></head><body><b \u00A0=\"\"><p>x</p></b></body></html>")]
    public void A_Name_Of_Nothing_But_Other_White_Space_Is_A_Name(string html, string expected)
    {
        Assert.Equal(expected, HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument(html).Document));
        Assert.Equal(expected, HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument(expected).Document));
    }

    /// <summary>
    /// A script can set an attribute with a U+00A0 in its name. Written out and read again, it used to be two.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void An_Attribute_That_A_Script_Sets_Does_Not_Become_A_Handler_On_The_Way()
    {
        var element = new DomDocument().CreateElement("p");
        element.SetAttribute("a\u00A0onclick", "f()");

        var read = Assert.IsType<DomElement>(Assert.Single(
            HtmlDocumentParser.ParseFragment(HtmlSerializer.Serialize(element), "div").Fragment.ChildNodes));

        Assert.Equal("a\u00A0onclick", Assert.Single(read.Attributes).Key.LocalName);
        Assert.Equal("f()", read.GetAttribute("a\u00A0onclick"));
    }

    /// <summary>
    /// The name of an element can end in U+00A0. Markup set on such an element is not parsed for the element
    /// whose name is the rest: the text of a <c>style</c> is markup in an <c>svg</c>, a <c>textarea</c> has no
    /// elements, and a <c>br</c> takes no content.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("svg")]
    [InlineData("textarea")]
    [InlineData("br")]
    public void An_Element_Whose_Name_Ends_In_A_No_Break_Space_Is_An_Unknown_One(string name)
    {
        const string html = "<style><img src=x onerror=f()></style><b>x</b>";
        var element = Assert.IsType<DomElement>(Assert.Single(Body($"<{name}\u00A0>").ChildNodes));

        Assert.Equal(name + "\u00A0", element.LocalName);
        Assert.True(HtmlFragmentParsing.TryBuildFragment(element, html, out var fragment));
        Assert.Equal(html, HtmlSerializer.Serialize(fragment));

        // A host may still put white space around a name.
        Assert.Equal(name + "\u00A0", HtmlFragmentParsing.NormalizeContextTag($" \t\r\n\f{name.ToUpperInvariant()}\u00A0 "));
    }

    // The scans of the markup that hosts make before they parse it read the same tokens.
    [Fact(Timeout = 600000)]
    public void The_Token_Scans_Read_Tags_The_Same_Way()
    {
        Assert.Empty(HtmlScriptScanner.EnumerateScripts("<script\u00A0src=a.js></script>"));
        Assert.Single(HtmlScriptScanner.EnumerateScripts("<script\nsrc=a.js></script>"));

        Assert.Null(HtmlMetaScanner.FindMetaRefreshContent("<meta http-equiv=refresh\u00A0content=0>"));
        Assert.Equal("0", HtmlMetaScanner.FindMetaRefreshContent("<meta http-equiv=refresh\tcontent=0>"));

        Assert.Null(HtmlDocumentQueries.GetEffectiveBaseHref("<base a\u00A0href=x>"));
        Assert.Equal("x", HtmlDocumentQueries.GetEffectiveBaseHref("<base a\fhref=x>"));
    }

    [Theory(Timeout = 600000)]
    [InlineData("a<\u00E9>b", "invalid-first-character-of-tag-name")]
    [InlineData("a</\u00E9>b", "invalid-first-character-of-tag-name")]
    [InlineData("<p a=\"1\"\u00A0b></p>", "missing-whitespace-between-attributes")]
    [InlineData("<p a=\"1\" b></p>")]
    [InlineData("<p a\u00A0 a\u00A0></p>", "duplicate-attribute")]
    [InlineData("<p a\u00A0 a\u2003 a></p>")]
    public void An_Error_Is_Reported_Where_The_Standard_Has_One(string html, params string[] codes) =>
        Assert.Equal(codes, HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html, null, Reporting).Diagnostics.Select(error => error.Code));
}
