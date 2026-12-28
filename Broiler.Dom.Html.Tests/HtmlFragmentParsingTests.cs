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
