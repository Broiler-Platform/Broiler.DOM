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
    /// The DOM puts the names that a script gives in ASCII lower case. U+212A KELVIN SIGN used to become a k, so
    /// an attribute that means nothing to a browser was kept as onclick.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Letter_Outside_Ascii_Keeps_Its_Case()
    {
        var element = new DomDocument().CreateElement("LIN\u212A");
        element.SetAttribute("ONCLIC\u212A", "1");
        element.SetAttribute("\u00C9", "2");

        Assert.Equal("lin\u212A", element.LocalName);
        Assert.Equal(["onclic\u212A", "\u00C9"], element.AttributeQualifiedNames);
        Assert.Equal(("1", "2"), (element.GetAttribute("onClic\u212A"), element.GetAttribute("\u00C9")));
        Assert.Equal((null, null), (element.GetAttribute("onclick"), element.GetAttribute("\u00E9")));
        Assert.True(element.RemoveAttribute("Onclic\u212A"));
        Assert.False(element.HasAttribute("onclic\u212A"));
    }

    [Fact(Timeout = 600000)]
    public void Only_The_Letters_A_To_Z_Go_To_Lower_Case()
    {
        var document = new DomDocument();
        for (var c = 0; c <= char.MaxValue; c++)
        {
            var lowered = (char)(c is >= 'A' and <= 'Z' ? c + 32 : c);
            Assert.Equal((c, $"x{lowered}"), (c, document.CreateElement($"x{(char)c}").LocalName));
            Assert.Equal((c, $"x{lowered}"), (c, document.CreateElement($"X{(char)c}").LocalName));
        }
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
