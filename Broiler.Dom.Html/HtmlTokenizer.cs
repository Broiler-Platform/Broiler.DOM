// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   43
// Annotated:        43/43
// Exempt:           28
// Human-reviewed:   0/43
// IP risk:          Low
// Security risk:    High
// Criteria:         35/33
// Resource impact:  6/10 max
// Unverified:       43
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
    /// <summary>Tag or doctype name, its ASCII letters in lower case.</summary>
    public string? Name { get; } = name;
    /// <summary>Payload for character and comment tokens.</summary>
    public string? Data { get; } = data;
    /// <summary>Whether the tag uses self-closing syntax.</summary>
    public bool SelfClosing { get; } = selfClosing;
    /// <summary>Attribute map. The ASCII letters of a name are in lower case, and a lookup finds it in any ASCII case.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=8C5058
    // Hairs-Human:        PENDING
    public Dictionary<string, string> Attributes => _attributes ??= new(DomNameComparer.AsciiIgnoreCase);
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
    /// <param name="html">The input.</param>
    /// <param name="errors">Where to report parse errors, if anywhere.</param>
    /// <param name="treeBuilder">The tree builder, if there is one.</param>
    /// <param name="contextTagName">
    /// The name of the HTML element that a fragment is parsed for. It sets the state that the input begins in,
    /// as the element's start tag would (HTML §13.4). Empty for a document, and for an SVG or MathML element.
    /// </param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=8EA517
    // Hairs-Falsified-If: with a tree builder that reports foreign content, <svg><style><b>x</b></style> yields one character token holding <b>x</b> instead of a b start tag
    // Hairs-Human:        PENDING
    internal static IEnumerable<HtmlToken> TokenizeWith(string html, HtmlParseErrorSink? errors, IHtmlTokenizerFeedback? treeBuilder, string contextTagName = "")
    {
        ArgumentNullException.ThrowIfNull(html);
        // Construct inside the iterator so repeated or interleaved enumerations never share state.

        var input = NormalizeNewlines(html);
        errors?.Attach(input);

        foreach (var token in new Scanner(input, errors, treeBuilder, contextTagName).Read())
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

    /// <summary>
    /// Reads the tokens of one input. What a token says is a piece of that input, with its character
    /// references decoded or its ASCII letters lowercased where the tokenizer does so, and is cut out in one go.
    /// </summary>
    /// <remarks>
    /// The states of HTML §13.2.5 are methods here: each reads a tag, a comment or a DOCTYPE to its end, or to
    /// the end of the input. Only what ends a text lasts from one token to the next (<see cref="TextState"/>).
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=6; Fingerprint=573DE8
    // Hairs-Falsified-If: a tag or attribute name spelled with U+212A KELVIN SIGN is lowercased to an ASCII k, so a name a spec tokenizer keeps as unknown arrives as onclick or link
    // Hairs-Human:        PENDING
    private sealed class Scanner(string input, HtmlParseErrorSink? errors, IHtmlTokenizerFeedback? treeBuilder, string contextTagName)
    {
        // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=6F52F8
        // Hairs-Human:        PENDING
        private enum TextState
        {
            Data,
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
        }

        // Elements that contain only text (HTML §13.2.6.2), and the state each start tag leaves the
        // tokenizer in. In the Standard the tokenizer does not decide this: tree construction does,
        // as it inserts the element — "in head" (§13.2.6.4.4) runs the generic RCDATA element parsing
        // algorithm for title and the generic raw text one for style, noframes and noscript, and
        // switches to script data for script; "in body" (§13.2.6.4.7) takes those from "in head" and
        // switches textarea to RCDATA, xmp, iframe and noembed to RAWTEXT, and plaintext to PLAINTEXT.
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
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.2; IP=Low; Security=High; Resources=0; Fingerprint=EA9A5C
        // Hairs-Falsified-If: a textarea or title start tag leaves the tokenizer in the data state, so <title><script> yields a script start tag
        // Hairs-Human:        PENDING
        private static TextState TextStateFor(string tagName) => tagName switch
        {
            "title" or "textarea" => TextState.RcData,
            "script" or "style" or "xmp" or "iframe" or "noembed" or "noframes" => TextState.RawText,
            // `noscript` is raw text because scripting is ENABLED. That is the whole condition: with
            // scripting off a browser parses a noscript body as ordinary markup so the fallback can
            // render, and with it on the body is raw text, which is what makes everything inside inert
            // — a nested <script> never runs, an <img> never loads, and the DOM holds one text node
            // rather than a subtree a page can walk into. Broiler has no scripting-disabled mode (no
            // such flag exists anywhere), so the mapping is flat; if one is ever added, this is the
            // line that has to consult it.
            "noscript" => TextState.RawText,
            "plaintext" => TextState.PlainText,
            _ => TextState.Data,
        };

        private int _pos;
        private TextState _state = TextStateFor(contextTagName);
        private int _textStart;     // where the text begins that no token holds yet
        private int _tokenStart;    // the '<' of the tag, comment or DOCTYPE being read
        private int _rawTextStart;  // where the start tag of an RCDATA or RAWTEXT run began, for eof-in-text

        // The tag read last, or the context of a fragment at first. In an RCDATA or RAWTEXT run that is its
        // start tag, whose name ends it.
        private string _tagName = contextTagName;
        private bool _isEndTag;
        private Dictionary<string, string>? _attributes; // null until the tag's first attribute

        // The tag and attribute names read so far, and the white space between tags. A page repeats a few of
        // them thousands of times, and the tree keeps the string it is given for each element, attribute
        // and text.
        private readonly HashSet<string>.AlternateLookup<ReadOnlySpan<char>> _shared =
            new HashSet<string>(StringComparer.Ordinal).GetAlternateLookup<ReadOnlySpan<char>>();

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=Low; Security=High; Resources=6; Fingerprint=3AC8BD
        // Hairs-Falsified-If: the input <!-- a --!><img src=x onerror=f()>--> becomes one comment token, so the img a spec tokenizer emits after the --!> is hidden in comment data
        // Hairs-Human:        PENDING
        public IEnumerable<HtmlToken> Read()
        {
            while (true)
            {
                // The text goes up to the next '<', or in RCDATA and RAWTEXT to the end tag, which alone
                // ends them: no other '<' there opens a tag, a comment, a DOCTYPE or a CDATA section, so
                // `<textarea><!--</textarea>` ends at its end tag. It is one token, whatever its length.
                var end = _state switch
                {
                    TextState.Data => IndexOrEnd('<', _pos),
                    TextState.PlainText => input.Length,
                    _ => AppropriateEndTagOrEnd(),
                };
                if (end > _textStart)
                    yield return Characters(_textStart, end);

                _textStart = _pos = end;
                if (end == input.Length)
                {
                    yield return new HtmlToken(TokenType.EndOfFile) { SourceOffset = end };
                    yield break;
                }

                _tokenStart = _pos++;
                if ((_state == TextState.Data ? ReadMarkup() : ReadAppropriateEndTag()) is { } token)
                    yield return token;
            }
        }

        /// <summary>
        /// The token of the text from <paramref name="start"/> to <paramref name="end"/>. Character references are
        /// decoded in ordinary text and in RCDATA (<c>&lt;title&gt;</c>, <c>&lt;textarea&gt;</c>), and in no
        /// other: RAWTEXT, script and PLAINTEXT have no character reference state.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=Low; Security=High; Resources=3; Fingerprint=6F75AE
        // Hairs-Falsified-If: RAWTEXT text containing &lt; is emitted decoded as a less-than sign, or a parse error in RCDATA is not placed at its ampersand
        // Hairs-Human:        PENDING
        private HtmlToken Characters(int start, int end)
        {
            // Most texts of a page are only the line break and the indentation in front of a tag.
            var piece = input.AsSpan(start..end);
            var text = piece.Length <= LongestShared && piece.IsWhiteSpace() ? Shared(piece) : input[start..end];
            return new HtmlToken(TokenType.Character, data: _state is TextState.Data or TextState.RcData
                ? HtmlCharacterReferences.Decode(text, errors: errors, offset: start)
                : text);
        }

        /// <summary>
        /// Reads what a <c>&lt;</c> begins, from the character after it on: the tag open and end tag open
        /// states (HTML §13.2.5.6 and §13.2.5.7).
        /// </summary>
        /// <returns>
        /// Its token, or <see langword="null"/> when there is none: a processing instruction and a tag that the
        /// input ends in are dropped, and a <c>&lt;</c> that begins nothing is the first character of the next text.
        /// </returns>
        /// <remarks>
        /// Only an ASCII letter begins a tag, so <c>&lt;é onclick=f()&gt;</c> is text and <c>&lt;/é&gt;</c> a comment, as in
        /// a browser. Any letter used to begin one, and the first was an element with a handler, after a filter that
        /// reads markup by the Standard had seen nothing but text.
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.6; IP=Low; Security=High; Resources=3; Fingerprint=E8E47A
        // Hairs-Falsified-If: the '<' of "a < b" or of "a </" is lost, the text after "</ x>" or "<?x>" begins with what they are made of, or "<é>" opens an element
        // Hairs-Human:        PENDING
        private HtmlToken? ReadMarkup()
        {
            var isEndTag = Current == '/';
            if (isEndTag)
                _pos++;

            HtmlToken? token = null;
            if (char.IsAsciiLetter(Current))
            {
                token = ReadTag(isEndTag);
            }
            else if (_pos == input.Length)
            {
                errors?.Report("eof-before-tag-name", $"The input ends after {(isEndTag ? "'</'" : "a '<'")}, which is kept as text.", _pos);
                return null;
            }
            else if (isEndTag)
            {
                if (Current == '>')
                    errors?.Report("missing-end-tag-name", "'</>' names no element.", _pos);
                else
                    errors?.Report("invalid-first-character-of-tag-name",
                        $"'</' followed by {Printable(Current)} is not an end tag; it becomes a comment up to the next '>'.", _pos);
                token = ReadBogusComment();
            }
            else if (Current == '!')
            {
                _pos++;
                token = ReadMarkupDeclaration();
            }
            else if (Current == '?')
            {
                errors?.Report("unexpected-question-mark-instead-of-tag-name",
                    "'<?' opens a processing instruction, which HTML does not have; it is dropped up to its '>'.", _pos);
                _pos = Math.Min(IndexOrEnd('>', _pos) + 1, input.Length);
            }
            else
            {
                errors?.Report("invalid-first-character-of-tag-name",
                    $"'<' followed by {Printable(Current)} does not start a tag and is kept as text (write &lt; for a literal '<').", _pos);
                return null;
            }

            _textStart = _pos;
            return token;
        }

        /// <summary>
        /// Reads a tag from its name on: the tag name, before attribute name and self-closing start tag states
        /// (HTML §13.2.5.8, §13.2.5.32 and §13.2.5.40). Gives nothing for one that the input ends in
        /// (eof-in-tag): that tag is never emitted.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.8; IP=Low; Security=High; Resources=3; Fingerprint=AF021F
        // Hairs-Falsified-If: an attribute or the self-closing flag of one tag appears on the next tag token, or an attribute after a '/' inside the tag is lost
        // Hairs-Human:        PENDING
        private HtmlToken? ReadTag(bool isEndTag)
        {
            var start = _pos;
            while (_pos < input.Length && input[_pos] is not ('/' or '>') && !IsWhitespace(input[_pos]))
                _pos++;

            _tagName = Name(input.AsSpan(start.._pos));
            _isEndTag = isEndTag;
            _attributes = null;
            while (true)
            {
                SkipWhitespace();
                if (_pos == input.Length)
                    return EndInTag();

                switch (input[_pos])
                {
                    case '>':
                        _pos++;
                        return Tag(selfClosing: false);

                    case '/':
                        _pos++;
                        if (_pos == input.Length)
                            return EndInTag();

                        if (input[_pos] == '>')
                        {
                            _pos++;
                            return Tag(selfClosing: true);
                        }

                        errors?.Report("unexpected-solidus-in-tag", $"A '/' inside <{_tagName}> that does not end it; it is ignored.", _pos);
                        continue;

                    case '=':
                        errors?.Report("unexpected-equals-sign-before-attribute-name", $"An '=' in <{_tagName}> has no attribute name before it.", _pos);
                        break;
                }

                if (!ReadAttribute())
                    return EndInTag();
            }
        }

        /// <summary>
        /// Reads an attribute: its name, and its value if an <c>=</c> follows (HTML §13.2.5.33 to §13.2.5.39).
        /// </summary>
        /// <remarks>
        /// White space between a name and its <c>=</c> belongs to neither, so <c>href = "x/"</c> gives href the
        /// value x/. Only ASCII white space counts (<see cref="IsWhitespace"/>): a U+00A0 belongs to the name or to
        /// the value that it is in.
        /// </remarks>
        /// <returns><see langword="false"/> when the input ends right after the <c>=</c>, or inside the quotes.</returns>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.33; IP=Low; Security=High; Resources=3; Fingerprint=200298
        // Hairs-Falsified-If: a greater-than sign inside a quoted value ends the tag, or the value of "<base href = x>" is lost
        // Hairs-Human:        PENDING
        private bool ReadAttribute()
        {
            var start = _pos;
            for (; _pos < input.Length && input[_pos] is not ('/' or '>' or '=') && !IsWhitespace(input[_pos]); _pos++)
            {
                if (input[_pos] is '"' or '\'' or '<')
                    errors?.Report("unexpected-character-in-attribute-name",
                        $"{Printable(input[_pos])} inside an attribute name of <{_tagName}> becomes part of the name.", _pos);
            }

            var name = input.AsSpan(start.._pos);
            SkipWhitespace();
            if (Current != '=')
            {
                AddAttribute(name, _pos, _pos);
                return true;
            }

            _pos++;
            SkipWhitespace();
            if (_pos == input.Length)
                return false;

            var quote = input[_pos];
            if (quote is '"' or '\'')
            {
                start = _pos + 1;
                var end = IndexOrEnd(quote, start);
                if (end == input.Length)
                    return false;

                _pos = end + 1;
                AddAttribute(name, start, end);
                if (_pos < input.Length && input[_pos] is not ('/' or '>') && !IsWhitespace(input[_pos]))
                    errors?.Report("missing-whitespace-between-attributes", $"Two attributes of <{_tagName}> with no space between them.", _pos);
                return true;
            }

            if (quote == '>')
                errors?.Report("missing-attribute-value", $"The attribute '{Name(name)}' of <{_tagName}> has an '=' and no value; it is empty.", _pos);

            start = _pos;
            for (; _pos < input.Length && input[_pos] != '>' && !IsWhitespace(input[_pos]); _pos++)
            {
                if (input[_pos] is '"' or '\'' or '<' or '=' or '`')
                    errors?.Report("unexpected-character-in-unquoted-attribute-value",
                        $"{Printable(input[_pos])} inside the unquoted value of '{Name(name)}' in <{_tagName}> becomes part of the value.", _pos);
            }

            AddAttribute(name, start, _pos);
            return true;
        }

        // An attribute value's character references are decoded here, in the tokenizer, exactly as
        // character data's are (WHATWG §13.2.5, the attribute-value character-reference states) —
        // so the DOM holds the value the attribute *means*, not the source text that spelled it. No
        // one decodes it again: that would eat a level of escaping.
        //
        // The first of two attributes of a name counts, and an '=' without a name before it gives none.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=Low; Security=High; Resources=3; Fingerprint=362806
        // Hairs-Falsified-If: a repeated attribute replaces the first value, so <a href=x href=y> yields an href of y
        // Hairs-Human:        PENDING
        private void AddAttribute(ReadOnlySpan<char> name, int start, int end)
        {
            if (name.IsEmpty)
                return;

            var attributeName = Name(name);
            _attributes ??= new(DomNameComparer.AsciiIgnoreCase);
            if (!_attributes.TryAdd(attributeName, HtmlCharacterReferences.Decode(input[start..end], inAttribute: true, errors, start)))
                errors?.Report("duplicate-attribute", $"<{_tagName}> repeats the attribute '{attributeName}'; the first value is kept.", _pos);
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=269E09
        // Hairs-Falsified-If: an end tag such as </textarea> switches the tokenizer into RCDATA, so the markup after it is read as text
        // Hairs-Human:        PENDING
        private HtmlToken Tag(bool selfClosing)
        {
            var tag = new HtmlToken(_isEndTag ? TokenType.EndTag : TokenType.StartTag, name: _tagName, selfClosing: selfClosing, attributes: _attributes)
            {
                SourceOffset = _tokenStart,
            };

            if (_isEndTag)
            {
                if (tag.HasAttributes)
                    errors?.Report("end-tag-with-attributes", $"</{_tagName}> has attributes; an end tag's attributes are ignored.", _tokenStart);
                if (selfClosing)
                    errors?.Report("end-tag-with-trailing-solidus", $"</{_tagName}/> ends with '/', which an end tag ignores.", _tokenStart);
                return tag;
            }

            // This is the one place that decides which state the text after a start tag is read in, before
            // the tag is emitted.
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
            if (!selfClosing && treeBuilder?.IsHtmlContent(tag) != false)
            {
                _state = TextStateFor(_tagName);
                _rawTextStart = _tokenStart;
            }

            return tag;
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=8236F2
        // Hairs-Human:        PENDING
        private HtmlToken? EndInTag()
        {
            errors?.Report("eof-in-tag", $"The input ends inside the <{(_isEndTag ? "/" : string.Empty)}{_tagName}> tag, which is dropped.", _tokenStart);
            _pos = input.Length;
            return null;
        }

        /// <summary>
        /// Where the appropriate end tag of the RCDATA or RAWTEXT run is (HTML §13.2.5.9–14), or the end of the
        /// input when there is none: the text there is the element's, a last <c>&lt;/title</c> included.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.9; IP=Low; Security=High; Resources=3; Fingerprint=F1A660
        // Hairs-Falsified-If: the text of "<title>a</b></title>" ends at the </b>, or a run without an end tag is not reported at its start tag
        // Hairs-Human:        PENDING
        private int AppropriateEndTagOrEnd()
        {
            for (var at = IndexOrEnd('<', _pos); at < input.Length; at = IndexOrEnd('<', at + 1))
            {
                if (IsAppropriateEndTag(at))
                    return at;
            }

            errors?.Report("eof-in-text", $"<{_tagName}> has no </{_tagName}>: everything after its start tag became its text.", _rawTextStart);
            return input.Length;
        }

        /// <summary>
        /// Whether the input at <paramref name="at"/>, which is a <c>&lt;</c>, is the appropriate end tag of the
        /// RCDATA or RAWTEXT run in progress: <c>&lt;/</c>, the name of the start tag that began the run in any
        /// ASCII case, and then tab, LF, FF, space, <c>/</c> or <c>&gt;</c>.
        /// </summary>
        /// <remarks>
        /// Anything else is "anything else" in the end tag open or end tag name state, which emits
        /// <c>&lt;/</c> and the name read so far as text: <c>&lt;/ textarea&gt;</c>,
        /// <c>&lt;/textareax&gt;</c>, a name of another text element, or an end tag the input cuts
        /// off before its terminator (<c>a&lt;/title</c> at end of input stays text). Case is folded
        /// for ASCII letters only, and the terminators are ASCII whitespace only — CR cannot occur
        /// once the input stream is preprocessed. Script text shares the test (the script data end tag
        /// name state, §13.2.5.17, has the same rule).
        /// </remarks>
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=DE2198
        // Hairs-Falsified-If: a script run ends at </scriptx> or at </script followed by U+00A0
        // Hairs-Human:        PENDING
        private bool IsAppropriateEndTag(int at)
        {
            var name = at + 2;
            var terminator = name + _tagName.Length;

            return terminator < input.Length && input[at + 1] == '/' &&
                Ascii.EqualsIgnoreCase(input.AsSpan(name, _tagName.Length), _tagName) &&
                (IsWhitespace(input[terminator]) || input[terminator] is '/' or '>');
        }

        // Reads the end tag of an RCDATA or RAWTEXT run, up to its '>' whatever is in front of that.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D6E0FC
        // Hairs-Falsified-If: the markup after "</script >" is still read as script text
        // Hairs-Human:        PENDING
        private HtmlToken ReadAppropriateEndTag()
        {
            _textStart = _pos = Math.Min(IndexOrEnd('>', _pos) + 1, input.Length);
            _state = TextState.Data;
            return new HtmlToken(TokenType.EndTag, name: _tagName) { SourceOffset = _tokenStart };
        }

        // Markup declaration open state (HTML §13.2.5.42).
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.42; IP=Low; Security=High; Resources=3; Fingerprint=62ECBD
        // Hairs-Falsified-If: a lower-case <!doctype html> becomes a bogus comment, or a CDATA section in HTML content becomes text
        // Hairs-Human:        PENDING
        private HtmlToken? ReadMarkupDeclaration()
        {
            if (Ahead("--"))
            {
                _pos += 2;
                return ReadComment();
            }

            if (Ahead("DOCTYPE", StringComparison.OrdinalIgnoreCase))
            {
                _pos += 7;
                return ReadDoctype();
            }

            if (Ahead("[CDATA["))
            {
                // A CDATA section is one only where the adjusted current node is an SVG or MathML element,
                // so `<svg><style><![CDATA[ a > b {} ]]></style>` is the style's text.
                if (treeBuilder?.AdjustedCurrentNodeIsForeign == true)
                    return ReadCdataSection();
                errors?.Report("cdata-in-html-content", "A CDATA section outside SVG or MathML becomes a comment.", _pos);
            }
            else
            {
                errors?.Report("incorrectly-opened-comment", "'<!' not followed by '--' or DOCTYPE opens a bogus comment up to the next '>'.", _pos);
            }

            return ReadBogusComment();
        }

        // CDATA section, bracket and end states (HTML §13.2.5.69–71): everything up to the first "]]>" is text,
        // with no character references and no tags. The tree builder joins it to the text around it.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.69; IP=Low; Security=High; Resources=3; Fingerprint=0C9D23
        // Hairs-Falsified-If: the text of "<svg><![CDATA[a&lt;b]]>" is a<b, or a tag in it opens an element
        // Hairs-Human:        PENDING
        private HtmlToken? ReadCdataSection()
        {
            var start = _pos + "[CDATA[".Length;
            var end = input.IndexOf("]]>", start, StringComparison.Ordinal);
            if (end < 0)
            {
                errors?.Report("eof-in-cdata", "The input ends inside a CDATA section: everything after '<![CDATA[' is its text.", _tokenStart);
                end = input.Length;
            }

            _pos = Math.Min(end + 3, input.Length);
            return end > start ? new HtmlToken(TokenType.Character, data: input[start..end]) : null;
        }

        /// <summary>
        /// Reads a comment after its <c>&lt;!--</c> (HTML §13.2.5.43 to §13.2.5.52). It goes up to the first
        /// <c>--&gt;</c> or <c>--!&gt;</c>, whatever else is in it.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.43; IP=Low; Security=High; Resources=3; Fingerprint=C3BC76
        // Hairs-Falsified-If: <!---><img src=x onerror=f()>--> becomes one comment token, so the img a spec tokenizer emits after the <!---> is hidden in comment data
        // Hairs-Human:        PENDING
        private HtmlToken ReadComment()
        {
            // `<!-->` and `<!--->` are empty, and over: the '>' ends the comment that has only begun.
            var start = _pos;
            if (Ahead(">") || Ahead("->"))
            {
                _pos = IndexOrEnd('>', start);
                errors?.Report("abrupt-closing-of-empty-comment", $"'<!--{input.AsSpan(start.._pos)}>' closes the comment it opens.", _pos);
                _pos++;
                return Comment(start, start);
            }

            for (var end = DashesFrom(start); end >= 0; end = DashesFrom(end + 1))
            {
                _pos = end + 2;
                var isBang = Current == '!';
                if (isBang)
                    _pos++;
                if (Current != '>')
                    continue;

                if (isBang)
                    errors?.Report("incorrectly-closed-comment", "'--!>' closes the comment, as '-->' does.", _pos);
                _pos++;
                return Comment(start, end);
            }

            // What could have become its end is no part of it.
            errors?.Report("eof-in-comment", "The input ends inside a comment: everything after '<!--' is the comment.", _tokenStart);
            _pos = input.Length;
            var text = input.AsSpan(start);
            var unfinishedEnd = text.EndsWith("--!") ? 3 : text.EndsWith("--") ? 2 : text.EndsWith("-") ? 1 : 0;
            return Comment(start, input.Length - unfinishedEnd);

            int DashesFrom(int at) => input.IndexOf("--", at, StringComparison.Ordinal);
        }

        // Bogus comment state (HTML §13.2.5.41): everything up to the next '>'.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.41; IP=Low; Security=High; Resources=3; Fingerprint=89B77F
        // Hairs-Falsified-If: the bogus comment of "<!x>" goes on past its greater-than sign and hides the markup after it
        // Hairs-Human:        PENDING
        private HtmlToken ReadBogusComment()
        {
            var (start, end) = (_pos, IndexOrEnd('>', _pos));
            _pos = Math.Min(end + 1, input.Length);
            return Comment(start, end);
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=1252A7
        // Hairs-Human:        PENDING
        private HtmlToken Comment(int start, int end) => new(TokenType.Comment, data: input[start..end]) { SourceOffset = _tokenStart };

        // Reads a DOCTYPE after that word: its name, plus its optional PUBLIC/SYSTEM external-identifier
        // strings (HTML Standard §13.2.5.53-70), then through the closing '>'. Anything
        // unrecognized between the identifiers and '>' is ignored.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A3085D
        // Hairs-Falsified-If: <!DOCTYPE HTML> yields a doctype name other than html, so the tree builder's quirks decision sees a mismatched name
        // Hairs-Human:        PENDING
        private HtmlToken ReadDoctype()
        {
            SkipWhitespace();
            if (_pos == input.Length)
            {
                errors?.Report("eof-in-doctype", "The input ends inside the DOCTYPE.", _pos);
                return new HtmlToken(TokenType.Doctype) { SourceOffset = _tokenStart };
            }

            if (Current == '>')
                errors?.Report("missing-doctype-name", "'<!DOCTYPE>' names no document type, which puts the document in quirks mode.", _tokenStart);

            var start = _pos;
            while (_pos < input.Length && input[_pos] != '>' && !IsWhitespace(input[_pos]))
                _pos++;
            var name = Name(input.AsSpan(start.._pos));

            string publicId = "", systemId = "";
            SkipWhitespace();
            if (Ahead("PUBLIC", StringComparison.OrdinalIgnoreCase))
            {
                _pos += 6;
                publicId = ReadDoctypeQuotedString();
                systemId = ReadDoctypeQuotedString();
            }
            else if (Ahead("SYSTEM", StringComparison.OrdinalIgnoreCase))
            {
                _pos += 6;
                systemId = ReadDoctypeQuotedString();
            }

            _pos = IndexOrEnd('>', _pos);
            if (_pos == input.Length)
                errors?.Report("eof-in-doctype", "The input ends inside the DOCTYPE.", _tokenStart);
            else
                _pos++;
            return new HtmlToken(TokenType.Doctype, name: name, publicId: publicId, systemId: systemId) { SourceOffset = _tokenStart };
        }

        // Reads a single- or double-quoted DOCTYPE identifier string (without the quotes), after white space.
        // Returns "" when the next character is not a quote. A '>' ends it as well as its quote does.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=8D7FC3
        // Hairs-Falsified-If: a greater-than sign inside an unterminated quoted public identifier does not end the DOCTYPE, so markup after it is consumed into the identifier
        // Hairs-Human:        PENDING
        private string ReadDoctypeQuotedString()
        {
            SkipWhitespace();
            var quote = Current;
            if (quote is not ('"' or '\''))
                return "";

            var start = ++_pos;
            var length = input.AsSpan(start).IndexOfAny(quote, '>');
            _pos = length < 0 ? input.Length : start + length;
            var value = input[start.._pos];
            if (Current == quote)
                _pos++;
            return value;
        }

        // The name with its ASCII letters in lower case. A letter outside ASCII stays as it is (HTML §13.2.5, which
        // lower-cases an "ASCII upper alpha" and nothing else).
        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=7768AB
        // Hairs-Falsified-If: a start tag and an end tag that differ in the case of ASCII letters alone get different names
        // Hairs-Human:        PENDING
        private string Name(ReadOnlySpan<char> name)
        {
            var lowered = name.Length <= LongestShared ? stackalloc char[name.Length] : new char[name.Length];
            for (var i = 0; i < name.Length; i++)
                lowered[i] = DomNameComparer.ToAsciiLower(name[i]);

            return Shared(lowered);
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=BB4944
        // Hairs-Human:        PENDING
        private const int LongestShared = 32;

        // The one string that this scan uses for the text. A name longer than any that HTML or SVG defines is
        // not worth a lookup and gets a string of its own.
        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=DB92F1
        // Hairs-Falsified-If: a tag or attribute name comes back as another name than the one that was read
        // Hairs-Human:        PENDING
        private string Shared(ReadOnlySpan<char> text)
        {
            if (text.Length > LongestShared)
                return text.ToString();

            if (!_shared.TryGetValue(text, out var shared))
            {
                shared = text.ToString();
                _shared.Set.Add(shared);
            }

            return shared;
        }

        /// <summary>A character as a message can show it: quoted, or by its code point when it would not show.</summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B95F8C
        // Hairs-Human:        PENDING
        private static string Printable(char c) => c switch
        {
            '\'' => "\"'\"",
            _ when char.IsControl(c) || char.IsWhiteSpace(c) => $"U+{(int)c:X4}",
            _ => $"'{c}'",
        };

        // The next character, or U+0000 at the end of the input. The input can hold one too, so whether it has
        // ended is a question of the position.
        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=C48D03
        // Hairs-Falsified-If: a U+0000 after a '<' or in a tag is taken for the end of the input
        // Hairs-Human:        PENDING
        private char Current => _pos < input.Length ? input[_pos] : '\0';

        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=3; Fingerprint=3F4DB9
        // Hairs-Falsified-If: a tag, a quoted value or a bogus comment that the input ends in is read past the end of the input
        // Hairs-Human:        PENDING
        private int IndexOrEnd(char c, int start)
        {
            var index = input.IndexOf(c, start);
            return index < 0 ? input.Length : index;
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=AF72B4
        // Hairs-Falsified-If: Ahead reads past the end of the input when fewer characters remain than the probe string holds
        // Hairs-Human:        PENDING
        private bool Ahead(string text, StringComparison comparison = StringComparison.Ordinal) =>
            input.AsSpan(_pos).StartsWith(text, comparison);

        /// <summary>
        /// Whether <paramref name="c"/> is white space in a tag or a DOCTYPE: tab, LF, FF or space, and no other
        /// character (HTML §13.2.5). CR cannot occur once the input stream is preprocessed.
        /// </summary>
        /// <remarks>
        /// <c>char.IsWhiteSpace</c> used to decide, which takes others too, such as U+000B and U+00A0. With one of
        /// them between an <c>a</c> and an <c>onclick=f()</c> a browser has a single attribute that means nothing, and
        /// there was a handler here. All states of a tag ask this method. If one of them ended a name at a character
        /// that the next did not skip, they would hand it back and forth forever.
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=None; Security=High; Resources=0; Fingerprint=0091FC
        // Hairs-Falsified-If: a U+00A0 or a U+000B ends the name of a tag, an attribute or a DOCTYPE, or a tab, LF, FF or space does not
        // Hairs-Human:        PENDING
        private static bool IsWhitespace(char c)
        {
            // Asked of every character in a tag. As a pattern of four characters it makes tokenizing 5 % slower.
            const long whitespace = 1L << '\t' | 1L << '\n' | 1L << '\f' | 1L << ' ';
            return c <= ' ' && (whitespace >> c & 1) != 0;
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=88151B
        // Hairs-Falsified-If: SkipWhitespace moves past a greater-than sign or a quote, so a DOCTYPE's identifiers or its end are missed
        // Hairs-Human:        PENDING
        private void SkipWhitespace()
        {
            while (_pos < input.Length && IsWhitespace(input[_pos]))
                _pos++;
        }
    }
}
