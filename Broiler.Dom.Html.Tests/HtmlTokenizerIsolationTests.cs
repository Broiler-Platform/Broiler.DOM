using Xunit;

namespace Broiler.Dom.Html.Tests;

public sealed class HtmlTokenizerIsolationTests
{
    [Fact]
    public void Interleaved_Inputs_On_One_Tokenizer_Keep_Their_Own_State()
    {
        _ = new HtmlTokenizer();
        using var first = HtmlTokenizer.Tokenize("<script>a < b</script>").GetEnumerator();
        using var second = HtmlTokenizer.Tokenize("<p>second</p>").GetEnumerator();

        Assert.True(first.MoveNext());
        Assert.Equal("script", first.Current.Name);
        Assert.True(second.MoveNext());
        Assert.Equal("p", second.Current.Name);
        Assert.True(first.MoveNext());
        Assert.Equal("a < b", first.Current.Data);
        Assert.True(second.MoveNext());
        Assert.Equal("second", second.Current.Data);
        Assert.True(first.MoveNext());
        Assert.Equal("script", first.Current.Name);
        Assert.True(second.MoveNext());
        Assert.Equal("p", second.Current.Name);
    }

    [Fact]
    public void The_Same_Sequence_Can_Be_Enumerated_Concurrently_And_Replayed()
    {
        var sequence = HtmlTokenizer.Tokenize("<div title='one'>text</div>");
        using var first = sequence.GetEnumerator();
        using var second = sequence.GetEnumerator();
        Assert.True(first.MoveNext());
        Assert.True(first.MoveNext());
        Assert.Equal("text", first.Current.Data);
        Assert.True(second.MoveNext());
        Assert.Equal("one", second.Current.Attributes["title"]);
        Assert.True(first.MoveNext());
        Assert.Equal(TokenType.EndTag, first.Current.Type);
        Assert.True(second.MoveNext());
        Assert.Equal("text", second.Current.Data);
        Assert.Equal([TokenType.StartTag, TokenType.Character, TokenType.EndTag, TokenType.EndOfFile],
            sequence.Select(token => token.Type));
    }

    [Fact]
    public void Long_Attribute_Names_Keep_Duplicate_And_Empty_Attribute_Behavior()
    {
        var name = new string('a', 4096);
        var token = HtmlTokenizer.Tokenize($"<div {name}='first' {name}='second' disabled>").First();
        Assert.Equal(2, token.Attributes.Count);
        Assert.Equal("first", token.Attributes[name]);
        Assert.Equal(string.Empty, token.Attributes["disabled"]);
    }

    [Fact]
    public void A_Repeated_Name_Is_One_String()
    {
        var tokens = HtmlTokenizer.Tokenize("<p class=a></P><p CLASS=b><pre classes=c>").ToList();
        Assert.Equal(["p", "p", "p", "pre"], tokens.SkipLast(1).Select(token => token.Name));
        Assert.Same(tokens[0].Name, tokens[1].Name);
        Assert.Same(tokens[0].Name, tokens[2].Name);

        var attributeNames = tokens.SelectMany(token => token.Attributes.Keys).ToList();
        Assert.Equal(["class", "class", "classes"], attributeNames);
        Assert.Same(attributeNames[0], attributeNames[1]);
    }

    [Theory]
    [InlineData(32)]
    [InlineData(33)]
    public void Names_Around_The_Longest_Shared_One_Are_Read_Whole(int length)
    {
        var name = new string('a', length);
        var tokens = HtmlTokenizer.Tokenize($"<{name} {name}b=1></{name}>").ToList();
        Assert.Equal(name, tokens[0].Name);
        Assert.Equal(name, tokens[1].Name);
        Assert.Equal(name + "b", Assert.Single(tokens[0].Attributes).Key);
    }
}
