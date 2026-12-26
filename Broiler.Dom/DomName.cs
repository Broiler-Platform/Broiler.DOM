// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   13
// Annotated:        13/13
// Exempt:           5
// Human-reviewed:   0/13
// IP risk:          Low
// Security risk:    High
// Criteria:         12/9
// Resource impact:  3/10 max
// Unverified:       13
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=589172
// Hairs-Falsified-If: the namespace-aware constructor accepts a qualified name with more than one colon, splitting off a local name that still holds a colon
// Hairs-Human:        PENDING
public readonly record struct DomName
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DBEF71
    // Hairs-Falsified-If: an unprefixed name other than xmlns, such as foo, is accepted in the XMLNS namespace instead of raising NamespaceError
    // Hairs-Human:        PENDING
    public DomName(string? namespaceUri, string qualifiedName)
    {
        if (string.IsNullOrWhiteSpace(qualifiedName))
            throw new ArgumentException("A qualified name is required.", nameof(qualifiedName));

        var separator = qualifiedName.IndexOf(':');
        if (separator != qualifiedName.LastIndexOf(':') ||
            separator == 0 ||
            separator == qualifiedName.Length - 1)
        {
            throw DomException.Namespace($"'{qualifiedName}' is not a valid qualified name.");
        }

        NamespaceUri = string.IsNullOrEmpty(namespaceUri) ? null : namespaceUri;
        Prefix = separator < 0 ? null : qualifiedName[..separator];
        LocalName = separator < 0 ? qualifiedName : qualifiedName[(separator + 1)..];

        if (Prefix is not null && NamespaceUri is null)
            throw DomException.Namespace("A prefixed name requires a namespace URI.");

        if (string.Equals(Prefix, "xml", StringComparison.Ordinal) &&
            !string.Equals(NamespaceUri, DomNamespaces.Xml, StringComparison.Ordinal))
        {
            throw DomException.Namespace("The xml prefix requires the XML namespace.");
        }

        if ((string.Equals(qualifiedName, "xmlns", StringComparison.Ordinal) ||
             string.Equals(Prefix, "xmlns", StringComparison.Ordinal)) &&
            !string.Equals(NamespaceUri, DomNamespaces.Xmlns, StringComparison.Ordinal))
        {
            throw DomException.Namespace("The xmlns name requires the XMLNS namespace.");
        }

        QualifiedName = qualifiedName;
    }

    // Distinguishes the non-splitting constructor below from the namespace-aware
    // one, which has the same parameter types.
    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=A9C12E
    // Hairs-Human:        PENDING
    private enum Unsplit { Name }

    // Non-splitting constructor: the whole name is the local name, with no
    // prefix processing; the namespace is taken as given (used by CreateLocal).
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=09DC9E
    // Hairs-Falsified-If: an empty namespace URI is stored as the empty string rather than null, so the name compares unequal to the same name created with a null namespace
    // Hairs-Human:        PENDING
    private DomName(string? namespaceUri, string localName, Unsplit _)
    {
        LocalName = localName;
        QualifiedName = localName;
        Prefix = null;
        NamespaceUri = string.IsNullOrEmpty(namespaceUri) ? null : namespaceUri;
    }

    /// <summary>
    /// Creates a name with NO namespace and NO prefix processing: the entire
    /// <paramref name="localName"/> becomes the local (and qualified) name even
    /// if it contains a ':'. This matches DOM <c>Element.setAttribute()</c>,
    /// which performs no namespace splitting — e.g. on an HTML-parsed SVG
    /// element <c>setAttribute("xlink:href", …)</c> stores an attribute named
    /// literally "xlink:href" (no namespace) rather than throwing. The
    /// namespace-aware constructor is for <c>setAttributeNS</c>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=F09D6B
    // Hairs-Falsified-If: a local name holding a colon, such as xlink:href, comes back with a prefix or a namespace
    // Hairs-Human:        PENDING
    public static DomName CreateLocal(string localName) => CreateLocal(null, localName);

    /// <summary>
    /// Creates a name in <paramref name="namespaceUri"/> with NO prefix processing:
    /// the entire <paramref name="localName"/> becomes the local (and qualified) name
    /// even if it contains a ':'. This is the shape of the DOM "create an element"
    /// internal algorithm, which takes a local name — not a qualified one — so neither
    /// the HTML parser nor <c>document.createElement()</c> splits off a prefix or
    /// rejects a colon; only <c>createElementNS</c> does namespace-aware validation
    /// (the constructor above).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=9B02BC
    // Hairs-Falsified-If: a local name holding a colon, such as xlink:href, is split into a prefix and a local name instead of being kept whole
    // Hairs-Human:        PENDING
    public static DomName CreateLocal(string? namespaceUri, string localName)
    {
        if (string.IsNullOrWhiteSpace(localName))
            throw new ArgumentException("A local name is required.", nameof(localName));

        return new DomName(namespaceUri, localName, Unsplit.Name);
    }

    public string? NamespaceUri { get; }

    public string? Prefix { get; }

    public string LocalName { get; }

    public string QualifiedName { get; }
}

// Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=A7BDFB
// Hairs-Falsified-If: one of the six URIs differs from its published namespace name, so the namespace checks and the parser's namespace decisions disagree with names created by script
// Hairs-Human:        PENDING
public static class DomNamespaces
{
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=728F70
    // Hairs-Falsified-If: Html differs by any character from http://www.w3.org/1999/xhtml, so an element created with that URI through CreateElementNS is not treated as an HTML element
    // Hairs-Human:        PENDING
    public const string Html = "http://www.w3.org/1999/xhtml";
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=218A04
    // Hairs-Falsified-If: Svg differs by any character from http://www.w3.org/2000/svg, so an element created with that URI through CreateElementNS is not treated as an SVG element
    // Hairs-Human:        PENDING
    public const string Svg = "http://www.w3.org/2000/svg";
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=89D463
    // Hairs-Falsified-If: MathMl differs by any character from http://www.w3.org/1998/Math/MathML, so an element created with that URI through CreateElementNS is not treated as a MathML element
    // Hairs-Human:        PENDING
    public const string MathMl = "http://www.w3.org/1998/Math/MathML";
    /// <summary>
    /// The XLink namespace (Infra §8). No element is created in it; the HTML parser puts the
    /// <c>xlink:</c> attributes of SVG and MathML elements there (HTML §13.2.6.1, "adjust foreign
    /// attributes").
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=89D8B2
    // Hairs-Falsified-If: XLink differs by any character from http://www.w3.org/1999/xlink, so a parsed xlink:href is not found by GetAttributeNS with that URI
    // Hairs-Human:        PENDING
    public const string XLink = "http://www.w3.org/1999/xlink";
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=AC00F0
    // Hairs-Falsified-If: Xml differs by any character from http://www.w3.org/XML/1998/namespace, so the xml prefix is refused with the XML namespace or accepted with another
    // Hairs-Human:        PENDING
    public const string Xml = "http://www.w3.org/XML/1998/namespace";
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=E1C5A8
    // Hairs-Falsified-If: Xmlns differs by any character from http://www.w3.org/2000/xmlns/, trailing slash included, so the xmlns prefix is refused with the XMLNS namespace or accepted with another
    // Hairs-Human:        PENDING
    public const string Xmlns = "http://www.w3.org/2000/xmlns/";
}
