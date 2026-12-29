// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

namespace Broiler.Dom.Tests;

/// <summary>
/// An attribute that is added, asked for by its name or given another prefix does not pay for all the others of its
/// element. A tag can have as many as it likes, and would take time in the square of its length otherwise.
/// </summary>
/// <remarks>
/// Going through the attributes allocates nothing, so these tests go by time: they compare with the methods that
/// take a namespace, which never did that, or with an element that has few attributes. It took hundreds or thousands
/// of times as long, and takes a few times as long at most now. No other test runs at the same time as those of this
/// collection.
/// </remarks>
[Collection(nameof(DomDeepTreeTests))]
public sealed class DomManyAttributesTests
{
    private const int Count = 50_000;

    private static string[] Names(string name, int count) => [.. Enumerable.Range(0, count).Select(i => name + i)];

    // With an attribute in a namespace and one with a capital in its name, as the parser gives to an SVG element.
    private static DomElement CreateElement(string namespaceUri)
    {
        var element = new DomDocument().CreateElementNS(namespaceUri, "a");
        element.SetAttributeNS(DomNamespaces.XLink, "xlink:href", "#a");
        element.SetAttributeNS(null, "viewBox", "0 0 1 1");
        return element;
    }

    /// <summary>As the parser adds those of a second body tag: each after asking whether the element has it.</summary>
    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html)]
    [InlineData(DomNamespaces.Svg)]
    public void Attributes_Are_Added_By_Name_Like_By_Namespace(string elementNamespace) =>
        AssertAddsLikeByNamespace(elementNamespace, "a", static (element, name) =>
        {
            if (!element.HasAttribute(name))
                element.SetAttribute(name, "");
        });

    /// <summary>By the method that looks for the name in any case first, also for a name with a capital in it.</summary>
    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html, "a")]
    [InlineData(DomNamespaces.Html, "A")]
    [InlineData(DomNamespaces.Svg, "a")]
    [InlineData(DomNamespaces.Svg, "A")]
    public void Attributes_Are_Added_By_Qualified_Name_Like_By_Namespace(string elementNamespace, string attributeName) =>
        AssertAddsLikeByNamespace(elementNamespace, attributeName, static (element, name) => element.SetAttributeByQualifiedName(name, ""));

    private static void AssertAddsLikeByNamespace(string elementNamespace, string attributeName, Action<DomElement, string> add)
    {
        var names = Names(attributeName, Count);
        DomDeepTreeTests.AssertTakesNoLonger(
            () => AddAll(static (element, name) =>
            {
                if (element.GetAttributeNS(null, name) is null)
                    element.SetAttributeNS(null, name, "");
            }),
            () => AddAll(add));

        void AddAll(Action<DomElement, string> add)
        {
            var element = CreateElement(elementNamespace);
            foreach (var name in names)
                add(element, name);
            Assert.Equal(Count + 2, element.Attributes.Count);
        }
    }

    /// <summary>For attributes that are there, by each way to find one by its name, and for others that are not.</summary>
    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html, null, "a")]
    [InlineData(DomNamespaces.Html, "urn:x", "a")]
    [InlineData(DomNamespaces.Svg, null, "a")]
    [InlineData(DomNamespaces.Svg, "urn:x", "a")]
    [InlineData(DomNamespaces.Svg, null, "aB")]
    public void Attributes_Are_Asked_For_By_Name_Like_By_Namespace(string elementNamespace, string? attributeNamespace, string attributeName) =>
        AssertAsksLikeByNamespace(elementNamespace, attributeNamespace, attributeName, attributeName, static (element, name) => element.HasAttribute(name));

    /// <summary>
    /// The same by the methods that find a name in any case, so it is asked for in another one here. On an HTML
    /// element, they find an attribute with a capital in its name as well.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html, null, "a", "A")]
    [InlineData(DomNamespaces.Html, "urn:x", "a", "A")]
    [InlineData(DomNamespaces.Html, null, "aB", "ab")]
    [InlineData(DomNamespaces.Svg, null, "a", "A")]
    [InlineData(DomNamespaces.Svg, "urn:x", "a", "A")]
    [InlineData(DomNamespaces.Svg, null, "aB", "ab")]
    public void Attributes_Are_Asked_For_By_Qualified_Name_Like_By_Namespace(
        string elementNamespace, string? attributeNamespace, string attributeName, string askedName) =>
        AssertAsksLikeByNamespace(elementNamespace, attributeNamespace, attributeName, askedName, static (element, name) => element.HasAttributeByQualifiedName(name));

    private static void AssertAsksLikeByNamespace(
        string elementNamespace, string? attributeNamespace, string attributeName, string askedName, Func<DomElement, string, bool> has)
    {
        const int asked = 5_000;
        var (names, askedNames, missing) = (Names(attributeName, Count), Names(askedName, Count), Names("missing" + askedName, asked));
        var element = CreateElement(elementNamespace);
        foreach (var name in names)
            element.SetAttributeNS(attributeNamespace, name, "");

        DomDeepTreeTests.AssertTakesNoLonger(
            () => Ask(names, name => element.GetAttributeNS(attributeNamespace, name) is not null),
            () => Ask(askedNames, name => has(element, name)));

        void Ask(string[] present, Func<string, bool> has) =>
            Assert.Equal((asked, 0), (present.TakeLast(asked).Count(has), missing.Count(has)));
    }

    /// <summary>
    /// A prefix is part of the qualified name, so an attribute that gets another one is found by another name. When
    /// several have the same name, each in its namespace, the old name then finds the next of them.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html, "a name of its own")]
    [InlineData(DomNamespaces.Html, "a name that two have")]
    [InlineData(DomNamespaces.Html, "a name that all have")]
    [InlineData(DomNamespaces.Svg, "a name of its own")]
    [InlineData(DomNamespaces.Svg, "a name that two have")]
    [InlineData(DomNamespaces.Svg, "a name that all have")]
    public void An_Attribute_Gets_Another_Prefix_Among_Many_Like_Among_Few(string elementNamespace, string what)
    {
        DomDeepTreeTests.AssertTakesNoLonger(ChangePrefixes(20), ChangePrefixes(Count));

        // Of the first half of the attributes, one after the other, and back when each has another. Where two have the
        // same name, the second is in the other half, and so there are many in between.
        Action ChangePrefixes(int count)
        {
            var (element, half, turn) = (CreateElement(elementNamespace), count / 2, 0);
            var names = Enumerable.Range(0, count).Select(i => what switch
            {
                "a name of its own" => ("urn:x", "a" + i),
                "a name that two have" => ("urn:" + i / half, "a" + i % half),
                _ => ("urn:" + i, "a"),
            }).ToArray();
            foreach (var (attributeNamespace, name) in names)
                element.SetAttributeNS(attributeNamespace, "p:" + name, "");

            return () =>
            {
                for (var i = 0; i < 500; i++, turn++)
                {
                    var (attributeNamespace, name) = names[turn % half];
                    var newName = (turn / half % 2 == 0 ? "q:" : "p:") + name;
                    element.SetAttributeNS(attributeNamespace, newName, "");
                    // Asked for each time, as a change could leave its work to the next lookup otherwise.
                    Assert.True(element.HasAttribute(newName));
                }
                Assert.Equal(count + 2, element.Attributes.Count);
            };
        }
    }
}
