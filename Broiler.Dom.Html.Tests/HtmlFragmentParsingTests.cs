using System.Linq;
using Xunit;

namespace Broiler.Dom.Html.Tests;

public sealed class HtmlFragmentParsingTests
{
    [Theory(Timeout = 600000)]
    [InlineData("div", "div")]
    [InlineData("DIV", "div")]
    [InlineData("  SPAN  ", "span")]
    [InlineData("#shadow-root", "div")]
    [InlineData("#document-fragment", "div")]
    [InlineData(null, "div")]
    [InlineData("", "div")]
    public void NormalizeContextTag_Handles_Normal_And_Pseudo_Tags(string? input, string expected)
    {
        Assert.Equal(expected, HtmlFragmentParsing.NormalizeContextTag(input));
    }

    [Theory(Timeout = 600000)]
    [InlineData("div", true)]
    [InlineData("p", true)]
    [InlineData("span", true)]
    [InlineData("table", true)]
    [InlineData("#shadow-root", true)]
    [InlineData("img", false)]
    [InlineData("IMG", false)]
    [InlineData("input", false)]
    [InlineData("br", false)]
    [InlineData("hr", false)]
    [InlineData("area", false)]
    [InlineData("base", false)]
    [InlineData("col", false)]
    [InlineData("embed", false)]
    [InlineData("link", false)]
    [InlineData("meta", false)]
    [InlineData("param", false)]
    [InlineData("source", false)]
    [InlineData("track", false)]
    [InlineData("wbr", false)]
    [InlineData(null, false)]
    [InlineData("", false)]
    public void CanHostFragment_Checks_Void_Elements(string? contextTag, bool expected)
    {
        Assert.Equal(expected, HtmlFragmentParsing.CanHostFragment(contextTag));
    }

    [Fact(Timeout = 600000)]
    public void TryBuildFragment_Builds_Fragment_For_Valid_Context()
    {
        var doc = new DomDocument();
        var div = doc.CreateElement("div");

        var success = HtmlFragmentParsing.TryBuildFragment(div, "<p>Hello <b>world</b></p>", out var fragment);
        Assert.True(success);
        Assert.NotNull(fragment);
        Assert.Single(fragment.ChildNodes);
        var p = Assert.IsType<DomElement>(fragment.FirstChild);
        Assert.Equal("p", p.TagName);
        Assert.Equal(2, p.ChildNodes.Count);
    }

    [Fact(Timeout = 600000)]
    public void TryBuildFragment_Fails_For_Void_Context()
    {
        var doc = new DomDocument();
        var img = doc.CreateElement("img");

        var success = HtmlFragmentParsing.TryBuildFragment(img, "<span>text</span>", out var fragment);
        Assert.False(success);
        Assert.Null(fragment);
    }

    [Fact(Timeout = 600000)]
    public void TryBuildFragment_Works_With_Pseudo_Tag_String()
    {
        var success = HtmlFragmentParsing.TryBuildFragment("#shadow-root", "<span>in shadow</span>", out var fragment);
        Assert.True(success);
        Assert.NotNull(fragment);
        var span = Assert.IsType<DomElement>(fragment.FirstChild);
        Assert.Equal("span", span.TagName);
    }

    /// <summary>
    /// The markup is parsed with the element it is for open, whatever that is called. It used to be parsed behind
    /// the start tag of a name, so what the start tag of an <c>image</c> or of a name like <c>_x</c> gives, which is
    /// another element or none, was in the fragment, and the end tag of a <c>title</c> took away what follows.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("title", "a</title>b", "ab")]
    [InlineData("title", "<b>a</b> &amp; c", "&lt;b&gt;a&lt;/b&gt; &amp; c")]
    [InlineData("image", "a<b>b", "a<b>b</b>")]
    [InlineData("_x", "a<p>b", "a<p>b</p>")]
    [InlineData("a>b", "c", "c")]
    [InlineData("x y", "c", "c")]
    public void A_Fragment_Holds_What_Is_In_The_Markup(string context, string html, string expected)
    {
        Assert.Equal(expected, HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment(html, context).Fragment));

        Assert.True(HtmlFragmentParsing.TryBuildFragment(new DomDocument().CreateElement(context), html, out var fragment));
        Assert.Equal(expected, HtmlSerializer.Serialize(fragment));
    }

    /// <summary>
    /// A second <c>&lt;body&gt;</c> adds its attributes to the body of a document. In a fragment there is none, and
    /// the element that it is parsed for does not get them: with this one it would hold HTML from there on.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Body_Start_Tag_Does_Not_Change_The_Context()
    {
        var context = new DomDocument().CreateElementNS(DomNamespaces.MathMl, "annotation-xml");

        var fragment = HtmlDocumentParser.ParseFragment("<body encoding=\"text/html\"><g></g>", context).Fragment;

        Assert.Equal(DomNamespaces.MathMl, Assert.IsType<DomElement>(Assert.Single(fragment.ChildNodes)).NamespaceUri);
        Assert.False(context.HasAttributes);
    }

    /// <summary>A void element holds nothing. An SVG element of the same name is not one.</summary>
    [Fact(Timeout = 600000)]
    public void A_Fragment_For_A_Void_Element_Is_Empty()
    {
        var document = new DomDocument();

        Assert.Empty(HtmlDocumentParser.ParseFragment("<b>x</b>", "BR").Fragment.ChildNodes);
        Assert.Empty(HtmlDocumentParser.ParseFragment("<b>x</b>", document.CreateElement("img")).Fragment.ChildNodes);
        Assert.Single(HtmlDocumentParser.ParseFragment("<rect/>", document.CreateElementNS(DomNamespaces.Svg, "link")).Fragment.ChildNodes);
    }

    /// <summary>A form that the markup is for is around its controls only when they are put into it.</summary>
    [Fact(Timeout = 600000)]
    public void Controls_Belong_To_The_Form_They_Are_Put_Into()
    {
        const string html = "<table><tr><td><input></table><form><select></select></form><button></button>";
        var document = HtmlDocumentParser.ParseDocument("<form></form><div></div>").Document;
        var form = document.Body!.FirstElementChild!;
        var div = document.Body.LastElementChild!;

        Assert.True(HtmlFragmentParsing.TryBuildFragment(form, html, out var outside));
        Assert.True(HtmlFragmentParsing.TryBuildFragment(form, html, out var inside));
        div.AppendChild(outside);
        form.AppendChild(inside);

        Assert.Equal(3, HtmlFormQueries.GetFormElements(form).Count);
        Assert.All(HtmlElementQueries.CollectFormControls(form), control => Assert.Same(form, HtmlFormQueries.GetFormOwner(control)));
        Assert.All(HtmlElementQueries.CollectFormControls(div), control => Assert.Null(HtmlFormQueries.GetFormOwner(control)));
    }

    /// <summary>The markup used to be put together with that of a document around it, and a text was then cut out of that again.</summary>
    [Fact(Timeout = 600000)]
    public void The_Markup_Is_Not_Copied()
    {
        var html = new string('x', 1_000_000);
        _ = HtmlDocumentParser.ParseFragment("x", "div");

        var before = GC.GetAllocatedBytesForCurrentThread();
        _ = HtmlDocumentParser.ParseFragment(html, "div");

        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 100_000);
    }

    /// <summary>
    /// A head context is parsed "in body" (HTML §13.2.4.1), so it holds what does not belong in a head too,
    /// as <c>document.head.innerHTML</c> does in a browser.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<div>a</div>b", "<div>,a,b")]
    [InlineData(" <meta name=a> b", " ,<meta>, b")]
    [InlineData("a<title>t</title><p>c", "a,<title>,t,<p>,c")]
    [InlineData("<style>a</style></head>b", "<style>,a,b")]
    [InlineData("<head><body>a</body>", "a")]
    public void A_Head_Context_Holds_All_Of_The_Markup(string html, string expected)
    {
        Assert.True(HtmlFragmentParsing.TryBuildFragment(new DomDocument().CreateElement("head"), html, out var fragment));

        Assert.Equal(expected, string.Join(",", fragment.Descendants()
            .Select(node => node is DomElement element ? $"<{element.LocalName}>" : node.TextContent)));
    }
}
