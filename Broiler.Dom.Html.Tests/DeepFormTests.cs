using System.Diagnostics;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>The controls of a form are found in time in proportion to the page, however deeply they are nested.</summary>
/// <remarks>
/// A query asked each control for its form. Each climbed to it, or to the root of the tree, and outside of a document it
/// looked through all of the tree for a form that it named. One query for 16,000 controls, nested in each other in a page
/// of 200 KB, took 1 to 3 s. None of that allocates, so this goes by time.
/// </remarks>
[CollectionDefinition(nameof(DeepFormTests), DisableParallelization = true)]
[Collection(nameof(DeepFormTests))]
public sealed class DeepFormTests
{
    private const int Count = 16_000;

    [Theory(Timeout = 600000)]
    [InlineData("<form>")]
    // The form is empty, and the controls belong to it all the same.
    [InlineData("<table><form><tr><td>")]
    public void The_Controls_Of_A_Form_Are_Found(string start) =>
        AssertTakesAsLongAsWithAnIndex(Nested(start), ControlsOfFirstForm);

    [Theory(Timeout = 600000)]
    [InlineData("<form>")]
    [InlineData("<table><form><tr><td>")]
    public void The_Radios_Of_A_Group_Are_Found(string start) =>
        AssertTakesAsLongAsWithAnIndex(Nested(start), static tree =>
            HtmlFormQueries.GetRadioGroupElements(Elements(tree).First(HtmlFormQueries.IsRadioInput)).Count);

    [Theory(Timeout = 600000)]
    [InlineData("<form>")]
    [InlineData("<table><form><tr><td>")]
    public void Only_The_Last_Checked_Radio_Of_A_Group_Stays_Checked(string start) =>
        AssertTakesAsLongAsWithAnIndex(Nested(start), static tree =>
        {
            var state = new HtmlFormState();
            state.EnforceRadioGroupExclusivity(((DomDocument)tree).Body!);
            return Elements(tree).Count(state.IsCheckedDirty) + 1;
        });

    [Fact(Timeout = 600000)]
    public void Controls_In_A_Copy_Find_The_Form_They_Name()
    {
        var copy = new DomDocument();
        copy.AppendChild(copy.ImportNode(NestedAndNaming().DocumentElement!, deep: true));

        AssertTakesAsLongAsWithAnIndex(copy, ControlsOfFirstForm);
    }

    [Fact(Timeout = 600000)]
    public void Controls_In_A_Fragment_Find_The_Form_They_Name() =>
        AssertTakesAsLongAsWithAnIndex(
            HtmlDocumentParser.ParseFragment(Times("<input form=f>") + "<form id=f></form>", "div").Fragment, ControlsOfFirstForm);

    private static string Times(string markup) => string.Concat(Enumerable.Repeat(markup, Count));

    private static DomDocument Nested(string start) =>
        HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + start + Times("<div><input type=radio name=r checked>")).Document;

    private static DomDocument NestedAndNaming() =>
        HtmlDocumentParser.ParseDocument("<!DOCTYPE html><form id=f></form>" + Times("<div><input type=radio name=r checked form=f>")).Document;

    private static IEnumerable<DomElement> Elements(DomNode tree) => tree.Descendants().OfType<DomElement>();

    private static int ControlsOfFirstForm(DomNode tree) =>
        HtmlFormQueries.GetFormElements(Elements(tree).First(static element => element.LocalName == "form")).Count;

    // The controls of a parsed document that name their form find it by the index of the ids, at any depth. Another program
    // may make a run longer, and none shorter, so the shortest of several counts. The others took more than a hundred times
    // as long, and take up to three times as long now.
    private static void AssertTakesAsLongAsWithAnIndex(DomNode tree, Func<DomNode, int> query)
    {
        var indexed = NestedAndNaming();
        var (indexedTime, time) = (TimeSpan.MaxValue, TimeSpan.MaxValue);
        for (var run = 0; run < 3 || (run < 6 && time > 20 * indexedTime); run++)
        {
            indexedTime = Shorter(indexedTime, indexed);
            time = Shorter(time, tree);
        }

        Assert.InRange(time, TimeSpan.Zero, 20 * indexedTime);

        TimeSpan Shorter(TimeSpan before, DomNode tree)
        {
            var begin = Stopwatch.GetTimestamp();
            var count = query(tree);
            var time = Stopwatch.GetElapsedTime(begin);
            Assert.Equal(Count, count);
            return time < before ? time : before;
        }
    }
}
