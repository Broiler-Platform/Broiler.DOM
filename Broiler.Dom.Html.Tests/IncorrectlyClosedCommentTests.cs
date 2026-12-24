using System.Linq;
using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// <c>--!&gt;</c> ends a comment, as <c>--&gt;</c> does. HTML §13.2.5.52 (the comment end bang state) calls it
/// the incorrectly-closed-comment parse error.
/// </summary>
/// <remarks>
/// The tokenizer did not have this state, so the comment went on to the next <c>--&gt;</c>. The markup between
/// them was gone, and so was all the rest of the page if there was no other one.
/// Each expected result here is the one of browsers.
/// </remarks>
public sealed class IncorrectlyClosedCommentTests
{
    private static string Tokens(string html) =>
        string.Join(" ", new HtmlTokenizer().Tokenize(html).Where(token => token.Type != TokenType.EndOfFile).Select(token => token.Type switch
        {
            TokenType.Comment => $"{{{token.Data}}}",
            TokenType.Character => $"'{token.Data}'",
            TokenType.StartTag => $"<{token.Name}>",
            _ => token.Type.ToString(),
        }));

    [Theory(Timeout = 600000)]
    [InlineData("<!--a--!>b", "{a} 'b'")]
    [InlineData("<!----!>b", "{} 'b'")]
    [InlineData("<!--a--!><p>b<!--c-->d", "{a} <p> 'b' {c} 'd'")]
    [InlineData("<!--a--!>b<!--c--!>d", "{a} 'b' {c} 'd'")]
    [InlineData("<!--a---!>b", "{a-} 'b'")]
    [InlineData("<!--a--!--!>b", "{a--!} 'b'")]
    [InlineData("<!--a <!-- b --!> c --> d", "{a <!-- b } ' c --> d'")]
    public void It_Ends_The_Comment(string html, string tokens) =>
        Assert.Equal(tokens, Tokens(html));

    [Theory(Timeout = 600000)]
    [InlineData("<!--a--!b-->c", "{a--!b} 'c'")]
    [InlineData("<!--a--! >b-->c", "{a--! >b} 'c'")]
    [InlineData("<!--a--!!>b-->c", "{a--!!>b} 'c'")]
    [InlineData("<!--a--!-->b", "{a--!} 'b'")]
    [InlineData("<!--a--!->b-->c", "{a--!->b} 'c'")]
    [InlineData("<!--a-!>b-->c", "{a-!>b} 'c'")]
    [InlineData("<!--a!>b-->c", "{a!>b} 'c'")]
    // A comment has to have begun: these two dashes are the ones that open it.
    [InlineData("<!--!>b-->c", "{!>b} 'c'")]
    [InlineData("<!---!>b-->c", "{-!>b} 'c'")]
    public void Anything_Else_Is_Part_Of_The_Comment(string html, string tokens) =>
        Assert.Equal(tokens, Tokens(html));

    [Theory(Timeout = 600000)]
    [InlineData("<!--a--!", "{a}")]
    [InlineData("<!--a--!-", "{a--!}")]
    [InlineData("<!--a--!--", "{a--!}")]
    [InlineData("<!--a--!b", "{a--!b}")]
    public void The_End_Of_The_Input_Ends_It_Too(string html, string tokens) =>
        Assert.Equal(tokens, Tokens(html));

    [Fact(Timeout = 600000)]
    public void What_Comes_After_It_Is_On_The_Page()
    {
        const string page = "<!-- a --!><!DOCTYPE html><title>t</title><p>x</p><!-- b --!><script>run()</script><p>y</p>";

        var result = HtmlDocumentParser.ParseDocument(page);

        Assert.False(result.IsQuirksMode);
        Assert.Equal("t", result.Title);
        Assert.Equal("<body><p>x</p><!-- b --><script>run()</script><p>y</p></body>", HtmlSerializer.Serialize(result.Document.Body!));
        Assert.Equal("run()", Assert.Single(HtmlScriptScanner.EnumerateScripts(page)).RawContent);
        Assert.Equal("a<!--b-->c", HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment("a<!--b--!>c", "div").Fragment));
    }
}
