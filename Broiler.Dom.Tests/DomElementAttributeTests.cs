using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom.Tests;

public sealed class DomElementAttributeTests
{
    [Fact(Timeout = 600000)]
    public void TryGetAttributeByQualifiedName_Matches_CaseInsensitive()
    {
        var doc = new DomDocument();
        var el = doc.CreateElement("svg");
        el.SetAttribute("viewBox", "0 0 100 100");

        Assert.True(el.TryGetAttributeByQualifiedName("viewBox", out var v1));
        Assert.Equal("0 0 100 100", v1);

        Assert.True(el.TryGetAttributeByQualifiedName("VIEWBOX", out var v2));
        Assert.Equal("0 0 100 100", v2);

        Assert.True(el.TryGetAttributeByQualifiedName("viewbox", out var v3));
        Assert.Equal("0 0 100 100", v3);

        Assert.False(el.TryGetAttributeByQualifiedName("nonexistent", out var absent));
        Assert.Equal(string.Empty, absent);
    }

    [Fact(Timeout = 600000)]
    public void GetAttributeByQualifiedName_And_HasAttributeByQualifiedName()
    {
        var doc = new DomDocument();
        var el = doc.CreateElement("div");
        el.SetAttribute("data-state", "active");

        Assert.True(el.HasAttributeByQualifiedName("DATA-STATE"));
        Assert.False(el.HasAttributeByQualifiedName("data-missing"));

        Assert.Equal("active", el.GetAttributeByQualifiedName("DATA-STATE"));
        Assert.Null(el.GetAttributeByQualifiedName("data-missing"));
    }

    [Fact(Timeout = 600000)]
    public void SetAttributeByQualifiedName_Updates_Existing_Namespaced_Attribute_Preserving_Namespace()
    {
        var doc = new DomDocument();
        var el = doc.CreateElementNS(DomNamespaces.Svg, "use");
        const string xlinkNs = "http://www.w3.org/1999/xlink";
        el.SetAttributeNS(xlinkNs, "xlink:href", "#initial");

        el.SetAttributeByQualifiedName("XLINK:HREF", "#updated");

        Assert.Equal("#updated", el.GetAttributeNS(xlinkNs, "href"));
        Assert.True(el.TryGetAttributeNS(xlinkNs, "href", out var qName, out var val));
        Assert.Equal("xlink:href", qName);
        Assert.Equal("#updated", val);
    }

    [Fact(Timeout = 600000)]
    public void SetAttributeByQualifiedName_Updates_Existing_Unprefixed_Colon_Attribute()
    {
        var doc = new DomDocument();
        var el = doc.CreateElement("div");
        // setAttribute stores literally with no namespace
        el.SetAttribute("xlink:href", "#first");

        el.SetAttributeByQualifiedName("XLINK:HREF", "#second");

        Assert.Equal("#second", el.GetAttribute("xlink:href"));
        Assert.Null(el.GetAttributeNS("http://www.w3.org/1999/xlink", "href"));
    }

    [Fact(Timeout = 600000)]
    public void SetAttributeByQualifiedName_Creates_New_Attribute_When_Absent()
    {
        var doc = new DomDocument();
        var el = doc.CreateElement("div");

        el.SetAttributeByQualifiedName("title", "hello");

        Assert.Equal("hello", el.GetAttribute("title"));
        Assert.True(el.HasAttributeByQualifiedName("TITLE"));
    }

    [Fact(Timeout = 600000)]
    public void RemoveAttributeByQualifiedName_Removes_CaseInsensitively()
    {
        var doc = new DomDocument();
        var el = doc.CreateElementNS(DomNamespaces.Svg, "use");
        const string xlinkNs = "http://www.w3.org/1999/xlink";
        el.SetAttributeNS(xlinkNs, "xlink:href", "#target");

        Assert.True(el.RemoveAttributeByQualifiedName("XLINK:HREF"));
        Assert.False(el.HasAttributeByQualifiedName("xlink:href"));
        Assert.Null(el.GetAttributeNS(xlinkNs, "href"));
        Assert.False(el.RemoveAttributeByQualifiedName("XLINK:HREF"));
    }

    [Fact(Timeout = 600000)]
    public void TryGetAttributeNS_Resolves_QualifiedName_And_Value()
    {
        var doc = new DomDocument();
        var el = doc.CreateElement("div");
        const string customNs = "https://example.com/ns";
        el.SetAttributeNS(customNs, "p:custom", "42");
        el.SetAttribute("localOnly", "100");

        Assert.True(el.TryGetAttributeNS(customNs, "custom", out var qn1, out var v1));
        Assert.Equal("p:custom", qn1);
        Assert.Equal("42", v1);

        // Normalized null or empty string for no namespace
        Assert.True(el.TryGetAttributeNS(null, "localonly", out var qn2, out var v2));
        Assert.Equal("localonly", qn2);
        Assert.Equal("100", v2);

        Assert.True(el.TryGetAttributeNS(string.Empty, "localonly", out var qn3, out var v3));
        Assert.Equal("localonly", qn3);
        Assert.Equal("100", v3);

        Assert.False(el.TryGetAttributeNS(customNs, "missing", out var qn4, out var v4));
        Assert.Equal(string.Empty, qn4);
        Assert.Equal(string.Empty, v4);
    }

    [Fact(Timeout = 600000)]
    public void AttributeQualifiedNames_Enumerates_All_Attributes()
    {
        var doc = new DomDocument();
        var el = doc.CreateElement("div");
        el.SetAttribute("id", "main");
        el.SetAttributeNS("http://www.w3.org/1999/xlink", "xlink:href", "#icon");

        var names = el.AttributeQualifiedNames.ToList();

        Assert.Contains("id", names);
        Assert.Contains("xlink:href", names);
        Assert.Equal(2, names.Count);
    }

    // The name-based methods find what the HTML parser creates on an SVG element: an attribute
    // that keeps its case, by either spelling. A new name is still stored lowercase; making the
    // lookup exact for foreign elements is the separate D1 correction in docs/roadmap.md.
    [Fact(Timeout = 600000)]
    public void Name_Based_Methods_Find_A_Foreign_Elements_Mixed_Case_Attribute()
    {
        var doc = new DomDocument();
        var svg = doc.CreateElementNS(DomNamespaces.Svg, "svg");
        svg.SetAttribute(DomName.CreateLocal("viewBox"), "0 0 10 10");

        Assert.Equal("viewBox", Assert.Single(svg.AttributeQualifiedNames));
        Assert.Equal("0 0 10 10", svg.GetAttribute("viewBox"));
        Assert.Equal("0 0 10 10", svg.GetAttribute("viewbox"));
        Assert.True(svg.HasAttribute("VIEWBOX"));

        // Changed in place under its own name, not shadowed by a lowercase twin.
        svg.SetAttribute("viewbox", "1 1 2 2");
        Assert.Equal("viewBox", Assert.Single(svg.AttributeQualifiedNames));
        Assert.Equal("1 1 2 2", svg.GetAttributeNS(null, "viewBox"));
        Assert.True(svg.RemoveAttribute("viewBox"));
        Assert.Empty(svg.Attributes);

        svg.SetAttribute("preserveAspectRatio", "none");
        Assert.Equal("preserveaspectratio", Assert.Single(svg.AttributeQualifiedNames));
    }

    [Fact(Timeout = 600000)]
    public void An_Html_Elements_Name_Based_Lookup_Is_Not_Caseless()
    {
        // Only a foreign element falls back to a caseless match; on an HTML element an attribute
        // whose stored name is not lowercase stays out of reach of the name-based methods.
        var doc = new DomDocument();
        var div = doc.CreateElement("div");
        div.SetAttributeNS(null, "Foo", "1");

        Assert.Null(div.GetAttribute("Foo"));
        Assert.Equal("1", div.GetAttributeNS(null, "Foo"));
    }

    [Fact(Timeout = 600000)]
    public void Name_Based_Methods_Still_Lowercase_For_An_Html_Element()
    {
        var doc = new DomDocument();
        var div = doc.CreateElement("div");
        div.SetAttribute("DATA-X", "1");

        Assert.Equal("data-x", Assert.Single(div.AttributeQualifiedNames));
        Assert.Equal("1", div.GetAttribute("Data-X"));
        Assert.True(div.RemoveAttribute("DATA-x"));
    }

    [Fact(Timeout = 600000)]
    public void Name_Based_Methods_Find_A_Namespaced_Attribute_By_Its_Qualified_Name()
    {
        var doc = new DomDocument();
        var use = doc.CreateElementNS(DomNamespaces.Svg, "use");
        use.SetAttributeNS(DomNamespaces.XLink, "xlink:href", "#a");

        Assert.Equal("#a", use.GetAttribute("xlink:href"));

        // Changed in place, not shadowed by a second attribute in no namespace.
        use.SetAttribute("xlink:href", "#b");
        var attribute = Assert.Single(use.Attributes.Values);
        Assert.Equal(DomNamespaces.XLink, attribute.NamespaceUri);
        Assert.Equal("#b", attribute.Value);

        Assert.True(use.RemoveAttribute("xlink:href"));
        Assert.Empty(use.Attributes);
    }

    [Fact(Timeout = 600000)]
    public void CreateElement_And_SetAttribute_With_A_Name_Keep_It_Exactly()
    {
        var doc = new DomDocument();
        var element = doc.CreateElement(DomName.CreateLocal(DomNamespaces.Svg, "a:b:c"));

        Assert.Equal("a:b:c", element.LocalName);
        Assert.Null(element.Prefix);
        Assert.Equal(DomNamespaces.Svg, element.NamespaceUri);
        Assert.Equal("foreignObject", doc.CreateElement(DomName.CreateLocal(DomNamespaces.Svg, "foreignObject")).LocalName);

        element.SetAttribute(DomName.CreateLocal("foo:bar"), "1");
        var attribute = Assert.Single(element.Attributes.Values);
        Assert.Equal("foo:bar", attribute.LocalName);
        Assert.Null(attribute.NamespaceUri);
        Assert.Null(attribute.Name.Prefix);
    }

    [Fact(Timeout = 600000)]
    public void Attributes_Are_Listed_In_The_Order_They_Were_Added_Whatever_Was_Removed()
    {
        // Against a plain list: every way of removing some and adding others, in a clone too, and in a
        // view that was read before any of it.
        var random = new Random(1);
        for (var round = 0; round < 200; round++)
        {
            var element = new DomDocument().CreateElement("p");
            var view = element.Attributes;
            var expected = new List<(string Name, string Value)>();
            for (var step = 0; step < 40; step++)
            {
                var name = "a" + random.Next(7);
                var index = expected.FindIndex(attribute => attribute.Name == name);
                if (random.Next(2) == 0)
                {
                    Assert.Equal(index >= 0, element.RemoveAttribute(name));
                    if (index >= 0)
                        expected.RemoveAt(index);
                }
                else
                {
                    element.SetAttribute(name, step.ToString());
                    if (index >= 0)
                        expected[index] = (name, step.ToString());
                    else
                        expected.Add((name, step.ToString()));
                }

                Assert.Equal(expected, view.Values.Select(static attribute => (attribute.QualifiedName, attribute.Value)));
                Assert.Equal(expected.Select(static attribute => attribute.Name), ((DomElement)element.CloneNode()).AttributeQualifiedNames);
                if (step == 20)
                    element = (DomElement)element.CloneNode();
                if (step >= 20)
                    view = element.Attributes;
            }
        }
    }

    [Fact(Timeout = 600000)]
    public void Attributes_Can_Be_Removed_While_They_Are_Listed()
    {
        var element = new DomDocument().CreateElement("p");
        foreach (var name in new[] { "a", "b", "c", "d" })
            element.SetAttribute(name, "1");

        foreach (var attribute in element.Attributes.Values)
        {
            if (attribute.QualifiedName != "c")
                element.RemoveAttribute(attribute.QualifiedName);
        }
        Assert.Equal(["c"], element.AttributeQualifiedNames);

        element.SetAttribute("e", "1");
        foreach (var name in element.AttributeQualifiedNames)
            element.RemoveAttribute(name);
        Assert.False(element.HasAttributes);
    }

    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html, 0)]
    [InlineData(DomNamespaces.Html, 40)]
    [InlineData(DomNamespaces.Svg, 0)]
    [InlineData(DomNamespaces.Svg, 40)]
    public void Reading_An_Element_And_Toggling_An_Attribute_Allocate_Nothing(string elementNamespace, int otherAttributes)
    {
        // Selector matching asks these of every element, and Broiler.CSS pins that they cost no memory.
        // Measured on the second call, long before the JIT optimizes one: code it has optimized can do
        // without an allocation that is there until then.
        var document = new DomDocument();
        var parent = document.CreateElement("p");
        document.AppendChild(parent);
        var element = document.CreateElementNS(elementNamespace, "input");
        parent.Append(document.CreateElement("b"), element, document.CreateElement("i"));
        for (var i = 0; i < otherAttributes; i++)
            element.SetAttribute("other" + i, "");
        element.SetAttribute("type", "checkbox");
        element.SetAttribute("disabled", "");
        var href = new DomName(DomNamespaces.XLink, "xlink:href");
        element.SetAttribute(href, "#a");
        var hrefWithOtherPrefix = new DomName(DomNamespaces.XLink, "x:href");
        var longName = new string('A', 1000);

        (string What, Func<object?> Do)[] operations =
        [
            ("HasAttribute", () => element.HasAttribute("disabled") ? element : null),
            ("HasAttribute, absent", () => element.HasAttribute("hidden") ? null : element),
            ("GetAttribute", () => element.GetAttribute("type")),
            ("GetAttribute, namespaced", () => element.GetAttribute("xlink:href")),
            ("GetAttributeNS", () => element.GetAttributeNS(DomNamespaces.XLink, "href")),
            ("GetAttributeByQualifiedName", () => element.GetAttributeByQualifiedName("TYPE")),
            ("GetAttributeByQualifiedName, namespaced", () => element.GetAttributeByQualifiedName("XLINK:HREF")),
            ("HasAttributeByQualifiedName, absent", () => element.HasAttributeByQualifiedName("HIDDEN") ? null : element),
            ("HasAttributeByQualifiedName, long", () => element.HasAttributeByQualifiedName(longName) ? null : element),
            ("HasAttributes", () => element.HasAttributes ? element : null),
            ("Attributes", () => element.Attributes),
            ("ChildNodes", () => parent.ChildNodes),
            ("siblings", () => element.PreviousSibling == element.NextSibling ? null : element),
            ("element siblings", () => element.PreviousElementSibling == element.NextElementSibling ? null : element),
            ("children", () => parent.FirstChild == parent.LastChild ? null : parent.FirstElementChild),
            ("ancestors", () => element.IsConnected && element.IsDescendantOf(parent) ? element.ParentElement : null),
            ("toggling", () =>
            {
                element.RemoveAttribute("disabled");
                element.SetAttribute("disabled", "");
                return element;
            }),
            ("toggling, namespaced", () =>
            {
                element.RemoveAttribute("xlink:href");
                element.SetAttribute(href, "#a");
                return element;
            }),
            ("changing a prefix", () =>
            {
                element.SetAttribute(hrefWithOtherPrefix, "#a");
                element.SetAttribute(href, "#a");
                return element;
            }),
        ];
        foreach (var (what, operation) in operations)
        {
            Assert.NotNull(operation());
            var before = GC.GetAllocatedBytesForCurrentThread();
            operation();
            Assert.Equal((what, 0L), (what, GC.GetAllocatedBytesForCurrentThread() - before));
        }
    }
}
