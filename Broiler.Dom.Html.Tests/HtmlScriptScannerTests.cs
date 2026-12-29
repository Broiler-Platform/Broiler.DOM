using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// What <see cref="HtmlScriptScanner"/> finds is what a host runs, so it has to leave out what a browser does not
/// run: the contents of a template are inert (HTML §4.12.3).
/// </summary>
/// <remarks>
/// It used to find the scripts in a template too. The expectations here are the scripts that a browser runs while it
/// loads the page. Only the last ones differ, where the scan is in doubt.
/// </remarks>
public sealed class HtmlScriptScannerTests
{
    private static string Scripts(string html) => string.Concat(HtmlScriptScanner.EnumerateScripts(html).Select(static script => script.RawContent));

    [Theory(Timeout = 600000)]
    [InlineData("<script>a</script><template><script>b</script></template><script>c</script>", "ac")]
    [InlineData("<TEMPLATE x='</template>'><script>a</script></Template ><script>b</script>", "b")]
    [InlineData("<template/><script>a</script></template><script>b</script>", "b")]
    [InlineData("<template><template></template><script>a</script></template><script>b</script>", "b")]
    [InlineData("<template><template><script>a</script></template></template><script>b</script>", "b")]
    [InlineData("<template><div><script>a</script></template><script>b</script>", "b")]
    [InlineData("<template><script>a</script>", "")]
    [InlineData("</template><template><script>a</script></template></template><script>b</script>", "b")]
    // What looks like a template there is text, or a comment.
    [InlineData("<!--<template>--><title><template></title><script>'<template>';</script><script>a</script>", "'<template>';a")]
    [InlineData("<!DOCTYPE template><script>a</script>", "a")]
    [InlineData("<template><!DOCTYPE template><script>a</script></template>", "")]
    public void A_Script_In_A_Template_Is_Not_Found(string html, string scripts) => Assert.Equal(scripts, Scripts(html));

    /// <summary>A template can also make the shadow root of the element around it. That one is live.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<div><template shadowrootmode=open><script>a</script></template></div><script>b</script>", "ab")]
    [InlineData("<div>\n  <template shadowrootmode=open><script>a</script></template></div>", "a")]
    [InlineData("<x-a>\n  <!-- x --><template shadowrootmode=\"CLOSED\"><p><script>a</script></p></template></x-a>", "a")]
    [InlineData("<div><template shadowrootmode=open><template><script>a</script></template><script>b</script></template></div>", "b")]
    [InlineData("<div><template shadowrootmode=open><p><template shadowrootmode=open><script>a</script></template></p></template></div>", "a")]
    [InlineData("<template><div><template shadowrootmode=open><script>a</script></template></div><script>b</script></template>", "")]
    // The text in the div opens the b again, which cannot have a shadow root. In front of the x-a it is open already.
    [InlineData("<p><b></p><div> <template shadowrootmode=open><script>a</script></template></div>", "")]
    [InlineData("<p><b></p><div><template shadowrootmode=open><script>a</script></template></div>", "a")]
    [InlineData("<p><b></p><x-a> <template shadowrootmode=open><script>a</script></template></x-a>", "a")]
    // No shadow root: the element cannot have one, or has one, or the mode is none.
    [InlineData("<ul><template shadowrootmode=open><script>a</script></template></ul>", "")]
    [InlineData("<div><template shadowrootmode=open></template><template shadowrootmode=open><script>a</script></template></div>", "")]
    [InlineData("<div><template shadowrootmode=none><script>a</script></template></div>", "")]
    [InlineData("<div><template shadowrootmode=' open'><script>a</script></template></div>", "")]
    [InlineData("<div><template shadowrootmode><script>a</script></template></div>", "")]
    [InlineData("<div><template><script>a</script></template></div>", "")]
    public void A_Script_In_A_Declarative_Shadow_Root_Is_Found(string html, string scripts) => Assert.Equal(scripts, Scripts(html));

    /// <summary>
    /// The scan builds no tree, so it is not always certain of the element around a template. A script that it misses
    /// does less harm than one that it finds and a browser does not run.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<div><p>x</p><template shadowrootmode=open><script>a</script></template></div>")]
    [InlineData("<b>x</b><div> <template shadowrootmode=open><script>a</script></template></div>")]
    [InlineData("<svg><template><script>a</script></template></svg>")]
    [InlineData("<body><template shadowrootmode=open><script>a</script></template>")]
    [InlineData("<ul><body><template shadowrootmode=open><script>a</script></template>")]
    public void A_Script_Is_Left_Out_In_Doubt(string html) => Assert.Empty(HtmlScriptScanner.EnumerateScripts(html));
}
