using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// HTML lets a page leave out many end tags, and a few start tags: the next start tag then ends what is
/// open and opens what is missing, by the rules of the "in body" insertion mode (HTML §13.2.6.4.7) and of
/// the modes for tables (§13.2.6.4.9 to §13.2.6.4.15).
/// </summary>
/// <remarks>
/// A start tag used to close the current node only. A row has to end a cell and a row, so each one went
/// into the row before it, and a list item with a paragraph in it kept the next one.
/// Each expected tree here is the one that browsers build.
/// </remarks>
public sealed class UnclosedElementTests
{
    private static string Body(string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document.Body!);

    private static string Fragment(string context, string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment(html, context).Fragment);

    [Theory(Timeout = 600000)]
    [InlineData("<table><tr><td>a<td>b<tr><td>c<td>d</table>e",
        "<body><table><tbody><tr><td>a</td><td>b</td></tr><tr><td>c</td><td>d</td></tr></tbody></table>e</body>")]
    [InlineData("<table><tr><th>a<td><p>b<tr><td><div><b>c</b><tr><td>d</table>",
        "<body><table><tbody><tr><th>a</th><td><p>b</p></td></tr><tr><td><div><b>c</b></div></td></tr><tr><td>d</td></tr></tbody></table></body>")]
    [InlineData("<table><thead><tr><th>a<tbody><tr><td>b<tfoot><tr><td>c</table>",
        "<body><table><thead><tr><th>a</th></tr></thead><tbody><tr><td>b</td></tr></tbody><tfoot><tr><td>c</td></tr></tfoot></table></body>")]
    [InlineData("<table><caption>a<colgroup><col><col><tr><td>b</table>",
        "<body><table><caption>a</caption><colgroup><col><col></colgroup><tbody><tr><td>b</td></tr></tbody></table></body>")]
    // A row ends the cell of its own table, and not the one that the table is in.
    [InlineData("<table><tr><td><table><tr><td>a<tr><td>b</table>c<tr><td>d</table>",
        "<body><table><tbody><tr><td><table><tbody><tr><td>a</td></tr><tr><td>b</td></tr></tbody></table>c</td></tr><tr><td>d</td></tr></tbody></table></body>")]
    public void A_Table_Part_Ends_The_Ones_Before_It(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("<table><td>a<td>b<tr><td>c</table>",
        "<body><table><tbody><tr><td>a</td><td>b</td></tr><tr><td>c</td></tr></tbody></table></body>")]
    [InlineData("<table><tbody><th>a</table>", "<body><table><tbody><tr><th>a</th></tr></tbody></table></body>")]
    [InlineData("<table><col><col><thead><td>a</table>",
        "<body><table><colgroup><col><col></colgroup><thead><tr><td>a</td></tr></thead></table></body>")]
    public void A_Table_Gets_The_Rows_And_Groups_That_The_Page_Leaves_Out(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("<ul><li>a<li>b</ul>", "<body><ul><li>a</li><li>b</li></ul></body>")]
    [InlineData("<ul><li><p>a<li><div><span>b<li>c</ul>d",
        "<body><ul><li><p>a</p></li><li><div><span>b</span></div></li><li>c</li></ul>d</body>")]
    [InlineData("<ol><li>a<ul><li>b<li>c</ul><li>d</ol>", "<body><ol><li>a<ul><li>b</li><li>c</li></ul></li><li>d</li></ol></body>")]
    [InlineData("<dl><dt>a<dd><p>b<dt>c<dd>d</dl>", "<body><dl><dt>a</dt><dd><p>b</p></dd><dt>c</dt><dd>d</dd></dl></body>")]
    // A block around the last item keeps it open.
    [InlineData("<ul><li><section>a<li>b</ul>", "<body><ul><li><section>a<li>b</li></section></li></ul></body>")]
    public void A_List_Item_Ends_The_One_Before_It(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("<p>a<p>b", "<body><p>a</p><p>b</p></body>")]
    [InlineData("<p><span>a<p>b", "<body><p><span>a</span></p><p>b</p></body>")]
    [InlineData("<p>a<center>b</center>c", "<body><p>a</p><center>b</center>c</body>")]
    [InlineData("<p>a<table><tr><td>b</table>", "<body><p>a</p><table><tbody><tr><td>b</td></tr></tbody></table></body>")]
    // Only up to the button, the cell or the object that the block is in.
    [InlineData("<p>a<button><div>b</div></button>c", "<body><p>a<button><div>b</div></button>c</p></body>")]
    [InlineData("<h1>a<h2>b</h2>", "<body><h1>a</h1><h2>b</h2></body>")]
    [InlineData("<div><h1>a<span><h2>b</h2>", "<body><div><h1>a<span><h2>b</h2></span></h1></div></body>")]
    public void A_Block_Ends_A_Paragraph_And_A_Heading_Another(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>In quirks mode a table does not end a paragraph, and takes its alignment, for one.</summary>
    [Fact(Timeout = 600000)]
    public void A_Table_Stays_In_A_Paragraph_In_Quirks_Mode()
    {
        var body = HtmlDocumentParser.ParseDocument("<p align=center>a<table><tr><td>b</table>c").Document.Body!;

        Assert.Equal(
            "<body><p align=\"center\">a<table><tbody><tr><td>b</td></tr></tbody></table>c</p></body>",
            HtmlSerializer.Serialize(body));
        Assert.Equal("<p>a</p><table></table>", Fragment("div", "<p>a<table>"));
    }

    [Theory(Timeout = 600000)]
    [InlineData("<select><optgroup label=a><option>b<option>c<optgroup label=d><option>e</select>f",
        "<body><select><optgroup label=\"a\"><option>b</option><option>c</option></optgroup><optgroup label=\"d\"><option>e</option></optgroup></select>f</body>")]
    [InlineData("<select><option>a<hr><option>b</select>", "<body><select><option>a</option><hr><option>b</option></select></body>")]
    [InlineData("<select><option>a<input>b", "<body><select><option>a</option></select><input>b</body>")]
    [InlineData("<select><option>a<select>b", "<body><select><option>a</option></select>b</body>")]
    [InlineData("<select><div>a</select>b", "<body><select><div>a</div></select>b</body>")]
    [InlineData("<button>a<button>b</button>c", "<body><button>a</button><button>b</button>c</body>")]
    [InlineData("<ruby>a<rt>b<rt>c</ruby>d", "<body><ruby>a<rt>b</rt><rt>c</rt></ruby>d</body>")]
    [InlineData("<ruby><rb>a<rb>b<rt>c<rtc><rt>d<rp>e<rb>f</ruby>",
        "<body><ruby><rb>a</rb><rb>b</rb><rt>c</rt><rtc><rt>d</rt><rp>e</rp></rtc><rb>f</rb></ruby></body>")]
    public void An_Option_A_Control_Or_A_Ruby_Text_Ends_The_One_Before_It(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    // Old pages have a form between the table and its rows. It is empty, and the rows stay in the table.
    [InlineData("<table><form action=x><tr><td>a</td></tr></form></table>b",
        "<body><table><form action=\"x\"></form><tbody><tr><td>a</td></tr></tbody></table>b</body>")]
    [InlineData("<table><tr><form><td>a<td>b</form></table>",
        "<body><table><tbody><tr><form></form><td>a</td><td>b</td></tr></tbody></table></body>")]
    [InlineData("<table><p>a<form>b<tr><td>c</table>",
        "<body><p>a<form></form>b</p><table><tbody><tr><td>c</td></tr></tbody></table></body>")]
    [InlineData("<table><form>a<tr><td>b</table>", "<body>a<table><form></form><tbody><tr><td>b</td></tr></tbody></table></body>")]
    [InlineData("<table><input type=HIDDEN><tr><td>a</table>",
        "<body><table><input type=\"HIDDEN\"><tbody><tr><td>a</td></tr></tbody></table></body>")]
    // What a table does not take goes in front of it, and ends with the next part.
    [InlineData("a<table>b<tr><td>c</table>d", "<body>ab<table><tbody><tr><td>c</td></tr></tbody></table>d</body>")]
    [InlineData("<table><div>a<tr><td>b</table>", "<body><div>a</div><table><tbody><tr><td>b</td></tr></tbody></table></body>")]
    [InlineData("<table><tr>&nbsp;<td>a</table>", "<body>&#160;<table><tbody><tr><td>a</td></tr></tbody></table></body>")]
    [InlineData("<table><colgroup>a<tr><td>b</table>", "<body>a<table><colgroup></colgroup><tbody><tr><td>b</td></tr></tbody></table></body>")]
    // A table between the rows of another ends that one.
    [InlineData("<table><tr><table><tr><td>a</table>",
        "<body><table><tbody><tr></tr></tbody></table><table><tbody><tr><td>a</td></tr></tbody></table></body>")]
    public void Other_Content_Between_The_Parts_Of_A_Table_Does_Not_Take_Its_Rows(string html, string body) =>
        Assert.Equal(body, Body(html));

    /// <summary>In a caption the rules of the body apply, and what is in a template is in no table around that.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<table><caption>a<table><tr><td>b</table>c<tr><td>d</table>e",
        "<body><table><caption>a<table><tbody><tr><td>b</td></tr></tbody></table>c</caption><tbody><tr><td>d</td></tr></tbody></table>e</body>")]
    [InlineData("<table><tr><td><template><tr><table><td>a</template>b</table>c",
        "<body><table><tbody><tr><td><template><tr><td>a</td></tr></template>b</td></tr></tbody></table>c</body>")]
    // An SVG element that is only called tr is no row.
    [InlineData("<svg><tr><foreignObject><form>a</form>b</foreignObject></tr></svg>c",
        "<body><svg><tr><foreignObject><form>a</form>b</foreignObject></tr></svg>c</body>")]
    public void The_Nearest_Part_Of_A_Table_Decides_What_A_Table_Or_A_Form_Does(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("<div><tr><td>a</td></tr>b</div>", "<body><div>ab</div></body>")]
    [InlineData("<p><tbody><caption>a<col>b", "<body><p>ab</p></body>")]
    [InlineData("<template><div><tr><td>a</div>b</template>", "<body><template><div>a</div>b</template></body>")]
    public void A_Table_Part_Outside_Of_A_Table_Is_Ignored(string html, string body) =>
        Assert.Equal(body, Body("<body>" + html));

    [Theory(Timeout = 600000)]
    [InlineData("<template><tr><td>a<td>b<tr><td>c</template>", "<body><template><tr><td>a</td><td>b</td></tr><tr><td>c</td></tr></template></body>")]
    [InlineData("<template><td>a<td>b</template>", "<body><template><td>a</td><td>b</td></template></body>")]
    [InlineData("<template><col><col></template>", "<body><template><col><col></template></body>")]
    public void A_Template_Takes_Table_Parts_As_They_Are(string html, string body) =>
        Assert.Equal(body, Body("<body>" + html));

    /// <summary>
    /// The context of a fragment is not one of the open elements (HTML §13.4), so nothing in the markup
    /// ends it. It takes the parts of a table that it could hold itself.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("p", "a<div>b</div>c", "a<div>b</div>c")]
    [InlineData("li", "a<li>b<li>c", "a<li>b</li><li>c</li>")]
    [InlineData("option", "a<option>b<option>c", "a<option>b</option><option>c</option>")]
    [InlineData("h1", "a<h2>b</h2>", "a<h2>b</h2>")]
    [InlineData("table", "<tr><td>a<tr><td>b", "<tbody><tr><td>a</td></tr><tr><td>b</td></tr></tbody>")]
    [InlineData("table", "<tr><td>a</td></tr><table><tr><td>b", "<tbody><tr><td>a</td></tr><tr><td>b</td></tr></tbody>")]
    [InlineData("tbody", "<tr><td>a<tr><td>b<tbody>", "<tr><td>a</td></tr><tr><td>b</td></tr>")]
    [InlineData("tr", "<td>a<td>b", "<td>a</td><td>b</td>")]
    [InlineData("tr", "<table><td>a", "<td>a</td>")]
    [InlineData("td", "a<td>b<tr>c", "abc")]
    [InlineData("div", "<tr><td>a</td></tr>", "a")]
    [InlineData("colgroup", "<col>a<col>", "<col><col>")]
    [InlineData("form", "a<form>b</form>c", "abc")]
    // The Standard ignores an input here. Chromium 158 still takes it.
    [InlineData("select", "<option>a<input>b", "<option>ab</option>")]
    public void A_Fragments_Start_Tags_Do_Not_Close_Its_Context(string context, string html, string fragment) =>
        Assert.Equal(fragment, Fragment(context, html));
}
