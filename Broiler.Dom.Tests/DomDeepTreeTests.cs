// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;

namespace Broiler.Dom.Tests;

/// <summary>
/// What is deep in a tree does not pay for all of its ancestors. A page can nest its elements as deep as it
/// likes, and would take time in the square of its length otherwise.
/// </summary>
/// <remarks>
/// Climbing to the root allocates nothing, so these tests go by time: they compare with plain elements in the
/// same place. Each of them took several hundred times as long as those, and takes about as long now.
/// </remarks>
[CollectionDefinition(nameof(DomDeepTreeTests), DisableParallelization = true)]
[Collection(nameof(DomDeepTreeTests))]
public sealed class DomDeepTreeTests
{
    private const int Depth = 10_000;

    private readonly DomDocument _document = new();
    private readonly DomElement _deepest;

    public DomDeepTreeTests()
    {
        _deepest = (DomElement)_document.AppendChild(_document.CreateElement("html"));
        for (var i = 0; i < Depth; i++)
            _deepest = (DomElement)_deepest.AppendChild(_document.CreateElement("div"));
    }

    /// <summary>
    /// The check that a node does not go into itself climbed to the root for every element that can have
    /// something in it besides children, although nothing was.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("template")]
    [InlineData("shadow host")]
    public void An_Element_With_An_Empty_Fragment_Is_Inserted_Like_Any_Other(string what)
    {
        AssertTakesNoLonger(
            () => InsertAll(() => _document.CreateElement("div")),
            () => InsertAll(() =>
            {
                var element = _document.CreateElement(what == "template" ? "template" : "div");
                if (what != "template")
                    element.AttachShadow(DomShadowRootMode.Open);
                return element;
            }));

        void InsertAll(Func<DomElement> create)
        {
            for (var i = 0; i < Depth; i++)
                _deepest.AppendChild(create());
        }
    }

    /// <summary>
    /// A change waited to be counted in the versions of its ancestors only until there was one in another
    /// tree, or in another branch, and then went up to the root.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("template at the deepest element")]
    [InlineData("template in the root")]
    [InlineData("template in no document")]
    [InlineData("template with deep contents")]
    [InlineData("shadow root")]
    [InlineData("other branch")]
    public void Changes_That_Alternate_Between_Distant_Places_Cost_What_They_Do_In_One(string where)
    {
        var root = _document.DocumentElement!;
        var template = _document.CreateElement("template");
        var host = _document.CreateElement("div");
        var place = where switch
        {
            "shadow root" => host.AttachShadow(DomShadowRootMode.Open),
            "other branch" => root,
            _ => (DomNode)template.TemplateContents!,
        };

        if (where == "template in the root")
            root.AppendChild(template);
        else if (where != "template in no document")
            _deepest.AppendChild(where == "shadow root" ? host : template);
        for (var i = 0; i < (where is "template with deep contents" or "other branch" ? Depth : 1); i++)
            place = place.AppendChild(_document.CreateElement("p"));

        var child = (DomElement)_deepest.AppendChild(_document.CreateElement("p"));
        AssertTakesNoLonger(() => ChangeBoth(child), () => ChangeBoth((DomElement)place));

        void ChangeBoth(DomElement other)
        {
            for (var i = 0; i < Depth; i++)
            {
                _deepest.SetAttribute("a", (i % 2).ToString());
                other.SetAttribute("a", (i % 2).ToString());
            }
        }
    }

    // A machine that is busy with something else makes a run longer, and none shorter. So the shortest of
    // several counts, and only a multiple that no such thing explains is a failure.
    internal static void AssertTakesNoLonger(Action plain, Action action)
    {
        var (plainTime, time) = (TimeSpan.MaxValue, TimeSpan.MaxValue);
        for (var run = 0; run < 3 || (run < 6 && time > 30 * plainTime); run++)
        {
            plainTime = Shorter(plainTime, plain);
            time = Shorter(time, action);
        }

        Assert.InRange(time, TimeSpan.Zero, 30 * plainTime);

        static TimeSpan Shorter(TimeSpan before, Action action)
        {
            var start = Stopwatch.GetTimestamp();
            action();
            var time = Stopwatch.GetElapsedTime(start);
            return time < before ? time : before;
        }
    }
}
