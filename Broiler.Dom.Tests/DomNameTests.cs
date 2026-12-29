namespace Broiler.Dom.Tests;

/// <summary>
/// A name is kept in two references, since every element and attribute holds one. What it says of itself is the
/// same as with a field for each of its parts.
/// </summary>
public sealed class DomNameTests
{
    private const string XLink = DomNamespaces.XLink;

    public static TheoryData<DomName, string?, string?, string?, string?> Names => new()
    {
        { new DomName(XLink, "xlink:href"), XLink, "xlink", "href", "xlink:href" },
        { new DomName(XLink, "href"), XLink, null, "href", "href" },
        { new DomName("", "href"), null, null, "href", "href" },
        { DomName.CreateLocal(XLink, "xlink:href"), XLink, null, "xlink:href", "xlink:href" },
        { DomName.CreateLocal("a:b:c"), null, null, "a:b:c", "a:b:c" },
        { default, null, null, null, null },
    };

    [Theory(Timeout = 600000)]
    [MemberData(nameof(Names))]
    public void A_Name_Has_Its_Parts(DomName name, string? namespaceUri, string? prefix, string? localName, string? qualifiedName)
    {
        Assert.Equal((namespaceUri, prefix, localName, qualifiedName), (name.NamespaceUri, name.Prefix, name.LocalName, name.QualifiedName));
        Assert.Equal(
            $"DomName {{ NamespaceUri = {namespaceUri}, Prefix = {prefix}, LocalName = {localName}, QualifiedName = {qualifiedName} }}",
            name.ToString());
    }

    [Fact(Timeout = 600000)]
    public void Names_Are_Equal_When_All_Their_Parts_Are()
    {
        static string New(string text) => new(text.AsSpan());
        static DomName[] Create() =>
        [
            new(New(XLink), New("xlink:href")),
            new(New(XLink), New("x:href")),
            new(New(XLink), New("href")),
            new(New(DomNamespaces.Svg), New("href")),
            DomName.CreateLocal(New(XLink), New("xlink:href")),
            DomName.CreateLocal(New("href")),
            DomName.CreateLocal(New("HREF")),
            default,
        ];

        var (names, others) = (Create(), Create());
        for (var i = 0; i < names.Length; i++)
        {
            Assert.Equal(names[i].GetHashCode(), others[i].GetHashCode());
            for (var j = 0; j < others.Length; j++)
                Assert.Equal((i, j, i == j), (i, j, names[i] == others[j]));
        }
    }

    /// <summary>
    /// White space is ASCII white space in the DOM. Markup can have an attribute that is called by a no-break space
    /// alone, and that must not end the parse.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Name_Is_Anything_But_Ascii_White_Space()
    {
        Assert.All(["", " ", "\t\n\f\r "], static name =>
        {
            Assert.Throws<ArgumentException>("localName", () => DomName.CreateLocal(name));
            Assert.Throws<ArgumentException>("qualifiedName", () => new DomName(null, name));
        });
        Assert.All(["\u00A0", "\u000B", " \u3000"], static name =>
        {
            Assert.Equal(name, DomName.CreateLocal(name).LocalName);
            Assert.Equal(name, new DomName(null, name).LocalName);
        });
    }

    /// <summary>What a page has most of. These are the sizes on a 64-bit platform, where they matter.</summary>
    [Fact(Timeout = 600000)]
    public void Elements_And_Attributes_Are_Small()
    {
        const int count = 1000;
        var document = new DomDocument();
        var name = DomName.CreateLocal(DomNamespaces.Html, "p");
        var attributeName = DomName.CreateLocal("class");
        var texts = Enumerable.Range(0, count).Select(_ => document.CreateTextNode("a")).ToArray();
        var elements = new DomElement[count];

        long Allocated(Action<int> operation)
        {
            operation(0);
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 1; i < count; i++)
                operation(i);
            return (GC.GetAllocatedBytesForCurrentThread() - before) / (count - 1);
        }

        Assert.InRange(Allocated(i => elements[i] = document.CreateElement(name)), 1, 112);
        Assert.InRange(Allocated(i => elements[i].AppendChild(texts[i])), 1, 64);
        Assert.InRange(Allocated(i => elements[i].SetAttribute(attributeName, "a")), 1, 88);
    }
}
