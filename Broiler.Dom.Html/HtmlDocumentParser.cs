using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Broiler.Dom.Html;

/// <summary>Something a parse met in the markup that a reader of the result may need to know.</summary>
/// <param name="Message">What happened, in words.</param>
/// <param name="SourceOffset">
/// Where, as an offset into the input after input stream preprocessing (HTML §13.2.3.5), which turns
/// each CRLF into one LF; <see langword="null"/> when the parse does not locate it.
/// </param>
// Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=TBF
// Broiler-Human:        PENDING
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

// Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=TBF
// Broiler-Human:        PENDING
public sealed record HtmlDocumentParseResult(
    DomDocument Document,
    string Title,
    IReadOnlyList<HtmlParseDiagnostic> Diagnostics)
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
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=None; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: for some source, this differs from HtmlDocumentQueries.IsQuirksMode(source), such as a comment before <!DOCTYPE html> reading as quirks
    // Broiler-Human:        PENDING
    public bool IsQuirksMode { get; init; }
}

// Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=TBF
// Broiler-Human:        PENDING
public sealed record HtmlFragmentParseResult(
    DomDocumentFragment Fragment,
    IReadOnlyList<HtmlParseDiagnostic> Diagnostics);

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
// Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=TBF
// Broiler-Falsified-If: a default-constructed HtmlParseOptions reports AllowDeclarativeShadowRoots as true, so markup of unknown provenance grows declarative shadow trees
// Broiler-Human:        PENDING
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
    /// (<c>end-tag-closes-open-elements</c>); a <c>/</c> on a start tag that is not void
    /// (<c>non-void-html-element-start-tag-with-trailing-solidus</c>); and an element still open at end
    /// of input (<c>unclosed-element</c>). Where this parser departs from the Standard on one of these,
    /// the message says what each does.
    /// </para>
    /// <para>
    /// Fragment parsing reports none: this builder parses a fragment inside a synthetic document, whose
    /// positions and open elements are not the caller's.
    /// </para>
    /// </remarks>
    public bool ReportParseErrors { get; init; }
}

/// <summary>
/// Shared HTML tree builder for the supported WHATWG-aligned subset.
/// Document and fragment parsing use the same token stream and insertion rules.
/// </summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
// Broiler-Falsified-If: markup between a <template>'s tags changes the live document, as a <body onload> start tag inside a template sets onload on the document's body
// Broiler-Human:        PENDING
public sealed class HtmlDocumentParser
{
    /// <remarks>
    /// <c>frame</c> is here even though it is not one of the spec's "void elements": HTML
    /// §"the in frameset insertion mode" inserts a <c>frame</c> element and *immediately pops it*
    /// off the stack of open elements, so it can never take children either. Without it a
    /// <c>&lt;frameset&gt;</c>'s second frame parsed as a child of its first, the frameset saw one
    /// cell instead of two, and every frame after the first painted nothing —
    /// <c>DomParser.LayoutFramesetChildren</c> lays out the cells it is given.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: an element the serializer writes with no end tag, such as <wbr>, is pushed as an open element here and takes the following content as children
    // Broiler-Human:        PENDING
    private static readonly IReadOnlySet<string> VoidElements = HtmlElementNames.VoidElements;

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a second <body> start tag creates a new body element, or overwrites an attribute the existing one has, instead of adding the attributes that are missing there
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> StructuralTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "html", "head", "body"
    };

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a <div> or <img> start tag before any body content is appended to the head instead of the body
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> HeadMetadataElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "style", "link", "meta", "base", "basefont", "bgsound", "script", "noscript", "title"
    };

    /// <summary>
    /// Elements whose end tag may be left out: HTML §13.2.6.4.7 reports no parse error when end of
    /// input, or the end tag of an element they are in, closes them — the list the "in body" mode
    /// checks at end of input, and the table parts a <c>&lt;/table&gt;</c> closes.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a <div> left open at end of input goes unreported as unclosed-element while parse errors are reported
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> OptionalEndTagElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "dd", "dt", "li", "optgroup", "option", "p", "rb", "rp", "rt", "rtc",
        "caption", "colgroup", "tbody", "td", "tfoot", "th", "thead", "tr", "body", "html",
    };

    /// <summary>
    /// Elements whose content the tokenizer reads as text up to their end tag. One the input ends
    /// inside is the tokenizer's <c>eof-in-text</c>, so tree construction does not report it again.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: an unterminated <textarea> is reported twice, as eof-in-text and again as unclosed-element
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> TextElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "title", "textarea", "script", "style", "xmp", "iframe", "noembed", "noframes", "noscript", "plaintext",
    };

    /// <summary>
    /// The HTML elements that bound "has an element in scope" (HTML §13.2.4.2), by name. The MathML
    /// and SVG elements that bound it too are tested by namespace
    /// (<see cref="HtmlForeignContent.IsForeignScopeBoundary"/>). The list item, button and table
    /// scopes below extend or replace these, as the Standard's do.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </div> closes a <div> that lies outside an open <table>, <td> or <template>
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> ScopeBoundaries = new(StringComparer.OrdinalIgnoreCase)
    {
        "applet", "caption", "html", "table", "td", "th", "marquee", "object", "template",
    };

    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </li> inside a nested <ul> or <ol> closes an <li> of the outer list
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> ListItemScopeBoundaries = new(ScopeBoundaries, StringComparer.OrdinalIgnoreCase)
    {
        "ol", "ul",
    };

    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </p> inside a <button> closes a <p> that encloses the button instead of inserting an empty paragraph
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> ButtonScopeBoundaries = new(ScopeBoundaries, StringComparer.OrdinalIgnoreCase)
    {
        "button",
    };

    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </td> or </tr> inside a nested <table> or <template> closes a cell or row of the outer table
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> TableScopeBoundaries = new(StringComparer.OrdinalIgnoreCase)
    {
        "html", "table", "template",
    };

    /// <summary>
    /// The end tags the "in body" insertion mode acts on only when an element of that name is in
    /// scope (HTML §13.2.6.4.7); the headings are handled with them, each closing any heading.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </div> whose div still holds an open <p> or <li> is ignored instead of closing them and the div
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> ScopedEndTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "address", "article", "aside", "blockquote", "button", "center", "details", "dialog", "dir", "div",
        "dl", "fieldset", "figcaption", "figure", "footer", "header", "hgroup", "listing", "main", "menu",
        "nav", "ol", "pre", "search", "section", "summary", "ul", "dd", "dt", "form", "applet", "marquee",
        "object",
    };

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </h2> leaves an open <h1> open instead of closing it
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> Headings = new(StringComparer.OrdinalIgnoreCase)
    {
        "h1", "h2", "h3", "h4", "h5", "h6",
    };

    /// <summary>The table parts, whose end tags look for their element in table scope.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </tr> whose row still holds an open <td> is ignored instead of closing the cell and the row
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> TableEndTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "table", "tbody", "tfoot", "thead", "tr", "td", "th", "caption", "colgroup",
    };

    /// <summary>
    /// The formatting elements, whose end tags run the adoption agency algorithm (HTML §13.2.6.4.7).
    /// This builder does not model it, so theirs close the nearest element of the name wherever it is.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a </b> with an open <div> inside the b is ignored instead of closing the nearest <b>
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> FormattingElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "b", "big", "code", "em", "font", "i", "nobr", "s", "small", "strike", "strong", "tt", "u",
    };

    /// <summary>
    /// The "special" category (HTML §13.2.4.2), by name: the HTML elements an end tag with no rule of
    /// its own — "any other end tag" — does not reach past. Its MathML and SVG members are the
    /// foreign scope boundaries (<see cref="HtmlForeignContent.IsForeignScopeBoundary"/>).
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a stray </span> reaches past an open <div> or <td> and closes a <span> outside it
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> SpecialElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "address", "applet", "area", "article", "aside", "base", "basefont", "bgsound", "blockquote", "body",
        "br", "button", "caption", "center", "col", "colgroup", "dd", "details", "dir", "div", "dl", "dt",
        "embed", "fieldset", "figcaption", "figure", "footer", "form", "frame", "frameset", "h1", "h2", "h3",
        "h4", "h5", "h6", "head", "header", "hgroup", "hr", "html", "iframe", "img", "input", "keygen", "li",
        "link", "listing", "main", "marquee", "menu", "meta", "nav", "noembed", "noframes", "noscript",
        "object", "ol", "p", "param", "plaintext", "pre", "script", "search", "section", "select", "source",
        "style", "summary", "table", "tbody", "td", "template", "textarea", "tfoot", "th", "thead", "title",
        "tr", "track", "ul", "wbr", "xmp",
    };

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a <div> or <table> start tag while a <p> is the current node nests inside the paragraph instead of closing it
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> PClosers = new(StringComparer.OrdinalIgnoreCase)
    {
        "address", "article", "aside", "blockquote", "details", "dialog",
        "dd", "div", "dl", "dt", "fieldset", "figcaption", "figure",
        "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header",
        "hgroup", "hr", "li", "main", "nav", "ol", "p", "pre", "section",
        "table", "ul"
    };

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: non-whitespace text whose current node is a table, tbody or tr becomes a child of that element instead of being fostered out
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> TableElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "table", "thead", "tbody", "tfoot", "tr"
    };

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a start tag outside a table's content model, such as <div>, becomes a child of a table, tbody or tr element
    // Broiler-Human:        PENDING
    private static readonly HashSet<string> TableChildElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "caption", "colgroup", "col", "thead", "tbody", "tfoot", "tr",
        "td", "th", "style", "script", "template"
    };

    /// <summary>
    /// ASCII whitespace (Infra: tab, LF, FF, CR, space) — the only characters the "initial" insertion
    /// mode ignores. Not <c>char.IsWhiteSpace</c>: U+00A0, U+000B and U+FEFF are ordinary characters
    /// there, and end the mode.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: the set holds a character beyond tab, LF, FF, CR and space, so a leading U+00A0 or U+000B keeps the initial insertion mode and a later DOCTYPE still counts
    // Broiler-Human:        PENDING
    private static readonly SearchValues<char> AsciiWhitespace = SearchValues.Create("\t\n\f\r ");

    /// <remarks>
    /// <paramref name="html"/> is the already-decoded input stream. A byte order mark belongs to the
    /// input byte stream (HTML §13.2.3) and the Encoding Standard's decode strips it before
    /// tokenization, so it must not still be at the start of the string: a U+FEFF there is an
    /// ordinary character, which ends the "initial" insertion mode and makes a DOCTYPE after it a
    /// late one (no DocumentType). <c>File.ReadAllText</c> and <c>StreamReader</c> strip it;
    /// <c>Encoding.UTF8.GetString</c> does not.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: a template whose shadowrootmode is open attaches a shadow root when parsed through this overload, which passes no options
    // Broiler-Human:        PENDING
    public static HtmlDocumentParseResult ParseDocument(string html, DomDocument? document = null) =>
        ParseDocument(html, document, null);

    /// <inheritdoc cref="ParseDocument(string, DomDocument)"/>
    /// <param name="html">The already-decoded input stream.</param>
    /// <param name="document">The document to build into, or <see langword="null"/> for a new one.</param>
    /// <param name="options">
    /// Switches the markup does not answer, such as whether declarative shadow roots are allowed.
    /// <see langword="null"/> takes the defaults.
    /// </param>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: a null options, or one whose AllowDeclarativeShadowRoots is false, still lets a template whose shadowrootmode is open attach a shadow root
    // Broiler-Human:        PENDING
    public static HtmlDocumentParseResult ParseDocument(string html, DomDocument? document, HtmlParseOptions? options) =>
        ParseDocument(html, document, options, declarativeShadowRootFloor: 0, reportParseErrors: options?.ReportParseErrors == true);

    /// <param name="declarativeShadowRootFloor">
    /// How many elements must already be open before a <c>&lt;template shadowrootmode&gt;</c> may
    /// attach a shadow root — the open-element depth the caller's own markup starts at. HTML
    /// §13.2.6.4.4 refuses to attach when the adjusted current node is the topmost element in the
    /// stack of open elements, which keeps the root of a parse from acquiring a shadow root; for a
    /// document that is the html element, and for a fragment it is the context element, which the
    /// string wrapper opens before the caller's markup is reached.
    /// </param>
    /// <param name="reportParseErrors">
    /// Whether to add the parse errors met to the diagnostics — <see cref="HtmlParseOptions.ReportParseErrors"/>
    /// for a document, never for the synthetic document a fragment is parsed in.
    /// </param>
    /// <param name="fragmentContext">
    /// For a fragment whose context is an SVG or MathML element: an element of <paramref name="document"/>
    /// standing in for that context, not yet in any tree. It is appended to the body and opened before
    /// the first token, so <paramref name="html"/> must be the caller's markup alone, with no wrapper.
    /// </param>
    /// <inheritdoc cref="ParseDocument(string, DomDocument, HtmlParseOptions)"/>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: markup between a <template>'s tags changes the live document, as a <body onload> start tag inside a template copies onload onto the document's body
    // Broiler-Human:        PENDING
    private static HtmlDocumentParseResult ParseDocument(
        string html,
        DomDocument? document,
        HtmlParseOptions? options,
        int declarativeShadowRootFloor,
        bool reportParseErrors,
        DomElement? fragmentContext = null)
    {
        ArgumentNullException.ThrowIfNull(html);
        options ??= DefaultOptions;
        document ??= new DomDocument();
        foreach (var child in document.ChildNodes.ToArray())
            document.RemoveChild(child);

        var root = document.CreateElement("html");
        var head = document.CreateElement("head");
        var body = document.CreateElement("body");
        document.AppendChild(root);
        root.AppendChild(head);
        root.AppendChild(body);

        var openElements = new Stack<DomElement>();
        openElements.Push(body);
        var diagnostics = new List<HtmlParseDiagnostic>();

        // Parse errors, when they are asked for, and where each element opened by a start tag began,
        // so that one still open at end of input is reported at its start tag rather than at the end.
        var errors = reportParseErrors ? new HtmlParseErrorSink(diagnostics) : null;
        var startTags = errors is null ? null : new Dictionary<DomElement, int>();

        // The template elements whose contents are a declarative shadow root rather than their own
        // fragment. Parse-local by construction: these templates are never in the tree, so the map
        // dies with the parse, and a template that reaches a caller always carries its own
        // TemplateContents.
        var shadowContents = new Dictionary<DomElement, DomShadowRoot>();
        // The HTML title elements the parse inserts into the document — not into a template's contents
        // or a declarative shadow root — in the order it meets them. The document's title element is
        // the first of them in tree order (HTML §4.2.2, "the title element"; document.title reads
        // it), settled once the tree is built, and the result's Title is its text.
        List<DomElement>? titleElements = null;
        var bodyOpened = false;

        // The open elements no end tag in the markup may close: the body at the bottom of the stack,
        // and in a fragment every element the string wrapper opened, or the foreign context element
        // opened ahead of the markup — the context element included, which the fragment parsing
        // algorithm (§13.4) never puts on the stack at all.
        var endTagFloor = Math.Max(1, declarativeShadowRootFloor);

        // An element an end tag stands for — the <p> of a stray </p>, the <br> of a </br> — inserted
        // where a start tag's element would go, and closed at once.
        void InsertClosedElement(string name)
        {
            bodyOpened = true;
            var parent = openElements.Count > 0 ? openElements.Peek() : body;
            var target = IsHtmlTablePart(parent)
                ? FosterParent(openElements, body)
                : InsertionPoint(parent, shadowContents);
            target.AppendChild(document.CreateElement(name));
        }

        // Pops the open SVG and MathML elements a breakout token leaves (HTML §13.2.6.5): down to an
        // HTML element, an HTML integration point or a MathML text integration point. Never below the
        // floor — in a fragment whose context is an SVG or MathML element, that context element.
        void PopToHtmlContent()
        {
            while (openElements.Count > endTagFloor)
            {
                var current = openElements.Peek();
                if (HtmlForeignContent.IsHtml(current) ||
                    HtmlForeignContent.IsHtmlIntegrationPoint(current) ||
                    HtmlForeignContent.IsMathMlTextIntegrationPoint(current))
                {
                    break;
                }

                openElements.Pop();
            }
        }

        // The rules for parsing tokens in foreign content (HTML §13.2.6.5). Returns false for a token
        // that is to be reprocessed under the rules for HTML content: a start tag or end tag that
        // breaks out of foreign content (after the foreign elements are popped), an end tag that
        // reaches an HTML element before an element of its name, and a DOCTYPE, which the HTML rules
        // already ignore and report.
        bool ProcessForeignContent(HtmlToken token)
        {
            var current = openElements.Peek();
            switch (token.Type)
            {
                case TokenType.Character:
                    if (!string.IsNullOrEmpty(token.Data))
                        InsertText(current, token.Data.Replace('\0', '\uFFFD'));
                    return true;

                case TokenType.Comment:
                    current.AppendChild(document.CreateComment(token.Data ?? string.Empty));
                    return true;

                case TokenType.StartTag:
                {
                    var tag = token.Name ?? string.Empty;
                    if (HtmlForeignContent.IsBreakout(token))
                    {
                        errors?.Report("unexpected-html-element-in-foreign-content",
                            $"<{tag}> is an HTML element and ends the <{ForeignRootName(openElements)}> it is written in, as in a browser.",
                            token.SourceOffset);
                        PopToHtmlContent();
                        return false;
                    }

                    // "Any other start tag": an element in the adjusted current node's namespace. A
                    // self-closing flag is acknowledged — the element is inserted and popped at once,
                    // an SVG <script/> included, which this builder does not run.
                    var element = HtmlForeignContent.CreateElement(document, token, current.NamespaceUri!);
                    current.AppendChild(element);
                    if (!token.SelfClosing)
                    {
                        openElements.Push(element);
                        startTags?.TryAdd(element, token.SourceOffset);
                    }

                    return true;
                }

                case TokenType.EndTag:
                {
                    var tag = token.Name ?? string.Empty;
                    if (tag is "br" or "p")
                    {
                        errors?.Report("unexpected-html-element-in-foreign-content",
                            $"</{tag}> is an HTML end tag and ends the <{ForeignRootName(openElements)}> it is written in, as in a browser.",
                            token.SourceOffset);
                        PopToHtmlContent();
                        return false;
                    }

                    // "Any other end tag": the nearest open element whose tag name, lowercased, is the
                    // end tag's — unless an HTML element comes first, which hands the end tag to the
                    // rules for HTML content. An SVG </script> is this case too: it pops the script.
                    var reachable = openElements.Count - endTagFloor;
                    var index = 0;
                    List<string>? stillOpen = null;
                    foreach (var open in openElements)
                    {
                        if (index > 0 && HtmlForeignContent.IsHtml(open))
                            return false;
                        if (index >= reachable)
                            return true;

                        if (string.Equals(open.TagName, tag, StringComparison.OrdinalIgnoreCase))
                        {
                            if (stillOpen is not null)
                            {
                                errors?.Report("end-tag-closes-open-elements",
                                    $"</{tag}> also closes {ListElements(stillOpen)}, still open inside it.",
                                    token.SourceOffset);
                            }

                            for (var i = 0; i <= index; i++)
                                openElements.Pop();
                            return true;
                        }

                        (stillOpen ??= []).Add(open.LocalName);
                        index++;
                    }

                    return true;
                }

                default:
                    return false;
            }
        }

        // HTML §13.2.6.1, "insert a character": text goes into the Text node already at the insertion
        // point when there is one. Adjacent character tokens are rare here — the tokenizer emits a
        // whole run up to the next '<' — but a CDATA section is one of them: the text before, inside
        // and after <![CDATA[...]]> is one text node, as in a browser.
        void InsertText(DomNode target, string data)
        {
            if (target.LastChild is DomText previous)
                previous.AppendData(data);
            else
                target.AppendChild(document.CreateTextNode(data));
        }

        // The document's head and body exist from the start here, so these two flags stand in for
        // the insertion modes that decide where inter-element whitespace belongs (HTML §13.2.6.4):
        // "before html"/"before head" ignore it, "in head" keeps it in the head, and "after head"
        // puts it in the html element, between head and body.
        var headOpened = false;
        var headClosed = false;

        // HTML §13.2.6.4.1: the parser starts in the "initial" insertion mode, and only a DOCTYPE
        // token seen there becomes the document's DocumentType. Comments and ASCII whitespace keep it
        // there; anything else ends it, and every later mode ("before html" onward, and the fragment
        // parsing algorithm, which never enters "initial") ignores a DOCTYPE as a parse error. A
        // DocumentType node is the only document-mode signal this component emits, so a DOCTYPE
        // accepted after content turned a quirks-mode page into a standards-mode one for every
        // consumer of the tree.
        var initialInsertionMode = true;

        // Decided where the initial insertion mode ends, as HTML §13.2.6.4.1 decides it: by the
        // DOCTYPE token that ends it, or by its absence. A source that never leaves the mode is in
        // quirks mode, which is why this starts true.
        var quirksMode = true;

        // A fragment in an SVG or MathML context starts with that context open, where the string
        // wrapper's markup would have opened an HTML element of its name. Nothing is tokenized ahead
        // of the caller's markup, so the tokenizer starts in the data state, which is the state
        // §13.4 gives any context that is not an HTML element; and the parse is past the initial
        // insertion mode and in the body, as "reset the insertion mode appropriately" leaves it for
        // such a context ("in body"). The context is the current node until the markup opens an
        // element, which makes it the adjusted current node the dispatcher below asks about.
        if (fragmentContext is not null)
        {
            body.AppendChild(fragmentContext);
            openElements.Push(fragmentContext);
            bodyOpened = true;
            initialInsertionMode = false;
        }

        // The tokenizer asks this builder two questions HTML §13.2.5 leaves to tree construction:
        // whether a start tag's element is HTML (so a <style> or <title> switches it to RAWTEXT or
        // RCDATA, and an SVG <style> or <title> does not), and whether a CDATA section is in foreign
        // content. Tokens are pulled one at a time, so each answer sees every earlier token in the tree.
        var tokenizerFeedback = new TreeBuilderFeedback(openElements);

        foreach (var token in new HtmlTokenizer().TokenizeWith(html, errors, tokenizerFeedback))
        {
            // Decided here, ahead of the switch, rather than inside the per-type cases: the character
            // case `continue`s past whitespace it drops before the head exists — testing Unicode
            // whitespace, so U+00A0 with it — and a U+00A0 must still end the initial mode.
            var inInitialInsertionMode = initialInsertionMode;
            if (initialInsertionMode && !StaysInInitialInsertionMode(token))
            {
                initialInsertionMode = false;
                quirksMode = token.Type != TokenType.Doctype
                    || HtmlDocumentQueries.IsQuirksDoctype(token.Name, token.PublicId, token.SystemId);
                if (token.Type != TokenType.Doctype)
                {
                    errors?.Report("missing-doctype",
                        "The document does not begin with a DOCTYPE, which renders it in quirks mode.",
                        Math.Max(token.SourceOffset, 0));
                }
            }

            // The tree construction dispatcher (HTML §13.2.6): inside SVG and MathML, a token is
            // processed by the rules for foreign content, unless it is HTML content again at an
            // integration point. A token those rules hand back is processed below as HTML.
            if (UsesForeignContentRules(openElements, token) && ProcessForeignContent(token))
                continue;

            switch (token.Type)
            {
                case TokenType.Doctype:
                    // A DOCTYPE after the initial insertion mode is a parse error and ignored: no
                    // node, quirks mode (which, with no mode property, is just that absence). This
                    // used to insert the first named DOCTYPE before <html> wherever it appeared, so
                    // `<p>x</p><!DOCTYPE html>` read as standards where Chromium gives
                    // document.doctype === null. The mode flag also covers what the old
                    // `DocumentType is null` guard did: the first DOCTYPE ends the mode, so a second
                    // one is never in it, and the document's own children were removed above. A
                    // nameless DOCTYPE (`<!DOCTYPE>`) ends the mode too, so the named one after it is
                    // ignored; that the nameless token creates no node itself is a separate gap.
                    if (inInitialInsertionMode && !string.IsNullOrWhiteSpace(token.Name))
                    {
                        var doctype = document.CreateDocumentType(token.Name, token.PublicId, token.SystemId);
                        document.InsertBefore(doctype, root);
                        if (errors is not null && IsLegacyDoctype(token))
                        {
                            errors.Report("legacy-doctype",
                                "This DOCTYPE is not <!DOCTYPE html>; by its name and identifiers a browser may render the document in quirks or limited-quirks mode.",
                                token.SourceOffset);
                        }
                    }
                    else if (!inInitialInsertionMode)
                    {
                        errors?.Report("unexpected-doctype",
                            "A DOCTYPE after the start of the document is ignored and does not set its mode.",
                            token.SourceOffset);
                    }
                    break;

                case TokenType.StartTag:
                {
                    var tag = token.Name ?? string.Empty;
                    if (string.IsNullOrEmpty(tag))
                        break;

                    if (StructuralTags.Contains(tag))
                    {
                        // "In body" ignores these inside a template (HTML §13.2.6.4.7): what is between
                        // a template's tags is inert, and does not change the document around it.
                        if (IsInTemplate(openElements))
                            break;

                        var target = tag.Equals("html", StringComparison.OrdinalIgnoreCase)
                            ? root
                            : tag.Equals("head", StringComparison.OrdinalIgnoreCase) ? head : body;
                        if (tag.Equals("head", StringComparison.OrdinalIgnoreCase))
                            headOpened = true;
                        if (tag.Equals("body", StringComparison.OrdinalIgnoreCase))
                            bodyOpened = true;

                        // The element exists already, so the tag adds the attributes it does not have.
                        foreach (var (name, value) in token.Attributes)
                        {
                            if (!target.HasAttribute(name))
                                target.SetAttribute(name, value);
                        }
                        break;
                    }

                    // An <svg/> or <math/> in HTML content acknowledges its flag: it is the start of
                    // foreign content, inserted and popped at once.
                    var foreignRoot = tag is "svg" or "math";
                    if (errors is not null && token.SelfClosing && !VoidElements.Contains(tag) && !foreignRoot)
                        errors.Report("non-void-html-element-start-tag-with-trailing-solidus", TrailingSolidusMessage(tag), token.SourceOffset);

                    // An SVG or MathML <title> — an inline icon's tooltip, its accessible name — never
                    // reaches this branch: the rules for foreign content (HTML §13.2.6.5) insert it
                    // where it stands, above. A title at an HTML integration point is HTML content,
                    // and an HTML title element.
                    //
                    // Before the body, the "before head", "in head" and "after head" modes all put a
                    // title in the head. Once the body has started, "in body" processes it with the
                    // "in head" rules (HTML §13.2.6.4.7), which insert it at the appropriate place for
                    // inserting a node: the current node, or the foster parent in a table. Every
                    // fragment whose context is not the html or head element is past that point
                    // before its markup starts — the string wrapper opens the body, and an SVG or
                    // MathML context opens it too. This branch used to put every title outside a
                    // template in the head, so div.innerHTML = '<title>t</title>x' lost the title
                    // with the synthetic document it is parsed in, and a <title> in the body moved
                    // into the head. The title is always opened, a <title/> too: the flag is not
                    // acknowledged on a non-void HTML element, and its text follows in RCDATA.
                    if (tag.Equals("title", StringComparison.OrdinalIgnoreCase))
                    {
                        var titleElement = CreateElement(document, token);
                        var inTemplate = IsInTemplate(openElements);
                        if (!bodyOpened && !inTemplate)
                        {
                            headOpened = true;
                            head.AppendChild(titleElement);
                        }
                        else
                        {
                            var titleParent = openElements.Count > 0 ? openElements.Peek() : body;
                            var titleTarget = IsHtmlTablePart(titleParent)
                                ? FosterParent(openElements, body)
                                : InsertionPoint(titleParent, shadowContents);
                            titleTarget.AppendChild(titleElement);
                        }

                        openElements.Push(titleElement);
                        startTags?.TryAdd(titleElement, token.SourceOffset);
                        if (!inTemplate)
                            (titleElements ??= []).Add(titleElement);
                        break;
                    }

                    if (!bodyOpened && HeadMetadataElements.Contains(tag))
                    {
                        headOpened = true;
                        var metadata = CreateElement(document, token);
                        head.AppendChild(metadata);
                        if (!VoidElements.Contains(tag) && !token.SelfClosing)
                        {
                            openElements.Push(metadata);
                            startTags?.TryAdd(metadata, token.SourceOffset);
                        }
                        break;
                    }

                    bodyOpened = true;
                    AutoCloseCurrent(openElements, tag);
                    // HTML §13.2.6.4.7: an <svg> or <math> start tag in HTML content inserts a foreign
                    // element, with the SVG or MathML attribute adjustments, and everything after it is
                    // foreign content until it closes. Both used to be HTML elements, and so was
                    // everything inside them.
                    var element = foreignRoot
                        ? HtmlForeignContent.CreateElement(document, token, tag == "svg" ? DomNamespaces.Svg : DomNamespaces.MathMl)
                        : CreateElement(document, token);
                    var parent = openElements.Count > 0 ? openElements.Peek() : body;

                    if (tag.Equals("tr", StringComparison.OrdinalIgnoreCase) &&
                        HtmlForeignContent.IsHtml(parent, "table"))
                    {
                        var tbody = document.CreateElement("tbody");
                        parent.AppendChild(tbody);
                        openElements.Push(tbody);
                        parent = tbody;
                    }

                    var insertionTarget = IsHtmlTablePart(parent) && !TableChildElements.Contains(tag)
                        ? FosterParent(openElements, body)
                        : InsertionPoint(parent, shadowContents);

                    if (options.AllowDeclarativeShadowRoots && !token.SelfClosing &&
                        openElements.Count > declarativeShadowRootFloor &&
                        TryAttachDeclarativeShadowRoot(parent, token, diagnostics, out var declarativeShadow))
                    {
                        // HTML §13.2.6.4.4 inserts this template into the stack of open elements
                        // only — never into the tree — and makes its template contents the shadow
                        // root, so everything up to </template> is parsed straight into the shadow
                        // tree and the template itself is gone once the end tag pops it.
                        shadowContents[element] = declarativeShadow;
                        openElements.Push(element);
                        startTags?.TryAdd(element, token.SourceOffset);
                        break;
                    }

                    insertionTarget.AppendChild(element);
                    if (!VoidElements.Contains(tag) && !token.SelfClosing)
                    {
                        openElements.Push(element);
                        startTags?.TryAdd(element, token.SourceOffset);
                    }
                    break;
                }

                case TokenType.EndTag:
                {
                    var tag = token.Name ?? string.Empty;
                    if (tag.Equals("title", StringComparison.OrdinalIgnoreCase))
                    {
                        if (openElements.Count > 0 && HtmlForeignContent.IsHtml(openElements.Peek(), "title"))
                            openElements.Pop();
                        break;
                    }

                    if (tag.Equals("head", StringComparison.OrdinalIgnoreCase))
                        headClosed = true;

                    if (StructuralTags.Contains(tag) || VoidElements.Contains(tag))
                    {
                        // Only HTML content reaches here: in foreign content a void name is an
                        // ordinary end tag (§13.2.6.5), and a </br> breaks out of it first.
                        if (errors is not null && VoidElements.Contains(tag))
                            errors.Report("unexpected-end-tag", VoidEndTagMessage(tag), token.SourceOffset);

                        // HTML §13.2.6.4.7: "</br>" is a <br>. Every other void end tag is dropped.
                        if (tag.Equals("br", StringComparison.OrdinalIgnoreCase))
                            InsertClosedElement("br");
                        break;
                    }

                    var plan = PlanEndTag(openElements, tag, endTagFloor);

                    // Before the body, "</p>" is "any other end tag" of the head and body-less modes:
                    // ignored, not an empty paragraph.
                    if (plan.Outcome == EndTagOutcome.InsertParagraph && !bodyOpened)
                        plan = plan with { Outcome = EndTagOutcome.NoMatch };

                    if (errors is not null)
                        ReportEndTag(errors, plan, tag, token.SourceOffset);

                    if (plan.Outcome == EndTagOutcome.Close)
                    {
                        for (var i = 0; i < plan.PopCount; i++)
                            openElements.Pop();
                    }
                    else if (plan.Outcome == EndTagOutcome.InsertParagraph)
                    {
                        InsertClosedElement("p");
                    }
                    break;
                }

                case TokenType.Character:
                {
                    if (string.IsNullOrEmpty(token.Data))
                        break;

                    var parent = openElements.Count > 0 ? openElements.Peek() : body;
                    if (!bodyOpened && ReferenceEquals(parent, body))
                    {
                        // HTML tree construction ("in head" / "after head"): leading
                        // whitespace before the body is ignored (kept in the head as
                        // non-rendering text), but the first non-whitespace character
                        // opens the body and is inserted there. Previously *all*
                        // pre-body text was redirected to the head, so a document
                        // without an explicit <body> that began with text — extremely
                        // common in WPT reftests ("Test passes if …") — silently
                        // dropped that text from the rendered output.
                        if (string.IsNullOrWhiteSpace(token.Data))
                        {
                            // Where the whitespace belongs depends on how far the document has got
                            // (HTML §13.2.6.4). Before the head exists it is dropped; between
                            // </head> and the body it belongs to the html element; inside the head
                            // it stays there. All of it used to land in the head, which put the
                            // newline after the doctype — and the one before <body> — inside it.
                            if (!headOpened)
                                continue;

                            parent = headClosed ? root : head;
                        }
                        else
                        {
                            bodyOpened = true;
                        }
                    }
                    var textTarget = IsHtmlTablePart(parent) && !string.IsNullOrWhiteSpace(token.Data)
                        ? FosterParent(openElements, body)
                        : InsertionPoint(parent, shadowContents);

                    if (ReferenceEquals(textTarget, root))
                    {
                        // "after head" whitespace goes where the spec's insertion point is — after
                        // the head — but this builder creates the body up front, so appending to
                        // the html element would put it after the body instead.
                        root.InsertBefore(document.CreateTextNode(token.Data), body);
                    }
                    else
                    {
                        InsertText(textTarget, token.Data);
                    }
                    break;
                }

                case TokenType.Comment:
                {
                    var parent = !bodyOpened && openElements.Count > 0 && ReferenceEquals(openElements.Peek(), body)
                        ? head
                        : openElements.Count > 0 ? openElements.Peek() : body;
                    InsertionPoint(parent, shadowContents).AppendChild(document.CreateComment(token.Data ?? string.Empty));
                    break;
                }

                case TokenType.EndOfFile:
                    if (errors is not null)
                        ReportUnclosedElements(errors, openElements, startTags!, token.SourceOffset);
                    break;
            }
        }

        // Only the first HTML title element counts. The text of every title used to be appended, so
        // two titles in a head gave both, and an icon's SVG title joined the page's.
        var documentTitle = FirstInTreeOrder(titleElements);
        return new HtmlDocumentParseResult(document, documentTitle?.TextContent.Trim() ?? string.Empty, diagnostics)
        {
            IsQuirksMode = quirksMode,
        };
    }

    /// <summary>The element of <paramref name="elements"/> that comes first in tree order.</summary>
    /// <remarks>
    /// The first one the parse met is usually first in the tree too — a head title before any body
    /// title, and each title in the body after everything inserted ahead of it — but not a fostered
    /// one: content fostered out of a table is placed outside it, while a title the parse meets later,
    /// in a cell, is inside it.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s4.2.2; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a document whose first title in tree order is not the first one parsed, as in a table whose cell holds a title after one fostered out of it, reports the fostered title's text
    // Broiler-Human:        PENDING
    private static DomElement? FirstInTreeOrder(List<DomElement>? elements)
    {
        if (elements is null)
            return null;

        var first = elements[0];
        for (var i = 1; i < elements.Count; i++)
        {
            if ((elements[i].CompareDocumentPosition(first) & DomDocumentPosition.Following) != 0)
                first = elements[i];
        }

        return first;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: an innerHTML-style parse through this overload attaches a shadow root for a template in the markup whose shadowrootmode is open
    // Broiler-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, string contextTagName) =>
        ParseFragment(html, contextTagName, null);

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
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: markup that closes the synthetic context element returns an empty fragment, as a p whose innerHTML is set to '<div>x</div>' gets no div
    // Broiler-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, string contextTagName, HtmlParseOptions? options)
    {
        ArgumentNullException.ThrowIfNull(html);
        ArgumentException.ThrowIfNullOrWhiteSpace(contextTagName);
        if (VoidElements.Contains(contextTagName))
            return new HtmlFragmentParseResult(new DomDocument().CreateDocumentFragment(), []);

        var (wrapper, contextDepth) = BuildFragmentDocument(contextTagName.ToLowerInvariant(), html);
        var result = ParseDocument(wrapper, null, options, contextDepth, reportParseErrors: false);
        var context = FindContextElement(result.Document, contextTagName) ?? result.Document.Body ?? result.Document.DocumentElement!;
        var fragment = result.Document.CreateDocumentFragment();
        // A template context parsed the input into the wrapper template's contents, not into its
        // child list, so that is where the fragment's nodes are.
        var parsed = context.TemplateContents ?? (DomNode)context;
        foreach (var child in parsed.ChildNodes.ToArray())
            fragment.AppendChild(child);
        return new HtmlFragmentParseResult(fragment, result.Diagnostics);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: an innerHTML-style parse through this overload attaches a shadow root for a template in the markup whose shadowrootmode is open
    // Broiler-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, DomElement context) =>
        ParseFragment(html, context, null);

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
    /// Any other context is parsed by its local name, as
    /// <see cref="ParseFragment(string, string, HtmlParseOptions)"/> parses it: an HTML element, and
    /// also an element in another namespace or in none, which the Standard would treat as foreign
    /// content in that namespace. The string overloads always take an HTML element of the name they
    /// are given (an <c>svg</c> or <c>math</c> context excepted, whose wrapper markup starts foreign
    /// content), so a caller with the element passes the element.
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
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.4; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: a fragment parsed for an SVG g holds an HTML rect for '<rect/>', or one parsed for an SVG foreignObject holds an SVG div for '<div>'
    // Broiler-Human:        PENDING
    public static HtmlFragmentParseResult ParseFragment(string html, DomElement context, HtmlParseOptions? options)
    {
        ArgumentNullException.ThrowIfNull(html);
        ArgumentNullException.ThrowIfNull(context);
        if (!HtmlForeignContent.IsSvgOrMathMl(context))
            return ParseFragment(html, context.LocalName, options);

        // §13.4 creates a start tag token from the context's local name and attributes, for the
        // integration point test among others; a copy carrying both answers the same questions.
        var document = new DomDocument();
        var contextCopy = document.CreateElement(context.Name);
        foreach (var attribute in context.Attributes.Values)
            contextCopy.SetAttribute(attribute.Name, attribute.Value);

        // The floor is the body and the context: no end tag in the markup closes either, and a
        // template directly in the markup does not attach a shadow root to the context.
        var result = ParseDocument(html, document, options, declarativeShadowRootFloor: 2, reportParseErrors: false, contextCopy);
        var fragment = document.CreateDocumentFragment();
        foreach (var child in contextCopy.ChildNodes.ToArray())
            fragment.AppendChild(child);
        return new HtmlFragmentParseResult(fragment, result.Diagnostics);
    }

    /// <summary>
    /// Where a node inserted into <paramref name="parent"/> actually goes (HTML §13.2.6.1, "the
    /// appropriate place for inserting a node"). A <c>&lt;template&gt;</c> takes no children of its
    /// own: everything between its tags belongs to its template contents (§4.12.3), so insertions
    /// are redirected into that fragment — or, for a template that declared a shadow root, into
    /// the shadow root that became its contents.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a node inserted while a <template> or a declarative shadow template is the current node lands in the template element's own child list
    // Broiler-Human:        PENDING
    private static DomNode InsertionPoint(
        DomElement parent,
        Dictionary<DomElement, DomShadowRoot> shadowContents) =>
        shadowContents.TryGetValue(parent, out var shadow)
            ? shadow
            : parent.TemplateContents ?? (DomNode)parent;

    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: DefaultOptions allows declarative shadow roots, so a parse given null options attaches one for a template whose shadowrootmode is open
    // Broiler-Human:        PENDING
    private static readonly HtmlParseOptions DefaultOptions = new();

    /// <summary>
    /// Attribute values that put <c>shadowrootmode</c> in a state other than "none", and the
    /// encapsulation mode each one asks for (HTML §4.12.3).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: the value closed maps to an open shadow root, so the host's ShadowRoot property exposes a tree declared closed
    // Broiler-Human:        PENDING
    private static readonly Dictionary<string, DomShadowRootMode> ShadowRootModes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["open"] = DomShadowRootMode.Open,
            ["closed"] = DomShadowRootMode.Closed,
        };

    /// <summary>
    /// Attaches a shadow root to <paramref name="intendedParent"/> when <paramref name="token"/> is
    /// a <c>&lt;template&gt;</c> start tag declaring one (HTML §13.2.6.4.4, the "in head" insertion
    /// mode's template start tag), and reports it as the template's contents.
    /// </summary>
    /// <remarks>
    /// All four <c>shadowroot*</c> attributes are read, not just the mode: the other three are the
    /// options <c>attachShadow</c> takes, and an author who wrote them meant them. The three
    /// besides the mode are HTML boolean attributes, so presence is the value.
    /// <para>
    /// Attaching can legitimately fail — the intended parent may be an element that hosts no shadow
    /// tree, or may already host one, which is how the Standard makes only the first declarative
    /// shadow root on a host win. Both are parse errors and neither is fatal: the template stays an
    /// ordinary, inert template and a diagnostic records why, because a document is not worth
    /// refusing over one template a browser would simply leave alone.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.4; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a shadowrootmode value other than open or closed once trimmed, such as none or auto, attaches a shadow root instead of leaving an ordinary template
    // Broiler-Human:        PENDING
    private static bool TryAttachDeclarativeShadowRoot(
        DomElement intendedParent,
        HtmlToken token,
        List<HtmlParseDiagnostic> diagnostics,
        [NotNullWhen(true)] out DomShadowRoot? shadowRoot)
    {
        shadowRoot = null;
        if (!string.Equals(token.Name, "template", StringComparison.OrdinalIgnoreCase) ||
            !token.Attributes.TryGetValue("shadowrootmode", out var declaredMode) ||
            !ShadowRootModes.TryGetValue(declaredMode?.Trim() ?? string.Empty, out var mode))
        {
            return false;
        }

        try
        {
            shadowRoot = intendedParent.AttachShadow(
                mode,
                delegatesFocus: token.Attributes.ContainsKey("shadowrootdelegatesfocus"),
                slotAssignment: DomSlotAssignmentMode.Named,
                clonable: token.Attributes.ContainsKey("shadowrootclonable"),
                serializable: token.Attributes.ContainsKey("shadowrootserializable"));
            return true;
        }
        catch (DomException exception)
        {
            diagnostics.Add(new HtmlParseDiagnostic(
                $"A <template shadowrootmode=\"{declaredMode}\"> inside <{intendedParent.LocalName}> " +
                $"stays an ordinary template: {exception.Message}"));
            return false;
        }
    }

    /// <summary>
    /// Whether a DOCTYPE is a parse error in the "initial" insertion mode (HTML §13.2.6.4.1): a name
    /// other than <c>html</c>, a public identifier, or a system identifier other than
    /// <c>about:legacy-compat</c>. The tokenizer gives an absent identifier as the empty string, so an
    /// empty one written out (<c>PUBLIC ""</c>) counts as absent here.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a plain <!DOCTYPE html> with no identifiers is reported as legacy-doctype
    // Broiler-Human:        PENDING
    private static bool IsLegacyDoctype(HtmlToken token) =>
        !string.Equals(token.Name, "html", StringComparison.Ordinal) ||
        token.PublicId.Length > 0 ||
        token.SystemId.Length > 0 && !string.Equals(token.SystemId, "about:legacy-compat", StringComparison.Ordinal);

    /// <summary>
    /// Whether the tree construction dispatcher (HTML §13.2.6) sends <paramref name="token"/> to the
    /// rules for foreign content: the adjusted current node is an SVG or MathML element, and neither
    /// integration point rule makes the token HTML content again.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The adjusted current node is the current node here. The Standard substitutes the context
    /// element when a fragment's stack holds only the html element; this builder opens the context
    /// element itself — through the string wrapper, or, for an SVG or MathML context, as a copy in
    /// its own namespace (<see cref="ParseFragment(string, DomElement, HtmlParseOptions)"/>) — so it
    /// is already the current node.
    /// </para>
    /// <para>
    /// This used to be decided from the open elements' names: an <c>svg</c> or <c>math</c> open
    /// below the nearest integration point made it foreign content. It only switched the parse error
    /// report and the <c>&lt;/br&gt;</c> rule, because every element was created in the HTML
    /// namespace whatever the answer.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a start tag inside <svg><foreignObject> is processed by the rules for foreign content, so a <div> there is created in the SVG namespace
    // Broiler-Human:        PENDING
    private static bool UsesForeignContentRules(Stack<DomElement> openElements, HtmlToken token)
    {
        if (openElements.Count == 0 || token.Type == TokenType.EndOfFile)
            return false;

        var node = openElements.Peek();
        if (HtmlForeignContent.IsHtml(node))
            return false;

        var startTag = token.Type == TokenType.StartTag;
        var name = token.Name;
        if (HtmlForeignContent.IsMathMlTextIntegrationPoint(node) &&
            (token.Type == TokenType.Character || startTag && name is not ("mglyph" or "malignmark")))
        {
            return false;
        }

        if (startTag && name == "svg" &&
            string.Equals(node.NamespaceUri, DomNamespaces.MathMl, StringComparison.Ordinal) && node.LocalName == "annotation-xml")
        {
            return false;
        }

        return !(HtmlForeignContent.IsHtmlIntegrationPoint(node) && (startTag || token.Type == TokenType.Character));
    }

    /// <summary>The name of the outermost open <c>svg</c> or <c>math</c> element, for a message.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private static string ForeignRootName(Stack<DomElement> openElements)
    {
        var root = "svg";
        foreach (var open in openElements)
        {
            if (HtmlForeignContent.IsHtml(open))
                break;
            if (open.LocalName is "svg" or "math")
                root = open.LocalName;
        }

        return root;
    }

    /// <summary>
    /// Whether <paramref name="element"/> is an HTML table, tbody, thead, tfoot or tr — a current node
    /// that fosters out what the table does not take. An SVG or MathML element of one of those names
    /// takes it as content.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: text inside an SVG element named tr is fostered out of the svg instead of becoming that element's child
    // Broiler-Human:        PENDING
    private static bool IsHtmlTablePart(DomElement element) =>
        HtmlForeignContent.IsHtml(element) && TableElements.Contains(element.LocalName);

    /// <summary>
    /// Whether <paramref name="element"/> bounds a search of the stack of open elements: an HTML element
    /// named in <paramref name="htmlNames"/>, or, when <paramref name="foreignBoundaries"/> is set, one
    /// of the MathML and SVG elements every scope but table scope stops at.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: an SVG element named table bounds a </div>'s search, so a </div> written after it inside the svg's div is ignored
    // Broiler-Human:        PENDING
    private static bool IsBoundary(DomElement element, HashSet<string> htmlNames, bool foreignBoundaries) =>
        HtmlForeignContent.IsHtml(element)
            ? htmlNames.Contains(element.LocalName)
            : foreignBoundaries && HtmlForeignContent.IsForeignScopeBoundary(element);

    /// <summary>
    /// The tree builder's answers to what the tokenizer asks of it (<see cref="IHtmlTokenizerFeedback"/>),
    /// read from the stack of open elements as it stands when the tokenizer asks.
    /// </summary>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6; IP=Low; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: with an <svg> open, a <style> start tag is answered as HTML content, so the tokenizer reads the SVG style's text as RAWTEXT
    // Broiler-Human:        PENDING
    private sealed class TreeBuilderFeedback(Stack<DomElement> openElements) : IHtmlTokenizerFeedback
    {
        public bool AdjustedCurrentNodeIsForeign =>
            openElements.Count > 0 && !HtmlForeignContent.IsHtml(openElements.Peek());

        public bool IsHtmlContent(HtmlToken startTag) =>
            !UsesForeignContentRules(openElements, startTag) || HtmlForeignContent.IsBreakout(startTag);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private static string TrailingSolidusMessage(string tag) =>
        tag.Equals("title", StringComparison.OrdinalIgnoreCase)
            ? "<title/> is not a void element: the '/' is ignored and the title stays open."
            : $"<{tag}/> is not a void element: a browser ignores the '/' and leaves the element open, where this " +
              "parser closes it at once, so the content after it can end up in a different parent.";

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private static string VoidEndTagMessage(string tag) =>
        tag.Equals("br", StringComparison.OrdinalIgnoreCase)
            ? "</br> is read as <br>, a line break, as a browser reads it."
            : $"</{tag}> ends a void element, which has no end tag; it is ignored.";

    /// <summary>What an end tag does to the stack of open elements.</summary>
    // Broiler-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private enum EndTagOutcome
    {
        /// <summary>Pops <see cref="EndTagPlan.PopCount"/> elements, the one it names last.</summary>
        Close,

        /// <summary>Nothing it may close has its name: it is ignored.</summary>
        NoMatch,

        /// <summary>An element of its name is open, beyond an element the end tag does not reach past: it is ignored.</summary>
        OutOfScope,

        /// <summary>A "&lt;/p&gt;" with no paragraph in button scope: an empty &lt;p&gt; is inserted.</summary>
        InsertParagraph,
    }

    /// <param name="Outcome">What the end tag does.</param>
    /// <param name="PopCount">How many elements a <see cref="EndTagOutcome.Close"/> pops.</param>
    /// <param name="Target">The element it closes, or the one out of its reach.</param>
    /// <param name="Blocker">The element it does not reach past, for <see cref="EndTagOutcome.OutOfScope"/>.</param>
    /// <param name="StillOpen">The elements without an optional end tag a close pops on its way.</param>
    // Broiler-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private readonly record struct EndTagPlan(
        EndTagOutcome Outcome,
        int PopCount = 0,
        string? Target = null,
        string? Blocker = null,
        List<string>? StillOpen = null);

    /// <summary>
    /// Decides what an end tag does, by the rules of the "in body" insertion mode (HTML §13.2.6.4.7),
    /// and says so once for both the tree and the parse error report.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The stack is searched innermost first, and never at or below <paramref name="floor"/>. What
    /// stops the search depends on the end tag: the block elements', <c>&lt;/dd&gt;</c>'s,
    /// <c>&lt;/dt&gt;</c>'s and the headings' look for their element in scope, <c>&lt;/li&gt;</c>'s in
    /// list item scope, <c>&lt;/p&gt;</c>'s in button scope and the table parts' in table scope; an end
    /// tag with no rule of its own ("any other end tag") does not reach past a special element. A
    /// heading's end tag closes any heading. <c>&lt;/template&gt;</c> and the formatting elements'
    /// end tags close the nearest element of their name, wherever it is: the first because templates
    /// are closed by name, the second because the adoption agency algorithm is not modelled.
    /// </para>
    /// <para>
    /// This used to pop elements until one had the end tag's name, and an end tag that matched no
    /// open element emptied the stack down to the body on the way. A single stray <c>&lt;/span&gt;</c>
    /// or <c>&lt;/div&gt;</c> closed every container it was in, and the rest of the page rendered
    /// outside them, where a browser ignores the tag.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: an end tag closes an element at or below the floor, so a div whose innerHTML is set to 'a</div>b' loses its b to the wrapper
    // Broiler-Human:        PENDING
    private static EndTagPlan PlanEndTag(Stack<DomElement> openElements, string tag, int floor)
    {
        var heading = Headings.Contains(tag);
        var boundaries =
            tag.Equals("p", StringComparison.OrdinalIgnoreCase) ? ButtonScopeBoundaries
            : tag.Equals("li", StringComparison.OrdinalIgnoreCase) ? ListItemScopeBoundaries
            : heading || ScopedEndTags.Contains(tag) ? ScopeBoundaries
            : TableEndTags.Contains(tag) ? TableScopeBoundaries
            : tag.Equals("template", StringComparison.OrdinalIgnoreCase) || FormattingElements.Contains(tag) ? null
            : SpecialElements;

        var foreignBoundaries = !ReferenceEquals(boundaries, TableScopeBoundaries);
        var reachable = openElements.Count - floor;
        string? blocker = null;
        List<string>? stillOpen = null;
        var index = 0;
        foreach (var open in openElements)
        {
            if (index >= reachable)
                break;

            // Only an HTML element answers an end tag here: the rules for HTML content look for "an
            // HTML element with the same tag name", so </title> does not close an SVG title.
            var name = open.LocalName;
            var html = HtmlForeignContent.IsHtml(open);
            if (html && (heading ? Headings.Contains(name) : name.Equals(tag, StringComparison.OrdinalIgnoreCase)))
            {
                if (blocker is null)
                    return new EndTagPlan(EndTagOutcome.Close, index + 1, name, StillOpen: stillOpen);

                return tag.Equals("p", StringComparison.OrdinalIgnoreCase)
                    ? new EndTagPlan(EndTagOutcome.InsertParagraph, Target: name, Blocker: blocker)
                    : new EndTagPlan(EndTagOutcome.OutOfScope, Target: name, Blocker: blocker);
            }

            if (blocker is null && boundaries is not null && IsBoundary(open, boundaries, foreignBoundaries))
                blocker = name;
            if (blocker is null && !(html && OptionalEndTagElements.Contains(name)))
                (stillOpen ??= []).Add(name);
            index++;
        }

        return tag.Equals("p", StringComparison.OrdinalIgnoreCase)
            ? new EndTagPlan(EndTagOutcome.InsertParagraph)
            : new EndTagPlan(EndTagOutcome.NoMatch);
    }

    /// <summary>
    /// Reports the parse errors of an end tag as <paramref name="plan"/> handles it: one that closes
    /// elements still open inside the one it names, one that closes another heading, and one the
    /// builder ignores or stands in for. Elements with an optional end tag are closed without a
    /// report, as the Standard's implied end tags close them.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: an end tag that closes exactly its own element with nothing else open inside it is reported as a parse error
    // Broiler-Human:        PENDING
    private static void ReportEndTag(HtmlParseErrorSink errors, EndTagPlan plan, string tag, int offset)
    {
        switch (plan.Outcome)
        {
            case EndTagOutcome.Close when plan.StillOpen is { } stillOpen:
                errors.Report("end-tag-closes-open-elements",
                    $"</{tag}> also closes {ListElements(stillOpen)}, still open inside it.",
                    offset);
                break;
            case EndTagOutcome.Close when !string.Equals(plan.Target, tag, StringComparison.OrdinalIgnoreCase):
                errors.Report("unexpected-end-tag", $"</{tag}> closes the open <{plan.Target}>, as a browser does.", offset);
                break;
            case EndTagOutcome.NoMatch:
                errors.Report("unexpected-end-tag", $"</{tag}> matches no open element and is ignored.", offset);
                break;
            case EndTagOutcome.OutOfScope:
                errors.Report("unexpected-end-tag",
                    $"</{tag}> is ignored: the open <{plan.Target}> is outside the <{plan.Blocker}> it would have to close first.",
                    offset);
                break;
            case EndTagOutcome.InsertParagraph:
                errors.Report("unexpected-end-tag", "</p> matches no open <p> and stands for an empty one, as in a browser.", offset);
                break;
        }
    }

    /// <summary>
    /// Reports each element still open at end of input whose end tag is not optional, at its start
    /// tag — outermost first — or at the end of the input for one whose start tag was implied.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private static void ReportUnclosedElements(
        HtmlParseErrorSink errors,
        Stack<DomElement> openElements,
        Dictionary<DomElement, int> startTags,
        int endOfInput)
    {
        foreach (var open in openElements.Reverse())
        {
            if (HtmlForeignContent.IsHtml(open) &&
                (OptionalEndTagElements.Contains(open.LocalName) || TextElements.Contains(open.LocalName)))
            {
                continue;
            }

            errors.Report("unclosed-element",
                $"<{open.LocalName}> is still open at the end of the input.",
                startTags.TryGetValue(open, out var start) ? start : endOfInput);
        }
    }

    /// <summary>A few element names for a message: the first five, and how many more.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=TBF
    // Broiler-Human:        PENDING
    private static string ListElements(List<string> names)
    {
        var shown = string.Join(", ", names.Take(5).Select(name => $"<{name}>"));
        return names.Count > 5 ? $"{shown} and {names.Count - 5} more" : shown;
    }

    /// <summary>Whether any element still open is a <c>&lt;template&gt;</c>.</summary>
    /// <remarks>
    /// Asked only by the branches that answer "where does this go" with the document's head rather
    /// than the current insertion point. Inside a template those would pull content back out of the
    /// inert fragment the Standard just put it in — and, for a <c>&lt;title&gt;</c>, make markup
    /// that renders nothing the document's title.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a <title> inside a <template> that is not the current node, as in <template><div><title>, is moved into the document head
    // Broiler-Human:        PENDING
    private static bool IsInTemplate(Stack<DomElement> openElements)
    {
        foreach (var element in openElements)
        {
            if (HtmlForeignContent.IsHtml(element, "template"))
                return true;
        }

        return false;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a tag name holding U+212A KELVIN SIGN, such as lin followed by that sign, yields an element whose local name is the ASCII link
    // Broiler-Human:        PENDING
    private static DomElement CreateElement(DomDocument document, HtmlToken token)
    {
        var element = document.CreateElement(token.Name ?? throw new InvalidOperationException("A start tag must have a name."));
        CopyAttributes(element, token);
        return element;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: an attribute of the token is missing on the element, or has another value there
    // Broiler-Human:        PENDING
    private static void CopyAttributes(DomElement element, HtmlToken token)
    {
        if (!token.HasAttributes)
            return;

        foreach (var (name, value) in token.Attributes)
            element.SetAttribute(name, value);
    }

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
    /// The answer is only as good as the token stream, and two tokenizer departures reach it. Whitespace
    /// spelled as a character reference the tokenizer's decoder leaves literal is text here, so it ends
    /// the mode where the Standard's ignored whitespace would not: <c>&amp;Tab;</c> and
    /// <c>&amp;NewLine;</c> (named references outside the platform's table, which stays the platform's)
    /// and a numeric reference with no semicolon (<c>&amp;#32</c>). And the end tag open state accepts
    /// any letter where the Standard wants an ASCII alpha, so <c>&lt;/é&gt;</c> is an end tag, which ends
    /// the mode, rather than the bogus comment that would keep it. A DOCTYPE after either is ignored.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a character token holding U+00A0 or U+FEFF keeps the initial insertion mode, so a later DOCTYPE still becomes the DocumentType
    // Broiler-Human:        PENDING
    internal static bool StaysInInitialInsertionMode(HtmlToken token) => token.Type switch
    {
        TokenType.Comment => true,
        TokenType.Character => !token.Data.AsSpan().ContainsAnyExcept(AsciiWhitespace),
        _ => false,
    };

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a <tr> start tag while a cell of the previous row is open nests the new row inside that row instead of closing both
    // Broiler-Human:        PENDING
    private static void AutoCloseCurrent(Stack<DomElement> openElements, string incomingTag)
    {
        if (openElements.Count == 0 || !HtmlForeignContent.IsHtml(openElements.Peek()))
            return;

        var current = openElements.Peek().LocalName;
        var close =
            current.Equals("p", StringComparison.OrdinalIgnoreCase) && PClosers.Contains(incomingTag) ||
            current.Equals("li", StringComparison.OrdinalIgnoreCase) && incomingTag.Equals("li", StringComparison.OrdinalIgnoreCase) ||
            (current is "dd" or "dt") && incomingTag is "dd" or "dt" ||
            (current is "td" or "th") && incomingTag is "td" or "th" or "tr" ||
            current.Equals("tr", StringComparison.OrdinalIgnoreCase) && incomingTag.Equals("tr", StringComparison.OrdinalIgnoreCase) ||
            (current is "thead" or "tbody" or "tfoot") && incomingTag is "thead" or "tbody" or "tfoot" ||
            current.Equals("option", StringComparison.OrdinalIgnoreCase) && incomingTag is "option" or "optgroup" ||
            current.Equals("optgroup", StringComparison.OrdinalIgnoreCase) && incomingTag.Equals("optgroup", StringComparison.OrdinalIgnoreCase);
        if (close)
            openElements.Pop();
    }

    /// <remarks>
    /// HTML §13.2.6.1 fosters into the last table's <em>parent node</em>, which need not be an
    /// element: a table written inside a <c>&lt;template&gt;</c> hangs off the contents fragment,
    /// and one inside a declarative shadow root hangs off the shadow root. Narrowing the parent to
    /// <see cref="DomElement"/> turned both into the fallback, so
    /// <c>&lt;template&gt;&lt;table&gt;&lt;div&gt;</c> put the div in the body — markup the
    /// template model exists to keep inert, back in the document tree where every query here sees
    /// it again. The reverse case, a template <em>below</em> the table, needs nothing: a template
    /// is then the current node, which is not a table, so nothing is fostered at all.
    /// </remarks>
    // Broiler-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: fostered content, such as text between <table> and <tr>, is placed after the table in its parent rather than immediately before it
    // Broiler-Human:        PENDING
    private static DomNode FosterParent(Stack<DomElement> openElements, DomElement body)
    {
        foreach (var element in openElements)
        {
            if (HtmlForeignContent.IsHtml(element, "table"))
                return element.ParentNode ?? body;
        }
        return body;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=TBF
    // Broiler-Falsified-If: an element the markup created is returned ahead of the wrapper's context element of the same name
    // Broiler-Human:        PENDING
    private static DomElement? FindContextElement(DomDocument document, string contextTagName) =>
        document
            .Descendants()
            .OfType<DomElement>()
            .FirstOrDefault(element => element.LocalName.Equals(contextTagName, StringComparison.OrdinalIgnoreCase));

    /// <remarks>
    /// Every wrapper opens with <c>&lt;html&gt;</c>, a start tag, which takes
    /// <see cref="ParseDocument(string, DomDocument)"/> out of the "initial" insertion mode before
    /// the caller's markup is reached. That is what the
    /// HTML fragment parsing algorithm does too — it resets the insertion mode from the context
    /// element and never starts in "initial" — so a DOCTYPE in fragment input creates no node, not
    /// even in the synthetic document. A new wrapper must keep a start tag ahead of the input.
    /// <para>
    /// Nothing follows the input. The HTML fragment parsing algorithm (§13.4) tokenizes the input and
    /// nothing else, so the input's end is the end of the stream; this builder closes whatever is
    /// still open at end of input, so closing tags after it inserted nothing. What they did do was
    /// become part of any input left unfinished. In a div, an unterminated script, style or noscript
    /// read <c>&lt;/div&gt;&lt;/body&gt;&lt;/html&gt;</c> as its text, and so did an unterminated
    /// comment; <c>&lt;a href=x</c>, which end of input drops (eof-in-tag), became an element whose
    /// href was <c>x&lt;/div</c>. Once title, textarea, xmp, iframe, noembed,
    /// noframes and plaintext read as text too, every innerHTML or document.write with an unclosed
    /// one would have shown the wrapper's tags in the page, and a <c>plaintext</c> context — which no
    /// end tag leaves — always would.
    /// </para>
    /// <para>
    /// An end tag in the input never closes an element the wrapper opened: the tree builder does not
    /// search the stack below the context depth, so <c>div.innerHTML = "a&lt;/div&gt;b"</c> keeps its
    /// <c>b</c>, as it does in a browser, whose fragment parser never puts the context element on the
    /// stack. The tokenizer still ends a text context at its own end tag
    /// (<c>textarea.innerHTML = "a&lt;/textarea&gt;b"</c> gives <c>ab</c>, where a browser keeps the end
    /// tag as text): §13.4 sets the tokenizer state from the context element and has no appropriate end
    /// tag in the fragment case, which needs a parser seeded from the context rather than a string
    /// wrapper (roadmap D6).
    /// </para>
    /// </remarks>
    /// <returns>
    /// The wrapper document, and how many elements the prefix leaves open when the caller's markup
    /// is reached — the body this builder pushes up front, plus each element the prefix opens.
    /// <c>html</c>, <c>head</c> and <c>body</c> start tags open nothing: those three elements exist
    /// from the start of every parse, so their tags only carry attributes across. The count is what
    /// tells the tree builder where the caller's markup begins, which is the only thing that
    /// distinguishes the context element from an element the input opened itself.
    /// </returns>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a context name that does not tokenize as a start tag, such as _x, opens no context element, and the fragment then holds the wrapper's '<_x>' text
    // Broiler-Human:        PENDING
    private static (string Wrapper, int ContextDepth) BuildFragmentDocument(string contextTag, string html) => contextTag switch
    {
        "html" => ($"<html>{html}", 1),
        "head" => ($"<html><head>{html}", 1),
        "body" => ($"<html><head></head><body>{html}", 1),
        "table" => ($"<html><head></head><body><table>{html}", 2),
        "thead" or "tbody" or "tfoot" => ($"<html><head></head><body><table><{contextTag}>{html}", 3),
        "tr" => ($"<html><head></head><body><table><tbody><tr>{html}", 4),
        "td" or "th" => ($"<html><head></head><body><table><tbody><tr><{contextTag}>{html}", 5),
        "colgroup" => ($"<html><head></head><body><table><colgroup>{html}", 3),
        "caption" => ($"<html><head></head><body><table><caption>{html}", 3),
        "select" => ($"<html><head></head><body><select>{html}", 2),
        "template" => ($"<html><head></head><body><template>{html}", 2),
        _ => ($"<html><head></head><body><{contextTag}>{html}", 2)
    };
}
