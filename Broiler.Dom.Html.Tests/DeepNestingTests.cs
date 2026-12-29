using System.Diagnostics;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A tag costs the same however many elements are open, so that a page takes time in proportion to its length, also
/// when everything in it is nested.
/// </summary>
/// <remarks>
/// Most tags look for an open element, up to one that they do not reach past. For that the parser went through
/// everything that is open in between, with every tag again: 80 KB of nested divs in a button in a paragraph took 1.2 s,
/// and 380 KB of nested hidden inputs 2.8 s. The search allocates nothing, so this goes by time.
/// </remarks>
[CollectionDefinition(nameof(DeepNestingTests), DisableParallelization = true)]
[Collection(nameof(DeepNestingTests))]
public sealed class DeepNestingTests
{
    private const int Count = 32_000;

    /// <summary>What these start tags do depends on the nearest table, part of a table or template that is open.</summary>
    [Theory(Timeout = 600000)]
    // No table is open.
    [InlineData("", "<div><table></table>")]
    [InlineData("", "<div><input type=hidden>")]
    [InlineData("", "<div><form></form>")]
    [InlineData("", "<div><tr>")]
    // One is, at the top of the page. It takes no <div>, so these go in front of it, but it stays open.
    [InlineData("<table>", "<div><input type=hidden>")]
    [InlineData("<table>", "<div><form></form>")]
    // Everything is in one cell.
    [InlineData("<table><td>", "<div><table></table>")]
    // A template takes a row only between others, and a table in its row ends none outside of it.
    [InlineData("<template><div>", "<div><td>")]
    [InlineData("<table><td><template><tr>", "<div><table>")]
    public void A_Tag_Finds_The_Table_It_Is_In(string start, string nested) =>
        AssertParsedLikePlainElements(start, nested);

    /// <summary>A start tag that ends another element, or opens differently in one, looks for that element.</summary>
    [Theory(Timeout = 600000)]
    // The paragraph is open, but the button keeps every block from ending it.
    [InlineData("<p><button>", "<div>", "")]
    [InlineData("<button><table><td>", "<div>", "<button></button>")]
    [InlineData("<li><ul>", "<div>", "<li></li>")]
    [InlineData("<select><object>", "<div><input>", "")]
    // The select and the ruby are found, and stay open for the next tag to find them.
    [InlineData("<select>", "<div><option>", "")]
    [InlineData("<select>", "<div><hr>", "")]
    [InlineData("<ruby>", "<span><rt>", "")]
    public void A_Start_Tag_Finds_The_Element_It_Ends(string start, string nested, string repeated) =>
        AssertParsedLikePlainElements(start, nested, repeated);

    /// <summary>An end tag looks for its element, which can be open out of its reach.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<div><table><td>", "<span>", "</div>")]
    [InlineData("<h1><table><td>", "<span>", "</h2>")]
    [InlineData("<table><td><table>", "<div></td>", "")]
    [InlineData("<x><div>", "<span>", "</x>")]
    [InlineData("<b><select>", "<span>", "</b>")]
    // In an SVG it looks only among the elements of that.
    [InlineData("<svg>", "<g>", "</path>")]
    [InlineData("<svg><path><foreignObject><p><svg>", "<g>", "</path>")]
    public void An_End_Tag_Finds_Its_Element(string start, string nested, string repeated) =>
        AssertParsedLikePlainElements(start, nested, repeated);

    /// <summary>A control belongs to the form that is open, and has to know whether another one is around it.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<form>", "<div><input>", "")]
    [InlineData("<form>", "<div>", "<input>")]
    [InlineData("<form>", "<fieldset>", "")]
    // The form is empty, and none is around the controls.
    [InlineData("<table><form><tr><td>", "<div><input>", "")]
    // One is, which has ended.
    [InlineData("<form><div></form><table><form><tr><td>", "<div><input>", "")]
    public void A_Control_Knows_The_Form_Around_It(string start, string nested, string repeated) =>
        AssertParsedLikePlainElements(start, nested, repeated);

    /// <summary>The report of an error names the element that is in the way, and the one that is out of reach.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<div><table><td>", "<span>", "</div>")]
    [InlineData("<b><select>", "<span>", "</b>")]
    [InlineData("<svg>", "<g>", "<foreignObject><svg><p></p></foreignObject>")]
    public void An_Error_Is_Reported_Like_Any_Other(string start, string nested, string repeated) =>
        AssertParsedLikePlainElements(start, nested, repeated, plain: ("<div>", "<p></x></p>"), new HtmlParseOptions { ReportParseErrors = true });

    private static void AssertParsedLikePlainElements(string start, string nested, string repeated = "") =>
        AssertParsedLikePlainElements(start, nested, repeated, plain: ("<div>", "<p></p>"), options: null);

    // Another program may make a run longer, and none shorter, so the shortest of several counts. Each page took 60 to
    // 1,000 times as long as plain elements at the same depth, and takes a few times as long at most now.
    private static void AssertParsedLikePlainElements(string start, string nested, string repeated, (string Nested, string Repeated) plain, HtmlParseOptions? options)
    {
        var html = start + Times(nested) + Times(repeated);
        var plainHtml = Times(plain.Nested) + Times(plain.Repeated);
        var (plainTime, time) = (TimeSpan.MaxValue, TimeSpan.MaxValue);
        for (var run = 0; run < 3 || (run < 6 && time > 20 * plainTime); run++)
        {
            plainTime = Shorter(plainTime, plainHtml);
            time = Shorter(time, html);
        }

        Assert.InRange(time, TimeSpan.Zero, 20 * plainTime);

        static string Times(string markup) => string.Concat(Enumerable.Repeat(markup, Count));

        TimeSpan Shorter(TimeSpan before, string page)
        {
            var begin = Stopwatch.GetTimestamp();
            HtmlDocumentParser.ParseDocument(page, null, options);
            var time = Stopwatch.GetElapsedTime(begin);
            return time < before ? time : before;
        }
    }
}
