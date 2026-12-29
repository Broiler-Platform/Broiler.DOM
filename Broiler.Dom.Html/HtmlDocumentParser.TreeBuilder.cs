// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   46
// Annotated:        46/46
// Exempt:           24
// Human-reviewed:   0/46
// IP risk:          Low
// Security risk:    High
// Criteria:         45/44
// Resource impact:  6/10 max
// Unverified:       46
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=CA4D8F
// Hairs-Falsified-If: two parses at once share state, so that the open elements or flags of one show in the tree of the other
// Hairs-Human:        PENDING
public sealed partial class HtmlDocumentParser
{
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=358985
    // Hairs-Falsified-If: a second <body> start tag creates a new body element, or overwrites an attribute the existing one has, instead of adding the attributes that are missing there
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> StructuralTags = new(StringComparer.Ordinal)
    {
        "html", "head", "body"
    };

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=5D7FF3
    // Hairs-Falsified-If: a <div> or <img> start tag before any body content is appended to the head instead of the body
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> HeadMetadataElements = new(StringComparer.Ordinal)
    {
        "style", "link", "meta", "base", "basefont", "bgsound", "script", "noframes", "noscript", "template", "title"
    };

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=CDAAAB
    // Hairs-Falsified-If: non-whitespace text whose current node is a table, tbody or tr becomes a child of that element instead of being fostered out
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> TableElements = new(StringComparer.Ordinal)
    {
        "table", "thead", "tbody", "tfoot", "tr"
    };

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=02726E
    // Hairs-Falsified-If: a start tag outside a table's content model, such as <div>, becomes a child of a table, tbody or tr element
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> TableChildElements = new(StringComparer.Ordinal)
    {
        "caption", "colgroup", "col", "thead", "tbody", "tfoot", "tr",
        "td", "th", "style", "script", "template"
    };

    /// <summary>
    /// One parse: what tree construction (HTML §13.2.6) carries from token to token, and a method for
    /// each kind of token.
    /// </summary>
    /// <remarks>
    /// It also answers the two questions HTML §13.2.5 leaves to tree construction
    /// (<see cref="IHtmlTokenizerFeedback"/>): whether a start tag's element is HTML (so a
    /// <c>&lt;style&gt;</c> or <c>&lt;title&gt;</c> switches the tokenizer to RAWTEXT or RCDATA, and an
    /// SVG one does not), and whether a CDATA section is in foreign content. Tokens are pulled one at a
    /// time, so each answer sees every earlier token in the tree.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6; IP=Low; Security=High; Resources=6; Fingerprint=DE0C9D
    // Hairs-Falsified-If: with an <svg> open, a <style> start tag is answered as HTML content, so the tokenizer reads the SVG style's text as RAWTEXT
    // Hairs-Human:        PENDING
    private sealed partial class TreeBuilder : IHtmlTokenizerFeedback
    {
        private readonly DomDocument _document;

        // The fragment that the markup is parsed into, or null for a document. It will go into a document
        // whose mode is not known here.
        private readonly DomDocumentFragment? _fragment;

        // The html element, its head and its body. A fragment for an html element has them too. In any other
        // fragment all three are its context.
        private readonly DomElement _root;
        private readonly DomElement _head;
        private readonly DomElement _body;
        private readonly HtmlParseOptions _options;
        private readonly List<HtmlParseDiagnostic> _diagnostics = [];

        // The stack of open elements, the current node last. The first stays for the whole parse, so there is
        // always a current node: the body, or the context of a fragment. No tag in the markup closes it; the
        // fragment parsing algorithm (§13.4) does not put the context on the stack at all. An element comes
        // and goes through Push and RemoveOpen, which keep the count and the places below. Only the copy of a
        // formatting element takes the place of the original without them: it has the same name, and no part
        // of a table is open in the original.
        //
        // One that goes while others above it stay open leaves a gap, a null, so that those keep their places:
        // the lists of formatting elements and of table parts know them. Below leads past the gaps.
        private readonly List<DomElement> _openElements = [];

        // For each place on that stack: the next lower one that is no gap; the nearest one from there down whose
        // element bounds a scope; and whether that list had no more room for the formatting element here.
        private readonly List<(int Below, int Scope, bool IsForgotten)> _openLinks = [];

        // How many HTML elements of each name are open. The tokenizer has the ASCII letters of a name in lower
        // case, and two names that still differ, such as É and é, are the names of different elements. Most
        // tags look for one that is not open: an end tag that matches nothing, or an <li> without a list
        // item before it. Going through all open elements for each made a page of 300 KB, whose elements
        // are nested deeply, take many seconds.
        private readonly Dictionary<string, int> _openNames = new(StringComparer.Ordinal);

        // Where the tables, their parts and the templates are among the open elements. What a tag does in a
        // table depends on the nearest of them, and a page can nest anything in that, as deep as it likes. A
        // part goes straight into a table, another part or a template, so there are three of them at most
        // between one table or template and the next.
        private readonly List<int> _openTableParts = [];

        // Parse errors, when they are asked for, and where each element opened by a start tag began,
        // so that one still open at end of input is reported at its start tag rather than at the end.
        private readonly HtmlParseErrorSink? _errors;
        private readonly Dictionary<DomElement, int>? _startTags;

        // The elements whose content goes into another node than one of their own: the context of a
        // fragment, whose content is the fragment, and the template elements whose contents are a
        // declarative shadow root. Parse-local by construction: these elements are never in the tree, so
        // the map dies with the parse, and a template that reaches a caller always carries its own
        // TemplateContents.
        private readonly Dictionary<DomElement, DomDocumentFragment> _contents = [];

        // How many of the open templates are in _contents, so that what is in them is a shadow tree and not inert.
        private int _openShadowRoots;

        // Whether the markup has an HTML title anywhere, if only in a template. Without one, the tree is
        // not searched for the document's.
        private bool _hasTitle;

        // The form that the controls in the markup belong to, wherever they go (HTML §13.2.4.4, "the form
        // element pointer"): from its start tag to the next </form>. In a fragment for a form it is that one
        // from the beginning.
        private DomElement? _form;

        // Whether that form is open, so that a </form> has to look for it. One between the parts of a table
        // never is, and any other can end with an element around it before its own end tag comes.
        private bool _formIsOpen;

        // The document's head and body exist from the start here, so these two flags stand in for
        // the insertion modes that decide where inter-element whitespace belongs (HTML §13.2.6.4):
        // "before html"/"before head" ignore it, "in head" keeps it in the head, and "after head"
        // puts it in the html element, between head and body. A <head> start tag counts only in the
        // first two of these modes.
        private bool _headOpened;
        private bool _headClosed;

        // Whether anything has gone into the body, or a tag that opens it has been met. What is in a template of
        // the head does not open it.
        private bool _bodyOpened;

        // Whether the last token was a <pre>, a <listing> or a <textarea>, so that a line feed right after
        // it is dropped.
        private bool _dropsNewLine;

        // HTML §13.2.6.4.1: the parser starts in the "initial" insertion mode, and only a DOCTYPE
        // token seen there becomes the document's DocumentType. Comments and ASCII whitespace keep it
        // there; anything else ends it, and every later mode ("before html" onward, and the fragment
        // parsing algorithm, which never enters "initial") ignores a DOCTYPE as a parse error. A
        // DocumentType node is the only document-mode signal this component emits, so a DOCTYPE
        // accepted after content turned a quirks-mode page into a standards-mode one for every
        // consumer of the tree.
        private bool _initialInsertionMode = true;

        // Decided where the initial insertion mode ends, as HTML §13.2.6.4.1 decides it: by the
        // DOCTYPE token that ends it, or by its absence. A source that never leaves the mode is in
        // quirks mode, which is why this starts true.
        private bool _quirksMode = true;

        /// <param name="document">The document to build, or the one that a fragment's nodes belong to.</param>
        /// <param name="options">The caller's switches.</param>
        /// <param name="context">
        /// The element that a fragment is parsed for, in no tree yet, or <see langword="null"/> for a document.
        /// </param>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.4; IP=Low; Security=High; Resources=6; Fingerprint=E8E7C7
        // Hairs-Falsified-If: a node the document held before the parse is still in it afterwards, or a DOCTYPE in a fragment becomes a node
        // Hairs-Human:        PENDING
        public TreeBuilder(DomDocument document, HtmlParseOptions options, DomElement? context = null)
        {
            _document = document;
            _options = options;

            if (context is not null)
            {
                _fragment = document.CreateDocumentFragment();
                _initialInsertionMode = false;
            }
            else if (options.ReportParseErrors)
            {
                _errors = new HtmlParseErrorSink(_diagnostics);
                _startTags = [];
            }

            // A fragment starts with its context open, and past everything in front of the body, as "reset
            // the insertion mode appropriately" (HTML §13.2.4.1) leaves it: "in head" is only for a head that
            // is not the context, and what a table takes follows from the element that is open. The context
            // is the current node until the markup opens an element, which makes it the adjusted current node
            // Process asks about. Only an html element has a head and a body in it, as a document has.
            if (context is not null && !HtmlForeignContent.IsHtml(context, "html"))
            {
                _root = _head = _body = context;
                _bodyOpened = true;
                _contents.Add(context, _fragment!);
                if (HtmlForeignContent.IsHtml(context, "form"))
                    _form = context;

                Push(context);
                return;
            }

            foreach (var child in document.ChildNodes.ToArray())
                document.RemoveChild(child);

            _root = document.CreateElement("html");
            _head = document.CreateElement("head");
            _body = document.CreateElement("body");

            document.AppendChild(_root);
            _root.AppendChild(_head);
            _root.AppendChild(_body);

            Push(_body);
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=607C6B
        // Hairs-Human:        PENDING
        private DomElement CurrentNode => _openElements[^1];

        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=9A8BF2
        // Hairs-Falsified-If: The feedback reports an HTML current node as foreign, allowing the tokenizer to interpret a CDATA opener as a section in HTML content.
        // Hairs-Human:        PENDING
        bool IHtmlTokenizerFeedback.AdjustedCurrentNodeIsForeign => !HtmlForeignContent.IsHtml(CurrentNode);

        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=4352E4
        // Hairs-Falsified-If: A start tag that exits foreign-content processing is reported as foreign, so the tokenizer and tree builder disagree on the handling of its text.
        // Hairs-Human:        PENDING
        bool IHtmlTokenizerFeedback.IsHtmlContent(HtmlToken startTag) => !UsesForeignContentRules(startTag) || HtmlForeignContent.IsBreakout(startTag);

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=C2C7D6
        // Hairs-Falsified-If: markup between a <template>'s tags changes the live document, as a <body onload> start tag inside a template copies onload onto the document's body
        // Hairs-Human:        PENDING
        public HtmlDocumentParseResult BuildDocument(string html)
        {
            foreach (var token in HtmlTokenizer.TokenizeWith(html, _errors, this))
                Process(token);

            // Only the first HTML title element counts. The text of every title used to be appended, so
            // two titles in a head gave both, and an icon's SVG title joined the page's.
            var documentTitle = FindTitle();
            return new HtmlDocumentParseResult(_document, documentTitle?.TextContent.Trim() ?? string.Empty, _diagnostics)
            {
                IsQuirksMode = _quirksMode,
            };
        }

        // The tokenizer starts in the state of the context, so the markup of a textarea is its text. That is all of
        // it, "</textarea>" too: there is no appropriate end tag in the fragment case (§13.4), so in a browser
        // innerHTML never makes an element in a textarea, whatever a visitor wrote there.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.4; IP=Low; Security=High; Resources=6; Fingerprint=7A9841
        // Hairs-Falsified-If: the b of title.innerHTML = "a</title>b" is lost, or markup set on a textarea opens an element, as the img of "</textarea><img src=x onerror=f()>"
        // Hairs-Human:        PENDING
        public HtmlFragmentParseResult BuildFragment(string html)
        {
            var contextTagName = HtmlForeignContent.IsHtml(_body) ? _body.LocalName : string.Empty;
            foreach (var token in HtmlTokenizer.TokenizeWith(html, _errors, this, contextTagName))
                Process(token);

            if (!ReferenceEquals(_root, _body))
                MoveChildren(_root, _fragment!);

            return new HtmlFragmentParseResult(_fragment!, _diagnostics);
        }

        /// <inheritdoc cref="HtmlDocumentParser.LiveElements"/>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6; IP=Low; Security=High; Resources=6; Fingerprint=726BDE
        // Hairs-Falsified-If: it returns the script in "<svg><style><a title='</style><script>f()</script>'>" or in "<svg><script>f()</svg>", or f() as the text of "<svg><script><g>f()</g></script>"
        // Hairs-Human:        PENDING
        public static IEnumerable<(HtmlToken StartTag, string Text)> LiveElements(string html, string name, LiveScope scope)
        {
            // A host may have left a byte order mark at the start. It is no text of the page's.
            var input = html.StartsWith('\uFEFF') ? html[1..] : html;
            var builder = new TreeBuilder(new DomDocument(), new HtmlParseOptions(AllowDeclarativeShadowRoots: true));
            var incomplete = new Dictionary<DomElement, HtmlToken>();
            foreach (var token in HtmlTokenizer.TokenizeWith(input, errors: null, builder))
            {
                // A frameset takes the place of the body, and there are only frames in it.
                if (token is { Type: TokenType.StartTag, Name: "frameset" } && builder.IsInHead())
                    yield break;

                // Only its end tag completes a script in SVG. One in HTML goes up to the end of the input without it.
                var current = builder.CurrentNode;
                if ((token.Type == TokenType.EndTag && token.Name == name || token.Type == TokenType.EndOfFile && HtmlForeignContent.IsHtml(current)) &&
                    incomplete.Remove(current, out var startTag))
                {
                    yield return (startTag, string.Concat(current.ChildNodes.OfType<DomText>().Select(static text => text.Data)));
                }

                var isStartTag = token.Type == TokenType.StartTag && token.Name == name;
                var isForeign = isStartTag && !((IHtmlTokenizerFeedback)builder).IsHtmlContent(token);
                var isLive = isStartTag && builder.IsLive(token, isForeign, scope);
                builder.Process(token);
                if (isLive && (isForeign ? token.SelfClosing : VoidElements.Contains(name)))
                    yield return (token, string.Empty);
                else if (isLive)
                    incomplete[builder.CurrentNode] = token;

                // Nothing goes into the head after that.
                if (scope == LiveScope.Head && builder._bodyOpened)
                    yield break;
            }
        }

        /// <summary>Whether the element that <paramref name="startTag"/> is about to open has an effect in <paramref name="scope"/>.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.12.3; IP=Low; Security=High; Resources=1; Fingerprint=032372
        // Hairs-Falsified-If: it is true for a base in an svg or for a script in a math element, or false for a script in an svg
        // Hairs-Human:        PENDING
        private bool IsLive(HtmlToken startTag, bool isForeign, LiveScope scope)
        {
            if (isForeign && !(startTag.Name is "script" && CurrentNode.NamespaceUri == DomNamespaces.Svg))
                return false;

            return scope == LiveScope.DocumentAndShadowRoots
                ? _openNames.GetValueOrDefault("template") == _openShadowRoots
                : !IsInTemplate();
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6; IP=Low; Security=High; Resources=6; Fingerprint=0829A6
        // Hairs-Falsified-If: a U+00A0 before the first tag leaves the parse in the initial insertion mode
        // Hairs-Human:        PENDING
        private void Process(HtmlToken token)
        {
            if (_dropsNewLine && token.Type == TokenType.Character && token.Data is ['\n', .. var rest])
                token = new HtmlToken(TokenType.Character, data: rest);

            _dropsNewLine = false;

            // Decided here, ahead of the switch, because foreign content and the methods below it return
            // early for some tokens, and each of them must still end the initial mode.
            var inInitialInsertionMode = _initialInsertionMode;
            if (inInitialInsertionMode && !StaysInInitialInsertionMode(token))
                LeaveInitialInsertionMode(token);

            // The tree construction dispatcher (HTML §13.2.6): inside SVG and MathML, a token is
            // processed by the rules for foreign content, unless it is HTML content again at an
            // integration point. A token those rules hand back is processed below as HTML.
            if (UsesForeignContentRules(token) && ProcessForeignContent(token))
                return;

            // Anything but a <col> ends a column group (HTML §13.2.6.4.12). In a fragment for one, nothing
            // else has a place.
            if (HtmlForeignContent.IsHtml(CurrentNode, "colgroup") && !IsForColumnGroup(token))
            {
                if (_openElements.Count == 1)
                    return;

                CloseFrom(_openElements.Count - 1);
            }

            switch (token.Type)
            {
                case TokenType.Doctype:
                    ProcessDoctype(token, inInitialInsertionMode);
                    break;

                case TokenType.StartTag:
                    ProcessStartTag(token);
                    break;

                case TokenType.EndTag:
                    ProcessEndTag(token);
                    break;

                case TokenType.Character:
                    ProcessCharacters(token);
                    break;

                case TokenType.Comment:
                    ProcessComment(token);
                    break;

                case TokenType.EndOfFile:
                    ReportUnclosedElements(token.SourceOffset);
                    break;
            }
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.12; IP=Low; Security=High; Resources=1; Fingerprint=7CC525
        // Hairs-Falsified-If: text after "<colgroup>" goes into the column group
        // Hairs-Human:        PENDING
        private static bool IsForColumnGroup(HtmlToken token) => token.Type switch
        {
            TokenType.Character => IsWhitespace(token.Data),
            TokenType.StartTag => token.Name is "col" or "html" or "template",
            TokenType.EndTag => token.Name is "col" or "colgroup" or "template",
            _ => true,
        };

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=Low; Security=High; Resources=1; Fingerprint=07E1C7
        // Hairs-Falsified-If: a source without a DOCTYPE is put in standards mode
        // Hairs-Human:        PENDING
        private void LeaveInitialInsertionMode(HtmlToken token)
        {
            _initialInsertionMode = false;
            _quirksMode = token.Type != TokenType.Doctype
                || HtmlDocumentQueries.IsQuirksDoctype(token.Name, token.PublicId, token.SystemId);

            if (token.Type != TokenType.Doctype)
            {
                _errors?.Report("missing-doctype", "The document does not begin with a DOCTYPE, which renders it in quirks mode.",
                    Math.Max(token.SourceOffset, 0));
            }
        }

        // A DOCTYPE after the initial insertion mode is a parse error and ignored: no
        // node, quirks mode (which, with no mode property, is just that absence). The
        // first named DOCTYPE used to go in before <html> wherever it appeared, so
        // `<p>x</p><!DOCTYPE html>` read as standards where Chromium gives
        // document.doctype === null. The mode flag also covers what the old
        // `DocumentType is null` guard did: the first DOCTYPE ends the mode, so a second
        // one is never in it, and the constructor removed the document's own children. A
        // nameless DOCTYPE (`<!DOCTYPE>`) ends the mode too, so the named one after it is
        // ignored; that the nameless token creates no node itself is a separate gap.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=Low; Security=High; Resources=1; Fingerprint=F960D1
        // Hairs-Falsified-If: a DOCTYPE after content becomes the document's DocumentType
        // Hairs-Human:        PENDING
        private void ProcessDoctype(HtmlToken token, bool inInitialInsertionMode)
        {
            if (!inInitialInsertionMode)
            {
                _errors?.Report("unexpected-doctype",
                    "A DOCTYPE after the start of the document is ignored and does not set its mode.",
                    token.SourceOffset);
            }
            else if (!string.IsNullOrEmpty(token.Name))
            {
                _document.InsertBefore(_document.CreateDocumentType(token.Name, token.PublicId, token.SystemId), _root);
                if (_errors is not null && IsLegacyDoctype(token))
                {
                    _errors.Report("legacy-doctype",
                        "This DOCTYPE is not <!DOCTYPE html>; by its name and identifiers a browser may render the document in quirks or limited-quirks mode.",
                        token.SourceOffset);
                }
            }
        }

        /// <summary>
        /// Whether a DOCTYPE is a parse error in the "initial" insertion mode (HTML §13.2.6.4.1): a name
        /// other than <c>html</c>, a public identifier, or a system identifier other than
        /// <c>about:legacy-compat</c>. The tokenizer gives an absent identifier as the empty string, so an
        /// empty one written out (<c>PUBLIC ""</c>) counts as absent here.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.1; IP=Low; Security=Low; Resources=1; Fingerprint=F7D0E9
        // Hairs-Falsified-If: a plain <!DOCTYPE html> with no identifiers is reported as legacy-doctype
        // Hairs-Human:        PENDING
        private static bool IsLegacyDoctype(HtmlToken token) =>
            !string.Equals(token.Name, "html", StringComparison.Ordinal) ||
            token.PublicId.Length > 0 ||
            token.SystemId.Length > 0 && !string.Equals(token.SystemId, "about:legacy-compat", StringComparison.Ordinal);

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=23C438
        // Hairs-Falsified-If: a <meta> or <title> start tag before the body starts leaves the head without that element
        // Hairs-Human:        PENDING
        private void ProcessStartTag(HtmlToken token)
        {
            var tag = token.Name;
            if (string.IsNullOrEmpty(tag))
                return;

            if (StructuralTags.Contains(tag))
            {
                MergeStructuralTag(tag, token);
                return;
            }

            // An <image> stands for an <img> (HTML §13.2.6.4.7). One in an SVG does not get here.
            if (tag is "image")
            {
                _errors?.Report("unexpected-start-tag", "<image> is not an element of HTML and stands for <img>, as in a browser.", token.SourceOffset);
                tag = "img";
                token = token.WithName(tag);
            }

            // An <svg/> or <math/> in HTML content acknowledges its flag: it is the start of
            // foreign content, inserted and popped at once.
            var foreignRoot = tag is "svg" or "math";
            if (_errors is not null && token.SelfClosing && !VoidElements.Contains(tag) && !foreignRoot)
                _errors.Report("non-void-html-element-start-tag-with-trailing-solidus",
                    $"<{tag}/> is not a void element: the '/' is ignored, and the element stays open.", token.SourceOffset);

            if (tag is "title")
                InsertTitle(token);
            else if (HeadMetadataElements.Contains(tag) && IsInHead())
                InsertMetadata(tag, token);
            else
                InsertElement(tag, token, foreignRoot);
        }

        // The html, head and body elements exist from the start, so their start tags open nothing and
        // only add attributes.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=185B22
        // Hairs-Falsified-If: a second <body> or <html> start tag overwrites an attribute the element already has instead of only adding missing ones, or a second <head> adds any
        // Hairs-Human:        PENDING
        private void MergeStructuralTag(string tag, HtmlToken token)
        {
            // "In body" ignores these inside a template (HTML §13.2.6.4.7): what is between
            // a template's tags is inert, and does not change the document around it. In a
            // fragment that has none of these elements it ignores them too.
            if (IsInTemplate() || ReferenceEquals(_root, _body))
                return;

            // A <head> counts only as long as nothing else has opened the head or the body (HTML §13.2.6.4.3).
            // Any later one is ignored, and does not add its attributes as a second <html> or <body> does.
            if (tag is "head" && (_headOpened || _headClosed || _bodyOpened))
            {
                _errors?.Report("unexpected-start-tag", "<head> is ignored: the head has already begun.", token.SourceOffset);
                return;
            }

            var target = tag switch { "html" => _root, "head" => _head, _ => _body };
            _headOpened |= tag is "head";
            _bodyOpened |= tag is "body";
            foreach (var (name, value) in token.Attributes)
            {
                if (!target.HasAttribute(name))
                    target.SetAttribute(name, value);
            }
        }

        // An SVG or MathML <title> — an inline icon's tooltip, its accessible name — never
        // gets here: the rules for foreign content (HTML §13.2.6.5) insert it where it
        // stands. A title at an HTML integration point is HTML content, and an HTML title
        // element.
        //
        // Before the body, the "before head", "in head" and "after head" modes all put a
        // title in the head. Once the body has started, "in body" processes it with the
        // "in head" rules (HTML §13.2.6.4.7), which insert it at the appropriate place for
        // inserting a node: the current node, or the foster parent in a table. Every
        // fragment whose context is not the html element is past that point
        // before its markup starts. Every title outside a template used to go in the
        // head, so div.innerHTML = '<title>t</title>x' lost the title with the document
        // it was parsed in, and a <title> in the body moved into the head.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=23C99C
        // Hairs-Falsified-If: a <title> in the body is moved into the head, or one in a template becomes the document's title
        // Hairs-Human:        PENDING
        private void InsertTitle(HtmlToken token)
        {
            var title = CreateElement(_document, token);
            if (IsInHead())
            {
                _headOpened = true;
                _head.AppendChild(title);
            }
            else
            {
                Insert(title, CurrentNode);
            }

            Open(title, token);
            _hasTitle = true;
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.4; IP=Low; Security=High; Resources=3; Fingerprint=F504E1
        // Hairs-Falsified-If: a <script> or a <template> before the body starts goes into the body, or the <title> after "<template><p></p></template>" does
        // Hairs-Human:        PENDING
        private void InsertMetadata(string tag, HtmlToken token)
        {
            _headOpened = true;

            // A head cannot have a shadow root, so a template that declares one stays an ordinary one there.
            if (_options.AllowDeclarativeShadowRoots)
                TryAttachDeclarativeShadowRoot(_head, token, _diagnostics, out _);

            var metadata = CreateElement(_document, token);
            _head.AppendChild(metadata);
            if (!VoidElements.Contains(tag))
                Open(metadata, token);
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=6; Fingerprint=F43126
        // Hairs-Falsified-If: a <tr> directly inside a <table> is not put into a tbody, or a <div> there is not fostered out, or the text in <a/>x</a> is not in the link
        // Hairs-Human:        PENDING
        private void InsertElement(string tag, HtmlToken token, bool foreignRoot)
        {
            _bodyOpened = _bodyOpened || !IsInTemplate();
            if (!MakeWayFor(tag, token))
                return;

            // HTML §13.2.6.4.7: an <svg> or <math> start tag in HTML content inserts a foreign
            // element, with the SVG or MathML attribute adjustments, and everything after it is
            // foreign content until it closes. Both used to be HTML elements, and so was
            // everything inside them.
            var element = foreignRoot
                ? HtmlForeignContent.CreateElement(_document, token, tag == "svg" ? DomNamespaces.Svg : DomNamespaces.MathMl)
                : CreateElement(_document, token);
            var parent = CurrentNode;

            // HTML §13.2.6.4.4 does not attach one to the topmost element in the stack of open elements. In
            // a fragment that is the context, and in a document the html element, which is not on it here.
            if (_options.AllowDeclarativeShadowRoots &&
                (_fragment is null || _openElements.Count > 1) &&
                TryAttachDeclarativeShadowRoot(parent, token, _diagnostics, out var declarativeShadow))
            {
                // HTML §13.2.6.4.4 inserts this template into the stack of open elements
                // only — never into the tree — and makes its template contents the shadow
                // root, so everything up to </template> is parsed straight into the shadow
                // tree and the template itself is gone once the end tag pops it.
                _contents[element] = declarativeShadow;
                Open(element, token);
                return;
            }

            var emptyInTable = IsEmptyInTable(tag, token);
            Insert(element, parent, fosters: !emptyInTable && !TableChildElements.Contains(tag));

            // A form that the fragment is parsed for is only a copy here, and no control belongs to that. They get
            // into the form itself with the fragment.
            if (tag is "form" && !IsInTemplate())
                (_form, _formIsOpen) = (element, !emptyInTable);
            else if (_form is not null && !ReferenceEquals(_form, _body) && HtmlFormQueries.IsListedFormControl(element) && !IsInTemplate())
                HtmlFormQueries.SetParserFormOwner(element, _form);

            // A "/>" closes only the element that begins foreign content. On an HTML element it has no effect.
            if (!emptyInTable && !VoidElements.Contains(tag) && !(foreignRoot && token.SelfClosing))
            {
                Open(element, token);
                _dropsNewLine = HtmlElementNames.DropsLeadingNewLine(tag);
            }
        }

        // Makes an element the current node, and remembers where its start tag was for the error report.
        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=8F4D48
        // Hairs-Falsified-If: an element still open at the end of the input is reported there although its start tag was written
        // Hairs-Human:        PENDING
        private void Open(DomElement element, HtmlToken token)
        {
            Push(element);
            _startTags?.TryAdd(element, token.SourceOffset);
            if (!HtmlForeignContent.IsHtml(element))
                return;

            if (IsMarked(element))
                _formattingElements.Add(default);
            else if (FormattingElements.Contains(element.LocalName))
                RememberFormattingElement(element);
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=737A71
        // Hairs-Falsified-If: the second <nobr> of "<div><nobr>a</div><nobr>b" goes into the one that was opened again in front of it, or the <form> of "<svg><tr><foreignObject><form>a" stays empty as in a table
        // Hairs-Human:        PENDING
        private void Push(DomElement element)
        {
            var place = _openElements.Count;
            if (element.LocalName is "table" or "tbody" or "tfoot" or "thead" or "tr" or "colgroup" or "td" or "th" or "caption" or "template" &&
                HtmlForeignContent.IsHtml(element))
            {
                _openTableParts.Add(place);
            }

            var scope = place == 0 || IsBoundary(element, ScopeBoundaries, foreignBoundaries: true) ? place : _openLinks[^1].Scope;
            _openElements.Add(element);
            _openLinks.Add((place - 1, scope, false));
            CountOpen(element, 1);
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=F2930F
        // Hairs-Falsified-If: the <body class=x> after "<template></template>" is ignored, as if the template were still open, or the <tr> of "<a><table><a><tr>", as if the table were not
        // Hairs-Human:        PENDING
        private void RemoveOpen(int index)
        {
            var element = _openElements[index];
            CountOpen(element, -1);
            if (ReferenceEquals(element, _form))
                _formIsOpen = false;

            // A part of a table goes only as the current node, and is the last of them then.
            if (_openTableParts.Count > 0 && _openTableParts[^1] == index)
                _openTableParts.RemoveAt(_openTableParts.Count - 1);

            var below = _openLinks[index].Below;
            if (index == _openElements.Count - 1)
            {
                // The gaps below the current node go with it, so the last place is always that of an element.
                _openElements.RemoveRange(below + 1, index - below);
                _openLinks.RemoveRange(below + 1, index - below);
            }
            else
            {
                _openElements[index] = null!;
                var above = _openElements.FindIndex(index, static open => open is not null);
                _openLinks[above] = _openLinks[above] with { Below = below };
            }
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=4DB937
        // Hairs-Falsified-If: an SVG element called template counts as one, so the <body class=x> in "<svg><template><foreignObject><body class=x>" is ignored
        // Hairs-Human:        PENDING
        private void CountOpen(DomElement element, int change)
        {
            if (!HtmlForeignContent.IsHtml(element))
                return;

            CollectionsMarshal.GetValueRefOrAddDefault(_openNames, element.LocalName, out _) += change;
            if (_contents.Count > 0 && element.LocalName is "template" && _contents.ContainsKey(element))
                _openShadowRoots += change;
        }

        // The next lower place on the stack of open elements that is no gap, or -1 below the first.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=0; Fingerprint=C0CE67
        // Hairs-Falsified-If: the c of "<b><span><div>a</b>b</div>c" is in the <span>
        // Hairs-Human:        PENDING
        private int Below(int place) => place > 0 && _openElements[place - 1] is not null ? place - 1 : _openLinks[place].Below;

        /// <summary>Whether any HTML element of the name is open, the context of a fragment included.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=0; Fingerprint=A33EAD
        // Hairs-Falsified-If: an end tag that is written in another ASCII case than the start tag leaves the element open
        // Hairs-Human:        PENDING
        private bool IsOpen(string name) => _openNames.GetValueOrDefault(name) > 0;

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=6C657B
        // Hairs-Falsified-If: text before an implied body, such as "a<p>b", is left out of the body
        // Hairs-Human:        PENDING
        private void ProcessCharacters(HtmlToken token)
        {
            // A browser drops a null character, so it opens no body either. In an element that contains only text, such
            // as a title or a script, it becomes a U+FFFD (HTML §13.2.5.2 to §13.2.5.5).
            var parent = CurrentNode;
            var data = token.Data;
            if (data?.Contains('\0') == true)
                data = data.Replace("\0", TextElements.Contains(parent.LocalName) ? "\uFFFD" : string.Empty);

            if (string.IsNullOrEmpty(data))
                return;

            var isWhitespace = IsWhitespace(data);
            if (!_bodyOpened && ReferenceEquals(parent, _body))
            {
                // HTML tree construction ("in head" / "after head"): leading
                // whitespace before the body is ignored (kept in the head as
                // non-rendering text), but the first non-whitespace character
                // opens the body and is inserted there. Previously *all*
                // pre-body text was redirected to the head, so a document
                // without an explicit <body> that began with text — extremely
                // common in WPT reftests ("Test passes if …") — silently
                // dropped that text from the rendered output.
                if (!isWhitespace)
                {
                    _bodyOpened = true;
                }
                else
                {
                    // Where the whitespace belongs depends on how far the document has got
                    // (HTML §13.2.6.4). Before the head exists it is dropped; between
                    // </head> and the body it belongs to the html element; inside the head
                    // it stays there. All of it used to land in the head, which put the
                    // newline after the doctype — and the one before <body> — inside it.
                    if (!_headOpened)
                        return;

                    // "After head" whitespace goes where the spec's insertion point is — after
                    // the head — but this builder creates the body up front, so appending to
                    // the html element would put it after the body instead.
                    if (_headClosed)
                        InsertText(_root, _body, data);
                    else
                        InsertText(_head, null, data);
                    return;
                }
            }

            // The white space between the parts of a table opens no formatting element again, nor does the
            // text of an element that holds nothing else, such as a <textarea>.
            var betweenParts = isWhitespace && (IsHtmlTablePart(parent) || HtmlForeignContent.IsHtml(parent, "colgroup"));
            if (!betweenParts && (parent.LocalName is "plaintext" || !TextElements.Contains(parent.LocalName)))
            {
                ReopenFormattingElements();
                parent = CurrentNode;
            }

            var (place, before) = PlaceFor(parent, fosters: !isWhitespace);
            InsertText(place, before, data);
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=06E5D2
        // Hairs-Falsified-If: a comment before any body content goes into the body
        // Hairs-Human:        PENDING
        private void ProcessComment(HtmlToken token)
        {
            var parent = !_bodyOpened && ReferenceEquals(CurrentNode, _body) ? _head : CurrentNode;
            InsertionPoint(parent).AppendChild(_document.CreateComment(token.Data ?? string.Empty));
        }

        // HTML §13.2.6.1, "insert a character": text goes into the Text node already at the insertion
        // point when there is one. Adjacent character tokens are rare here — the tokenizer emits a
        // whole run up to the next '<' — but a CDATA section is one of them: the text before, inside
        // and after <![CDATA[...]]> is one text node, as in a browser.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=High; Resources=4; Fingerprint=5FBB08
        // Hairs-Falsified-If: the text on both sides of a CDATA section in an svg becomes more than one text node
        // Hairs-Human:        PENDING
        private void InsertText(DomNode place, DomNode? before, string data)
        {
            if ((before is null ? place.LastChild : before.PreviousSibling) is DomText previous)
                previous.AppendData(data);
            else
                place.InsertBefore(_document.CreateTextNode(data), before);
        }

        // An element an end tag stands for — the <p> of a stray </p>, the <br> of a </br> — inserted
        // where a start tag's element would go, and closed at once.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=486C82
        // Hairs-Falsified-If: the br of a </br> takes what follows it as children
        // Hairs-Human:        PENDING
        private void InsertClosedElement(string name)
        {
            _bodyOpened = _bodyOpened || !IsInTemplate();
            Insert(_document.CreateElement(name), CurrentNode);
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=High; Resources=3; Fingerprint=C07ED9
        // Hairs-Falsified-If: a <div> between a <table> and its first <tr> goes into the table or behind it
        // Hairs-Human:        PENDING
        private void Insert(DomNode node, DomElement parent, bool fosters = true)
        {
            var (place, before) = PlaceFor(parent, fosters);
            place.InsertBefore(node, before);
        }

        // Where a node goes whose place is parent: at its end, or in front of the table when parent is a
        // part of one that does not take the node.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=High; Resources=3; Fingerprint=5C6BB6
        // Hairs-Falsified-If: text between a <table> and its first <tr> goes into the table, or a <tr> there goes in front of it
        // Hairs-Human:        PENDING
        private (DomNode Place, DomNode? Before) PlaceFor(DomElement parent, bool fosters) =>
            fosters && IsHtmlTablePart(parent) ? FosterPlace() : (InsertionPoint(parent), null);

        /// <summary>
        /// Where a node inserted into <paramref name="parent"/> actually goes (HTML §13.2.6.1, "the
        /// appropriate place for inserting a node"). A <c>&lt;template&gt;</c> takes no children of its
        /// own: everything between its tags belongs to its template contents (§4.12.3), so insertions
        /// are redirected into that fragment — or, for a template that declared a shadow root, into
        /// the shadow root that became its contents. What is parsed for a context goes straight into the
        /// fragment.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=High; Resources=1; Fingerprint=CBDBE0
        // Hairs-Falsified-If: a node inserted while a <template> or a declarative shadow template is the current node lands in the template element's own child list
        // Hairs-Human:        PENDING
        private DomNode InsertionPoint(DomElement parent) =>
            _contents.TryGetValue(parent, out var contents)
                ? contents
                : parent.TemplateContents ?? (DomNode)parent;

        /// <remarks>
        /// <para>
        /// HTML §13.2.6.1 fosters into the last table's <em>parent node</em>, in front of the table. That
        /// node need not be an element: a table written inside a <c>&lt;template&gt;</c> hangs off the
        /// contents fragment, and one inside a declarative shadow root hangs off the shadow root.
        /// Narrowing the parent to <see cref="DomElement"/> turned both into the fallback, so
        /// <c>&lt;template&gt;&lt;table&gt;&lt;div&gt;</c> put the div in the body — markup the
        /// template model exists to keep inert, back in the document tree where every query here sees
        /// it again.
        /// </para>
        /// <para>
        /// A row or a row group need not be in a table: one written straight into a template or a
        /// fragment fosters into that template's contents or that fragment, at its end.
        /// </para>
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=High; Resources=3; Fingerprint=D6BA2C
        // Hairs-Falsified-If: fostered content, such as text between <table> and <tr>, is placed after the table in its parent rather than immediately before it
        // Hairs-Human:        PENDING
        private (DomNode Place, DomNode? Before) FosterPlace()
        {
            var i = _openElements.Count - 1;
            for (; i > 0; i = Below(i))
            {
                var element = _openElements[i];
                if (HtmlForeignContent.IsHtml(element, "table") && element.ParentNode is { } parent)
                    return (parent, element);
                if (HtmlForeignContent.IsHtml(element, "template"))
                    break;
            }

            return (InsertionPoint(_openElements[i]), null);
        }

        /// <summary>
        /// Whether <paramref name="element"/> is an HTML table, tbody, thead, tfoot or tr — a current node
        /// that fosters out what the table does not take. An SVG or MathML element of one of those names
        /// takes it as content.
        /// </summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E174BD
        // Hairs-Falsified-If: text inside an SVG element named tr is fostered out of the svg instead of becoming that element's child
        // Hairs-Human:        PENDING
        private static bool IsHtmlTablePart(DomElement element) =>
            HtmlForeignContent.IsHtml(element) && TableElements.Contains(element.LocalName);

        /// <summary>Whether any element still open is a <c>&lt;template&gt;</c>.</summary>
        /// <remarks>
        /// Asked only by the branches that answer "where does this go" with the document's head rather
        /// than the current insertion point. Inside a template those would pull content back out of the
        /// inert fragment the Standard just put it in — and, for a <c>&lt;title&gt;</c>, make markup
        /// that renders nothing the document's title.
        /// </remarks>
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=8DD371
        // Hairs-Falsified-If: a <title> inside a <template> that is not the current node, as in <template><div><title>, is moved into the document head
        // Hairs-Human:        PENDING
        private bool IsInTemplate() => IsOpen("template");

        /// <summary>
        /// Whether what belongs in the head goes there now, also after its end tag (HTML §13.2.6.4.6): nothing has
        /// opened the body, and no template of the head is open.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.6; IP=Low; Security=High; Resources=0; Fingerprint=237DE7
        // Hairs-Falsified-If: it is false for the <title> in "</head><title>" or "<template><p></p></template><title>", or true for the one in "<template><title>" or "x<title>"
        // Hairs-Human:        PENDING
        private bool IsInHead() => !_bodyOpened && !IsInTemplate();

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=2C8DD0
        // Hairs-Falsified-If: a tag name holding U+212A KELVIN SIGN, such as lin followed by that sign, yields an element whose local name is the ASCII link
        // Hairs-Human:        PENDING
        private static DomElement CreateElement(DomDocument document, HtmlToken token)
        {
            var element = document.CreateElement(token.Name ?? throw new InvalidOperationException("A start tag must have a name."));
            CopyAttributes(element, token);
            return element;
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A539B8
        // Hairs-Falsified-If: an attribute of the token is missing on the element, or has another value there
        // Hairs-Human:        PENDING
        private static void CopyAttributes(DomElement element, HtmlToken token)
        {
            if (!token.HasAttributes)
                return;

            foreach (var (name, value) in token.Attributes)
                element.SetAttribute(name, value);
        }

        /// <summary>
        /// Attribute values that put <c>shadowrootmode</c> in a state other than "none", and the
        /// encapsulation mode each one asks for (HTML §4.12.3).
        /// </summary>
        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=FA97CB
        // Hairs-Falsified-If: the value closed maps to an open shadow root, so the host's ShadowRoot property exposes a tree declared closed
        // Hairs-Human:        PENDING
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
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.4; IP=Low; Security=High; Resources=3; Fingerprint=098B1F
        // Hairs-Falsified-If: a shadowrootmode value other than open or closed in any case, such as none or " open", attaches a shadow root instead of leaving an ordinary template
        // Hairs-Human:        PENDING
        private static bool TryAttachDeclarativeShadowRoot(
            DomElement intendedParent,
            HtmlToken token,
            List<HtmlParseDiagnostic> diagnostics,
            [NotNullWhen(true)] out DomShadowRoot? shadowRoot)
        {
            shadowRoot = null;
            if (!string.Equals(token.Name, "template", StringComparison.OrdinalIgnoreCase) ||
                !token.Attributes.TryGetValue("shadowrootmode", out var declaredMode) ||
                !ShadowRootModes.TryGetValue(declaredMode, out var mode))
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
        /// The document's title element (HTML §4.2.2): the first HTML title in tree order, once the tree is
        /// built. What is in a template's contents or in a shadow tree is not in the document.
        /// </summary>
        /// <remarks>
        /// That is mostly the first one the parse met, but not when a later one is fostered out of a table: it
        /// goes in front of the table, and so of a title in one of the cells. Each title used to be compared
        /// with the first one so far, climbing from both to the root, so a page of 500 KB with titles nested
        /// deeply in it took many seconds.
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.2.2; IP=Low; Security=High; Resources=5; Fingerprint=6485E4
        // Hairs-Falsified-If: the title of "<table><tr><td><title>a</title></td></tr><title>b</title></table>" is a, or finding it takes four times as long when a page of nested titles is twice as long
        // Hairs-Human:        PENDING
        private DomElement? FindTitle() => _hasTitle
            ? _document.Descendants().OfType<DomElement>().FirstOrDefault(static element => HtmlForeignContent.IsHtml(element, "title"))
            : null;
    }
}
