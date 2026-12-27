// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   36
// Annotated:        36/36
// Exempt:           57
// Human-reviewed:   0/36
// IP risk:          Low
// Security risk:    High
// Criteria:         28/26
// Resource impact:  6/10 max
// Unverified:       36
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Text;

namespace Broiler.Dom.Html;

/// <summary>Identifies the kind of <see cref="HtmlToken"/>.</summary>
// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=5D6583
// Hairs-Human:        PENDING
public enum TokenType
{
    /// <summary>A DOCTYPE token.</summary>
    Doctype,
    /// <summary>A start-tag token.</summary>
    StartTag,
    /// <summary>An end-tag token.</summary>
    EndTag,
    /// <summary>Character data.</summary>
    Character,
    /// <summary>An HTML comment.</summary>
    Comment,
    /// <summary>End of the input stream.</summary>
    EndOfFile
}

/// <summary>A single token emitted by <see cref="HtmlTokenizer"/>.</summary>
/// <remarks>Creates a new <see cref="HtmlToken"/>.</remarks>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=2A0D02
// Hairs-Falsified-If: a token constructed with a null attribute map exposes a case-sensitive map, so a lookup for HREF misses an href attribute
// Hairs-Human:        PENDING
public sealed class HtmlToken(TokenType type, string? name = null, string? data = null,
    bool selfClosing = false, Dictionary<string, string>? attributes = null,
    string publicId = "", string systemId = "")
{
    // Null for a token without attributes, which is every text, comment and end-of-file token and
    // most tags, until someone asks for the map.
    private Dictionary<string, string>? _attributes = attributes;

    /// <summary>The kind of token.</summary>
    public TokenType Type { get; } = type;
    /// <summary>Tag or doctype name (lower-cased).</summary>
    public string? Name { get; } = name;
    /// <summary>Payload for character and comment tokens.</summary>
    public string? Data { get; } = data;
    /// <summary>Whether the tag uses self-closing syntax.</summary>
    public bool SelfClosing { get; } = selfClosing;
    /// <summary>Attribute map (keys are lower-cased).</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A0FDCB
    // Hairs-Human:        PENDING
    public Dictionary<string, string> Attributes => _attributes ??= new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Whether there are any <see cref="Attributes"/>, without creating the map to find out.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=294C68
    // Hairs-Human:        PENDING
    internal bool HasAttributes => _attributes is { Count: > 0 };
    /// <summary>Doctype PUBLIC identifier (empty when absent). Only set on <see cref="TokenType.Doctype"/> tokens.</summary>
    public string PublicId { get; } = publicId ?? "";
    /// <summary>Doctype SYSTEM identifier (empty when absent). Only set on <see cref="TokenType.Doctype"/> tokens.</summary>
    public string SystemId { get; } = systemId ?? "";

    /// <summary>
    /// Where the token starts in the preprocessed input — the <c>&lt;</c> of a tag, comment or DOCTYPE,
    /// the end of the input for end-of-file — or -1 where the tokenizer does not track it (character
    /// data). Read by the tree builder to locate the parse errors it reports.
    /// </summary>
    internal int SourceOffset { get; init; } = -1;

    /// <summary>The same token with another name, for a start tag that stands for another one.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=071D8A
    // Hairs-Falsified-If: an attribute or the place of the token is missing in the new one
    // Hairs-Human:        PENDING
    internal HtmlToken WithName(string name) =>
        new(Type, name, Data, SelfClosing, _attributes, PublicId, SystemId) { SourceOffset = SourceOffset };
}

/// <summary>
/// What tokenization asks of tree construction (HTML §13.2.5): where the tokenizer's next state
/// depends on the tree being built, the tree builder that consumes the tokens answers.
/// </summary>
// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=None; Security=High; Resources=0; Fingerprint=A9AD55
// Hairs-Falsified-If: The two feedback decisions are treated as interchangeable at an integration point where CDATA handling and the namespace of an incoming start tag require different answers.
// Hairs-Human:        PENDING
internal interface IHtmlTokenizerFeedback
{
    /// <summary>
    /// Whether the adjusted current node is an element outside the HTML namespace, where the
    /// markup declaration open state (§13.2.5.42) reads <c>&lt;![CDATA[</c> as a CDATA section
    /// rather than a bogus comment.
    /// </summary>
    bool AdjustedCurrentNodeIsForeign { get; }

    /// <summary>
    /// Whether <paramref name="startTag"/>, which has just been read, will be inserted as an HTML
    /// element — so that a <c>title</c>, <c>style</c> or <c>script</c> switches the tokenizer to its
    /// text state — rather than as an SVG or MathML element, which leaves it in the data state.
    /// </summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=High; Resources=0; Fingerprint=186EBB
    // Hairs-Falsified-If: An SVG title start tag is reported as creating an HTML element, causing its children to be read as RCDATA.
    // Hairs-Human:        PENDING
    bool IsHtmlContent(HtmlToken startTag);
}

/// <summary>
/// Simplified WHATWG-aligned HTML tokenizer (§13.2.5) that processes an
/// HTML string character-by-character.
/// Shared between Broiler.HTML rendering, canonical DOM parsing, and the
/// JavaScript bridge.
/// </summary>
// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=Low; Security=High; Resources=6; Fingerprint=5130BD
// Hairs-Falsified-If: The emitted token sequence loses source order across token kinds, for example when a comment is reported after a start tag that occurs later in the input.
// Hairs-Human:        PENDING
public sealed class HtmlTokenizer
{
    /// <summary>Tokenizes <paramref name="html"/> into an independent token sequence.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=6; Fingerprint=225149
    // Hairs-Falsified-If: <textarea><script>f()</script></textarea> yields a script start tag token instead of textarea text
    // Hairs-Human:        PENDING
    public static IEnumerable<HtmlToken> Tokenize(string html) => TokenizeWith(html, errors: null);

    /// <summary>
    /// Tokenizes <paramref name="html"/> and adds each parse error the tokenizer meets to
    /// <paramref name="errors"/>, with the code HTML §13.2.5 gives it (<c>duplicate-attribute</c>,
    /// <c>eof-in-tag</c>, …) and its line and column. The token sequence is the same either way.
    /// </summary>
    /// <remarks>
    /// Only the errors of the states this tokenizer models are reported, and one it adds: a text
    /// element — <c>script</c>, <c>style</c>, <c>textarea</c>, <c>title</c> — whose end tag never comes
    /// (<c>eof-in-text</c>), which in tree construction is the parse error of the "text" insertion mode
    /// and in a page is the reason everything after an unterminated <c>&lt;script&gt;</c> is gone.
    /// A name that a browser knows and the platform does not is reported as an unknown one, since it
    /// stays text here.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=6; Fingerprint=9F14E0
    // Hairs-Falsified-If: the same input yields a different token sequence when an errors collection is passed than when it is null
    // Hairs-Human:        PENDING
    public static IEnumerable<HtmlToken> Tokenize(string html, ICollection<HtmlParseDiagnostic>? errors) =>
        TokenizeWith(html, errors is null ? null : new HtmlParseErrorSink(errors));

    /// <summary>
    /// Tokenizes <paramref name="html"/>, reporting parse errors to <paramref name="errors"/>, which the
    /// tree builder shares so that its own errors are located against the same input.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=982771
    // Hairs-Falsified-If: enumerating the returned sequence a second time continues from the first enumeration's position instead of restarting at the start of the input
    // Hairs-Human:        PENDING
    internal static IEnumerable<HtmlToken> TokenizeWith(string html, HtmlParseErrorSink? errors) =>
        TokenizeWith(html, errors, treeBuilder: null);

    /// <summary>
    /// Tokenizes <paramref name="html"/> for a tree builder that answers what tokenization asks of
    /// tree construction (<see cref="IHtmlTokenizerFeedback"/>). The sequence is lazy, and the
    /// builder consumes each token before the next is read, so every answer reflects the tokens
    /// before it.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=BF9A67
    // Hairs-Falsified-If: with a tree builder that reports foreign content, <svg><style><b>x</b></style> yields one character token holding <b>x</b> instead of a b start tag
    // Hairs-Human:        PENDING
    internal static IEnumerable<HtmlToken> TokenizeWith(string html, HtmlParseErrorSink? errors, IHtmlTokenizerFeedback? treeBuilder)
    {
        ArgumentNullException.ThrowIfNull(html);
        // Construct inside the iterator so repeated or interleaved enumerations never share state.

        var input = NormalizeNewlines(html);
        errors?.Attach(input);

        foreach (var token in new Scanner(input, errors, treeBuilder).Read())
            yield return token;
    }

    /// <summary>
    /// Preprocessing the input stream (HTML §13.2.3.5): CRLF pairs and lone CR characters both
    /// become a single LF before tokenizing, so a document's text nodes read the same whichever
    /// line endings the file was saved with.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.3.5; IP=Low; Security=High; Resources=3; Fingerprint=422F38
    // Hairs-Falsified-If: a CRLF pair becomes two line feeds, or a lone CR survives into a text token
    // Hairs-Human:        PENDING
    private static string NormalizeNewlines(string html) => html.Contains('\r') ? html.Replace("\r\n", "\n").Replace('\r', '\n') : html;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=A5D524
    // Hairs-Falsified-If: a tag or attribute name spelled with U+212A KELVIN SIGN is lowercased to an ASCII k, so a name a spec tokenizer keeps as unknown arrives as onclick or link
    // Hairs-Human:        PENDING
    private sealed class Scanner(string input, HtmlParseErrorSink? errors, IHtmlTokenizerFeedback? treeBuilder)
    {
        // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=A7D4EA
        // Hairs-Human:        PENDING
        private enum State
        {
            Data,
            TagOpen,
            EndTagOpen,
            TagName,
            BeforeAttributeName,
            AttributeName,
            AfterAttributeName,
            BeforeAttributeValue,
            AttributeValueDoubleQuoted,
            AttributeValueSingleQuoted,
            AttributeValueUnquoted,
            AfterAttributeValueQuoted,
            SelfClosingStartTag,
            BogusComment,
            MarkupDeclarationOpen,
            CommentStart,
            CommentStartDash,
            Comment,
            CommentEndDash,
            CommentEnd,
            CommentEndBang,
            Doctype,
            // RCDATA state (HTML §13.2.5.2): text up to the appropriate end tag, character
            // references decoded.
            RcData,
            // RAWTEXT state (HTML §13.2.5.3): the same, with no character reference state. Script
            // text is read here too; the script data state (§13.2.5.4) differs only in its escape
            // states (§13.2.5.15–31), which are not modelled.
            RawText,
            // PLAINTEXT state (HTML §13.2.5.5): the rest of the input is text. No end tag, never
            // decoded, no way out.
            PlainText,
            // CDATA section state (HTML §13.2.5.69–71): in foreign content only, the text up to the
            // first "]]>", never decoded.
            CdataSection
        }

        // Elements that contain only text (HTML §13.2.6.2), and the state each start tag leaves the
        // tokenizer in. In the Standard the tokenizer does not decide this: tree construction does,
        // as it inserts the element — "in head" (§13.2.6.4.4) runs the generic RCDATA element parsing
        // algorithm for title and the generic raw text one for style, noframes and noscript, and
        // switches to script data for script; "in body" (§13.2.6.4.7) takes those from "in head" and
        // switches textarea to RCDATA, xmp, iframe and noembed to RAWTEXT, and plaintext to PLAINTEXT.
        //
        // Only script, style and noscript used to switch, so a title, textarea, xmp, iframe, noembed,
        // noframes or plaintext was tokenized as markup: a `<base>` or `<script>` spelled in a
        // textarea's text became an element, a base URL and a script to run, and xmp, iframe,
        // noembed and noframes text had its references decoded.
        //
        // The switch stays here, keyed by name, because this tokenizer is a public API in its own
        // right. HtmlScriptScanner and the host's pre-parse scans (base href, CSP and refresh metas,
        // preload, doctype) read its tokens with no tree builder behind them, the way a browser's
        // preload scanner does, and they must not find a script spelled in a textarea any more than
        // the tree may hold one.
        //
        // The Standard switches only for an element inserted under the rules for HTML content; in
        // SVG or MathML (§13.2.6.5, foreign content) these names are ordinary foreign elements and
        // the tokenizer stays in the data state. Only the tree builder knows which applies, so when
        // HtmlDocumentParser drives the tokenizer it is asked first (IHtmlTokenizerFeedback), and
        // `<svg><style>`, `<svg><title>` and `<svg><script>` read as markup, as in a browser. With no
        // tree builder behind it the tokenizer still switches by name alone: a scan reads an SVG
        // title as RCDATA and an SVG style or script as RAWTEXT — the same text as the parse unless
        // that text holds a '<' — and the names no one writes in SVG (`<svg><textarea>`,
        // `<svg><plaintext>`) swallow what the parse reads as markup. A scanner cannot follow
        // foreign content without modelling the stack of open elements, and one that guessed wrong
        // after an unclosed <svg> would read every later <script> as markup.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.2; IP=Low; Security=High; Resources=0; Fingerprint=FE1D32
        // Hairs-Falsified-If: a textarea or title start tag leaves the tokenizer in the data state, so <title><script> yields a script start tag
        // Hairs-Human:        PENDING
        private static State TextStateFor(string tagName) => tagName switch
        {
            "title" or "textarea" => State.RcData,
            "script" or "style" or "xmp" or "iframe" or "noembed" or "noframes" => State.RawText,
            // `noscript` is raw text because scripting is ENABLED. That is the whole condition: with
            // scripting off a browser parses a noscript body as ordinary markup so the fallback can
            // render, and with it on the body is raw text, which is what makes everything inside inert
            // — a nested <script> never runs, an <img> never loads, and the DOM holds one text node
            // rather than a subtree a page can walk into. Broiler has no scripting-disabled mode (no
            // such flag exists anywhere), so the mapping is flat; if one is ever added, this is the
            // line that has to consult it.
            "noscript" => State.RawText,
            "plaintext" => State.PlainText,
            _ => State.Data,
        };

        private string _rawTextTag = string.Empty; // the start tag an RCDATA/RAWTEXT run ends at
        private int _rawTextStart;                 // where that start tag began, for eof-in-text
        private int _tokenStart;                   // the '<' of the tag, comment or DOCTYPE being read
        private readonly HtmlParseErrorSink? _errors = errors;
        private readonly IHtmlTokenizerFeedback? _treeBuilder = treeBuilder;
        private readonly string _input = input;
        private int _pos;
        private State _state;
        private readonly StringBuilder _tag = new();
        private readonly StringBuilder _buf = new();
        private readonly StringBuilder _av = new();
        private int _attributeValueStart;          // where the value in _av begins
        private Dictionary<string, string>? _attrs; // null until the tag's first attribute
        private readonly StringBuilder _attributeName = new();
        private bool _selfClose, _isEnd;

        // The tag and attribute names read so far. A page repeats a few names thousands of times, and
        // the tree keeps the string it is given for each element and attribute.
        private readonly HashSet<string>.AlternateLookup<ReadOnlySpan<char>> _names =
            new HashSet<string>(StringComparer.Ordinal).GetAlternateLookup<ReadOnlySpan<char>>();

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=Low; Security=High; Resources=6; Fingerprint=823FE6
        // Hairs-Falsified-If: the input <!-- a --!><img src=x onerror=f()>--> becomes one comment token, so the img a spec tokenizer emits after the --!> is hidden in comment data
        // Hairs-Human:        PENDING
        public IEnumerable<HtmlToken> Read()
        {
            while (true)
            {
                bool eof = _pos >= _input.Length;
                char c = eof ? '\0' : _input[_pos];

                switch (_state)
                {
                    case State.Data:
                        if (eof)
                        {
                            if (_buf.Length > 0)
                                yield return CharTok();
                            yield return Eof();
                            yield break;
                        }

                        if (c == '<')
                        {
                            if (_buf.Length > 0)
                                yield return CharTok();
                            _tokenStart = _pos;
                            _state = State.TagOpen;
                            _pos++;
                        }
                        else
                        {
                            // Consume the whole run up to the next '<' at once. Character data used
                            // to be appended one char at a time, so a text node cost a loop pass per
                            // character and then two full-size buffers — the builder's copy and the
                            // string materialised from it. Nothing is buffered in the common case, so
                            // the run is emitted straight from the input and materialised once; the
                            // buffered case (a '<' that turned out to be text) still needs the builder
                            // but at least appends in one go. Token boundaries are unchanged: a run is
                            // still only flushed at a '<' or at EOF.
                            var next = _input.IndexOf('<', _pos);
                            var end = next < 0 ? _input.Length : next;
                            if (_buf.Length == 0)
                            {
                                var start = _pos;
                                _pos = end;
                                yield return new HtmlToken(TokenType.Character, data: DecodeReferences(_input[start..end], start));
                            }
                            else
                            {
                                _buf.Append(_input, _pos, end - _pos);
                                _pos = end;
                            }
                        }

                        break;

                    case State.TagOpen:
                        if (eof)
                        {
                            _errors?.Report("eof-before-tag-name", "The input ends after a '<', which is kept as text.", _pos);
                            _buf.Append('<');
                            _state = State.Data;
                        }
                        else if (c == '!')
                        {
                            _pos++;
                            _state = State.MarkupDeclarationOpen;
                        }
                        else if (c == '?')
                        {
                            _errors?.Report("unexpected-question-mark-instead-of-tag-name",
                                "'<?' opens a processing instruction, which HTML does not have; it is dropped up to its '>'.", _pos);
                            _pos++;
                            SkipProcessingInstruction();
                            _state = State.Data;
                        }
                        else if (c == '/')
                        {
                            _pos++;
                            _state = State.EndTagOpen;
                        }
                        else if (char.IsLetter(c))
                        {
                            Reset(false);
                            _state = State.TagName;
                        }
                        else
                        {
                            _errors?.Report("invalid-first-character-of-tag-name",
                                $"'<' followed by {Printable(c)} does not start a tag and is kept as text (write &lt; for a literal '<').", _pos);
                            _buf.Append('<');
                            _state = State.Data;
                        }

                        break;

                    case State.EndTagOpen:
                        if (eof)
                        {
                            _errors?.Report("eof-before-tag-name", "The input ends after '</', which is kept as text.", _pos);
                            _buf.Append("</");
                            _state = State.Data;
                        }
                        else if (char.IsLetter(c))
                        {
                            Reset(true);
                            _state = State.TagName;
                        }
                        else
                        {
                            if (c == '>')
                                _errors?.Report("missing-end-tag-name", "'</>' names no element.", _pos);
                            else
                                _errors?.Report("invalid-first-character-of-tag-name",
                                    $"'</' followed by {Printable(c)} is not an end tag; it becomes a comment up to the next '>'.", _pos);
                            _buf.Clear();
                            _state = State.BogusComment;
                        }

                        break;

                    case State.TagName:
                        if (eof)
                        {
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            _pos++;
                            _state = State.BeforeAttributeName;
                        }
                        else if (c == '/')
                        {
                            _pos++;
                            _state = State.SelfClosingStartTag;
                        }
                        else if (c == '>')
                        {
                            _pos++;
                            yield return TagTok();
                        }
                        else
                        {
                            _tag.Append(char.ToLowerInvariant(c));
                            _pos++;
                        }

                        break;

                    case State.BeforeAttributeName:
                        if (eof)
                        {
                            Flush();
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (c == '>')
                        {
                            Flush();
                            _pos++;
                            yield return TagTok();
                        }
                        else if (c == '/')
                        {
                            Flush();
                            _pos++;
                            _state = State.SelfClosingStartTag;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            _pos++;
                        }
                        else
                        {
                            if (c == '=')
                                _errors?.Report("unexpected-equals-sign-before-attribute-name",
                                    $"An '=' in <{_tag}> has no attribute name before it.", _pos);
                            Flush();
                            _attributeName.Clear();
                            _av.Clear();
                            _state = State.AttributeName;
                        }

                        break;

                    case State.AttributeName:
                        if (eof || c == '>' || c == '/' || char.IsWhiteSpace(c))
                        {
                            // Attribute name state (HTML §13.2.5.33): reconsume in the after attribute
                            // name state. The name is complete, but the attribute is NOT committed yet —
                            // an '=' may still follow the whitespace, and the value it introduces
                            // belongs to this name.
                            _state = State.AfterAttributeName;
                        }
                        else if (c == '=')
                        {
                            _pos++;
                            _state = State.BeforeAttributeValue;
                        }
                        else
                        {
                            if (c is '"' or '\'' or '<')
                                _errors?.Report("unexpected-character-in-attribute-name",
                                    $"{Printable(c)} inside an attribute name of <{_tag}> becomes part of the name.", _pos);
                            _attributeName.Append(char.ToLowerInvariant(c));
                            _pos++;
                        }

                        break;

                    case State.AfterAttributeName:
                        // After attribute name state (HTML §13.2.5.34). Whitespace between a name and
                        // its '=' belongs to neither, so `href = "x/"` gives href the value x/. The
                        // attribute name state used to hand that whitespace to the before attribute name
                        // state, which read the '=' as the start of the NEXT attribute: it committed
                        // href with an empty value, then read "x/" under an empty name and dropped it.
                        // `<base href = "x/">`, `<script src = …>` and `<meta http-equiv = …>` reached
                        // the token stream and the DOM empty, a duplicate's empty first value won over
                        // the real one, and HtmlBridge had to close the whitespace up in the source
                        // before tokenizing (HtmlSourceAttributes.CloseSpaceBeforeEquals).
                        //
                        // Nothing here appends to the pending name, so Flush refusing a name the tag
                        // already has is the spec's duplicate-attribute check "when the user agent
                        // leaves the attribute name state": the first attribute still wins.
                        //
                        // The whitespace test MUST stay the attribute name state's exit predicate,
                        // char.IsWhiteSpace. The Standard means ASCII whitespace only (TAB, LF, FF,
                        // SPACE), so a U+00A0 belongs to the name — but every tag state here uses the
                        // Unicode predicate, and if this one alone were narrowed, a U+00A0 would bounce
                        // between the two states forever without being consumed (the attribute name
                        // state reconsumes it here, and the anything-else rule below reconsumes it
                        // there). That departure has to be fixed across all the tag states at once.
                        if (eof)
                        {
                            // eof-in-tag: the tag token is never emitted.
                            Flush();
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            _pos++;
                        }
                        else if (c == '=')
                        {
                            // No Flush: the pending name receives the value, and the attribute is
                            // committed when that value ends (or with the tag, when it is missing).
                            _pos++;
                            _state = State.BeforeAttributeValue;
                        }
                        else if (c == '>')
                        {
                            Flush();
                            _pos++;
                            yield return TagTok();
                        }
                        else if (c == '/')
                        {
                            Flush();
                            _pos++;
                            _state = State.SelfClosingStartTag;
                        }
                        else
                        {
                            // A valueless attribute (`<input disabled class=x>`): commit it with its
                            // empty value and start the next attribute, reconsuming this character in
                            // the attribute name state.
                            Flush();
                            _attributeName.Clear();
                            _av.Clear();
                            _state = State.AttributeName;
                        }

                        break;

                    case State.BeforeAttributeValue:
                        if (eof)
                        {
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            _pos++;
                        }
                        else if (c == '"')
                        {
                            _pos++;
                            _attributeValueStart = _pos;
                            _state = State.AttributeValueDoubleQuoted;
                        }
                        else if (c == '\'')
                        {
                            _pos++;
                            _attributeValueStart = _pos;
                            _state = State.AttributeValueSingleQuoted;
                        }
                        else
                        {
                            if (c == '>')
                                _errors?.Report("missing-attribute-value",
                                    $"The attribute '{_attributeName}' of <{_tag}> has an '=' and no value; it is empty.", _pos);
                            _attributeValueStart = _pos;
                            _state = State.AttributeValueUnquoted;
                        }

                        break;

                    case State.AttributeValueDoubleQuoted:
                        if (eof)
                        {
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (c == '"')
                        {
                            _pos++;
                            _state = State.AfterAttributeValueQuoted;
                        }
                        else
                        {
                            _av.Append(c);
                            _pos++;
                        }

                        break;

                    case State.AttributeValueSingleQuoted:
                        if (eof)
                        {
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (c == '\'')
                        {
                            _pos++;
                            _state = State.AfterAttributeValueQuoted;
                        }
                        else
                        {
                            _av.Append(c);
                            _pos++;
                        }

                        break;

                    case State.AttributeValueUnquoted:
                        if (eof)
                        {
                            Flush();
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            Flush();
                            _pos++;
                            _state = State.BeforeAttributeName;
                        }
                        else if (c == '>')
                        {
                            Flush();
                            _pos++;
                            yield return TagTok();
                        }
                        else
                        {
                            if (c is '"' or '\'' or '<' or '=' or '`')
                                _errors?.Report("unexpected-character-in-unquoted-attribute-value",
                                    $"{Printable(c)} inside the unquoted value of '{_attributeName}' in <{_tag}> becomes part of the value.", _pos);
                            _av.Append(c);
                            _pos++;
                        }

                        break;

                    case State.AfterAttributeValueQuoted:
                        Flush();
                        if (eof)
                        {
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            _pos++;
                            _state = State.BeforeAttributeName;
                        }
                        else if (c == '/')
                        {
                            _pos++;
                            _state = State.SelfClosingStartTag;
                        }
                        else if (c == '>')
                        {
                            _pos++;
                            yield return TagTok();
                        }
                        else
                        {
                            _errors?.Report("missing-whitespace-between-attributes",
                                $"Two attributes of <{_tag}> with no space between them.", _pos);
                            _state = State.BeforeAttributeName;
                        }

                        break;

                    case State.SelfClosingStartTag:
                        if (eof)
                        {
                            EofInTag();
                            _state = State.Data;
                        }
                        else if (c == '>')
                        {
                            _selfClose = true;
                            _pos++;
                            yield return TagTok();
                        }
                        else
                        {
                            _errors?.Report("unexpected-solidus-in-tag", $"A '/' inside <{_tag}> that does not end it; it is ignored.", _pos);
                            _state = State.BeforeAttributeName;
                        }

                        break;

                    case State.RcData:
                    case State.RawText:
                        {
                            // RCDATA (HTML §13.2.5.2) and RAWTEXT (§13.2.5.3), with their less-than sign,
                            // end tag open and end tag name states (§13.2.5.9–14) folded into
                            // AtAppropriateEndTag. Everything up to the appropriate end tag is one run of
                            // text: no '<' here opens a tag, a comment, a DOCTYPE or a CDATA section, so
                            // `<textarea><!--</textarea>` ends at its end tag. The two states differ only
                            // in '&': RCDATA has the character reference state, so title and textarea text
                            // is decoded; RAWTEXT has none, and neither has script text here.
                            var decode = _state == State.RcData;
                            while (_pos < _input.Length)
                            {
                                if (AtAppropriateEndTag())
                                {
                                    if (_buf.Length > 0)
                                        yield return CharTok(decode: decode);
                                    var endTagStart = _pos;
                                    // Skip to after the '>'
                                    _pos += 2 + _rawTextTag.Length;
                                    while (_pos < _input.Length && _input[_pos] != '>')
                                        _pos++;
                                    if (_pos < _input.Length)
                                        _pos++; // skip '>'
                                    yield return new HtmlToken(TokenType.EndTag, name: _rawTextTag) { SourceOffset = endTagStart };
                                    _rawTextTag = string.Empty;
                                    _state = State.Data;
                                    break;
                                }

                                // Only a '<' can start the end tag, so take the text up to the next one in
                                // one go rather than a character per loop pass: with title, textarea and
                                // iframe now read here, so is a form's prefilled text or a page's fallback.
                                var next = _input.IndexOf('<', _pos + 1);
                                var end = next < 0 ? _input.Length : next;
                                _buf.Append(_input, _pos, end - _pos);
                                _pos = end;
                            }

                            if (_pos >= _input.Length && (_state is State.RcData or State.RawText))
                            {
                                // End of input: the text read so far is the element's (§13.2.5.2/3 emit the
                                // end-of-file token), and a trailing "</title" was already appended to it.
                                _errors?.Report("eof-in-text",
                                    $"<{_rawTextTag}> has no </{_rawTextTag}>: everything after its start tag became its text.",
                                    _rawTextStart);
                                if (_buf.Length > 0)
                                    yield return CharTok(decode: decode);
                                _state = State.Data;
                            }
                        }

                        break;

                    case State.PlainText:
                        // PLAINTEXT state (HTML §13.2.5.5): no '<' branch and no '&' branch. The rest of
                        // the input is text — a `</plaintext>` included, since nothing can match it —
                        // and the next token is the last one, end-of-file. The data state flushed any
                        // pending text at the '<' of the start tag, so the buffer is empty here.
                        if (_pos < _input.Length)
                        {
                            yield return new HtmlToken(TokenType.Character, data: _input[_pos..]);
                            _pos = _input.Length;
                        }

                        yield return Eof();
                        yield break;

                    case State.MarkupDeclarationOpen:
                        if (Ahead("--"))
                        {
                            _pos += 2;
                            _buf.Clear();
                            _state = State.CommentStart;
                        }
                        else if (AheadCI("DOCTYPE"))
                        {
                            _pos += 7;
                            _tag.Clear();
                            _state = State.Doctype;
                        }
                        else if (Ahead("[CDATA[") && _treeBuilder?.AdjustedCurrentNodeIsForeign == true)
                        {
                            // Markup declaration open state (§13.2.5.42): a CDATA section is one only
                            // where the adjusted current node is an SVG or MathML element, so
                            // `<svg><style><![CDATA[ a > b {} ]]></style>` is the style's text.
                            _pos += 7;
                            _state = State.CdataSection;
                        }
                        else
                        {
                            if (Ahead("[CDATA["))
                                _errors?.Report("cdata-in-html-content", "A CDATA section outside SVG or MathML becomes a comment.", _pos);
                            else
                                _errors?.Report("incorrectly-opened-comment", "'<!' not followed by '--' or DOCTYPE opens a bogus comment up to the next '>'.", _pos);
                            _buf.Clear();
                            _state = State.BogusComment;
                        }

                        break;

                    case State.CdataSection:
                        {
                            // CDATA section, bracket and end states (§13.2.5.69–71): everything up to the
                            // first "]]>" is text, with no character references and no tags. The data
                            // state flushed any pending text at the '<', so the run is emitted on its own;
                            // the tree builder joins it to the text around it.
                            var end = _input.IndexOf("]]>", _pos, StringComparison.Ordinal);
                            if (end < 0)
                            {
                                _errors?.Report("eof-in-cdata", "The input ends inside a CDATA section: everything after '<![CDATA[' is its text.", _tokenStart);
                                end = _input.Length;
                            }

                            if (end > _pos)
                                yield return new HtmlToken(TokenType.Character, data: _input[_pos..end]);
                            _pos = Math.Min(end + 3, _input.Length);
                            _state = State.Data;
                            break;
                        }

                    case State.CommentStart:
                        if (eof)
                        {
                            EofInComment();
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else if (c == '-')
                        {
                            _pos++;
                            _state = State.CommentStartDash;
                        }
                        else if (c == '>')
                        {
                            // `<!-->`: the abrupt-closing-of-empty-comment parse error (HTML
                            // §13.2.5.43, comment start state). The comment is empty and over.
                            _errors?.Report("abrupt-closing-of-empty-comment", "'<!-->' closes the comment it opens.", _pos);
                            _pos++;
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else
                        {
                            _state = State.Comment;
                        }

                        break;

                    case State.CommentStartDash:
                        // Comment start dash state (HTML §13.2.5.44). `<!--->` is an abruptly closed
                        // empty comment: its '>' ends it, exactly as the '>' straight after `<!--`
                        // does in the comment start state. This state used to be folded into the
                        // comment end dash state, which has no '>' rule, so `<!--->` read its '>' as
                        // comment text and swallowed the document up to the next `-->` — a DOCTYPE,
                        // the markup after it, a script — all one comment node (and in a fragment,
                        // the wrapper's closing tags too). Apart from '>' it behaves exactly like the
                        // comment end dash state, so no other comment spelling changes: '-' goes on
                        // to the comment end state (`<!---->`), and anything else is one literal
                        // dash of comment data (`<!---x-->` holds "-x").
                        if (eof)
                        {
                            EofInComment();
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else if (c == '-')
                        {
                            _pos++;
                            _state = State.CommentEnd;
                        }
                        else if (c == '>')
                        {
                            _errors?.Report("abrupt-closing-of-empty-comment", "'<!--->' closes the comment it opens.", _pos);
                            _pos++;
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else
                        {
                            // Append the dash and reconsume in the comment state: `c` is not
                            // consumed here, so the comment state is the one that appends it.
                            _buf.Append('-');
                            _state = State.Comment;
                        }

                        break;

                    case State.Comment:
                        if (eof)
                        {
                            EofInComment();
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else if (c == '-')
                        {
                            _pos++;
                            _state = State.CommentEndDash;
                        }
                        else
                        {
                            _buf.Append(c);
                            _pos++;
                        }

                        break;

                    case State.CommentEndDash:
                        if (eof)
                        {
                            EofInComment();
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else if (c == '-')
                        {
                            _pos++;
                            _state = State.CommentEnd;
                        }
                        else
                        {
                            _buf.Append('-');
                            _buf.Append(c);
                            _pos++;
                            _state = State.Comment;
                        }

                        break;

                    case State.CommentEnd:
                        if (eof || c == '>')
                        {
                            if (eof)
                                EofInComment();
                            else
                                _pos++;
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else if (c == '!')
                        {
                            _pos++;
                            _state = State.CommentEndBang;
                        }
                        else if (c == '-')
                        {
                            _buf.Append('-');
                            _pos++;
                        }
                        else
                        {
                            _buf.Append("--");
                            _buf.Append(c);
                            _pos++;
                            _state = State.Comment;
                        }

                        break;

                    case State.CommentEndBang:
                        // Comment end bang state (HTML §13.2.5.52): `--!>` ends a comment too. This state
                        // was missing, and the comment went on to the next `-->`. The markup between them
                        // was gone, and so was the rest of the page if there was none.
                        if (eof || c == '>')
                        {
                            if (eof)
                            {
                                EofInComment();
                            }
                            else
                            {
                                _errors?.Report("incorrectly-closed-comment", "'--!>' closes the comment, as '-->' does.", _pos);
                                _pos++;
                            }

                            yield return ComTok();
                            _state = State.Data;
                        }
                        else
                        {
                            // The comment state goes on with `c`. A '-' gets from there to the comment end
                            // dash state, to which the Standard sends it at once.
                            _buf.Append("--!");
                            _state = State.Comment;
                        }

                        break;

                    case State.Doctype:
                        if (eof)
                        {
                            _errors?.Report("eof-in-doctype", "The input ends inside the DOCTYPE.", _pos);
                            yield return new HtmlToken(TokenType.Doctype) { SourceOffset = _tokenStart };
                            yield return Eof();
                            yield break;
                        }
                        else if (char.IsWhiteSpace(c))
                        {
                            _pos++;
                        }
                        else if (c == '>')
                        {
                            _errors?.Report("missing-doctype-name", "'<!DOCTYPE>' names no document type, which puts the document in quirks mode.", _tokenStart);
                            _pos++;
                            yield return new HtmlToken(TokenType.Doctype, name: _tag.ToString()) { SourceOffset = _tokenStart };
                            _state = State.Data;
                        }
                        else
                        {
                            ReadDoctype(out var dtPublicId, out var dtSystemId);
                            yield return new HtmlToken(TokenType.Doctype, name: _tag.ToString(), publicId: dtPublicId, systemId: dtSystemId) { SourceOffset = _tokenStart };
                            _state = State.Data;
                        }

                        break;

                    case State.BogusComment:
                        if (eof || c == '>')
                        {
                            if (!eof)
                                _pos++;
                            yield return ComTok();
                            _state = State.Data;
                        }
                        else
                        {
                            _buf.Append(c);
                            _pos++;
                        }

                        break;
                }
            }
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=612222
        // Hairs-Falsified-If: the map treats href and HREF as different keys, so a repeated attribute differing only in case replaces the first value
        // Hairs-Human:        PENDING
        private static Dictionary<string, string> NewAttrs() => new(StringComparer.OrdinalIgnoreCase);

        // The name in the builder, as the one string that this scan uses for it. A name longer than any
        // that HTML or SVG defines is not worth a lookup and gets a string of its own.
        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=DDCA67
        // Hairs-Falsified-If: a tag or attribute name comes back as another name than the one that was read
        // Hairs-Human:        PENDING
        private string NameFrom(StringBuilder builder)
        {
            const int longestShared = 32;
            if (builder.Length > longestShared)
                return builder.ToString();

            Span<char> characters = stackalloc char[longestShared];
            characters = characters[..builder.Length];
            builder.CopyTo(0, characters, characters.Length);

            if (!_names.TryGetValue(characters, out var name))
            {
                name = characters.ToString();
                _names.Set.Add(name);
            }

            return name;
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=062746
        // Hairs-Falsified-If: an attribute or the self-closing flag of one tag appears on the next tag token
        // Hairs-Human:        PENDING
        private void Reset(bool end)
        {
            _isEnd = end;
            _tag.Clear();
            _selfClose = false;
            _attrs = null;
            _attributeName.Clear();
            _av.Clear();
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=Low; Security=High; Resources=3; Fingerprint=4AD908
        // Hairs-Falsified-If: a repeated attribute replaces the first value, so <a href=x href=y> yields an href of y
        // Hairs-Human:        PENDING
        private void Flush()
        {
            // An attribute value's character references are decoded here, in the tokenizer, exactly as
            // character data's are (WHATWG §13.2.5, the attribute-value character-reference states) —
            // so the DOM holds the value the attribute *means*, not the source text that spelled it.
            //
            // This used to leave the raw text for Broiler.HTML's HtmlParser to decode when it built
            // boxes, which made the rendering right and everything reading the DOM wrong:
            // `getAttribute("href")` on `href="?a=1&amp;b=2"` returned `?a=1&amp;b=2`, an
            // `[attr="…"]` selector had to be written against the escaped spelling, and serializing
            // re-escaped the ampersand so a DOM round-trip corrupted the value a little more each time.
            // The downstream decode is gone with it — decoding twice would eat a level of escaping.
            if (_attributeName.Length > 0)
            {
                var attributeName = NameFrom(_attributeName);
                _attrs ??= NewAttrs();
                if (!_attrs.TryAdd(attributeName, HtmlCharacterReferences.Decode(_av.ToString(), inAttribute: true, _errors, _attributeValueStart)))
                    _errors?.Report("duplicate-attribute", $"<{_tag}> repeats the attribute '{attributeName}'; the first value is kept.", _pos);
            }

            _attributeName.Clear();
            _av.Clear();
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=8EE585
        // Hairs-Falsified-If: an end tag such as </textarea> switches the tokenizer into RCDATA, so the markup after it is read as text
        // Hairs-Human:        PENDING
        private HtmlToken TagTok()
        {
            Flush();

            var tagName = NameFrom(_tag);
            var tok = new HtmlToken(_isEnd ? TokenType.EndTag : TokenType.StartTag, name: tagName, selfClosing: _selfClose, attributes: _attrs)
            {
                SourceOffset = _tokenStart,
            };

            if (_isEnd && tok.HasAttributes)
                _errors?.Report("end-tag-with-attributes", $"</{tagName}> has attributes; an end tag's attributes are ignored.", _tokenStart);

            if (_isEnd && _selfClose)
                _errors?.Report("end-tag-with-trailing-solidus", $"</{tagName}/> ends with '/', which an end tag ignores.", _tokenStart);

            // Every state that emits a tag does it through here, so this is the one place that decides
            // the state the tokenizer resumes in — before the token is yielded. Each call site used to
            // reset the state to data after the yield unless it read RawText, which a new text state
            // (or a new tag state that copied the line) would silently undo.
            //
            // A self-closing start tag does not switch. For an HTML element that departs from the
            // Standard: the self-closing flag on a non-void element is a parse error with no effect,
            // so `<textarea/>` and `<iframe src=x />` still open RCDATA and RAWTEXT. But in foreign
            // content (§13.2.6.5) the flag is acknowledged and the element popped at once, and a
            // switch keyed by name cannot tell `<svg><title/>` from `<title/>`: switching would turn
            // the rest of a page with an inline SVG icon into title text. HtmlDocumentParser does not
            // push a self-closing element either, so a switched tokenizer would pour that text into
            // the element's parent, and the host's pre-parse scans already read a self-closing tag as
            // opening nothing. An HTML title is the parser's exception: its branch pushes the element
            // whatever the flag says, so after `<title/>` the markup that follows, which stays markup
            // here, becomes the title element's children (a separate inconsistency of the tree builder).
            // An SVG or MathML `<title/>` is not: the tree builder inserts it as the foreign element it
            // is, and a self-closing one opens nothing.
            //
            // A tree builder, when there is one, decides first whether the element is HTML at all: in
            // foreign content (§13.2.6.5) a style, title or script is an SVG or MathML element and the
            // tokenizer stays in the data state.
            _state = State.Data;
            if (!_isEnd && !_selfClose && _treeBuilder?.IsHtmlContent(tok) != false)
            {
                _state = TextStateFor(tagName);
                if (_state is State.RcData or State.RawText)
                {
                    _rawTextTag = tagName;
                    _rawTextStart = _tokenStart;
                }
            }

            return tok;
        }

        /// <summary>
        /// Whether the input at the current position is the appropriate end tag of the RCDATA or
        /// RAWTEXT run in progress (HTML §13.2.5.9–14): <c>&lt;/</c>, the name of the start tag that
        /// began the run in any ASCII case, and then tab, LF, FF, space, <c>/</c> or <c>&gt;</c>.
        /// </summary>
        /// <remarks>
        /// Anything else is "anything else" in the end tag open or end tag name state, which emits
        /// <c>&lt;/</c> and the name read so far as text: <c>&lt;/ textarea&gt;</c>,
        /// <c>&lt;/textareax&gt;</c>, a name of another text element, or an end tag the input cuts
        /// off before its terminator (<c>a&lt;/title</c> at end of input stays text). Case is folded
        /// for ASCII letters only, and the terminators are ASCII whitespace only — CR cannot occur
        /// once the input stream is preprocessed. Script text shares the test (the script data end tag
        /// name state, §13.2.5.17, has the same rule); it used to match with
        /// <c>OrdinalIgnoreCase</c> and <c>char.IsWhiteSpace</c>, so <c>&lt;/script\v&gt;</c> or a
        /// U+00A0 after the name ended a script there too.
        /// </remarks>
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3979A0
        // Hairs-Falsified-If: a script run ends at </scriptx> or at </script followed by U+00A0
        // Hairs-Human:        PENDING
        private bool AtAppropriateEndTag()
        {
            var name = _pos + 2;
            var terminator = name + _rawTextTag.Length;

            if (terminator >= _input.Length || _input[_pos] != '<' || _input[_pos + 1] != '/')
                return false;

            for (var i = 0; i < _rawTextTag.Length; i++)
            {
                var c = _input[name + i];
                if ((c is >= 'A' and <= 'Z' ? (char)(c + ('a' - 'A')) : c) != _rawTextTag[i])
                    return false;
            }

            return _input[terminator] is '\t' or '\n' or '\f' or ' ' or '/' or '>';
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=729D5F
        // Hairs-Falsified-If: RAWTEXT text containing &lt; is emitted decoded as a less-than sign
        // Hairs-Human:        PENDING
        private HtmlToken CharTok(bool decode = true)
        {
            // The buffer holds the input up to here, without a gap.
            var raw = _buf.ToString();
            _buf.Clear();

            return new HtmlToken(TokenType.Character, data: decode ? DecodeReferences(raw, _pos - raw.Length) : raw);
        }

        /// <summary>
        /// Decodes the character references in ordinary character data and in RCDATA
        /// (<c>&lt;title&gt;</c>/<c>&lt;textarea&gt;</c> text), which begins at <paramref name="start"/> of the
        /// input (<see cref="HtmlCharacterReferences"/>). RAWTEXT (style, xmp, iframe, noembed, noframes,
        /// noscript), script and PLAINTEXT text has no character reference state and is emitted undecoded
        /// — its call sites pass <c>decode: false</c> or skip this.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=Low; Security=High; Resources=3; Fingerprint=234969
        // Hairs-Falsified-If: <title>&copy</title> keeps its reference, or a parse error in it is not placed at the ampersand
        // Hairs-Human:        PENDING
        private string DecodeReferences(string value, int start) => HtmlCharacterReferences.Decode(value, errors: _errors, offset: start);

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=321E59
        // Hairs-Falsified-If: the comment buffer is not cleared, so a later comment's data begins with an earlier comment's text
        // Hairs-Human:        PENDING
        private HtmlToken ComTok()
        {
            var t = new HtmlToken(TokenType.Comment, data: _buf.ToString()) { SourceOffset = _tokenStart };
            _buf.Clear();
            return t;
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=0775E1
        // Hairs-Human:        PENDING
        private HtmlToken Eof() => new(TokenType.EndOfFile) { SourceOffset = _input.Length };

        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=970D4B
        // Hairs-Human:        PENDING
        private void EofInTag() =>
            _errors?.Report("eof-in-tag", $"The input ends inside the <{(_isEnd ? "/" : string.Empty)}{_tag}> tag, which is dropped.", _tokenStart);

        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=77D8A4
        // Hairs-Human:        PENDING
        private void EofInComment() =>
            _errors?.Report("eof-in-comment", "The input ends inside a comment: everything after '<!--' is the comment.", _tokenStart);

        /// <summary>A character as a message can show it: quoted, or by its code point when it would not show.</summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B95F8C
        // Hairs-Human:        PENDING
        private static string Printable(char c) => c switch
        {
            '\'' => "\"'\"",
            _ when char.IsControl(c) || char.IsWhiteSpace(c) => $"U+{(int)c:X4}",
            _ => $"'{c}'",
        };
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=BCD2AF
        // Hairs-Falsified-If: Ahead reads past the end of the input when fewer characters remain than the probe string holds
        // Hairs-Human:        PENDING
        private bool Ahead(string s) => _pos + s.Length <= _input.Length && _input.AsSpan(_pos, s.Length).SequenceEqual(s.AsSpan());
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4426D3
        // Hairs-Falsified-If: a lower-case <!doctype html> is not recognised as a DOCTYPE and becomes a bogus comment
        // Hairs-Human:        PENDING
        private bool AheadCI(string s) => _pos + s.Length <= _input.Length && string.Compare(_input, _pos, s, 0, s.Length, StringComparison.OrdinalIgnoreCase) == 0;
        // Reads a DOCTYPE's name into _tag, plus its optional PUBLIC/SYSTEM external-identifier
        // strings (HTML Standard §13.2.5.53-70), then consumes through the closing '>'. Anything
        // unrecognized between the identifiers and '>' is ignored, matching the prior name-only skip.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0E4800
        // Hairs-Falsified-If: <!DOCTYPE HTML> yields a doctype name other than html, so the tree builder's quirks decision sees a mismatched name
        // Hairs-Human:        PENDING
        private void ReadDoctype(out string publicId, out string systemId)
        {
            publicId = "";
            systemId = "";
            _tag.Clear();
            while (_pos < _input.Length && _input[_pos] != '>' && !char.IsWhiteSpace(_input[_pos]))
            {
                _tag.Append(char.ToLowerInvariant(_input[_pos]));
                _pos++;
            }

            SkipWhitespace();
            if (AheadCI("PUBLIC"))
            {
                _pos += 6;
                SkipWhitespace();
                publicId = ReadDoctypeQuotedString();
                SkipWhitespace();
                systemId = ReadDoctypeQuotedString();
            }
            else if (AheadCI("SYSTEM"))
            {
                _pos += 6;
                SkipWhitespace();
                systemId = ReadDoctypeQuotedString();
            }

            while (_pos < _input.Length && _input[_pos] != '>')
                _pos++;
            if (_pos < _input.Length)
                _pos++;
            else
                _errors?.Report("eof-in-doctype", "The input ends inside the DOCTYPE.", _tokenStart);
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=8CAF44
        // Hairs-Falsified-If: SkipWhitespace moves past a greater-than sign or a quote, so a DOCTYPE's identifiers or its end are missed
        // Hairs-Human:        PENDING
        private void SkipWhitespace()
        {
            while (_pos < _input.Length && char.IsWhiteSpace(_input[_pos]))
                _pos++;
        }

        // Reads a single- or double-quoted DOCTYPE identifier string (without the quotes).
        // Returns "" when the next character is not a quote.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A982C5
        // Hairs-Falsified-If: a greater-than sign inside an unterminated quoted public identifier does not end the DOCTYPE, so markup after it is consumed into the identifier
        // Hairs-Human:        PENDING
        private string ReadDoctypeQuotedString()
        {
            if (_pos >= _input.Length || (_input[_pos] != '"' && _input[_pos] != '\''))
                return "";
            var quote = _input[_pos];
            _pos++;
            var start = _pos;
            while (_pos < _input.Length && _input[_pos] != quote && _input[_pos] != '>')
                _pos++;
            var value = _input[start.._pos];
            if (_pos < _input.Length && _input[_pos] == quote)
                _pos++;
            return value;
        }

        /// <summary>
        /// Skips an XML processing instruction (<c>&lt;?...?&gt;</c>), such as
        /// <c>&lt;?xml version="1.0" encoding="UTF-8"?&gt;</c>.
        /// </summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=9D1DFE
        // Hairs-Falsified-If: <?x <img src=x onerror=f()> ?> is skipped past its first greater-than sign, hiding markup a spec tokenizer emits after that bracket
        // Hairs-Human:        PENDING
        private void SkipProcessingInstruction()
        {
            while (_pos < _input.Length)
            {
                if (_input[_pos] == '?' && _pos + 1 < _input.Length && _input[_pos + 1] == '>')
                {
                    _pos += 2;
                    return;
                }

                if (_input[_pos] == '>')
                {
                    _pos++;
                    return;
                }

                _pos++;
            }
        }
    }
}
