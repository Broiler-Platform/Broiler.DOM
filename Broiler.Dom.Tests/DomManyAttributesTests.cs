// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

namespace Broiler.Dom.Tests;

/// <summary>
/// An attribute that is added or asked for by its name does not pay for all the others of its element. A tag can
/// have as many as it likes, and would take time in the square of its length otherwise.
/// </summary>
/// <remarks>
/// Going through the attributes allocates nothing, so these tests go by time: they compare with the methods that
/// take a namespace, which never did that. By name, it took hundreds of times as long, and takes a few times as
/// long at most now. No other test runs at the same time as those of this collection.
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
    public void Attributes_Are_Added_By_Name_Like_By_Namespace(string elementNamespace)
    {
        var names = Names("a", Count);
        DomDeepTreeTests.AssertTakesNoLonger(
            () => AddAll(static (element, name) =>
            {
                if (element.GetAttributeNS(null, name) is null)
                    element.SetAttributeNS(null, name, "");
            }),
            () => AddAll(static (element, name) =>
            {
                if (!element.HasAttribute(name))
                    element.SetAttribute(name, "");
            }));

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
    public void Attributes_Are_Asked_For_By_Name_Like_By_Namespace(string elementNamespace, string? attributeNamespace, string attributeName)
    {
        const int asked = 5_000;
        var (names, missing) = (Names(attributeName, Count), Names("missing", asked));
        var element = CreateElement(elementNamespace);
        foreach (var name in names)
            element.SetAttributeNS(attributeNamespace, name, "");

        DomDeepTreeTests.AssertTakesNoLonger(
            () => Ask(name => element.GetAttributeNS(attributeNamespace, name) is not null),
            () => Ask(element.HasAttribute));

        void Ask(Func<string, bool> has) => Assert.Equal((asked, 0), (names.TakeLast(asked).Count(has), missing.Count(has)));
    }
}
