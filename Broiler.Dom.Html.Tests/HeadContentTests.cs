using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// What belongs in the head goes there as long as nothing has opened the body, also after the end tag of the head (HTML
/// §13.2.6.4.4 and §13.2.6.4.6).
/// </summary>
/// <remarks>
/// A <c>&lt;template&gt;</c> and a <c>&lt;noframes&gt;</c> used to open the body, and so did a null character. The title
/// and the style sheets behind one of them went into the body, and so did a policy. What is expected here is what a
/// browser makes of each page.
/// </remarks>
public sealed class HeadContentTests
{
    private static readonly HtmlParseOptions Allowed = new(AllowDeclarativeShadowRoots: true);

    [Theory(Timeout = 600000)]
    [InlineData("<template><p>x</p></template><title>t</title><style>s</style><p>y",
        "<head><template><p>x</p></template><title>t</title><style>s</style></head><body><p>y</p></body>")]
    [InlineData("<noframes><p></noframes><title>t</title>x",
        "<head><noframes><p></noframes><title>t</title></head><body>x</body>")]
    [InlineData("</head><template>a</template><link><noframes>n</noframes><p>y",
        "<head><template>a</template><link><noframes>n</noframes></head><body><p>y</p></body>")]
    [InlineData("<template></head></body></html><p>x</template> <title>t</title>y",
        "<head><template><p>x</p></template> <title>t</title></head><body>y</body>")]
    [InlineData("<template><div></p></br></div></template><title>t</title>x",
        "<head><template><div><p></p><br></div></template><title>t</title></head><body>x</body>")]
    [InlineData("<title>a\0b</title><script>\0</script><p>\0<textarea>\0</textarea>",
        "<head><title>a\uFFFDb</title><script>\uFFFD</script></head><body><p><textarea>\uFFFD</textarea></p></body>")]
    [InlineData("<head><template><title>a</title><meta><noframes>n</noframes></template> <title>t</title></head>x",
        "<head><template><title>a</title><meta><noframes>n</noframes></template> <title>t</title></head><body>x</body>")]
    [InlineData("<template><template>a</template><p>b</template><base>c",
        "<head><template><template>a</template><p>b</p></template><base></head><body>c</body>")]
    [InlineData("<template><body class=a><html class=b><head class=c></template><body class=d>x",
        "<head><template></template></head><body class=\"d\">x</body>")]
    [InlineData("<template><div>a</template><script>s</script><template>b",
        "<head><template><div>a</div></template><script>s</script><template>b</template></head><body></body>")]
    [InlineData("\0<title>t</title>a\0b",
        "<head><title>t</title></head><body>ab</body>")]
    [InlineData("<head>\0 \0<title>t</title>",
        "<head> <title>t</title></head><body></body>")]
    [InlineData("x<template>a</template><title>t</title>",
        "<head></head><body>x<template>a</template><title>t</title></body>")]
    [InlineData("<body><template>a</template><noframes>n</noframes>",
        "<head></head><body><template>a</template><noframes>n</noframes></body>")]
    [InlineData("<p>x</p></body><template>a</template>",
        "<head></head><body><p>x</p><template>a</template></body>")]
    [InlineData("<template shadowrootmode=open><p>x</p></template><title>t</title>",
        "<head><template shadowrootmode=\"open\"><p>x</p></template><title>t</title></head><body></body>")]
    public void It_Goes_Into_The_Head_Until_Something_Opens_The_Body(string html, string headAndBody)
    {
        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html, null, Allowed).Document;

        Assert.Equal(headAndBody, HtmlSerializer.Serialize(document.Head!) + HtmlSerializer.Serialize(document.Body!));
    }

    /// <summary>A head cannot have a shadow root. The template of one stays an ordinary one there, and its contents inert.</summary>
    [Fact(Timeout = 600000)]
    public void A_Declarative_Shadow_Root_In_The_Head_Is_Reported()
    {
        var result = HtmlDocumentParser.ParseDocument("<!DOCTYPE html><template shadowrootmode=open><p>x</p></template>", null, Allowed);

        Assert.Null(result.Document.Body!.InternalShadowRoot);
        Assert.Contains("inside <head> stays an ordinary template", Assert.Single(result.Diagnostics).Message);
    }
}
