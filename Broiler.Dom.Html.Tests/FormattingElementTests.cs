using System.Linq;
using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// The formatting elements — <c>b</c>, <c>i</c>, <c>a</c>, <c>font</c> and the like — need not nest with the
/// blocks around them (HTML §13.2.4.3): one that ends with its block goes on in the next, and one that ends
/// inside a block leaves the block open.
/// </summary>
/// <remarks>Each expected tree here is the one that browsers build.</remarks>
public sealed class FormattingElementTests
{
    private static string Body(string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document.Body!);

    [Theory(Timeout = 600000)]
    [InlineData("<p><b>a</p><p>b</b>c</p>", "<body><p><b>a</b></p><p><b>b</b>c</p></body>")]
    [InlineData("<p><font color=red size=2>a<p>b</font>c",
        "<body><p><font color=\"red\" size=\"2\">a</font></p><p><font color=\"red\" size=\"2\">b</font>c</p></body>")]
    [InlineData("<ul><li><i><b>a<li>b</b>c</i>d</ul>", "<body><ul><li><i><b>a</b></i></li><li><i><b>b</b>c</i>d</li></ul></body>")]
    // It goes on with the next text, white space included, and not around a block in front of that.
    [InlineData("<div><b>a</div><div>b</div>", "<body><div><b>a</b></div><div><b>b</b></div></body>")]
    [InlineData("<div><b>a</div>\n<div>b</div>", "<body><div><b>a</b></div><b>\n<div>b</div></b></body>")]
    [InlineData("<div><u>a</div><hr><script></script><br>", "<body><div><u>a</u></div><hr><script></script><u><br></u></body>")]
    [InlineData("<div><b>a</div><textarea>b</textarea>", "<body><div><b>a</b></div><textarea>b</textarea></body>")]
    [InlineData("<div><b>a</div><xmp>b</xmp>", "<body><div><b>a</b></div><b><xmp>b</xmp></b></body>")]
    [InlineData("<div><b>a</div></br>", "<body><div><b>a</b></div><b><br></b></body>")]
    // Unless its end tag comes first.
    [InlineData("<p><b>a</p></b>b", "<body><p><b>a</b></p>b</body>")]
    public void One_That_Ends_With_Its_Block_Goes_On_In_The_Next(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("<b><i>a</b>b</i>c", "<body><b><i>a</i></b><i>b</i>c</body>")]
    [InlineData("<b>a<p>b</b>c</p>d", "<body><b>a</b><p><b>b</b>c</p>d</body>")]
    [InlineData("<b><i><p>a</b>b</i>c", "<body><b><i></i></b><i></i><p><i><b>a</b>b</i>c</p></body>")]
    [InlineData("<a href=x><div>a</a>b</div>", "<body><a href=\"x\"></a><div><a href=\"x\">a</a>b</div></body>")]
    // Of a deep nest around a block, the innermost three go on inside.
    [InlineData("<b><i><u><s><em><div>a</b>b",
        "<body><b><i><u><s><em></em></s></u></i></b><u><s><em><div><b>a</b>b</div></em></s></u></body>")]
    // Two blocks need two rounds.
    [InlineData("<b><p>a<div>b</b>c", "<body><b><p>a</p></b><div><b>b</b>c</div></body>")]
    [InlineData("<b><section><div>a</b>b", "<body><b></b><section><b></b><div><b>a</b>b</div></section></body>")]
    public void One_That_Ends_Inside_A_Block_Leaves_It_Open(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>The Standard stops after eight blocks: the bold text goes on in the last one, inside of the italic.</summary>
    [Fact(Timeout = 600000)]
    public void One_That_Ends_More_Than_Eight_Blocks_Deep_Goes_On_There()
    {
        static string Times(int count, string text) => string.Concat(Enumerable.Repeat(text, count));

        Assert.Equal(
            $"<body><b><i></i></b><i>{Times(7, "<div><b></b>")}<div><b>a</b></div><b>b</b>{Times(7, "</div>")}</i></body>",
            Body($"<b><i>{Times(8, "<div>")}a</b></div>b"));
    }

    [Theory(Timeout = 600000)]
    [InlineData("<a href=1>a<a href=2>b</a>c", "<body><a href=\"1\">a</a><a href=\"2\">b</a>c</body>")]
    [InlineData("<a href=1>a<p>b<a href=2>c</a>d",
        "<body><a href=\"1\">a</a><p><a href=\"1\">b</a><a href=\"2\">c</a>d</p></body>")]
    [InlineData("<a name=x>a<h2><a name=y>b</a></h2>c",
        "<body><a name=\"x\">a</a><h2><a name=\"x\"></a><a name=\"y\">b</a></h2>c</body>")]
    // Also one around the table that the second is in, which an end tag does not reach.
    [InlineData("<a href=1>a<table><a href=2>b</table>c",
        "<body><a href=\"1\">a<a href=\"2\">b</a><table></table></a><a href=\"2\">c</a></body>")]
    // The parts of that table still find it, and so does a hidden input.
    [InlineData("<a href=1>a<table><a href=2>b<tr><td>c</table>d",
        "<body><a href=\"1\">a<a href=\"2\">b</a><table><tbody><tr><td>c</td></tr></tbody></table></a><a href=\"2\">d</a></body>")]
    [InlineData("<a href=1>a<table><a href=2></a><input type=hidden><tr><td>b</table>c",
        "<body><a href=\"1\">a<a href=\"2\"></a><table><input type=\"hidden\"><tbody><tr><td>b</td></tr></tbody></table></a>c</body>")]
    [InlineData("<b>a<table></b><tr><td>b</table>c", "<body><b>a<table><tbody><tr><td>b</td></tr></tbody></table>c</b></body>")]
    [InlineData("<nobr>a<nobr>b</nobr>c", "<body><nobr>a</nobr><nobr>b</nobr>c</body>")]
    public void A_Link_Ends_The_One_Before_It(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>A cell, a caption, an object and a template keep what begins in them, and what is around them out.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<table><tr><td><b>a<td>b</table>c", "<body><table><tbody><tr><td><b>a</b></td><td>b</td></tr></tbody></table>c</body>")]
    [InlineData("<p><b>a</p><table><tr><td>b</table>c",
        "<body><p><b>a</b></p><table><tbody><tr><td>b</td></tr></tbody></table><b>c</b></body>")]
    [InlineData("<font size=2><table><tr><td>a</font><td>b</table>c</font>d",
        "<body><font size=\"2\"><table><tbody><tr><td>a</td><td>b</td></tr></tbody></table>c</font>d</body>")]
    [InlineData("<object><b>a</object>b", "<body><object><b>a</b></object>b</body>")]
    [InlineData("<div><template><i>a</template>b</div>", "<body><div><template><i>a</i></template>b</div></body>")]
    [InlineData("<b><select><option>a</b></select>b", "<body><b><select><option>a</option></select>b</b></body>")]
    [InlineData("<p><b>a</p><table> <tr> <td>b</table>",
        "<body><p><b>a</b></p><table> <tbody><tr> <td>b</td></tr></tbody></table></body>")]
    // One that a table does not take ends in front of it, and goes on behind it.
    [InlineData("<table><b>a<tr><td>b</table>c", "<body><b>a</b><table><tbody><tr><td>b</td></tr></tbody></table><b>c</b></body>")]
    public void A_Cell_Has_Formatting_Of_Its_Own(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>At most three with the same tag go on (the "Noah's Ark clause"), with the same attributes in any order.</summary>
    [Fact(Timeout = 600000)]
    public void Three_Of_The_Same_Tag_Go_On()
    {
        Assert.Equal(
            "<body><p><b><b><b><b><b>a</b></b></b></b></b></p><p><b><b><b>b</b></b></b></p></body>",
            Body("<p><b><b><b><b><b>a<p>b"));
        Assert.EndsWith(
            "<p><font size=\"2\"><font color=\"red\" size=\"1\"><font size=\"1\" color=\"red\"><font color=\"red\" size=\"1\">b</font></font></font></font></p></body>",
            Body("<p><font color=red size=1><font size=2><font color=red size=1><font size=1 color=red><font color=red size=1>a<p>b"));
        // The fourth from the end is no longer in the list, and its end tag closes it, not the one around it.
        Assert.Equal(
            "<body><b id=\"x\"><b><b><b><b>a</b></b></b></b>b</b></body>",
            Body("<b id=x><b><b><b><b>a</b></b></b></b>b"));
    }

    /// <summary>
    /// A page that opens a thousand different fonts and closes none would get a thousand elements in every
    /// paragraph after them. The parser lets a hundred go on.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Page_Cannot_Multiply_Itself_By_Its_Formatting()
    {
        var html = string.Concat(Enumerable.Range(0, 1000).Select(i => $"<p><font size={i}>x"));

        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document;

        var last = document.Body!.LastElementChild!;
        Assert.Equal(1000, document.Body.ChildElementCount);
        Assert.Equal(101, last.Descendants().OfType<DomElement>().Count());
        Assert.Equal("899", last.FirstElementChild!.GetAttribute("size"));
    }

    [Theory(Timeout = 600000)]
    // The context of a fragment is not one of them, whatever its name.
    [InlineData("b", "a<p>b</b>c</p>d", "a<p>bc</p>d")]
    [InlineData("a", "a<a href=x>b</a>c", "a<a href=\"x\">b</a>c")]
    [InlineData("div", "<p><i>a</p>b", "<p><i>a</i></p><i>b</i>")]
    [InlineData("td", "<font>a<p>b</font>c", "<font>a</font><p><font>b</font>c</p>")]
    public void A_Fragment_Begins_Without_Any(string context, string html, string fragment) =>
        Assert.Equal(fragment, HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment(html, context).Fragment));
}
