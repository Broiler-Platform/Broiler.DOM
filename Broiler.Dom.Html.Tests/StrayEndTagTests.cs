using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// An end tag closes an element only where the "in body" insertion mode (HTML §13.2.6.4.7) lets it:
/// its element must be open and in the scope its rule names, and an end tag with no rule of its own
/// does not reach past a special element. Anything else is ignored — except <c>&lt;/p&gt;</c>, which
/// stands for an empty paragraph, and <c>&lt;/br&gt;</c>, which is a line break.
/// </summary>
/// <remarks>
/// The tree builder used to pop elements until one had the end tag's name, so an end tag that matched
/// nothing emptied the stack down to the body: a single stray <c>&lt;/span&gt;</c> closed every
/// container it was in, and the rest of the page rendered outside them. Each expected tree here is the
/// one a browser builds.
/// </remarks>
public sealed class StrayEndTagTests
{
    private static string Body(string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document.Body!);

    [Theory(Timeout = 600000)]
    // Any other end tag, matching nothing: ignored.
    [InlineData("<div>a</span>b</div>c", "<body><div>ab</div>c</body>")]
    [InlineData("a</div>b", "<body>ab</body>")]
    [InlineData("<div>a</td>b</div>", "<body><div>ab</div></body>")]
    // A stray </p> stands for an empty paragraph where it is.
    [InlineData("<div><span>a</p>b</span>c</div>d", "<body><div><span>a<p></p>b</span>c</div>d</body>")]
    [InlineData("<p>a<div>b</p>c</div>", "<body><p>a</p><div>b<p></p>c</div></body>")]
    // "</br>" is a line break.
    [InlineData("a</br>b", "<body>a<br>b</body>")]
    public void An_End_Tag_That_Matches_Nothing_Closes_Nothing(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    // A block's end tag does not reach its element past a table cell.
    [InlineData("<div><table><tr><td>x</div>y</td></tr></table>z</div>",
        "<body><div><table><tbody><tr><td>xy</td></tr></tbody></table>z</div></body>")]
    // An end tag with no rule of its own does not reach past a special element.
    [InlineData("<span><div>x</span>y</div>z", "<body><span><div>xy</div>z</span></body>")]
    [InlineData("<x><address></x>a", "<body><x><address>a</address></x></body>")]
    [InlineData("<div><svg><g></path></g></svg>x</div>", "<body><div><svg><g></g></svg>x</div></body>")]
    // A list item's end tag does not reach past a nested list.
    [InlineData("<ul><li>a<ol><li>b</li></ol></li>c</ul>", "<body><ul><li>a<ol><li>b</li></ol></li>c</ul></body>")]
    [InlineData("<ul><li>a<ul></li>b", "<body><ul><li>a<ul>b</ul></li></ul></body>")]
    [InlineData("<ul><li>a<ol></li>b", "<body><ul><li>a<ol>b</ol></li></ul></body>")]
    [InlineData("<li>a<ul><li>b</ul>c", "<body><li>a<ul><li>b</li></ul>c</li></body>")]
    public void An_End_Tag_Does_Not_Reach_Past_Its_Scope(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    // A heading's end tag closes whichever heading is open.
    [InlineData("<div><h1>x</h2>y</div>", "<body><div><h1>x</h1>y</div></body>")]
    [InlineData("<h1>a<div><h2>b</h1>c", "<body><h1>a<div><h2>b</h2>c</div></h1></body>")]
    // What matched before still closes as before.
    [InlineData("<ul><li>a<li>b</ul>c", "<body><ul><li>a</li><li>b</li></ul>c</body>")]
    [InlineData("<div><span>a</div>b", "<body><div><span>a</span></div>b</body>")]
    [InlineData("<table><tr><td>a</table>b", "<body><table><tbody><tr><td>a</td></tr></tbody></table>b</body>")]
    [InlineData("<svg><g><path></path></g></svg>x", "<body><svg><g><path></path></g></svg>x</body>")]
    public void An_End_Tag_In_Reach_Closes_Its_Element(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>The end tag of a form leaves open what is still open in it. A form in a form is ignored.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<form>a<form>b</form>c", "<body><form>ab</form>c</body>")]
    [InlineData("<form>a</form><form>b</form>", "<body><form>a</form><form>b</form></body>")]
    [InlineData("<form><div>a</form>b</div>c", "<body><form><div>ab</div></form>c</body>")]
    [InlineData("<div><form>a</div>b</form>c", "<body><div><form>a</form></div>bc</body>")]
    [InlineData("<form><table><tr><td>a</form></table>b", "<body><form><table><tbody><tr><td>a</td></tr></tbody></table>b</form></body>")]
    [InlineData("<div><template><form>a</template><form>b</form></div>", "<body><div><template><form>a</form></template><form>b</form></div></body>")]
    [InlineData("<form><template><form>a</form></template></form>", "<body><form><template><form>a</form></template></form></body>")]
    // The end tag in the cell leaves the first form open. The last one is that of the second form, which is in the table.
    [InlineData("<form><table><tr><td></form></table><table><form></table></form>a",
        "<body><form><table><tbody><tr><td></td></tr></tbody></table><table><form></form></table>a</form></body>")]
    public void A_Form_Ends_With_Its_End_Tag_Only(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>
    /// An element can be open without its start tag having just been read, and one can end in the middle of
    /// others that stay open. The tags after it still find each element that is open, and only those.
    /// </summary>
    [Theory(Timeout = 600000)]
    // Opened again after its block.
    [InlineData("<div><nobr>a</div><nobr>b", "<body><div><nobr>a</nobr></div><nobr></nobr><nobr>b</nobr></body>")]
    // Opened for a cell that is not in a row.
    [InlineData("<table><td>a</tr><td>b</tbody><td>c</table>d",
        "<body><table><tbody><tr><td>a</td></tr><tr><td>b</td></tr></tbody><tbody><tr><td>c</td></tr></tbody></table>d</body>")]
    // The form ends around the block, and so does the link.
    [InlineData("<form><div><p>a</form>b<p>c</div>d", "<body><form><div><p>a</p>b<p>c</p></div></form>d</body>")]
    [InlineData("<a href=1><div><a href=2>a</div>b</a>c",
        "<body><a href=\"1\"></a><div><a href=\"1\"></a><a href=\"2\">a</a></div><a href=\"2\">b</a>c</body>")]
    // What is open in the form is in the list item, and in the SVG, that the form was in.
    [InlineData("<ul><li><form><span>a</form><li>b</ul>c", "<body><ul><li><form><span>a</span></form></li><li>b</li></ul>c</body>")]
    [InlineData("<svg><foreignObject><form><svg></form></foreignObject>a</svg>b",
        "<body><svg><foreignObject><form><svg></svg></form></foreignObject>a</svg>b</body>")]
    // One of the name in a drawing is not HTML.
    [InlineData("<svg><p></p></svg><li>a<svg><li></svg><li>b", "<body><svg></svg><p></p><li>a<svg></svg></li><li></li><li>b</li></body>")]
    public void A_Tag_Finds_The_Elements_That_Are_Open(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>U+10400 is a capital letter outside of ASCII. The start tag and the end tag still mean one name.</summary>
    [Fact(Timeout = 600000)]
    public void An_End_Tag_Matches_In_Any_Case()
    {
        var body = HtmlDocumentParser.ParseDocument("<DIV>a</div>b<x\U00010400>c</X\U00010400>d").Document.Body!;

        Assert.Equal(["a", "b", "c", "d"], body.ChildNodes.Select(static node => node.TextContent));
        Assert.Equal(2, body.ChildElementCount);
    }

    /// <summary>
    /// For every tag that matched nothing, all open elements were gone through, and their names collected for
    /// the message of an error that nobody had asked for: 130 MB for a page of 30 KB.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("", "<div>", "</section>")]
    [InlineData("", "<span>", "</unknown>")]
    [InlineData("", "<div>", "</h1>")]
    [InlineData("<section><table><tr><td>", "<span>", "</section>")]
    [InlineData("<svg>", "<g>", "</path>")]
    public void Tags_That_Match_Nothing_Cost_No_Memory(string start, string nested, string stray)
    {
        const int count = 2000;
        var html = start + string.Concat(Enumerable.Repeat(nested, count)) + string.Concat(Enumerable.Repeat(stray, count));
        HtmlDocumentParser.ParseDocument(start + nested + stray);

        var before = GC.GetAllocatedBytesForCurrentThread();
        HtmlDocumentParser.ParseDocument(html);

        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 10_000_000);
    }

    [Fact(Timeout = 600000)]
    public void A_Stray_Paragraph_End_Tag_Before_The_Body_Is_Ignored() =>
        Assert.Equal("<body><p>x</p></body>", Body("</p><p>x</p>"));

    [Fact(Timeout = 600000)]
    public void A_Template_Closes_By_Name_And_A_Stray_One_Is_Ignored()
    {
        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE html><template><div>x</template>y</template>z").Document;

        var template = Assert.IsType<DomElement>(document.Head!.FirstChild);
        Assert.Equal("template", template.LocalName);
        Assert.Equal("<div>x</div>", HtmlSerializer.Serialize(template.TemplateContents!));
        Assert.Equal("<body>yz</body>", HtmlSerializer.Serialize(document.Body!));
    }

    /// <summary>
    /// The fragment parsing algorithm (§13.4) never puts the context element on the stack, so the
    /// context's own end tag in the input matches nothing. This builder does put it there; end tags must
    /// not reach it, or what follows is lost.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("div", "a</div>b", "ab")]
    [InlineData("td", "<span>a</td>b</span>", "<span>ab</span>")]
    [InlineData("ul", "<li>a</ul>b", "<li>ab</li>")]
    [InlineData("div", "<p>a</div>b</p>c", "<p>ab</p>c")]
    public void A_Fragments_End_Tags_Do_Not_Close_Its_Context(string context, string html, string fragment)
    {
        var result = HtmlDocumentParser.ParseFragment(html, context).Fragment;

        Assert.Equal(fragment, string.Concat(result.ChildNodes.Select(static node => HtmlSerializer.Serialize(node))));
    }
}
