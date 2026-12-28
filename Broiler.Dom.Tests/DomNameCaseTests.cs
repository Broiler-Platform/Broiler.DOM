namespace Broiler.Dom.Tests;

/// <summary>
/// The methods that take the name of an element or attribute put its ASCII letters in lower case and leave
/// every other letter alone (DOM §4.5 and §4.9, "ASCII lowercase").
/// </summary>
/// <remarks>
/// They used to lower-case all letters. U+212A KELVIN SIGN is the one letter outside ASCII whose lower case is
/// in it, a <c>k</c>, so a name with it became one that means something: <c>onclick</c>, or <c>link</c>.
/// <c>É</c> stands here for the letters that only became another name.
/// </remarks>
public sealed class DomNameCaseTests
{
    [Theory(Timeout = 600000)]
    [InlineData("lin\u212A", "lin\u212A")]
    [InlineData("LIN\u212A", "lin\u212A")]
    [InlineData("\u00C9", "\u00C9")]
    [InlineData("X-\u00C9", "x-\u00C9")]
    public void CreateElement_Lower_Cases_Ascii_Letters_Only(string name, string expected) =>
        Assert.Equal(expected, new DomDocument().CreateElement(name).LocalName);

    [Fact(Timeout = 600000)]
    public void SetAttribute_Makes_No_Event_Handler_Of_An_Unknown_Name()
    {
        var element = new DomDocument().CreateElement("p");
        element.SetAttribute("ONCLIC\u212A", "f()");

        Assert.Equal("onclic\u212A", Assert.Single(element.Attributes).Key.LocalName);
        Assert.False(element.HasAttribute("onclick"));
        Assert.Null(element.GetAttribute("onclick"));
        Assert.False(element.RemoveAttribute("onclick"));

        Assert.Equal("f()", element.GetAttribute("OnClic\u212A"));
        Assert.True(element.RemoveAttribute("onCLIC\u212A"));
        Assert.False(element.HasAttributes);
    }

    [Fact(Timeout = 600000)]
    public void Names_That_Differ_In_The_Case_Of_Another_Letter_Are_Two_Attributes()
    {
        var element = new DomDocument().CreateElement("p");
        element.SetAttribute("\u00C9", "1");
        element.SetAttribute("\u00E9", "2");
        element.SetAttributeByQualifiedName("\u00C9", "3");

        Assert.Equal(["\u00C9=3", "\u00E9=2"], element.Attributes.Values.Select(a => $"{a.LocalName}={a.Value}"));
        Assert.Equal(("3", "2"), (element.GetAttribute("\u00C9"), element.GetAttribute("\u00E9")));
        Assert.Equal(("3", "2"), (element.GetAttributeByQualifiedName("\u00C9"), element.GetAttributeByQualifiedName("\u00E9")));

        Assert.True(element.RemoveAttributeByQualifiedName("\u00C9"));
        Assert.Equal((false, true), (element.HasAttribute("\u00C9"), element.HasAttribute("\u00E9")));
    }

    /// <summary>
    /// On an SVG element a name is found in any ASCII case, and so it is by the methods that take a qualified
    /// name. Neither finds a name with another letter in it.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Lookup_In_Any_Case_Is_One_In_Any_Ascii_Case()
    {
        var element = new DomDocument().CreateElementNS(DomNamespaces.Svg, "g");
        element.SetAttribute(DomName.CreateLocal("x\u00C9Box"), "1");
        element.SetAttribute(DomName.CreateLocal("stro\u212AeWidth"), "2");

        Assert.Equal(("1", "1"), (element.GetAttribute("X\u00C9box"), element.GetAttributeByQualifiedName("X\u00C9box")));
        Assert.Equal((null, null), (element.GetAttribute("x\u00E9Box"), element.GetAttributeByQualifiedName("x\u00E9Box")));
        Assert.Equal((null, null), (element.GetAttribute("strokeWidth"), element.GetAttributeByQualifiedName("strokeWidth")));
    }

    [Theory(Timeout = 600000)]
    [InlineData("LINK", "link")]
    [InlineData("LIN\u212A", "lin\u212A")]
    [InlineData("X-\u00C9", "x-\u00C9")]
    [InlineData("X-\u00E9", "x-\u00E9")]
    public void GetElementsByTagName_Finds_One_Name_In_Any_Ascii_Case(string query, string expected)
    {
        var document = new DomDocument();
        var root = document.CreateElement("div");
        document.AppendChild(root);
        foreach (var name in new[] { "link", "lin\u212A", "x-\u00C9", "x-\u00E9" })
            root.AppendChild(document.CreateElement(DomName.CreateLocal(DomNamespaces.Html, name)));

        Assert.Equal([expected], document.GetElementsByTagName(query).Select(element => element.LocalName));
    }
}
