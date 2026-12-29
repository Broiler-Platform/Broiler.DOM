using Broiler.Dom;
using Broiler.Dom.Html;
using Xunit;

namespace Broiler.Dom.Html.Tests;

/// <summary>
/// An <c>&lt;image&gt;</c> stands for an <c>&lt;img&gt;</c> (HTML §13.2.6.4.7), a mistake that browsers have always
/// put up with. Only SVG has an element of this name.
/// </summary>
/// <remarks>
/// It used to be an unknown element that took what follows as its content, so there was no picture.
/// Each expected tree here is the one that browsers build.
/// </remarks>
public sealed class ImageStartTagTests
{
    private static string Body(string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document.Body!);

    private static string Fragment(string context, string html) =>
        HtmlSerializer.Serialize(HtmlDocumentParser.ParseFragment(html, context).Fragment);

    [Theory(Timeout = 600000)]
    [InlineData("<image src=\"a.png\" alt=\"x\">b", "<body><img src=\"a.png\" alt=\"x\">b</body>")]
    [InlineData("<p>a<IMAGE SRC=\"a.png\"/>b</p>", "<body><p>a<img src=\"a.png\">b</p></body>")]
    [InlineData("<image>a</image>b", "<body><img>ab</body>")]
    [InlineData("<b><p>a</b><image>", "<body><b></b><p><b>a</b><img></p></body>")]
    [InlineData("<table><image><tr><td><image></table>", "<body><img><table><tbody><tr><td><img></td></tr></tbody></table></body>")]
    [InlineData("<p><template><image>a</template>", "<body><p><template><img>a</template></p></body>")]
    [InlineData("<picture><source srcset=\"a\"><image src=\"b\"></picture>c",
        "<body><picture><source srcset=\"a\"><img src=\"b\"></picture>c</body>")]
    [InlineData("<svg><foreignObject><image src=\"a\">b</foreignObject></svg>",
        "<body><svg><foreignObject><img src=\"a\">b</foreignObject></svg></body>")]
    public void It_Stands_For_An_Img(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("<svg><image href=\"a\"><title>x</title></image><g></g></svg>",
        "<body><svg><image href=\"a\"><title>x</title></image><g></g></svg></body>")]
    [InlineData("<math><image>a</image></math>", "<body><math><image>a</image></math></body>")]
    public void One_In_An_Svg_Or_In_MathMl_Stays(string html, string body) =>
        Assert.Equal(body, Body(html));

    [Theory(Timeout = 600000)]
    [InlineData("div", "<image src=\"a\">b", "<img src=\"a\">b")]
    [InlineData("td", "a<image>", "a<img>")]
    public void It_Does_In_A_Fragment_Too(string context, string html, string markup) =>
        Assert.Equal(markup, Fragment(context, html));

    /// <summary><c>document.createElement("image")</c> makes an element of that name, in a browser too.</summary>
    [Fact(Timeout = 600000)]
    public void Only_The_Parser_Does_It() =>
        Assert.Equal("<image></image>", HtmlSerializer.Serialize(new DomDocument().CreateElement("image")));
}
