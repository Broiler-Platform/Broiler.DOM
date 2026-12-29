using System.Diagnostics;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A page takes time in proportion to its length, also when its templates are nested deep in it.
/// </summary>
/// <remarks>
/// Each template that was inserted, and each switch between the page and the contents of a template, used to
/// climb from there to the root: a page of 1 MB took 3.3 s. <c>DomDeepTreeTests</c> has the two causes one by
/// one. The climb allocates nothing, so this goes by time.
/// </remarks>
[CollectionDefinition(nameof(DeepTemplateTests), DisableParallelization = true)]
[Collection(nameof(DeepTemplateTests))]
public sealed class DeepTemplateTests
{
    [Theory(Timeout = 600000)]
    [InlineData("<div><template><p>a</p></template>")]
    [InlineData("<div><template shadowrootmode=open><p>a</p></template>")]
    [InlineData("<template><p>a</p>")]
    public void A_Page_Of_Nested_Templates_Is_Parsed_Like_One_Of_Plain_Elements(string markup)
    {
        // Another program may make a run longer, and none shorter, so the shortest of several counts. It was
        // about a hundred times as long as with plain elements, and is a few times as long at most now.
        var (plainTime, time) = (TimeSpan.MaxValue, TimeSpan.MaxValue);
        for (var run = 0; run < 3 || (run < 6 && time > 20 * plainTime); run++)
        {
            plainTime = Shorter(plainTime, "<div><p>a</p>");
            time = Shorter(time, markup);
        }

        Assert.InRange(time, TimeSpan.Zero, 20 * plainTime);

        static TimeSpan Shorter(TimeSpan before, string markup)
        {
            var html = string.Concat(Enumerable.Repeat(markup, 16_000));
            var start = Stopwatch.GetTimestamp();
            HtmlDocumentParser.ParseDocument(html, null, new HtmlParseOptions(AllowDeclarativeShadowRoots: true));
            var time = Stopwatch.GetElapsedTime(start);
            return time < before ? time : before;
        }
    }
}
