using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A page takes time in proportion to its length, also when its formatting elements do not nest with the blocks
/// that are open in them.
/// </summary>
/// <remarks>
/// An end tag such as <c>&lt;/b&gt;</c> moves up to eight blocks, with all that is open in them. That used to
/// cost as much as there was: a page of 45 KB took 1.7 s. <see cref="FormattingElementTests"/> has the trees.
/// </remarks>
[CollectionDefinition(nameof(MisnestedFormattingTests), DisableParallelization = true)]
[Collection(nameof(MisnestedFormattingTests))]
public sealed class MisnestedFormattingTests
{
    [Theory(Timeout = 600000)]
    [InlineData("<b> 6000*<div> 750*</b>a")]
    [InlineData("<div><template><b> 10000*<div> 1250*</b>a")]
    // What is open between the element and the block is not any more afterwards, or goes around it as a copy.
    [InlineData("<b> 5000*<span><div> 600*</b>")]
    [InlineData("<i><u><b> 5000*<div> 600*</b>a</u>a</i>a")]
    [InlineData("5000*<template> <i><u><b> 5000*<div> 600*</b>a</u>a</i>a")]
    [InlineData("<b><span><div></b> 20000*<x> 20000*</span>")]
    // New ones, deeper and deeper.
    [InlineData("20000*<div><b><p>a</b></p>")]
    [InlineData("40000*<div><a>")]
    // Text looks for elements to open again, and finds one that is open far away.
    [InlineData("<b> 40000*<div>a")]
    // Many children, which are all in the copy then.
    [InlineData("<b><div> 100000*a<br> </b>")]
    [InlineData("10000*<template> <b><div> 10000*<u>a</u> </b>")]
    public void A_Page_Is_Parsed_Like_One_Of_Plain_Elements(string parts) =>
        AssertTakesNoLonger(parts, static () => new DomDocument());

    /// <summary>
    /// Who listens must not find the id of an element that has left its place and is not in the next one yet. So
    /// all that is in a block left the id index with it, and came back, as long as somebody did.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("20000*<div><b><p>a</b></p>", "Mutated")]
    [InlineData("20000*<div><b><p>a</b></p>", "Removing")]
    [InlineData("<b> 6000*<div> 750*</b>a", "Mutated")]
    [InlineData("<b> 6000*<div> 750*</b>a", "Removing")]
    public void So_Is_One_In_A_Document_That_Somebody_Listens_To(string parts, string what) =>
        AssertTakesNoLonger(parts, () =>
        {
            var document = new DomDocument();
            if (what == "Mutated")
                document.Mutated += static _ => { };
            else
                document.Removing += static _ => { };
            return document;
        });

    private static void AssertTakesNoLonger(string parts, Func<DomDocument> create)
    {
        var html = string.Concat(parts.Split(' ').Select(static part =>
            part.IndexOf('*') is var end and > 0
                ? string.Concat(Enumerable.Repeat(part[(end + 1)..], int.Parse(part[..end], CultureInfo.InvariantCulture)))
                : part));
        var plain = string.Concat(Enumerable.Repeat("<div>a", html.Length / 6));

        // Another program may make a run longer, and none shorter, so the shortest of several counts. Most of these
        // took at least sixty times as long as plain elements, and all take a few times as long at most now.
        var (plainTime, time) = (TimeSpan.MaxValue, TimeSpan.MaxValue);
        for (var run = 0; run < 3 || (run < 6 && time > 20 * plainTime); run++)
        {
            plainTime = Shorter(plainTime, plain);
            time = Shorter(time, html);
        }

        Assert.InRange(time, TimeSpan.Zero, 20 * plainTime);

        TimeSpan Shorter(TimeSpan before, string html)
        {
            var document = create();
            var start = Stopwatch.GetTimestamp();
            HtmlDocumentParser.ParseDocument(html, document);
            var time = Stopwatch.GetElapsedTime(start);
            return time < before ? time : before;
        }
    }
}
