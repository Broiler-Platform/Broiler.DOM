using System;
using System.Collections.Generic;
using System.Linq;
using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A line feed right after the start tag of a <c>pre</c>, a <c>listing</c> or a <c>textarea</c> is not part of
/// its text (HTML §13.2.6.4.7). It is there so that the text can begin on a line of its own in the source.
/// </summary>
/// <remarks>
/// It used to stay, so a code block that is written in this way began with an empty line.
/// Each expected tree here is the one that browsers build.
/// </remarks>
public sealed class LeadingNewLineTests
{
    private static readonly HtmlSerializationOptions ToBeReadAgain = new() { RepeatLeadingNewLine = true };

    private static string Body(string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document.Body!);

    private static string Fragment(string context, string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment(html, context).Fragment);

    [Theory(Timeout = 600000)]
    [InlineData("<pre>\nif (a)\n    b();\n</pre>", "<body><pre>if (a)\n    b();\n</pre></body>")]
    [InlineData("<PRE class=\"x\">\r\na\r\n</PRE>", "<body><pre class=\"x\">a\n</pre></body>")]
    [InlineData("<listing>\na</listing>", "<body><listing>a</listing></body>")]
    [InlineData("<textarea rows=\"2\">\na\n</textarea>", "<body><textarea rows=\"2\">a\n</textarea></body>")]
    [InlineData("<pre>&#10;a</pre><textarea>&#xA;b</textarea>", "<body><pre>a</pre><textarea>b</textarea></body>")]
    [InlineData("<b><p>x<pre>\na", "<body><b><p>x</p><pre>a</pre></b></body>")]
    [InlineData("<table><pre>\na</pre><tr><td><pre>\nb</pre></table>",
        "<body><pre>a</pre><table><tbody><tr><td><pre>b</pre></td></tr></tbody></table></body>")]
    [InlineData("<svg><g><pre>\na", "<body><svg><g></g></svg><pre>a</pre></body>")]
    public void The_One_After_The_Start_Tag_Is_Dropped(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("<pre>\n\na</pre>", "<body><pre>\na</pre></body>")]
    [InlineData("<textarea>\n\na</textarea>", "<body><textarea>\na</textarea></body>")]
    [InlineData("<pre>&#10;&#10;a</pre>", "<body><pre>\na</pre></body>")]
    // Something else comes first.
    [InlineData("<pre> \na</pre>", "<body><pre> \na</pre></body>")]
    [InlineData("<pre>&#13;\na</pre>", "<body><pre>\r\na</pre></body>")]
    [InlineData("<pre><!--\nb-->\na</pre>", "<body><pre><!--\nb-->\na</pre></body>")]
    [InlineData("<pre><code>\na</code></pre>", "<body><pre><code>\na</code></pre></body>")]
    [InlineData("<pre></pre>\na", "<body><pre></pre>\na</body>")]
    [InlineData("<pre><textarea>a</textarea>\nb</pre>", "<body><pre><textarea>a</textarea>\nb</pre></body>")]
    // No other element has the rule, and neither has an SVG element with such a name.
    [InlineData("<div>\na</div><xmp>\nb</xmp><button>\nc</button>", "<body><div>\na</div><xmp>\nb</xmp><button>\nc</button></body>")]
    [InlineData("<svg><textarea>\na</textarea></svg>", "<body><svg><textarea>\na</textarea></svg></body>")]
    public void Any_Other_Stays(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Fact(Timeout = 600000)]
    public void Nothing_Is_Left_Of_A_Text_That_Is_Only_This()
    {
        var body = HtmlDocumentParser.ParseDocument("<!DOCTYPE html><pre>\n</pre><textarea>\n</textarea>").Document.Body!;

        Assert.Equal(["pre", "textarea"], body.ChildNodes.OfType<DomElement>().Select(static element => element.LocalName));
        Assert.All(body.ChildNodes, static element => Assert.Empty(element.ChildNodes));
    }

    /// <summary>The context of a fragment has no start tag, so <c>pre.innerHTML = "\na"</c> keeps the line feed.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("pre", "\na", "\na")]
    [InlineData("listing", "\na", "\na")]
    [InlineData("textarea", "\na", "\na")]
    [InlineData("pre", "\n<b>\na</b>", "\n<b>\na</b>")]
    [InlineData("div", "\n<pre>\na</pre>", "\n<pre>a</pre>")]
    [InlineData("pre", "<textarea>\na</textarea>", "<textarea>a</textarea>")]
    [InlineData("td", "<textarea>\n\na</textarea>\nb", "<textarea>\na</textarea>\nb")]
    public void The_Context_Of_A_Fragment_Drops_None(string context, string html, string markup) =>
        Assert.Equal(markup, Fragment(context, html));

    /// <summary>What the serializer writes by default is what <c>innerHTML</c> returns in a browser.</summary>
    [Fact(Timeout = 600000)]
    public void The_Serializer_Writes_The_Text_As_It_Is_By_Default()
    {
        Assert.False(new HtmlSerializationOptions().RepeatLeadingNewLine);
        Assert.Equal("<pre>\na</pre>", Fragment("div", "<pre>\n\na</pre>"));
    }

    [Theory(Timeout = 600000)]
    [InlineData("<pre>\n\na</pre>", "<pre>\n\na</pre>")]
    [InlineData("<listing>\n\n\na</listing><textarea>\n\n</textarea>", "<listing>\n\n\na</listing><textarea>\n\n</textarea>")]
    [InlineData("<pre>\na</pre><pre><b>\na</b></pre><pre><!---->\na</pre><pre></pre>", "<pre>a</pre><pre><b>\na</b></pre><pre><!---->\na</pre><pre></pre>")]
    [InlineData("<div>\na</div><xmp>\na</xmp><svg><textarea>\na</textarea></svg>", "<div>\na</div><xmp>\na</xmp><svg><textarea>\na</textarea></svg>")]
    public void A_Document_That_Is_Written_To_Be_Read_Again_Keeps_Its_Text(string html, string markup)
    {
        var fragment = HtmlDocumentParser.ParseFragment(html, "div").Fragment;

        var written = HtmlSerializer.Serialize(fragment, ToBeReadAgain);

        Assert.Equal(markup, written);
        var again = HtmlDocumentParser.ParseFragment(written, "div").Fragment;
        Assert.Equal(fragment.TextContent, again.TextContent);
        Assert.Equal(written, HtmlSerializer.Serialize(again, ToBeReadAgain));
    }

    /// <summary>The text of an element can come in several nodes, of which the first are empty.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<pre>\n\nab</pre>", "", "\na", "b")]
    [InlineData("<pre>ab</pre>", "", "a", "b")]
    [InlineData("<pre>a\nb</pre>", "a", "\nb")]
    [InlineData("<pre></pre>", "", "")]
    public void The_First_Text_That_Is_Not_Empty_Counts(string markup, params string[] texts)
    {
        var document = new DomDocument();
        var pre = document.CreateElement("pre");
        foreach (var text in texts)
            pre.AppendChild(document.CreateTextNode(text));

        Assert.Equal(markup, HtmlSerializer.Serialize(pre, ToBeReadAgain));
    }

    /// <summary>An adapter can hand over the text of an element without child nodes, or its markup.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("TEXTAREA", "\na<", null, "<textarea>\n\na&lt;</textarea>")]
    [InlineData("TEXTAREA", "a", null, "<textarea>a</textarea>")]
    [InlineData("pre", "", "\n<b>a</b>", "<pre>\n\n<b>a</b></pre>")]
    [InlineData("pre", null, "<b>\na</b>", "<pre><b>\na</b></pre>")]
    [InlineData("div", "\na", null, "<div>\na</div>")]
    public void Text_And_Markup_From_An_Adapter_Count_Too(string name, string? text, string? rawInnerHtml, string markup)
    {
        var adapter = new HtmlSerializationAdapter<string>(
            static _ => HtmlSerializationNodeKind.Element,
            static name => name,
            static _ => [],
            static _ => Array.Empty<KeyValuePair<string, string>>(),
            static _ => Array.Empty<KeyValuePair<string, string>>(),
            _ => text,
            _ => rawInnerHtml);

        Assert.Equal(markup, HtmlSerializer.Serialize(name, adapter, ToBeReadAgain));
    }
}
