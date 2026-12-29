using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// What <see cref="HtmlScriptScanner"/> finds is what a host runs, so it has to leave out what a browser does not
/// run: the contents of a template are inert (HTML §4.12.3), and what looks like a tag can be text in an SVG.
/// </summary>
/// <remarks>
/// The expectations here are the scripts that a browser runs while it loads the page. The scan went by the tags alone
/// once, and was wrong or in doubt in many of these.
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
    // Which element is around the template, takes a tree to tell.
    [InlineData("<div><p>x</p><template shadowrootmode=open><script>a</script></template></div>", "a")]
    [InlineData("<b>x</b><div> <template shadowrootmode=open><script>a</script></template></div>", "a")]
    [InlineData("<body><template shadowrootmode=open><script>a</script></template>", "a")]
    [InlineData("<template shadowrootmode=open><script>a</script></template>", "")]
    [InlineData("<ul><body><template shadowrootmode=open><script>a</script></template>", "")]
    [InlineData("<div><template shadowrootmode=open><template></template></template><template><script>a</script></template></div><script>b</script>", "b")]
    public void A_Script_In_A_Declarative_Shadow_Root_Is_Found(string html, string scripts) => Assert.Equal(scripts, Scripts(html));

    /// <summary>
    /// A style or a title in an SVG can have elements in it, so a tag in one of their attributes is not a tag, and a
    /// CDATA section is text. A host ran the script in each of the first ones, where a browser only shows it.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<svg><style><a title='</style><script>a</script>'></a></style></svg>", "")]
    [InlineData("<svg><title><style></title><script>a</script></style></svg>", "")]
    [InlineData("<svg><![CDATA[><script>a</script>]]></svg>", "")]
    [InlineData("<svg><title><![CDATA[</title><script>a</script>]]></title></svg><script>b</script>", "b")]
    [InlineData("<math><style><mi title='</style><script>a</script>'></mi></style></math>", "")]
    [InlineData("<svg><style>.a{}</style><title>x</title></svg><script>a</script>", "a")]
    [InlineData("<svg><style><p></style><script>a</script>", "a")]
    [InlineData("<svg><desc><style><i title='</style><script>a</script>'></desc></svg>", "a")]
    public void What_Is_Text_In_An_Svg_Is_No_Script(string html, string scripts) => Assert.Equal(scripts, Scripts(html));

    /// <summary>
    /// A script in SVG runs as one in HTML does, but its code is written like any other text there. One in MathML is an
    /// element without a meaning.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<svg><script>a</script></svg>", "a")]
    [InlineData("<svg><g><script>1 &lt; 2</script></g></svg>", "1 < 2")]
    [InlineData("<svg><script><![CDATA[1 < 2]]></script></svg>", "1 < 2")]
    [InlineData("<svg><script>1 <!-- x -->+ 2</script></svg>", "1 + 2")]
    [InlineData("<svg><script>1 <g>x</g>+ 2</script></svg>", "1 + 2")]
    [InlineData("<svg><script>a</svg>", "")]
    [InlineData("<svg><script>a<p>b</script>", "")]
    [InlineData("<svg><script>a", "")]
    [InlineData("<svg><script>a<script>b</script>c</script></svg>", "bac")]
    [InlineData("<svg><script/>a</svg><script>b</script>", "b")]
    [InlineData("<svg><template><script>a</script></template></svg>", "a")]
    [InlineData("<svg><foreignObject><script>1 &lt; 2</script></foreignObject></svg>", "1 &lt; 2")]
    [InlineData("<math><script>a</script></math>", "")]
    [InlineData("<math><mi><script>a</script></mi></math>", "a")]
    public void A_Script_In_An_Svg_Runs(string html, string scripts) => Assert.Equal(scripts, Scripts(html));

    /// <summary>The empty one is a script as well. It can have the address of its code in an attribute.</summary>
    [Fact(Timeout = 600000)]
    public void A_Self_Closing_Script_In_An_Svg_Is_Found_With_Its_Attributes()
    {
        var script = Assert.Single(HtmlScriptScanner.EnumerateScripts("<svg><script href=a.js />x</svg>"));

        Assert.Equal(("a.js", ""), (script.Attributes["href"], script.RawContent));
    }

    /// <summary>A frameset takes the place of the body, and a browser ignores all in it but the frames.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("<script>a</script><frameset><script>b</script><frame></frameset><script>c</script>", "a")]
    [InlineData("<frameset><noframes><script>a</script></noframes></frameset>", "")]
    [InlineData("<body><frameset><script>a</script></frameset>", "a")]
    [InlineData("<template><frameset></template><script>a</script>", "a")]
    public void A_Script_In_A_Frameset_Is_Not_Found(string html, string scripts) => Assert.Equal(scripts, Scripts(html));

    /// <summary>
    /// A page can break off in its last script. That one is found with what there is of it, although a browser does not
    /// run it.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void An_Unterminated_Script_Goes_Up_To_The_End() =>
        Assert.Equal("ab</p>", Scripts("<script>a</script><script>b</p>"));

    /// <summary>The scan reads as far as it is asked to, and starts anew each time.</summary>
    [Fact(Timeout = 600000)]
    public void The_Scripts_Can_Be_Enumerated_Again()
    {
        var scripts = HtmlScriptScanner.EnumerateScripts("<script>a</script><div><script>b</script>");

        Assert.Equal("a", scripts.First().RawContent);
        Assert.Equal(["a", "b"], scripts.Select(static script => script.RawContent));
    }
}
