using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A <c>/&gt;</c> closes an element in SVG and MathML. On an HTML element it has no effect (HTML §13.2.6,
/// "acknowledge the token's self-closing flag"): a void element is closed in any case, and any other stays open.
/// </summary>
/// <remarks>
/// It used to close every element. So the text of <c>&lt;a href="x"/&gt;FAQ&lt;/a&gt;</c> was not in the link, and what follows
/// a <c>&lt;style/&gt;</c> or a <c>&lt;template/&gt;</c> was live markup, where a browser has a text or something inert.
/// </remarks>
public sealed class SelfClosingTagTests
{
    private static string Body(string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument("<!DOCTYPE html><body>" + html).Document.Body!);

    [Theory(Timeout = 600000)]
    [InlineData("<div/>x", "<div>x</div>")]
    [InlineData("<a href=\"x\"/>FAQ</a>.", "<a href=\"x\">FAQ</a>.")]
    [InlineData("<unknown/>x", "<unknown>x</unknown>")]
    [InlineData("<p/>a<p/>b", "<p>a</p><p>b</p>")]
    [InlineData("<b/>x<p>y", "<b>x<p>y</p></b>")]
    [InlineData("<ul/><li/>a<li/>b", "<ul><li>a</li><li>b</li></ul>")]
    [InlineData("<table/><tr/><td/>x", "<table><tbody><tr><td>x</td></tr></tbody></table>")]
    [InlineData("<select/><option/>a<option/>b</select>c", "<select><option>a</option><option>b</option></select>c")]
    [InlineData("<form/><input/>x", "<form><input>x</form>")]
    [InlineData("<pre/>\nx", "<pre>x</pre>")]
    [InlineData("<br/>x<img/>y<input/>z", "<br>x<img>y<input>z")]
    [InlineData("<svg/>x<math/>y", "<svg></svg>x<math></math>y")]
    [InlineData("<svg><title/><style/><g/></svg>x", "<svg><title></title><style></style><g></g></svg>x")]
    [InlineData("<svg><foreignObject><div/>x</foreignObject></svg>y", "<svg><foreignObject><div>xy</div></foreignObject></svg>")]
    // With the b closed at once, this style was an SVG element, and the image was live.
    [InlineData("<b/><svg></b><style><img src=x onerror=f()></style>", "<b><svg></svg></b><style><img src=x onerror=f()></style>")]
    public void It_Closes_Only_Foreign_And_Void_Elements(string html, string body) => Assert.Equal($"<body>{body}</body>", Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("iframe")]
    [InlineData("noembed")]
    [InlineData("noframes")]
    [InlineData("noscript")]
    [InlineData("script")]
    [InlineData("style")]
    [InlineData("textarea")]
    [InlineData("title")]
    [InlineData("xmp")]
    public void What_Follows_Is_The_Text_Of_A_Text_Element(string name)
    {
        const string text = "<img onerror=f()><script>g()</scrip>";
        foreach (var page in new[] { "<!DOCTYPE html>", "<!DOCTYPE html><body>", "<!DOCTYPE html><svg><foreignObject>" })
        {
            var document = HtmlDocumentParser.ParseDocument($"{page}<{name}/>{text}</{name}>x").Document;

            Assert.Equal(text, Assert.Single(document.GetElementsByTagName(name)).TextContent);
            Assert.Empty(document.GetElementsByTagName("img"));
        }
    }

    [Fact(Timeout = 600000)]
    public void What_Follows_A_Template_Is_In_It()
    {
        var document = HtmlDocumentParser.ParseDocument("<template/><img onerror=f()></template>x").Document;

        Assert.Empty(document.GetElementsByTagName("img"));
        Assert.Equal("<img onerror=\"f()\">", HtmlSerializer.Serialize(Assert.Single(document.GetElementsByTagName("template")).TemplateContents!));
    }

    [Fact(Timeout = 600000)]
    public void A_Declarative_Shadow_Root_Has_What_Follows_Its_Template()
    {
        var document = HtmlDocumentParser.ParseDocument("<div><template shadowrootmode=\"open\"/>x</template>y</div>", null, new HtmlParseOptions(true)).Document;
        var host = Assert.Single(document.GetElementsByTagName("div"));

        Assert.Equal(("x", "y"), (host.ShadowRoot?.TextContent, host.TextContent));
    }

    /// <summary>
    /// The tokenizer has no tree on its own. It takes a <c>/&gt;</c> at its word only where the element is certainly an SVG or
    /// MathML one: the title of an icon must not turn the rest of the page into its text.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<title/><p></title>", "title/ '<p>' /title")]
    [InlineData("<iframe src=x /><p></iframe>", "iframe/ '<p>' /iframe")]
    [InlineData("<svg><title/></svg><p>", "svg title/ /svg p")]
    [InlineData("<math><style/></math><p>", "math style/ /math p")]
    [InlineData("<svg><svg></svg><title/></svg><p>", "svg svg /svg title/ /svg p")]
    [InlineData("<svg></svg><title/><p></title>", "svg /svg title/ '<p>' /title")]
    [InlineData("<svg/><title/><p></title>", "svg/ title/ '<p>' /title")]
    [InlineData("</svg><svg><title/></svg><p>", "/svg svg title/ /svg p")]
    [InlineData("<svg><script/></svg><p>", "svg script/ /svg p")]
    [InlineData("<svg><img><plaintext/><p>", "svg img plaintext/ '<p>'")]
    public void The_Tokenizer_On_Its_Own_Goes_By_The_Tags_It_Has_Seen(string html, string tokens) =>
        Assert.Equal(tokens, string.Join(' ', HtmlTokenizer.Tokenize(html).Select(static token => token.Type switch
        {
            TokenType.StartTag => token.Name + (token.SelfClosing ? "/" : ""),
            TokenType.EndTag => "/" + token.Name,
            _ => token.Data is null ? null : $"'{token.Data}'",
        }).Where(static token => token is not null)));

    /// <summary>What a scan of the source finds has to be in the tree. A host runs the scripts that it finds this way.</summary>
    [Fact(Timeout = 600000)]
    public void The_Scans_Of_The_Source_Agree_With_The_Tree()
    {
        const string page = "<!DOCTYPE html><style/><script>a()</script></style><svg><style/><title/></svg><script>b()</script>"
            + "<template/><base href=x></template><base href=y>";
        var document = HtmlDocumentParser.ParseDocument(page).Document;

        Assert.Equal(["b()"], document.GetElementsByTagName("script").Select(static script => script.TextContent));
        Assert.Equal(["b()"], HtmlScriptScanner.EnumerateScripts(page).Select(static script => script.RawContent));
        Assert.Equal(("y", "y"), (HtmlDocumentQueries.GetEffectiveBaseHref(document), HtmlDocumentQueries.GetEffectiveBaseHref(page)));
    }

    private static string[] Scripts(string html) => [.. HtmlScriptScanner.EnumerateScripts(html).Select(static script => script.RawContent)];

    /// <summary>What the page only shows as text gives no script to run, no address and no policy.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("iframe")]
    [InlineData("noembed")]
    [InlineData("noframes")]
    [InlineData("noscript")]
    [InlineData("plaintext")]
    [InlineData("script")]
    [InlineData("style")]
    [InlineData("textarea")]
    [InlineData("title")]
    [InlineData("xmp")]
    public void A_Scan_Finds_Nothing_In_The_Text_Of_A_Self_Closing_Start_Tag(string name)
    {
        // The start tag of a script is one, and has the next one for its text.
        Assert.Equal(name == "script" ? ["<script>f()"] : [], Scripts($"<{name}/><script>f()</script></{name}>"));
        Assert.Null(HtmlDocumentQueries.GetEffectiveBaseHref($"<{name}/><base href=x></{name}>"));
        Assert.Null(HtmlMetaScanner.FindMetaRefreshContent($"<{name}/><meta http-equiv=refresh content=x></{name}>"));
        Assert.Null(HtmlMetaScanner.FindCspPolicyContent($"<{name}/><meta http-equiv=Content-Security-Policy content=x></{name}>"));
    }

    /// <summary>An icon as drawing programs write them does not hide the scripts of the page behind it.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<svg viewBox='0 0 1 1'><title/><path d='M0 0'/></svg>")]
    [InlineData("<svg><defs><style>.a{fill:none}</style></defs><title/><g><path/></g></svg>")]
    [InlineData("<svg><title>Icon</title><desc>x</desc><defs><style/></defs></svg>")]
    [InlineData("<svg><g><title/><path></path></g><g><title/></g></svg>")]
    [InlineData("<svg><foreignObject>x</foreignObject><title/></svg>")]
    [InlineData("<svg><svg><title/></svg><title/></svg>")]
    [InlineData("<math><mi>x</mi><title/></math>")]
    [InlineData("<svg><title/>")]
    public void A_Scan_Reads_On_After_A_Self_Closing_Svg_Title_Or_Style(string icon)
    {
        Assert.Equal(["f()"], Scripts($"{icon}<script>f()</script>"));
        Assert.Equal("x", HtmlDocumentQueries.GetEffectiveBaseHref($"{icon}<base href=x>"));
    }

    /// <summary>
    /// Where the tags leave a doubt, the scan takes the element for HTML. It would find a script otherwise that is
    /// text in a browser, as in each of these.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<svg></svg>")]
    [InlineData("<svg/>")]
    [InlineData("<svg><p>")]
    [InlineData("<svg><p/>")]
    [InlineData("<svg><font color=x>")]
    [InlineData("<svg></p>")]
    [InlineData("<svg></br>")]
    [InlineData("<div><svg></div>")]
    [InlineData("<svg><desc>")]
    [InlineData("<svg><foreignObject><b></b>")]
    [InlineData("<svg><foreignObject><x></foreignObject>")]
    [InlineData("<math><mtext>")]
    [InlineData("<math><annotation-xml encoding='text/html'>")]
    [InlineData("<svg><style><p></style>")]
    [InlineData("<svg><title><b></title>")]
    public void A_Scan_In_Doubt_Takes_The_Element_For_Html(string before)
    {
        var html = $"{before}<title/><script>f()</script></title>";

        Assert.Empty(Scripts(html));
        Assert.DoesNotContain(HtmlDocumentParser.ParseDocument(html).Document.Descendants().OfType<DomElement>(), static element => element.LocalName == "script");
    }
}
