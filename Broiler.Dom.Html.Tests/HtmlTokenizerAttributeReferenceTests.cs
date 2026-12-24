using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// Character references in attribute values (WHATWG §13.2.5, the attribute-value
/// character-reference states). The tokenizer used to leave an attribute value as the source text
/// that spelled it and let the renderer decode it when building boxes — which made the rendering
/// right and everything reading the DOM wrong: <c>getAttribute("href")</c> on
/// <c>href="?a=1&amp;amp;b=2"</c> returned the escaped spelling, an <c>[attr="…"]</c> selector had
/// to be written against it, and serializing re-escaped the ampersand so a round-trip corrupted
/// the value a little more each time.
/// </summary>
public sealed class HtmlTokenizerAttributeReferenceTests
{
    private static string Attribute(string html, string name = "x") =>
        new HtmlTokenizer().Tokenize(html)
            .First(t => t.Type == TokenType.StartTag)
            .Attributes[name];

    [Fact(Timeout = 600000)]
    public void Named_References_Are_Decoded()
    {
        Assert.Equal("a\"b", Attribute("""<i x="a&quot;b">"""));
        Assert.Equal("a&b", Attribute("""<i x="a&amp;b">"""));
        Assert.Equal("a<b>c", Attribute("""<i x="a&lt;b&gt;c">"""));
    }

    [Fact(Timeout = 600000)]
    public void Numeric_And_Hexadecimal_References_Are_Decoded()
    {
        Assert.Equal("AB", Attribute("""<i x="&#65;&#x42;">"""));
    }

    [Fact(Timeout = 600000)]
    public void A_NonBreaking_Space_Is_Decoded_To_Its_Character()
    {
        Assert.Equal("a b", Attribute("""<i x="a&nbsp;b">"""));
    }

    /// <summary>The shape the bug was found through: a query string's escaped separator is an
    /// ampersand, so the URL the DOM reports is the URL the page meant.</summary>
    [Fact(Timeout = 600000)]
    public void An_Escaped_Query_Separator_Decodes_To_An_Ampersand()
    {
        Assert.Equal("?a=1&b=2", Attribute("""<a x="?a=1&amp;b=2">"""));
    }

    /// <summary>
    /// One level of escaping, not two: <c>&amp;amp;amp;</c> is the spelling of a literal
    /// <c>&amp;amp;</c>. This is what the removed downstream decode used to eat.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void Only_One_Level_Of_Escaping_Is_Removed()
    {
        Assert.Equal("&amp;", Attribute("""<i x="&amp;amp;">"""));
    }

    /// <summary>
    /// A name with no terminating <c>;</c> is left alone when an <c>=</c>, a letter or a digit follows it.
    /// That is what keeps a query string's <c>&amp;copy=2</c> from becoming a <c>©</c>. Otherwise it is a
    /// reference, as in text.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("?a=1&copy=2", "?a=1&copy=2")]
    [InlineData("?a=1&copyright=2&reg1", "?a=1&copyright=2&reg1")]
    [InlineData("&notit;", "&notit;")]
    [InlineData("&copy 2026", "© 2026")]
    [InlineData("?a=1&copy", "?a=1©")]
    [InlineData("&copy;=2", "©=2")]
    [InlineData("a&#61b&#146s", "a=b’s")]
    public void An_Unterminated_Name_Is_Left_Literal_In_A_Word(string value, string decoded)
    {
        Assert.Equal(decoded, Attribute($"""<a x="{value}">"""));
        Assert.Equal(decoded, Attribute($"""<a x='{value}'>"""));
        if (!value.Contains(' '))
            Assert.Equal(decoded, Attribute($"<a x={value}>"));
    }

    /// <summary>Quoting does not change what a value means: an unquoted attribute decodes too.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void An_Unquoted_Value_Is_Decoded()
    {
        Assert.Equal("a&b", Attribute("<i x=a&amp;b>"));
    }

    /// <summary>A value with no reference in it is returned unchanged.</summary>
    [Fact(Timeout = 600000)]
    public void A_Value_With_No_Reference_Is_Untouched()
    {
        Assert.Equal("plain value", Attribute("""<i x="plain value">"""));
    }
}
