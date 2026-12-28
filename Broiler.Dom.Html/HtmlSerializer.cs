// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   19
// Annotated:        19/19
// Exempt:           12
// Human-reviewed:   0/19
// IP risk:          Low
// Security risk:    High
// Criteria:         20/15
// Resource impact:  4/10 max
// Unverified:       19
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=0CF386
// Hairs-Human:        PENDING
public enum HtmlSerializationNodeKind
{
    Element,
    Text,
    Comment,
    Fragment,
    DocumentRoot,
    DocumentType
}

// Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=D1AF44
// Hairs-Falsified-If: an adapter's GetRawInnerHtml or GetName hands back character data taken from the tree, and it reaches the output as markup without passing Encode
// Hairs-Human:        PENDING
public sealed record HtmlSerializationAdapter<TNode>(
    Func<TNode, HtmlSerializationNodeKind> GetKind,
    Func<TNode, string> GetName,
    Func<TNode, IEnumerable<TNode>> GetChildren,
    Func<TNode, IEnumerable<KeyValuePair<string, string>>> GetAttributes,
    Func<TNode, IEnumerable<KeyValuePair<string, string>>> GetStyles,
    Func<TNode, string?> GetText,
    Func<TNode, string?> GetRawInnerHtml)
{
    /// <summary>
    /// The namespace URI of an element node, or <c>null</c> for an element in no namespace. Only
    /// asked of element nodes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// HTML §13.3 reads the namespace before the name: it applies the void and raw-text rules to
    /// HTML elements only, and it writes a foreign element's name in the case it has. Supplying
    /// this delegate selects those rules. <see cref="GetName"/> should then return the local name
    /// for an HTML, SVG or MathML element and the qualified name for any other, as the canonical
    /// adapter does.
    /// </para>
    /// <para>
    /// Leaving it unset keeps the behaviour that predates it: every element is treated as HTML,
    /// so its name is lowercased and matched against the void and raw-text sets whatever its
    /// namespace. It is an init-only property rather than a constructor parameter so that the
    /// seven-delegate constructor, which existing adapters compile against, stays unchanged.
    /// </para>
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.3; IP=None; Security=High; Resources=1; Fingerprint=D128EE
    // Hairs-Falsified-If: an adapter whose GetNamespace returns the SVG namespace for a style element has that element's text child <img src=x onerror=f()> written unescaped
    // Hairs-Human:        PENDING
    public Func<TNode, string?>? GetNamespace { get; init; }
}

// Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=6049A0
// Hairs-Falsified-If: a default-constructed options value has EncodeTextNodes false, so text nodes are written without escaping
// Hairs-Human:        PENDING
public sealed record HtmlSerializationOptions(
    bool IncludeHtmlDoctype = false,
    int MaximumDepth = 100_000,
    bool EncodeTextNodes = true,
    bool NewLineAfterDoctype = false)
{
    /// <summary>
    /// Whether a line feed at the start of a <c>pre</c>, a <c>listing</c> or a <c>textarea</c> is written
    /// twice. The parser drops one of them (HTML §13.2.6.4.7), so output that is to be read again needs this
    /// to keep its text. HTML §13.3 writes it once, and so does <c>innerHTML</c>, so this is off by default.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=A72D75
    // Hairs-Falsified-If: a default-constructed options value has it set, so that innerHTML returns a line feed that is not in the tree
    // Hairs-Human:        PENDING
    public bool RepeatLeadingNewLine { get; init; }
}

/// <summary>Deterministic HTML serialization shared by canonical and compatibility DOM surfaces.</summary>
// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.3; IP=Low; Security=High; Resources=4; Fingerprint=FB6D4C
// Hairs-Falsified-If: Equivalent DOM and adapter trees serialize with different element or attribute boundaries under the same options, so reparsing changes the tree structure for only one entry point.
// Hairs-Human:        PENDING
public static class HtmlSerializer
{
    /// <remarks>
    /// <c>frame</c> is one of the tags HTML §"HTML fragment serialisation algorithm" names
    /// alongside the void elements as taking no end tag, and it can hold no children to close
    /// around (see <c>HtmlDocumentParser.VoidElements</c>). Emitting <c>&lt;/frame&gt;</c> put an
    /// end tag in the markup that re-parsing has to discard.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=A5B0B9
    // Hairs-Falsified-If: an element named keygen, bgsound or basefont is written with its children and an end tag, where HTML fragment serialization treats it as void
    // Hairs-Human:        PENDING
    public static readonly IReadOnlySet<string> VoidElements = HtmlElementNames.VoidElements;

    /// <summary>
    /// HTML elements whose character-data children serialize literally (not
    /// HTML-escaped) per the HTML Standard section 13.3 "Serialising HTML
    /// fragments" - the raw text elements (script, style), the legacy ones the
    /// tokenizer also reads as RAWTEXT or PLAINTEXT (xmp, iframe, noembed,
    /// noframes, plaintext), and noscript with scripting enabled. The escapable
    /// raw text elements, title and textarea, are NOT here: their text is
    /// escaped, and the tokenizer's RCDATA state decodes it back. Single source
    /// of truth for both this serializer's leaf-text branch and compatibility
    /// adapters (e.g. the HtmlBridge serializer).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=846BD1
    // Hairs-Falsified-If: the set contains title, textarea or another name the tokenizer does not read as RAWTEXT or PLAINTEXT, so literal text under it re-parses as markup or decoded references
    // Hairs-Human:        PENDING
    public static readonly IReadOnlySet<string> RawTextElements =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "script", "style", "xmp", "iframe",
            "noembed", "noframes", "noscript", "plaintext"
        };

    /// <summary>
    /// Whether <paramref name="tagName"/> is an element whose text content is
    /// serialized literally rather than HTML-escaped (see <see cref="RawTextElements"/>).
    /// </summary>
    /// <remarks>
    /// Matches the name alone, so it answers for an HTML element. When the element may be
    /// foreign, use the overload that takes its namespace: an SVG <c>style</c> is not raw text.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=938F51
    // Hairs-Falsified-If: IsRawTextElement returns true for textarea, so textarea text holding </textarea><img src=x onerror=f()> is written unescaped and re-parses as an img element
    // Hairs-Human:        PENDING
    public static bool IsRawTextElement(string tagName) => RawTextElements.Contains(tagName);

    /// <summary>
    /// Whether an element with <paramref name="localName"/> in <paramref name="namespaceUri"/>
    /// has its text content serialized literally. Only HTML elements do (HTML §13.3): the text
    /// of an SVG or MathML <c>style</c> or <c>script</c> is escaped like any other.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.3; IP=None; Security=High; Resources=0; Fingerprint=B02CB8
    // Hairs-Falsified-If: IsRawTextElement returns true for style in the SVG namespace, so an adapter that consults it writes <img src=x onerror=f()> under an SVG style unescaped
    // Hairs-Human:        PENDING
    public static bool IsRawTextElement(string localName, string? namespaceUri) => IsHtmlNamespace(namespaceUri) && IsRawTextElement(localName);

    /// <summary>
    /// Returns <c>true</c> when <paramref name="property"/> is a CSS shorthand
    /// that, if emitted after its longhands, would reset those longhands to
    /// initial values (e.g. <c>margin</c> resets <c>margin-left</c>).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A877E6
    // Hairs-Falsified-If: IsShorthandProperty returns false for flex, a shorthand that resets flex-grow when it is emitted after it
    // Hairs-Human:        PENDING
    public static bool IsShorthandProperty(string property) =>
        property switch
        {
            "margin" or "padding" or "border" or "background"
                or "font" or "list-style" or "outline" => true,
            _ => false,
        };

    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.3; IP=Low; Security=High; Resources=4; Fingerprint=5CAAE8
    // Hairs-Falsified-If: a call with null options writes the less-than signs and ampersands of a text node unescaped
    // Hairs-Human:        PENDING
    public static string Serialize<TNode>(TNode node, HtmlSerializationAdapter<TNode> adapter, HtmlSerializationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(adapter);
        options ??= new HtmlSerializationOptions();
        var builder = new StringBuilder();
        if (options.IncludeHtmlDoctype)
        {
            builder.Append("<!DOCTYPE html>");
            if (options.NewLineAfterDoctype)
                builder.AppendLine();
        }
        Append(node, adapter, options, builder, 0);
        return builder.ToString();
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=4; Fingerprint=B3109B
    // Hairs-Falsified-If: a DomText child of a div whose data is </div><img src=x onerror=f()> is written without its less-than signs escaped
    // Hairs-Human:        PENDING
    public static string Serialize(DomNode node, HtmlSerializationOptions? options = null) => Serialize(node, CanonicalAdapter, options);

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=3; Fingerprint=02E586
    // Hairs-Falsified-If: a double quote inside an attribute value is written as a literal quote character, ending the attribute early when the output is parsed again
    // Hairs-Human:        PENDING
    public static string Encode(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

    // A pending unit of serialization work. Either a node to open (ClosingTagName is
    // null) or the name of the close tag to write once a node's children have
    // all been written. Kept on an explicit heap stack so serialization does not
    // recurse on the .NET call stack: a legitimately deep DOM (e.g. hundreds of
    // nested shadow hosts, WPT shadow-dom/build-deep-detached-shadow-then-append-
    // text.html) would otherwise overflow the stack. Depth is still tracked so a
    // runaway/cyclic structure is bounded by MaximumDepth instead of exhausting
    // memory.
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=EF1831
    // Hairs-Falsified-If: an entry created without the rawText argument, such as the root or a fragment's child, carries RawText true, so its text is written unescaped
    // Hairs-Human:        PENDING
    private readonly struct PendingNode<TNode>(TNode node, string? closingTagName, int depth, bool rawText = false)
    {
        public readonly TNode Node = node;
        public readonly string? ClosingTagName = closingTagName;
        public readonly int Depth = depth;
        public readonly bool RawText = rawText;
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.3; IP=Low; Security=High; Resources=4; Fingerprint=3B357D
    // Hairs-Falsified-If: a text child of an SVG-namespace style element built through the DOM, such as <img src=x onerror=f()>, is written unescaped, so a spec parser reading the output again creates an img element
    // Hairs-Human:        PENDING
    private static void Append<TNode>(TNode root, HtmlSerializationAdapter<TNode> adapter, HtmlSerializationOptions options, StringBuilder builder, int depth)
    {
        var stack = new Stack<PendingNode<TNode>>();
        stack.Push(new PendingNode<TNode>(root, null, depth));
        var isCanonicalAdapter = ReferenceEquals(adapter, CanonicalAdapter);

        while (stack.Count > 0)
        {
            var pending = stack.Pop();
            if (pending.ClosingTagName is { } closingTagName)
            {
                builder.Append("</").Append(closingTagName).Append('>');
                continue;
            }

            var node = pending.Node;
            var nodeDepth = pending.Depth;
            if (nodeDepth > options.MaximumDepth)
                throw new InvalidOperationException($"Maximum HTML serialization depth ({options.MaximumDepth}) exceeded.");

            var kind = adapter.GetKind(node);
            if (kind == HtmlSerializationNodeKind.Text)
            {
                var textData = adapter.GetText(node) ?? string.Empty;
                builder.Append(options.EncodeTextNodes && !pending.RawText ? Encode(textData) : textData);
                continue;
            }

            if (kind == HtmlSerializationNodeKind.Comment)
            {
                builder.Append("<!--").Append(adapter.GetText(node) ?? string.Empty).Append("-->");
                continue;
            }

            if (kind is HtmlSerializationNodeKind.Fragment or HtmlSerializationNodeKind.DocumentRoot)
            {
                PushChildren(stack, adapter.GetChildren(node), nodeDepth + 1);
                continue;
            }

            if (kind == HtmlSerializationNodeKind.DocumentType)
            {
                var name = adapter.GetName(node);
                builder.Append("<!DOCTYPE ").Append(string.IsNullOrWhiteSpace(name) ? "html" : name).Append('>');
                continue;
            }

            // HTML §13.3 lowercases nothing: it writes the local name of an HTML, SVG or MathML
            // element and the qualified name of any other, and GetName supplies that. HTML names
            // are still lowercased for adapters that hand back an uppercase tagName. An adapter
            // that supplies no namespace has every element treated as HTML, as before it could.
            var isHtml = adapter.GetNamespace is not { } getNamespace || IsHtmlNamespace(getNamespace(node));
            var elementName = adapter.GetName(node);
            var tagName = isHtml ? DomNameComparer.ToAsciiLower(elementName) : elementName;

            // Void and raw text are properties of HTML elements only: an SVG <link> keeps its
            // children and end tag, and the text of an SVG <style> is escaped, because in foreign
            // content a parser reads that text as markup again.
            var rawText = isHtml && IsRawTextElement(tagName);
            builder.Append('<').Append(tagName);

            foreach (var (name, value) in adapter.GetAttributes(node))
                builder.Append(' ').Append(name).Append("=\"").Append(Encode(value)).Append('"');

            var styles = adapter.GetStyles(node).ToArray();
            if (styles.Length > 0)
            {
                builder.Append(" style=\"");
                for (var index = 0; index < styles.Length; index++)
                {
                    if (index > 0)
                        builder.Append("; ");

                    builder.Append(styles[index].Key).Append(": ").Append(Encode(styles[index].Value));
                }

                builder.Append('"');
            }

            builder.Append('>');
            if (isHtml && VoidElements.Contains(tagName))
                continue;

            var sourceChildren = adapter.GetChildren(node);
            // External adapters can run callbacks while probing the children for a leading newline.
            // Keep their snapshot semantics and reuse the canonical adapter's indexed view.
            var children = (isCanonicalAdapter ? sourceChildren as IReadOnlyList<TNode> : null) ?? sourceChildren.ToArray();
            if (options.RepeatLeadingNewLine && isHtml && HtmlElementNames.DropsLeadingNewLine(tagName) &&
                BeginsWithNewLine(node, children, adapter))
            {
                builder.Append('\n');
            }

            if (children.Count > 0)
            {
                // Defer the close tag until after every child is written, then
                // push the children so they pop (and serialize) in document order.
                stack.Push(new PendingNode<TNode>(default!, tagName, nodeDepth));
                PushChildren(stack, children, nodeDepth + 1, rawText);
                continue;
            }

            if (adapter.GetText(node) is { Length: > 0 } text)
            {
                builder.Append(rawText ? text : Encode(text));
            }
            else if (adapter.GetRawInnerHtml(node) is { Length: > 0 } rawInnerHtml)
            {
                builder.Append(rawInnerHtml);
            }

            builder.Append("</").Append(tagName).Append('>');
        }
    }

    // Whether what is written between the tags of an element begins with a line feed. An empty text node
    // writes nothing, so the one after it counts.
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=C675D6
    // Hairs-Falsified-If: it is true for a <pre> that begins with a <b>, whose text begins with a line feed
    // Hairs-Human:        PENDING
    private static bool BeginsWithNewLine<TNode>(TNode node, IReadOnlyList<TNode> children, HtmlSerializationAdapter<TNode> adapter)
    {
        if (children.Count == 0)
            return (adapter.GetText(node) is { Length: > 0 } own ? own : adapter.GetRawInnerHtml(node)) is ['\n', ..];

        foreach (var child in children)
        {
            if (adapter.GetKind(child) != HtmlSerializationNodeKind.Text)
                return false;
            if (adapter.GetText(child) is { Length: > 0 } text)
                return text[0] == '\n';
        }

        return false;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1936B1
    // Hairs-Falsified-If: a text child of an element that is not raw text is pushed with rawText true, so its data is written unescaped
    // Hairs-Human:        PENDING
    private static void PushChildren<TNode>(Stack<PendingNode<TNode>> stack, IEnumerable<TNode> children, int depth, bool rawText = false)
    {
        // Reverse so the first child pops first (document order).
        var buffer = children as IReadOnlyList<TNode> ?? children.ToArray();
        for (var index = buffer.Count - 1; index >= 0; index--)
            stack.Push(new PendingNode<TNode>(buffer[index], null, depth, rawText));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=B8BCA7
    // Hairs-Falsified-If: IsHtmlNamespace returns true for null or for the SVG namespace, so an element in no namespace or an SVG element is lowercased and matched against the void and raw-text sets
    // Hairs-Human:        PENDING
    private static bool IsHtmlNamespace(string? namespaceUri) =>
        string.Equals(namespaceUri, DomNamespaces.Html, StringComparison.Ordinal);

    /// <summary>
    /// The name HTML §13.3 writes for <paramref name="element"/>: its local name when it is an
    /// HTML, SVG or MathML element, so a prefix such as <c>svg:</c> is dropped, and its qualified
    /// name otherwise.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.3; IP=None; Security=Medium; Resources=0; Fingerprint=6FF8E7
    // Hairs-Falsified-If: an element created with CreateElementNS in the SVG namespace as svg:rect is written as <svg:rect>, or one in another namespace as x:Widget is written without its prefix
    // Hairs-Human:        PENDING
    private static string SerializationName(DomElement element) =>
        element.NamespaceUri is DomNamespaces.Html or DomNamespaces.Svg or DomNamespaces.MathMl
            ? element.LocalName
            : element.TagName;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=8943B3
    // Hairs-Falsified-If: the canonical adapter returns a non-null GetRawInnerHtml value for some DomNode, so that string is appended to the output with no escaping, or supplies no namespace, so an SVG linearGradient element is written as <lineargradient>
    // Hairs-Human:        PENDING
    private static readonly HtmlSerializationAdapter<DomNode> CanonicalAdapter = new(
        GetKind: static node => node switch
        {
            DomText => HtmlSerializationNodeKind.Text,
            DomComment => HtmlSerializationNodeKind.Comment,
            DomDocumentFragment => HtmlSerializationNodeKind.Fragment,
            DomDocument => HtmlSerializationNodeKind.DocumentRoot,
            DomDocumentType => HtmlSerializationNodeKind.DocumentType,
            _ => HtmlSerializationNodeKind.Element
        },
        GetName: static node => node switch
        {
            DomElement element => SerializationName(element),
            DomDocumentType doctype => doctype.Name,
            _ => string.Empty
        },
        // A template serializes its template contents (HTML §13.3): those are the nodes that were
        // written between its tags. Reading ChildNodes here would round-trip every parsed <template>
        // as an empty one. The converse is the part worth knowing: a template assembled through the
        // node API keeps its children on the element, and those are not what comes back out.
        // A node without children is not asked for its list, which it would create and keep.
        GetChildren: static node =>
        {
            var parent = node is DomElement { TemplateContents: { } contents } ? contents : node;
            return parent.FirstChild is null ? [] : parent.ChildNodes;
        },
        GetAttributes: static node => node is DomElement { HasAttributes: true } element
            ? element.Attributes.Values.Select(static attribute =>
                new KeyValuePair<string, string>(attribute.QualifiedName, attribute.Value))
            : [],
        GetStyles: static _ => [],
        GetText: static node => node is DomCharacterData data ? data.Data : null,
        GetRawInnerHtml: static _ => null)
    {
        GetNamespace = static node => (node as DomElement)?.NamespaceUri,
    };
}
