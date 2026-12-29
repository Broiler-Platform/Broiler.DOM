using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// <see cref="HtmlParseOptions.ReportParseErrors"/>: a document parse that is asked adds each parse
/// error it meets to its diagnostics, with a code, a line and a column, and builds the same tree.
/// </summary>
/// <remarks>
/// The question these answer is the one a page analysis asks of a page that renders wrong: which
/// markup did the parser have to repair, and how. Most cases are written to produce exactly one
/// error, so a report that fires where it should not fails as surely as one that is missing.
/// </remarks>
public sealed class HtmlParseErrorTests
{
    private static readonly HtmlParseOptions Reporting = new() { ReportParseErrors = true };

    private static IReadOnlyList<HtmlParseDiagnostic> Errors(string html) =>
        HtmlDocumentParser.ParseDocument(html, null, Reporting).Diagnostics;

    private static string[] Codes(string html) => [.. Errors(html).Select(error => error.Code ?? "(no code)")];

    private static string Token(HtmlToken token) =>
        $"{token.Type}:{token.Name}:{token.Data}:{string.Join(",", token.Attributes.Select(a => $"{a.Key}={a.Value}"))}:{token.SelfClosing}";

    [Theory(Timeout = 600000)]
    [InlineData("<p a=1 a=2></p>", "duplicate-attribute")]
    [InlineData("<div", "eof-in-tag")]
    [InlineData("<a href=\"x", "eof-in-tag")]
    [InlineData("<a href='x' href='&copy", "eof-in-tag")]
    [InlineData("<", "eof-before-tag-name")]
    [InlineData("a < b", "invalid-first-character-of-tag-name")]
    [InlineData("</ x>", "invalid-first-character-of-tag-name")]
    [InlineData("<?xml version=\"1.0\"?>", "unexpected-question-mark-instead-of-tag-name")]
    [InlineData("</>", "missing-end-tag-name")]
    [InlineData("<!-- x", "eof-in-comment")]
    [InlineData("<!-->", "abrupt-closing-of-empty-comment")]
    [InlineData("<!--->", "abrupt-closing-of-empty-comment")]
    [InlineData("<!-- x --!>", "incorrectly-closed-comment")]
    [InlineData("<!-- x --!", "eof-in-comment")]
    [InlineData("<![CDATA[x]]>", "cdata-in-html-content")]
    [InlineData("<!x>", "incorrectly-opened-comment")]
    [InlineData("<script>alert(1)", "eof-in-text")]
    [InlineData("<textarea>x", "eof-in-text")]
    [InlineData("<\u00E9>", "invalid-first-character-of-tag-name")]
    [InlineData("</\u00E9>", "invalid-first-character-of-tag-name")]
    [InlineData("<a href=\"x\"title=\"y\"></a>", "missing-whitespace-between-attributes")]
    [InlineData("<a href=\"x\"\u00A0title=\"y\"></a>", "missing-whitespace-between-attributes")]
    [InlineData("<a href=></a>", "missing-attribute-value")]
    [InlineData("<a b\"c></a>", "unexpected-character-in-attribute-name")]
    [InlineData("<a \"b></a>", "unexpected-character-in-attribute-name")]
    [InlineData("<a href=x\"y></a>", "unexpected-character-in-unquoted-attribute-value")]
    [InlineData("<a / href=x></a>", "unexpected-solidus-in-tag")]
    [InlineData("<a =x></a>", "unexpected-equals-sign-before-attribute-name")]
    [InlineData("<p></p x=1>", "end-tag-with-attributes")]
    [InlineData("<p></p/>", "end-tag-with-trailing-solidus")]
    [InlineData("<title></title x=1>", "end-tag-with-attributes")]
    [InlineData("<title></title/>", "end-tag-with-trailing-solidus")]
    [InlineData("<title></title x=\">", "eof-in-tag")]
    [InlineData("<p>&copy 2026", "missing-semicolon-after-character-reference")]
    [InlineData("<p title=\"&copy\">", "missing-semicolon-after-character-reference")]
    [InlineData("<p>&#169 2026", "missing-semicolon-after-character-reference")]
    [InlineData("<p>&copyrite;", "missing-semicolon-after-character-reference")]
    [InlineData("<p>&foo;", "unknown-named-character-reference")]
    [InlineData("<p>&#;", "absence-of-digits-in-numeric-character-reference")]
    [InlineData("<p>&#xg;", "absence-of-digits-in-numeric-character-reference")]
    [InlineData("<p>&#0;", "null-character-reference")]
    [InlineData("<p>&#x110000;", "character-reference-outside-unicode-range")]
    [InlineData("<p>&#xDFFF;", "surrogate-character-reference")]
    [InlineData("<p>&#xFDD0;", "noncharacter-character-reference")]
    [InlineData("<p>&#xFDEF;", "noncharacter-character-reference")]
    [InlineData("<p>&#x1FFFE;", "noncharacter-character-reference")]
    [InlineData("<p>&#146;", "control-character-reference")]
    [InlineData("<p>&#13;", "control-character-reference")]
    [InlineData("<p>&#127;", "control-character-reference")]
    [InlineData("<p>&#129;", "control-character-reference")]
    public void ATokenizerErrorIsReportedByTheCodeTheStandardGivesIt(string markup, string code) =>
        Assert.Equal([code], Codes("<!DOCTYPE html>" + markup));

    [Theory(Timeout = 600000)]
    [InlineData("<!DOCTYPE>", "missing-doctype-name")]
    [InlineData("<!DOCTYPE html", "eof-in-doctype")]
    [InlineData("<!DOCTYPE", "eof-in-doctype")]
    [InlineData("<p>x", "missing-doctype")]
    [InlineData("<!-- a comment -->\n<p>x", "missing-doctype")]
    [InlineData("<!DOCTYPE html><p>x</p><!DOCTYPE html>", "unexpected-doctype")]
    [InlineData("<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.01//EN\">", "legacy-doctype")]
    [InlineData("<!DOCTYPE svg>", "legacy-doctype")]
    public void ADoctypeErrorIsReported(string markup, string code) =>
        Assert.Equal([code], Codes(markup));

    [Theory(Timeout = 600000)]
    [InlineData("<div/>x</div>", "non-void-html-element-start-tag-with-trailing-solidus")]
    [InlineData("<svg><foreignObject><span/></span></foreignObject></svg>", "non-void-html-element-start-tag-with-trailing-solidus")]
    [InlineData("x</span>y", "unexpected-end-tag")]
    [InlineData("</br>", "unexpected-end-tag")]
    [InlineData("<img src=\"x\"></img>", "unexpected-end-tag")]
    [InlineData("<div><span>x</div>", "end-tag-closes-open-elements")]
    [InlineData("<b>x<p>y</b>z</p>", "unexpected-end-tag")]
    [InlineData("<ul><li><div>x<li>y</ul>", "start-tag-closes-open-elements")]
    [InlineData("<p><b>x<p>y</b>", "start-tag-closes-open-elements")]
    [InlineData("<h1>x<h2>y</h2>", "unexpected-start-tag")]
    [InlineData("<div><tr></div>", "unexpected-start-tag")]
    [InlineData("<title>x</title><head>", "unexpected-start-tag")]
    [InlineData("<p><image src=x /></p>", "unexpected-start-tag")]
    [InlineData("<main>", "unclosed-element")]
    public void ATreeConstructionErrorIsReported(string markup, string code) =>
        Assert.Equal([code], Codes("<!DOCTYPE html>" + markup));

    // Markup the Standard allows: optional end tags, void and foreign self-closing tags, a DOCTYPE
    // the "initial" insertion mode accepts.
    [Theory(Timeout = 600000)]
    [InlineData("<!DOCTYPE html><html><head><title>t</title></head><body><p>x</p></body></html>")]
    [InlineData("<!DOCTYPE html><ul><li>a<li>b</ul><p>c<dl><dt>d<dd>e</dl>")]
    [InlineData("<!DOCTYPE html><table><tr><td>x<td>y<tr><td>z</table>")]
    [InlineData("<!DOCTYPE html><table><caption>x<colgroup><col><thead><tr><th>y<tbody><tr><td><p>z<tfoot><tr><td>1</table>")]
    [InlineData("<!DOCTYPE html><select><optgroup label=x><option>a<option>b<optgroup label=y><option>c</select><ruby>a<rt>b<rp>c</ruby>")]
    [InlineData("<!DOCTYPE html><ul><li><p>a<li>b<ul><li>c</ul></ul><dl><dt>d<dd><p>e<dt>f</dl>")]
    [InlineData("<!DOCTYPE html><br/><img src=\"x\"/><input type=checkbox checked>")]
    [InlineData("<!DOCTYPE html><p>&lt;b&gt; &#169;&#xA9; &#10;&#x9;&#12; fish & chips, R&D, &x <a href=\"?a&copy=1&notit;&amp;b\">y</a>")]
    [InlineData("<!DOCTYPE html><svg><path d=\"M0 0\"/><circle r=\"1\"/></svg><math><mi/></math>")]
    [InlineData("<!DOCTYPE html><p>An icon <svg/> and a formula <math/></p>")]
    [InlineData("<!DOCTYPE html><title>Page</title><svg><title>Icon</title><title/></svg><math><title/></math>")]
    [InlineData("<!DOCTYPE html SYSTEM \"about:legacy-compat\"><p>x")]
    [InlineData("<!doctype HTML>\n<p>x</p>")]
    public void ConformingMarkupReportsNothing(string markup) => Assert.Empty(Errors(markup));

    [Fact(Timeout = 600000)]
    public void NothingIsReportedUnlessAskedAndAskingDoesNotChangeTheTree()
    {
        const string markup = "<p a=1 a=2>x</span><div/><main><!-- y";

        Assert.Empty(HtmlDocumentParser.ParseDocument(markup).Diagnostics);
        Assert.Empty(HtmlDocumentParser.ParseDocument(markup, null, new HtmlParseOptions()).Diagnostics);

        var quiet = HtmlDocumentParser.ParseDocument(markup).Document;
        var reported = HtmlDocumentParser.ParseDocument(markup, null, Reporting);
        Assert.NotEmpty(reported.Diagnostics);
        Assert.Equal(HtmlSerializer.Serialize(quiet), HtmlSerializer.Serialize(reported.Document));
    }

    [Fact(Timeout = 600000)]
    public void AFragmentParseReportsNothing() =>
        Assert.Empty(HtmlDocumentParser.ParseFragment("<p a=1 a=2>x</span><div/>", "div", Reporting).Diagnostics);

    // Input stream preprocessing turns each CRLF into one LF, so the offset counts the LF-only input;
    // the line and column are the same in either.
    [Fact(Timeout = 600000)]
    public void AnErrorIsLocatedByTheLineAndColumnOfTheOriginalInput()
    {
        var error = Assert.Single(Errors("<!DOCTYPE html>\r\n<p>x</p>\r\n  <div"));

        Assert.Equal("eof-in-tag", error.Code);
        Assert.Equal(3, error.Line);
        Assert.Equal(3, error.Column);
        Assert.Equal("<!DOCTYPE html>\n<p>x</p>\n  ".Length, error.SourceOffset);
    }

    [Theory(Timeout = 600000)]
    [InlineData("<!DOCTYPE html>\n<p>a\n b &copy c", 3, 4, "\"&copy\" has no semicolon and stands for '©' all the same, as in a browser.")]
    [InlineData("<!DOCTYPE html>\n<p title='a &#146;'>", 2, 13, "\"&#146;\" is a control character, and is read as the '’' of Windows-1252, as in a browser.")]
    [InlineData("<!DOCTYPE html>\n<p id='a' title=\"b &#1;\">", 2, 20, "\"&#1;\" is a control character.")]
    [InlineData("<!DOCTYPE html>\n<p title= x&foo;>", 2, 12, "\"&foo;\" is no name that this parser knows and stays text; a browser knows more of them.")]
    [InlineData("<!DOCTYPE html>\n<textarea>a<b> &#0;</textarea>", 2, 16, "\"&#0;\" is no character and becomes U+FFFD.")]
    [InlineData("<!DOCTYPE html>\n<p>a < b &#65 c", 2, 10, "\"&#65\" has no semicolon and is decoded all the same, as in a browser.")]
    public void ACharacterReferenceIsLocatedAtItsAmpersand(string markup, int line, int column, string message)
    {
        var error = Assert.Single(Errors(markup), error => error.Code!.Contains("character-reference", StringComparison.Ordinal));

        Assert.Equal((line, column), (error.Line, error.Column));
        Assert.Equal(message, error.Message);
    }

    /// <summary>An element of text that never ends has all that follows, so what matters is where it began.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("script")]
    [InlineData("textarea")]
    public void AnUnclosedTextElementIsLocatedAtItsStartTag(string name)
    {
        var error = Assert.Single(Errors($"<!DOCTYPE html>\n<p>a</p>\n b<{name} id=x>c</p>\n</{name}x>"));

        Assert.Equal(("eof-in-text", 3, 3), (error.Code, error.Line, error.Column));
        Assert.Equal($"<{name}> has no </{name}>: everything after its start tag became its text.", error.Message);
    }

    [Fact(Timeout = 600000)]
    public void AnUnclosedElementIsLocatedAtItsStartTagOutermostFirst()
    {
        var errors = Errors("<!DOCTYPE html>\n<div>\n  <p>x\n  <section>\n");

        Assert.Equal(
            ["unclosed-element@2:1 <div>", "unclosed-element@4:3 <section>"],
            errors.Select(error => $"{error.Code}@{error.Line}:{error.Column} {error.Message[..error.Message.IndexOf('>', StringComparison.Ordinal)]}>"));
    }

    [Theory(Timeout = 600000)]
    [InlineData("<div><span>x</p>", "</p> matches no open <p> and stands for an empty one, as in a browser.")]
    [InlineData("<div>x</span>", "</span> matches no open element and is ignored.")]
    [InlineData("<div><table><tr><td>x</div>", "</div> is ignored: the open <div> is outside the <td> it would have to close first.")]
    [InlineData("<span><div>x</span>", "</span> is ignored: the open <span> is outside the <div> it would have to close first.")]
    [InlineData("<h1>x</h2>", "</h2> closes the open <h1>, as a browser does.")]
    [InlineData("a</br>", "</br> is read as <br>, a line break, as a browser reads it.")]
    public void AnEndTagTheBuilderRepairsSaysWhatItDid(string markup, string message)
    {
        var error = Errors("<!DOCTYPE html>" + markup)[0];

        Assert.Equal("unexpected-end-tag", error.Code);
        Assert.Equal(message, error.Message);
    }

    [Theory(Timeout = 600000)]
    [InlineData("<b><i>x</b>", "end-tag-closes-open-elements", "</b> also closes <i>, still open inside it.")]
    [InlineData("<b><p>x</b>", "unexpected-end-tag", "</b> closes the <b> around the open <p>, which goes on without it, as in a browser.")]
    [InlineData("<b><table><tr><td>x</b>", "unexpected-end-tag", "</b> is ignored: the open <b> is outside the <td> it would have to close first.")]
    [InlineData("<form><div>x</form>", "unexpected-end-tag", "</form> ends the form, but not <div>, still open inside it, as in a browser.")]
    [InlineData("<div>x</form>", "unexpected-end-tag", "</form> matches no open element and is ignored.")]
    public void AMisnestedEndTagSaysWhatItDid(string markup, string code, string message)
    {
        var error = Errors("<!DOCTYPE html>" + markup)[0];

        Assert.Equal(code, error.Code);
        Assert.Equal(message, error.Message);
    }

    [Theory(Timeout = 600000)]
    [InlineData("<h1>x<h2>", "unexpected-start-tag", "<h2> closes the open <h1>, as a browser does.")]
    [InlineData("<a href=x>x<a href=y>", "unexpected-start-tag", "<a> closes the open <a>, as a browser does.")]
    [InlineData("<select><option>x<input>", "unexpected-start-tag", "<input> closes the open <select>, as a browser does.")]
    [InlineData("<form>x<form>", "unexpected-start-tag", "<form> is ignored: another form is still open.")]
    [InlineData("<div><td>x", "unexpected-start-tag", "<td> is ignored outside of a table.")]
    [InlineData("<image>", "unexpected-start-tag", "<image> is not an element of HTML and stands for <img>, as in a browser.")]
    [InlineData("<table><td>x", "unexpected-start-tag", "<td> is not in a row, and opens one.")]
    [InlineData("<table><tr><td><div><b>x<tr>", "start-tag-closes-open-elements", "<tr> also closes <b>, <div>, still open inside what it ends.")]
    public void AStartTagTheBuilderRepairsSaysWhatItDid(string markup, string code, string message)
    {
        var error = Errors("<!DOCTYPE html>" + markup)[0];

        Assert.Equal(code, error.Code);
        Assert.Equal(message, error.Message);
    }

    /// <summary>A formatting element that goes on in the next block is still the one of its start tag.</summary>
    [Fact(Timeout = 600000)]
    public void AFormattingElementThatGoesOnIsLocatedAtItsStartTag()
    {
        var error = Errors("<!DOCTYPE html>\n<p>\n<b>x\n<p>y").Single(error => error.Code == "unclosed-element");

        Assert.Equal((3, 1), (error.Line, error.Column));
    }

    /// <summary>What ended between a formatting element and a block is not open any more, so nothing else closes it.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<b><span><div>x</b>", "unclosed-element <div> is still open at the end of the input.")]
    [InlineData("<section><b><span><div>x</b></section>", "end-tag-closes-open-elements </section> also closes <div>, still open inside it.")]
    [InlineData("<form><b><span><div>x</b></form></div>", "unexpected-end-tag </form> ends the form, but not <div>, still open inside it, as in a browser.")]
    [InlineData("<b><span><div>x</b></span></div>", "unexpected-end-tag </span> matches no open element and is ignored.")]
    public void AnElementThatEndedAroundABlockIsNotReportedAgain(string markup, string expected)
    {
        var errors = Errors("<!DOCTYPE html>" + markup).Select(error => $"{error.Code} {error.Message}");

        Assert.Equal(["unexpected-end-tag </b> closes the <b> around the open <div>, which goes on without it, as in a browser.", expected], errors);
    }

    [Fact(Timeout = 600000)]
    public void AnEndTagThatClosesOthersNamesThem()
    {
        var error = Assert.Single(Errors("<!DOCTYPE html><section><div><b><i>x</section>"));

        Assert.Equal("end-tag-closes-open-elements", error.Code);
        Assert.Contains("<i>, <b>, <div>", error.Message, StringComparison.Ordinal);
    }

    [Fact(Timeout = 600000)]
    public void TheTokenizerReportsToACallersListAndEmitsTheSameTokens()
    {
        const string markup = "<p a=1 a=2 b=\"x\"c>y</p x><!-- z";
        var errors = new List<HtmlParseDiagnostic>();

        var reported = HtmlTokenizer.Tokenize(markup, errors).Select(Token).ToArray();
        var quiet = HtmlTokenizer.Tokenize(markup).Select(Token).ToArray();

        Assert.Equal(quiet, reported);
        Assert.Equal(
            ["duplicate-attribute", "missing-whitespace-between-attributes", "end-tag-with-attributes", "eof-in-comment"],
            errors.Select(error => error.Code));
    }
}
