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

    /// <summary>
    /// A node that moved left the id index with everything in it and came back, and every ancestor that it had
    /// or got was told. It also looked for itself among all of the new ones. It still leaves the index when
    /// somebody hears of it, or when it is in no tree for a moment, but does not come back before somebody asks.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("with a deep tree in it")]
    [InlineData("with a deep tree in it, and somebody listens")]
    [InlineData("with a deep tree in it, and leaves the document before")]
    [InlineData("deep in the document")]
    [InlineData("deep in nested templates")]
    public void A_Node_With_Content_Moves_Like_One_Without(string what)
    {
        DomNode place = what == "deep in the document" ? _deepest : _document.DocumentElement!;
        for (var i = 0; i < (what == "deep in nested templates" ? Depth : 0); i++)
            place = ((DomElement)place.AppendChild(_document.CreateElement("template"))).TemplateContents!;

        var parents = new[] { place.AppendChild(_document.CreateElement("p")), place.AppendChild(_document.CreateElement("p")) };
        var node = what.StartsWith("with a deep tree in it") ? _document.DocumentElement!.FirstChild! : _document.CreateElement("div");
        node.AppendChild(_document.CreateElement("p"));
        if (what.EndsWith("listens"))
            _document.Mutated += static _ => { };
        AssertTakesNoLonger(() => Move(_document.CreateElement("div")), () => Move(node));

        void Move(DomNode node)
        {
            for (var i = 0; i < Depth; i++)
            {
                if (what.EndsWith("before"))
                    node.Remove();
                parents[i % 2].AppendChild(node);
            }
        }
    }

    /// <summary>When nearly all of a document has moved, its id index is built again for the first question only.</summary>
    [Fact(Timeout = 600000)]
    public void Ids_Are_Found_After_A_Move_Like_In_A_New_Document()
    {
        var root = _document.DocumentElement!;
        root.AppendChild(root.RemoveChild(root.FirstChild!));
        _ = _document.GetElementById("x");

        AssertTakesNoLonger(() => Ask(new DomDocument()), () => Ask(_document));

        static void Ask(DomDocument document)
        {
            for (var i = 0; i < Depth; i++)
                _ = document.GetElementById("x");
        }
    }

    /// <summary>Reading a version after a change made every ancestor of the change count it.</summary>
    [Fact(Timeout = 600000)]
    public void Versions_Are_Read_After_Each_Deep_Change_Like_After_Any_Other()
    {
        AssertTakesNoLonger(() => ChangeAndRead(_document.DocumentElement!), () => ChangeAndRead(_deepest));

        void ChangeAndRead(DomElement element)
        {
            for (var i = 0; i < Depth; i++)
            {
                element.SetAttribute("a", (i % 2).ToString());
                _ = _document.TreeVersion;
            }
        }
    }

    /// <summary>
    /// Ancestors that follow each other count a change together, and one that comes in between parts them. After
    /// many of those, the next changes would go from part to part, if these did not come together again.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void Changes_In_Many_Places_Do_Not_Slow_Down_The_Next()
    {
        var deepest = _deepest;
        for (var i = 0; i < 3 * Depth; i++)
            deepest = (DomElement)deepest.AppendChild(_document.CreateElement("div"));

        AssertTakesNoLonger(ChangeDeepest, () =>
        {
            foreach (var element in deepest.InclusiveAncestors().OfType<DomElement>().Where(static (_, i) => i % 4 == 0))
                element.SetAttribute("a", "2");
            ChangeDeepest();
        });

        void ChangeDeepest()
        {
            for (var i = 0; i < Depth; i++)
                deepest.SetAttribute("a", (i % 2).ToString());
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
