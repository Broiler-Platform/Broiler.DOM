// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   18
// Annotated:        18/18
// Exempt:           3
// Human-reviewed:   0/18
// IP risk:          Low
// Security risk:    High
// Criteria:         16/10
// Resource impact:  3/10 max
// Unverified:       18
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=589172
// Hairs-Falsified-If: the namespace-aware constructor accepts a qualified name with more than one colon, splitting off a local name that still holds a colon
// Hairs-Human:        PENDING
public readonly record struct DomName
{
    // The local name, which is the qualified name as well when there is no prefix. A name with one is rare,
    // and has its three parts in an object. Every element and every attribute holds a name, so it is
    // kept to two references.
    private readonly object? _name;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=3826E0
    // Hairs-Human:        PENDING
    private sealed record PrefixedName(string Prefix, string LocalName, string QualifiedName);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=741773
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
        var prefix = separator < 0 ? null : qualifiedName[..separator];

        if (prefix is not null && NamespaceUri is null)
            throw DomException.Namespace("A prefixed name requires a namespace URI.");

        if (string.Equals(prefix, "xml", StringComparison.Ordinal) &&
            !string.Equals(NamespaceUri, DomNamespaces.Xml, StringComparison.Ordinal))
        {
            throw DomException.Namespace("The xml prefix requires the XML namespace.");
        }

        if ((string.Equals(qualifiedName, "xmlns", StringComparison.Ordinal) ||
             string.Equals(prefix, "xmlns", StringComparison.Ordinal)) &&
            !string.Equals(NamespaceUri, DomNamespaces.Xmlns, StringComparison.Ordinal))
        {
            throw DomException.Namespace("The xmlns name requires the XMLNS namespace.");
        }

        _name = prefix is null ? qualifiedName : new PrefixedName(prefix, qualifiedName[(separator + 1)..], qualifiedName);
    }

    // Distinguishes the non-splitting constructor below from the namespace-aware
    // one, which has the same parameter types.
    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=A9C12E
    // Hairs-Human:        PENDING
    private enum Unsplit { Name }

    // Non-splitting constructor: the whole name is the local name, with no
    // prefix processing; the namespace is taken as given (used by CreateLocal).
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=502224
    // Hairs-Falsified-If: an empty namespace URI is stored as the empty string rather than null, so the name compares unequal to the same name created with a null namespace
    // Hairs-Human:        PENDING
    private DomName(string? namespaceUri, string localName, Unsplit _)
    {
        _name = localName;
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

    // A name as the DOM puts it in lower case ("ASCII lowercase"): the letters A to Z change, and nothing else.
    // ToLowerInvariant also makes a k of U+212A KELVIN SIGN, and so an onclick or a link of a name that means
    // nothing to a browser.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=None; Security=High; Resources=1; Fingerprint=A911AD
    // Hairs-Falsified-If: a letter outside ASCII changes, such as U+212A KELVIN SIGN or U+00C9
    // Hairs-Human:        PENDING
    internal static string ToLower(string name) =>
        !name.AsSpan().ContainsAnyInRange('A', 'Z') ? name : string.Create(name.Length, name, static (lowered, name) =>
        {
            for (var i = 0; i < name.Length; i++)
                lowered[i] = char.IsAsciiLetterUpper(name[i]) ? (char)(name[i] + ('a' - 'A')) : name[i];
        });

    public string? NamespaceUri { get; }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=14ABE5
    // Hairs-Falsified-If: a name made by CreateLocal has a prefix because there is a colon in it
    // Hairs-Human:        PENDING
    public string? Prefix => (_name as PrefixedName)?.Prefix;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=22BC9D
    // Hairs-Falsified-If: the local name of xlink:href in the XLink namespace is anything but href
    // Hairs-Human:        PENDING
    public string LocalName => _name as string ?? (_name as PrefixedName)?.LocalName!;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=77F25E
    // Hairs-Falsified-If: the qualified name of an element or attribute without a prefix is not its local name
    // Hairs-Human:        PENDING
    public string QualifiedName => _name as string ?? (_name as PrefixedName)?.QualifiedName!;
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
