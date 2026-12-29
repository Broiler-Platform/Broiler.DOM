using System.Linq;
using Xunit;

namespace Broiler.Dom.Html.Tests;

public sealed class HtmlMetaScannerTests
{
    [Fact(Timeout = 600000)]
    public void FindHttpEquivContent_And_CspPolicy_Find_Matching_Content()
    {
        var html = """
            <html>
            <head>
                <!-- <meta http-equiv="Content-Security-Policy" content="script-src 'none'"> -->
                <meta http-equiv="content-security-policy" content="default-src 'self'; img-src *">
                <meta http-equiv="refresh" content="5; url=https://example.com">
            </head>
            </html>
            """;

        Assert.Equal("default-src 'self'; img-src *", HtmlMetaScanner.FindCspPolicyContent(html));
        Assert.Equal("default-src 'self'; img-src *", HtmlMetaScanner.FindHttpEquivContent(html, "Content-Security-Policy"));
        Assert.Equal("5; url=https://example.com", HtmlMetaScanner.FindMetaRefreshContent(html));

        // CSP does not match when http-equiv has trailing whitespace (HTML / CSP §8.1.1 exact match)
        var htmlTrailingSpace = "<meta http-equiv=\"Content-Security-Policy \" content=\"style-src *\">";
        Assert.Null(HtmlMetaScanner.FindCspPolicyContent(htmlTrailingSpace));

        // Refresh DOES match when http-equiv has surrounding whitespace
        var refreshTrailingSpace = "<meta http-equiv=\"  refresh  \" content=\"0; url=/next\">";
        Assert.Equal("0; url=/next", HtmlMetaScanner.FindMetaRefreshContent(refreshTrailingSpace));
    }

    [Fact(Timeout = 600000)]
    public void FindAllHttpEquivContents_Enumerates_All_Matching_Tags()
    {
        var html = """
            <meta http-equiv="refresh" content="1">
            <meta http-equiv="REFRESH" content="2; url=/next">
            <meta http-equiv="other" content="3">
            """;

        var contents = HtmlMetaScanner.FindAllHttpEquivContents(html, "refresh").ToArray();
        Assert.Equal(["1", "2; url=/next"], contents);
    }

    private static string Meta(string name, string content) => $"<meta http-equiv={name} content=\"{content}\">";

    /// <summary>
    /// A meta element has an effect in the tree of the document only. One in a template used to be found all the same, and
    /// so was what only looks like one, in the text of an SVG.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<template>*</template>")]
    [InlineData("<TEMPLATE title='</template>'>*</Template >")]
    [InlineData("<template><template></template>*</template>")]
    [InlineData("<div><template shadowrootmode=open>*</template></div>")]
    [InlineData("<svg><![CDATA[>*]]></svg>")]
    [InlineData("<svg><style><a title='</style>*'></a></style></svg>")]
    public void A_Meta_Element_In_A_Template_Or_In_Text_Has_No_Effect(string template)
    {
        template = template.Replace("*", "<meta http-equiv=refresh content=0;url=/a>");
        var page = template + Meta("refresh", "0; url=/b");

        Assert.Equal(["0; url=/b"], HtmlMetaScanner.FindAllHttpEquivContents(page, "refresh"));
        Assert.Equal("0; url=/b", HtmlMetaScanner.FindMetaRefreshContent(page));
        Assert.Null(HtmlMetaScanner.FindMetaRefreshContent(template));
    }

    /// <summary>
    /// A policy counts in the head only (HTML §4.2.5.3). The head goes on after its end tag, up to what opens the body. A
    /// policy in the body used to be found all the same, and so was one in a template.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("*", true)]
    [InlineData("<!DOCTYPE html>\n<html>\n<head>\n<!--x--> *", true)]
    [InlineData("<title>x</title><style>x</style><script>x</script><noscript>x</noscript><noframes>x</noframes>*", true)]
    [InlineData("<meta charset=utf-8><base><basefont><bgsound><link>*", true)]
    [InlineData("<html><head></head> <head><html>*", true)]
    [InlineData("</p></div>*", true)]
    [InlineData("<head></head><template><p>x</p></template>*", true)]
    [InlineData("\uFEFF<!DOCTYPE html>\0&#32;*", true)]
    [InlineData("<template><svg><title></template>*", true)]
    [InlineData("<template><svg><template><p></template>*", true)]
    [InlineData("<body>*", false)]
    [InlineData("<head>x*", false)]
    [InlineData("<title>x</title>x*", false)]
    [InlineData("&nbsp;*", false)]
    [InlineData("<p></p>*", false)]
    [InlineData("<svg></svg>*", false)]
    [InlineData("<noembed></noembed>*", false)]
    [InlineData("<head></head></body>*", false)]
    [InlineData("</html>*", false)]
    [InlineData("</br>*", false)]
    [InlineData("<frameset>*", false)]
    [InlineData("<template>*</template>", false)]
    [InlineData("<template><template></template>*</template>", false)]
    [InlineData("<template></body></template><template>*</template>", false)]
    [InlineData("<template><svg><title><![CDATA[</title></template>*", false)]
    public void A_Policy_Counts_In_The_Head_Only(string page, bool isInHead)
    {
        page = page.Replace("*", Meta("Content-Security-Policy", "script-src 'none'"));
        string[] policies = isInHead ? ["script-src 'none'"] : [];

        Assert.Equal(policies, HtmlMetaScanner.FindAllHttpEquivContents(page, "content-security-policy"));
        Assert.Equal(policies.FirstOrDefault(), HtmlMetaScanner.FindCspPolicyContent(page));
    }

    /// <summary>The one in the template came first, so it used to be returned in place of the one that the page has.</summary>
    [Fact(Timeout = 600000)]
    public void The_Policy_Of_A_Page_Is_The_First_One_That_Counts()
    {
        var page = $"<template>{Meta("Content-Security-Policy", "script-src *")}</template>" +
            Meta("Content-Security-Policy", "script-src 'none'") + "<body>" + Meta("Content-Security-Policy", "img-src *");

        Assert.Equal("script-src 'none'", HtmlMetaScanner.FindCspPolicyContent(page));
        Assert.Equal(["script-src 'none'"], HtmlMetaScanner.FindAllHttpEquivContents(page, "Content-Security-Policy"));
    }

    [Fact(Timeout = 600000)]
    public void FindMetaColorScheme_Finds_First_Valid_Outside_Shadow_Tree()
    {
        var doc = new DomDocument();
        var html = doc.CreateElement("html");
        var head = doc.CreateElement("head");

        // Invalid comma-separated content: should be skipped
        var invalidMeta = doc.CreateElement("meta");
        invalidMeta.SetAttribute("name", "color-scheme");
        invalidMeta.SetAttribute("content", "light,dark");
        head.AppendChild(invalidMeta);

        // Valid meta inside shadow root: should be skipped per HTML §4.2.5.3
        var shadowHost = doc.CreateElement("div");
        var shadowRoot = doc.CreateElement("#shadow-root");
        var shadowMeta = doc.CreateElement("meta");
        shadowMeta.SetAttribute("name", "color-scheme");
        shadowMeta.SetAttribute("content", "dark");
        shadowRoot.AppendChild(shadowMeta);
        shadowHost.AppendChild(shadowRoot);
        head.AppendChild(shadowHost);

        // First valid meta in light tree: should be chosen
        var validMeta = doc.CreateElement("meta");
        validMeta.SetAttribute("name", "color-scheme");
        validMeta.SetAttribute("content", "  light dark  ");
        head.AppendChild(validMeta);

        // Later valid meta: should be ignored
        var secondValidMeta = doc.CreateElement("meta");
        secondValidMeta.SetAttribute("name", "color-scheme");
        secondValidMeta.SetAttribute("content", "only dark");
        head.AppendChild(secondValidMeta);

        html.AppendChild(head);
        doc.AppendChild(html);

        Assert.Equal("light dark", HtmlMetaScanner.FindMetaColorScheme(doc));
    }

    [Theory(Timeout = 600000)]
    [InlineData("normal", true)]
    [InlineData("light", true)]
    [InlineData("dark", true)]
    [InlineData("only", true)]
    [InlineData("light dark", true)]
    [InlineData("dark light", true)]
    [InlineData("only light", true)]
    [InlineData("custom-ident_123", true)]
    [InlineData("light,dark", false)]
    [InlineData("light;dark", false)]
    [InlineData("light/dark", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void IsValidColorSchemeValue_Validates_Css_Syntax(string? content, bool expected)
    {
        Assert.Equal(expected, HtmlMetaScanner.IsValidColorSchemeValue(content));
    }
}
