using System.Diagnostics;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A page takes time in proportion to its length, also when tables, forms and hidden inputs are nested deep in it.
/// </summary>
/// <remarks>
/// What each of these start tags does depends on the nearest table, part of a table or template that is open. To find
/// it, the parser went through everything that is nested in that, and through all open elements when there was none:
/// 380 KB of hidden inputs took 2.8 s. The search allocates nothing, so this goes by time.
/// </remarks>
[CollectionDefinition(nameof(DeepTableTests), DisableParallelization = true)]
[Collection(nameof(DeepTableTests))]
public sealed class DeepTableTests
{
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
    public void A_Page_Of_Nested_Tables_And_Forms_Is_Parsed_Like_One_Of_Plain_Elements(string start, string markup)
    {
        // Another program may make a run longer, and none shorter, so the shortest of several counts. It was 60 to
        // 300 times as long as with plain elements, and is a few times as long at most now.
        var (plainTime, time) = (TimeSpan.MaxValue, TimeSpan.MaxValue);
        for (var run = 0; run < 3 || (run < 6 && time > 20 * plainTime); run++)
        {
            plainTime = Shorter(plainTime, "", "<div><p></p>");
            time = Shorter(time, start, markup);
        }

        Assert.InRange(time, TimeSpan.Zero, 20 * plainTime);

        static TimeSpan Shorter(TimeSpan before, string start, string markup)
        {
            var html = start + string.Concat(Enumerable.Repeat(markup, 32_000));
            var begin = Stopwatch.GetTimestamp();
            HtmlDocumentParser.ParseDocument(html);
            var time = Stopwatch.GetElapsedTime(begin);
            return time < before ? time : before;
        }
    }
}
