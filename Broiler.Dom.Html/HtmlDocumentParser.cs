// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   21
// Annotated:        21/21
// Exempt:           5
// Human-reviewed:   0/21
// IP risk:          Low
// Security risk:    High
// Criteria:         19/18
// Resource impact:  6/10 max
// Unverified:       21
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom.Html;

/// <summary>Something a parse met in the markup that a reader of the result may need to know.</summary>
/// <param name="Message">What happened, in words.</param>
/// <param name="SourceOffset">
/// Where, as an offset into the input after input stream preprocessing (HTML §13.2.3.5), which turns
/// each CRLF into one LF; <see langword="null"/> when the parse does not locate it.
/// </param>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=6B92BE
// Hairs-Human:        PENDING
public sealed record HtmlParseDiagnostic(string Message, int? SourceOffset = null)
{
    /// <summary>
    /// The parse error's code, for a diagnostic that reports one (see
    /// <see cref="HtmlParseOptions.ReportParseErrors"/>): the tokenizer's are the codes HTML §13.2.2
    /// gives them, such as <c>duplicate-attribute</c> or <c>eof-in-tag</c>; tree construction's have
    /// none in the Standard and are named here (<c>unexpected-end-tag</c>, <c>unclosed-element</c>, …).
    /// </summary>
    public string? Code { get; init; }

    /// <summary>The 1-based line of <see cref="SourceOffset"/>, the same in the original input.</summary>
    public int? Line { get; init; }

    /// <summary>The 1-based column of <see cref="SourceOffset"/> on <see cref="Line"/>, in UTF-16 code units.</summary>
    public int? Column { get; init; }
}

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=12BECC
// Hairs-Human:        PENDING
public sealed record HtmlDocumentParseResult(DomDocument Document, string Title, IReadOnlyList<HtmlParseDiagnostic> Diagnostics)
{
    /// <summary>
    /// Whether the tree builder put the document in quirks mode (HTML §13.2.6.4.1): the token that
    /// ended the initial insertion mode was not a DOCTYPE, or was one that
    /// <see cref="HtmlDocumentQueries.IsQuirksDoctype"/> classifies as quirks. A source with no such
    /// token is in quirks mode too. This is the answer
    /// <see cref="HtmlDocumentQueries.IsQuirksMode(string?)"/> gives for the same source, read from
    /// the parse instead of a second tokenization of it.
    /// </summary>
    /// <remarks>
    /// Init-only rather than a constructor parameter, so the three-parameter constructor and
    /// <c>Deconstruct</c> that callers compile against are unchanged. A result built through that
    /// constructor reports <see langword="false"/>.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=None; Security=Medium; Resources=0; Fingerprint=69B836
    // Hairs-Falsified-If: for some source, this differs from HtmlDocumentQueries.IsQuirksMode(source), such as a comment before <!DOCTYPE html> reading as quirks
    // Hairs-Human:        PENDING
    public bool IsQuirksMode { get; init; }
}

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=1E4A4E
// Hairs-Human:        PENDING
public sealed record HtmlFragmentParseResult(DomDocumentFragment Fragment, IReadOnlyList<HtmlParseDiagnostic> Diagnostics);

/// <summary>
/// Caller-supplied switches for a parse whose answer the markup alone does not give.
/// </summary>
/// <param name="AllowDeclarativeShadowRoots">
/// Whether a <c>&lt;template shadowrootmode&gt;</c> attaches a shadow root to its intended parent
/// (HTML §13.2.6.4.4) rather than staying an ordinary template. Defaults to <c>false</c>.
/// </param>
/// <remarks>
/// The Standard gates declarative shadow roots on the document's "allow declarative shadow roots"
/// flag, which is set by the entry point and not by the markup: navigation and
/// <c>DOMParser.parseFromString</c> set it, <c>setHTMLUnsafe</c> sets it, and <c>innerHTML</c>
/// deliberately does not — that is the whole point of the "unsafe" in the other name. This parser
/// sees none of those contexts, so the caller that does supplies the answer, and the default is the
/// conservative one: markup of unknown provenance does not silently grow shadow trees.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=FDAC26
// Hairs-Falsified-If: a default-constructed HtmlParseOptions reports AllowDeclarativeShadowRoots as true, so markup of unknown provenance grows declarative shadow trees
// Hairs-Human:        PENDING
public sealed record HtmlParseOptions(bool AllowDeclarativeShadowRoots = false)
{
    /// <summary>
    /// Whether a document parse adds each parse error it meets to its diagnostics, with a code, a
    /// line and a column. Defaults to <c>false</c>, and the tree is the same either way.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is for tools that ask why a page came out as it did — an HTML validator's question, put to
    /// this parser. Errors from the tokenizer carry the codes HTML §13.2.2 gives them. Tree
    /// construction's parse errors have no codes in the Standard, and only those that change what a
    /// page shows are reported, under names given here: a missing, late or legacy DOCTYPE
    /// (<c>missing-doctype</c>, <c>unexpected-doctype</c>, <c>legacy-doctype</c>); an end tag that
    /// matches no open element it may close, or stands for another (<c>unexpected-end-tag</c>), or closes others still open
    /// (<c>end-tag-closes-open-elements</c>); a start tag that has no place where it is, or stands for
    /// another, or ends an element that must not be around its own (<c>unexpected-start-tag</c>), or closes
    /// others still open (<c>start-tag-closes-open-elements</c>); a <c>/</c> on a start tag that is not void
    /// (<c>non-void-html-element-start-tag-with-trailing-solidus</c>); and an element still open at end
    /// of input (<c>unclosed-element</c>). Where this parser departs from the Standard on one of these,
    /// the message says what each does.
    /// </para>
    /// <para>
    /// Fragment parsing reports none.
    /// </para>
    /// </remarks>
    public bool ReportParseErrors { get; init; }
}

/// <summary>
/// Shared HTML tree builder for the supported WHATWG-aligned subset.
/// Document and fragment parsing use the same token stream and insertion rules.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=CA4D8F
// Hairs-Falsified-If: markup between a <template>'s tags changes the live document, as a <body onload> start tag inside a template sets onload on the document's body
// Hairs-Human:        PENDING
public sealed partial class HtmlDocumentParser
{
    /// <remarks>
    /// <c>frame</c> is here even though it is not one of the spec's "void elements": HTML
    /// §"the in frameset insertion mode" inserts a <c>frame</c> element and *immediately pops it*
    /// off the stack of open elements, so it can never take children either. Without it a
    /// <c>&lt;frameset&gt;</c>'s second frame parsed as a child of its first, the frameset saw one
    /// cell instead of two, and every frame after the first painted nothing —
    /// <c>DomParser.LayoutFramesetChildren</c> lays out the cells it is given.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=64D7C5
    // Hairs-Falsified-If: an element the serializer writes with no end tag, such as <wbr>, is pushed as an open element here and takes the following content as children
    // Hairs-Human:        PENDING
    private static readonly FrozenSet<string> VoidElements = HtmlElementNames.VoidElements;

    /// <summary>
    /// ASCII whitespace (Infra: tab, LF, FF, CR, space) — the only characters that are white space to
    /// tree construction, such as the ones the "initial" insertion mode ignores. Not
    /// <c>char.IsWhiteSpace</c>: U+00A0, U+000B and U+FEFF are ordinary characters.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=3910A0
    // Hairs-Falsified-If: the set holds a character beyond tab, LF, FF, CR and space, so a leading U+00A0 or U+000B keeps the initial insertion mode and a later DOCTYPE still counts
    // Hairs-Human:        PENDING
    private static readonly SearchValues<char> AsciiWhitespace = SearchValues.Create("\t\n\f\r ");

    /// <remarks>
    /// <paramref name="html"/> is the already-decoded input stream. A byte order mark belongs to the
    /// input byte stream (HTML §13.2.3) and the Encoding Standard's decode strips it before
    /// tokenization, so it must not still be at the start of the string: a U+FEFF there is an
    /// ordinary character, which ends the "initial" insertion mode and makes a DOCTYPE after it a
    /// late one (no DocumentType). <c>File.ReadAllText</c> and <c>StreamReader</c> strip it;
    /// <c>Encoding.UTF8.GetString</c> does not.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=996199
    // Hairs-Falsified-If: a template whose shadowrootmode is open attaches a shadow root when parsed through this overload, which passes no options
    // Hairs-Human:        PENDING
    public static HtmlDocumentParseResult ParseDocument(string html, DomDocument? document = null) => ParseDocument(html, document, null);

    /// <inheritdoc cref="ParseDocument(string, DomDocument)"/>
    /// <param name="html">The already-decoded input stream.</param>
    /// <param name="document">The document to build into, or <see langword="null"/> for a new one.</param>
    /// <param name="options">
    /// Switches the markup does not answer, such as whether declarative shadow roots are allowed.
    /// <see langword="null"/> takes the defaults.
    /// </param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=C9DFB8
    // Hairs-Falsified-If: a null options, or one whose AllowDeclarativeShadowRoots is false, still lets a template whose shadowrootmode is open attach a shadow root
    // Hairs-Human:        PENDING
    public static HtmlDocumentParseResult ParseDocument(string html, DomDocument? document, HtmlParseOptions? options)
    {
        ArgumentNullException.ThrowIfNull(html);

        return new TreeBuilder(document ?? new DomDocument(), options ?? DefaultOptions).BuildDocument(html);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=9ABB0E
    // Hairs-Falsified-If: an innerHTML-style parse through this overload attaches a shadow root for a template in the markup whose shadowrootmode is open
    // Hairs-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, string contextTagName) => ParseFragment(html, contextTagName, null);

    /// <inheritdoc cref="ParseFragment(string, string)"/>
    /// <param name="html">The fragment's markup.</param>
    /// <param name="contextTagName">
    /// The context element's tag name. The context is an HTML element of that name, except that an
    /// <c>svg</c> or <c>math</c> context starts foreign content; for an SVG or MathML context element
    /// of any other name, pass the element (<see cref="ParseFragment(string, DomElement, HtmlParseOptions)"/>).
    /// </param>
    /// <param name="options">
    /// Switches the markup does not answer. Declarative shadow roots belong to
    /// <c>setHTMLUnsafe</c> on this path and not to <c>innerHTML</c>, so a caller implementing the
    /// former passes them in and a caller implementing the latter does not.
    /// </param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=37C405
    // Hairs-Falsified-If: markup that closes the synthetic context element returns an empty fragment, as a p whose innerHTML is set to '<div>x</div>' gets no div
    // Hairs-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, string contextTagName, HtmlParseOptions? options)
    {
        ArgumentNullException.ThrowIfNull(html);
        ArgumentException.ThrowIfNullOrWhiteSpace(contextTagName);

        var name = DomNameComparer.ToAsciiLower(contextTagName);
        var namespaceUri = name switch
        {
            "svg" => DomNamespaces.Svg,
            "math" => DomNamespaces.MathMl,
            _ => DomNamespaces.Html,
        };
        var document = new DomDocument();
        return ParseFragment(html, document.CreateElement(DomName.CreateLocal(namespaceUri, name)), document, options);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=EBB72D
    // Hairs-Falsified-If: an innerHTML-style parse through this overload attaches a shadow root for a template in the markup whose shadowrootmode is open
    // Hairs-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, DomElement context) => ParseFragment(html, context, null);

    /// <summary>
    /// Parses <paramref name="html"/> as the HTML fragment parsing algorithm (HTML §13.4) does for
    /// <paramref name="context"/>, by its namespace as well as its name.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A context in the SVG or MathML namespace is the adjusted current node until the markup opens
    /// an element, so the tree construction dispatcher (§13.2.6) sends the markup to the rules for
    /// foreign content: <c>g.innerHTML = '&lt;rect/&gt;'</c> gives an SVG <c>rect</c>, with the SVG
    /// tag and attribute name adjustments, and a <c>&lt;![CDATA[…]]&gt;</c> is text. The HTML start
    /// tags that cannot appear in foreign content, and <c>&lt;/p&gt;</c> and <c>&lt;/br&gt;</c>, are
    /// HTML elements in the fragment, as in a browser. An SVG <c>foreignObject</c>, <c>desc</c> or
    /// <c>title</c>, a MathML <c>annotation-xml</c> whose <c>encoding</c> attribute is
    /// <c>text/html</c> or <c>application/xhtml+xml</c>, and a MathML <c>mi</c>, <c>mo</c>,
    /// <c>mn</c>, <c>ms</c> or <c>mtext</c> are integration points, whose content is HTML. Those
    /// names are matched exactly, as the Standard matches them: an SVG element a script named
    /// <c>foreignobject</c> is not an integration point. The tokenizer starts in the data state, so an
    /// SVG <c>style</c>, <c>title</c> or <c>script</c> context reads its markup as markup.
    /// </para>
    /// <para>
    /// An HTML element that is only called <c>svg</c> or <c>math</c> holds HTML. Any other context is
    /// parsed by its local name, as
    /// <see cref="ParseFragment(string, string, HtmlParseOptions)"/> parses it: an HTML element, and
    /// also an element in another namespace or in none, which the Standard would treat as foreign
    /// content in that namespace. The string overloads always take an HTML element of the name they
    /// are given (an <c>svg</c> or <c>math</c> context excepted, which is the SVG or MathML element),
    /// so a caller with the element passes the element.
    /// </para>
    /// </remarks>
    /// <param name="html">The fragment's markup.</param>
    /// <param name="context">
    /// The element the fragment is parsed for. It is only read: the parse opens a copy of it, with its
    /// name and attributes, in the document the fragment's nodes belong to.
    /// </param>
    /// <param name="options">
    /// Switches the markup does not answer. Declarative shadow roots belong to
    /// <c>setHTMLUnsafe</c> on this path and not to <c>innerHTML</c>, so a caller implementing the
    /// former passes them in and a caller implementing the latter does not.
    /// </param>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.4; IP=Low; Security=High; Resources=6; Fingerprint=808E0E
    // Hairs-Falsified-If: a fragment parsed for an SVG g holds an HTML rect for '<rect/>', or one parsed for an SVG foreignObject holds an SVG div for '<div>'
    // Hairs-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, DomElement context, HtmlParseOptions? options)
    {
        ArgumentNullException.ThrowIfNull(html);
        ArgumentNullException.ThrowIfNull(context);
        if (!IsOpenedAsElement(context))
            return ParseFragment(html, context.LocalName, options);

        // §13.4 creates a start tag token from the context's local name and attributes, for the
        // integration point test among others; a copy carrying both answers the same questions.
        var document = new DomDocument();
        return ParseFragment(html, (DomElement)document.ImportNode(context), document, options);
    }

    /// <summary>
    /// Parses <paramref name="html"/> for <paramref name="context"/>, an element of <paramref name="document"/> that
    /// is in no tree. The fragment's nodes belong to that document.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.4; IP=Low; Security=High; Resources=6; Fingerprint=B951E1
    // Hairs-Falsified-If: a fragment for a br or an img holds anything, or one for an SVG element called image or link holds nothing
    // Hairs-Human:        PENDING
    private static HtmlFragmentParseResult ParseFragment(string html, DomElement context, DomDocument document, HtmlParseOptions? options) =>
        HtmlForeignContent.IsHtml(context) && VoidElements.Contains(context.LocalName)
            ? new HtmlFragmentParseResult(document.CreateDocumentFragment(), [])
            : new TreeBuilder(document, options ?? DefaultOptions, context).BuildFragment(html);

    /// <summary>
    /// Whether the name of <paramref name="context"/> alone does not say what a fragment is parsed for: an SVG
    /// or MathML element, and an HTML element that is only called <c>svg</c> or <c>math</c>, as
    /// <c>document.createElement('svg')</c> makes one.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.4; IP=None; Security=High; Resources=0; Fingerprint=5ABC12
    // Hairs-Falsified-If: markup set on an HTML element named svg is parsed into SVG elements
    // Hairs-Human:        PENDING
    internal static bool IsOpenedAsElement(DomElement context) =>
        HtmlForeignContent.IsSvgOrMathMl(context) ||
        HtmlForeignContent.IsHtml(context, "svg") ||
        HtmlForeignContent.IsHtml(context, "math");

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=3; Fingerprint=4244EF
    // Hairs-Falsified-If: Children reach the result in reverse order, or one remains under the source.
    // Hairs-Human:        PENDING
    private static void MoveChildren(DomNode source, DomNode target)
    {
        // Both belong to the document being parsed. Detach from the end so each
        // removal leaves the remaining siblings in place, then append in tree order.
        var children = source.ChildNodes.ToArray();
        for (var index = children.Length - 1; index >= 0; index--)
            source.RemoveChild(children[index]);

        foreach (var child in children)
            target.AppendChild(child);
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=98626E
    // Hairs-Falsified-If: DefaultOptions allows declarative shadow roots, so a parse given null options attaches one for a template whose shadowrootmode is open
    // Hairs-Human:        PENDING
    private static readonly HtmlParseOptions DefaultOptions = new();

    /// <summary>Whether <paramref name="token"/> leaves the parser in HTML §13.2.6.4.1's "initial" insertion mode.</summary>
    /// <remarks>
    /// Only a comment or ASCII whitespace does. A DOCTYPE is processed there and then moves the
    /// parser to "before html", so it ends the mode too, nameless or not; so does any tag and any
    /// other character. The spec emits one character token per code point, where this tokenizer
    /// emits a whole run up to the next <c>&lt;</c>, but a DOCTYPE can only follow the whole run, so
    /// "is anything in the run not ASCII whitespace" gives the same answer for it. CR stays in the
    /// set even though input stream preprocessing turns literal CRs into LF: <c>&amp;#13;</c> still
    /// decodes to U+000D. A <c>&lt;?xml ...?&gt;</c> produces no token here at all (the spec's bogus
    /// comment would be a comment token), so it keeps the mode either way.
    /// <para>
    /// The answer is only as good as the token stream, and a tokenizer departure reaches it. Whitespace
    /// spelled as <c>&amp;Tab;</c> or <c>&amp;NewLine;</c> is text here, so it ends the mode where the
    /// Standard's ignored whitespace would not: the names are outside the platform's table, which stays
    /// the platform's. A DOCTYPE after it is ignored.
    /// </para>
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=Low; Security=High; Resources=3; Fingerprint=025F54
    // Hairs-Falsified-If: a character token holding U+00A0 or U+FEFF keeps the initial insertion mode, so a later DOCTYPE still becomes the DocumentType
    // Hairs-Human:        PENDING
    internal static bool StaysInInitialInsertionMode(HtmlToken token) => token.Type switch
    {
        TokenType.Comment => true,
        TokenType.Character => IsWhitespace(token.Data),
        _ => false,
    };

    /// <summary>
    /// The tokens of <paramref name="html"/> that are in no template, for a scan that builds no tree. The contents of a
    /// template are inert: a script in there never runs, and a meta or base element has no effect (HTML §4.12.3).
    /// </summary>
    /// <param name="html">The source text.</param>
    /// <param name="inShadowRoots">
    /// Whether the tokens in a declarative shadow root are among them. A script runs there too, but a meta or base element
    /// counts in the tree of the document only.
    /// </param>
    /// <remarks>
    /// A template with a <c>shadowrootmode</c> can make the shadow root of its parent, and what is in that is live. It
    /// counts as such a one only where the tags leave no doubt about the parent. In doubt it counts as inert: a script
    /// that a scan misses does less harm than one that is run although a browser leaves it alone.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.12.3; IP=Low; Security=High; Resources=4; Fingerprint=6F572A
    // Hairs-Falsified-If: the script is yielded for "<template><script>", "<ul><template shadowrootmode=open><script>" or "<p><b></p><div> <template shadowrootmode=open><script>", or is not for "<div><template shadowrootmode=open><script>" with inShadowRoots
    // Hairs-Human:        PENDING
    internal static IEnumerable<HtmlToken> LiveTokens(string html, bool inShadowRoots)
    {
        // How many templates are open, from the first one on whose contents are inert.
        var inertTemplates = 0;

        // The name of the element that a template would go into here, where that is certain.
        string? parent = null;
        var hasFormatting = false;

        foreach (var token in HtmlTokenizer.Tokenize(html))
        {
            if (token is { Type: TokenType.StartTag, Name: "template" })
            {
                var isShadowRoot = inShadowRoots && inertTemplates == 0 && parent is not null &&
                    token.Attributes.ContainsKey("shadowrootmode") &&
                    TreeBuilder.TryAttachDeclarativeShadowRoot(new DomDocument().CreateElement(parent), token, [], out _);
                if (!isShadowRoot)
                    inertTemplates++;
            }
            else if (token is { Type: TokenType.EndTag, Name: "template" })
            {
                inertTemplates = Math.Max(0, inertTemplates - 1);
            }
            else if (inertTemplates == 0)
            {
                yield return token;
            }

            hasFormatting = hasFormatting || token.Type == TokenType.StartTag && FormattingElements.Contains(token.Name!);
            parent = token.Type switch
            {
                // A <body> opens nothing where there is a body already.
                TokenType.StartTag when token.Name != "body" => token.Name,
                TokenType.Comment => parent,
                // Text opens a formatting element again that ended with its block, as the <b> of "<p><b></p><div> ". The
                // start tag of a custom element has done that already.
                TokenType.Character when !hasFormatting || parent?.Contains('-') == true => parent,
                _ => null,
            };
        }
    }

    /// <summary>
    /// Those of <paramref name="tokens"/> that are in front of the body, or of the frameset in its place. What belongs in
    /// the head goes there up to that point, also after the end tag of the head (HTML §13.2.6.4.6).
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.6; IP=Low; Security=High; Resources=3; Fingerprint=D0F9C1
    // Hairs-Falsified-If: the meta tag in "<title>x</title></head><noframes>x</noframes><meta>" is left out, or the one in "x<meta>", "<p><meta>", "</body><meta>" or "<frameset><meta>" is not
    // Hairs-Human:        PENDING
    internal static IEnumerable<HtmlToken> HeadTokens(IEnumerable<HtmlToken> tokens)
    {
        var inTextElement = false;
        foreach (var token in tokens)
        {
            var opensBody = token.Type switch
            {
                TokenType.StartTag => token.Name is not ("html" or "head" or "noframes") && !HeadMetadataElements.Contains(token.Name!),
                TokenType.EndTag => token.Name is "body" or "html" or "br",
                // A browser drops a null character, and a byte order mark, which a host may have left at the start.
                TokenType.Character => !inTextElement && token.Data.AsSpan().ContainsAnyExcept("\t\n\f\r \0\uFEFF"),
                _ => false,
            };
            if (opensBody)
                yield break;

            if (token.Type != TokenType.Character)
                inTextElement = token.Type == TokenType.StartTag && TextElements.Contains(token.Name!);

            yield return token;
        }
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=3; Fingerprint=75D31C
    // Hairs-Falsified-If: a U+00A0 counts as white space, so "<table><tr>&nbsp;<td>" gets a text node in its row
    // Hairs-Human:        PENDING
    private static bool IsWhitespace(string? text) => !text.AsSpan().ContainsAnyExcept(AsciiWhitespace);
}
