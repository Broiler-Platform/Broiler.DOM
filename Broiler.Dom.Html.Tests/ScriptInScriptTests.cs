using System.Diagnostics;
using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// A <c>&lt;!--</c> in a script begins a text that looks like a comment and goes up to the next <c>--&gt;</c>. A script in
/// there has an end tag of its own, which does not end the script around it: the script data escaped and
/// double escaped states (HTML §13.2.5.20 to §13.2.5.31).
/// </summary>
/// <remarks>
/// The first <c>&lt;/script&gt;</c> used to end the outer script in any case. What came after it was markup here, where a
/// browser and a filter that reads the page as a browser does have script text.
/// </remarks>
public sealed class ScriptInScriptTests
{
    [Theory(Timeout = 600000)]
    [InlineData("<!--<script></script><img onerror=f()>")]
    [InlineData("<!--<SCRIPT></Script>")]
    [InlineData("<!--<script/></script>-->")]
    [InlineData("<!--<script\n></script\t>")]
    [InlineData("<!--<script></script><script></script>")]
    [InlineData("<!-- a <script> b </script> c --> d ")]
    [InlineData("<!--<script>--!></script>")]
    [InlineData("<!--<script></scriptx></script>")]
    [InlineData("<!--<script><script></script>")]
    // The end tag after these ends the script, since no other one is open there.
    [InlineData("a<b")]
    [InlineData("<script>")]
    [InlineData("<!--")]
    [InlineData("<!-<script>")]
    [InlineData("<!--<scriptx>")]
    [InlineData("<!--<script-->")]
    [InlineData("<!--<script>-->")]
    [InlineData("<!--><script>")]
    [InlineData("<!---><script>")]
    [InlineData("<!--a--><script>")]
    [InlineData("<!--a--><!--<script></script>--><script>")]
    public void The_Script_Ends_Where_It_Does_In_A_Browser(string text)
    {
        var body = $"<body><script>{text}</script>b</body>";

        Assert.Equal(body, HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument(body).Document.Body!));
        Assert.Equal(text, Assert.Single(HtmlScriptScanner.EnumerateScripts(body)).RawContent);
    }

    /// <summary>Only a script has these states.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("style")]
    [InlineData("xmp")]
    [InlineData("textarea")]
    public void Another_Text_Element_Ends_At_Its_First_End_Tag(string name)
    {
        var fragment = HtmlDocumentParser.ParseFragment($"<{name}><!--<{name}></{name}>b", "div").Fragment;

        Assert.Equal(2, fragment.ChildNodes.Count);
        Assert.Equal(($"<!--<{name}>", "b"), (fragment.FirstChild!.TextContent, fragment.LastChild!.TextContent));
    }

    /// <summary>The rest of the page is the script then, which the errors have to explain.</summary>
    [Fact(Timeout = 600000)]
    public void An_Inner_Script_Without_An_End_Of_Its_Own_Takes_The_Rest_Of_The_Page()
    {
        const string page = "<!DOCTYPE html><script>a<!--<script></script><p>b";
        var result = HtmlDocumentParser.ParseDocument(page, null, new HtmlParseOptions { ReportParseErrors = true });

        Assert.Equal("a<!--<script></script><p>b", Assert.Single(result.Document.GetElementsByTagName("script")).TextContent);
        Assert.Equal(
            [("eof-in-script-html-comment-like-text", page.IndexOf("<!--")), ("eof-in-text", page.IndexOf("<script>"))],
            result.Diagnostics.Select(static error => (error.Code, error.SourceOffset)));
    }

    /// <summary>
    /// The end of such a comment is not looked for behind the script. A page of nothing but such scripts would take the
    /// square of its length, which is ten seconds for two megabytes.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Comment_Without_An_End_Does_Not_Cost_The_Square_Of_The_Page()
    {
        // Both pages have as many scripts of the same length, and take about the same time. The square is some fifty
        // times as much at this size.
        var plain = Milliseconds("<script>x!--</script>");
        Assert.InRange(Milliseconds("<script><!--</script>"), 0, 10 * plain);

        static double Milliseconds(string script)
        {
            var page = string.Concat(Enumerable.Repeat(script, 100_000));
            return Enumerable.Range(0, 3).Min(_ =>
            {
                var watch = Stopwatch.StartNew();
                Assert.Equal(300_001, HtmlTokenizer.Tokenize(page).Count());
                return watch.Elapsed.TotalMilliseconds;
            });
        }
    }
}
