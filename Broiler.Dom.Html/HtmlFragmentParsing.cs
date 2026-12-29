// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           0
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    High
// Criteria:         7/7
// Resource impact:  5/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Diagnostics.CodeAnalysis;

namespace Broiler.Dom.Html;

/// <summary>
/// Helper operations for HTML fragment parsing, including context tag normalisation,
/// void element guards, and fragment creation.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=1FF41C
// Hairs-Falsified-If: markup assigned to a textarea, title, script or style context comes back as elements instead of one run of text
// Hairs-Human:        PENDING
public static class HtmlFragmentParsing
{
    /// <summary>
    /// Normalises a fragment parsing context tag name. Internal pseudo-tags starting with
    /// <c>#</c> (such as <c>#shadow-root</c>) are mapped to <c>"div"</c>, and regular tag
    /// names are trimmed of ASCII white space and converted to ASCII lower case.
    /// </summary>
    /// <remarks>
    /// Other white space is a part of the name. A U+00A0 right after the <c>svg</c> of a tag makes an unknown element
    /// of it, and what is parsed for that element is not the content of an <c>svg</c>.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=65FFC3
    // Hairs-Falsified-If: a padded or upper-case text-only name such as ' TEXTAREA ' normalises to a name that no longer selects the text state, or a name that ends in U+00A0 to the one without it
    // Hairs-Human:        PENDING
    public static string NormalizeContextTag(string? contextTag)
    {
        if (string.IsNullOrWhiteSpace(contextTag))
            return "div";

        var trimmed = contextTag.Trim('\t', '\n', '\f', '\r', ' ');
        if (trimmed.StartsWith('#'))
            return "div";

        return DomNameComparer.ToAsciiLower(trimmed);
    }

    /// <summary>
    /// Determines whether an element with the given tag name can host parsed child fragments.
    /// Void elements (such as <c>&lt;img&gt;</c> or <c>&lt;input&gt;</c>) cannot have children and
    /// therefore cannot host an innerHTML fragment.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=D2E0CB
    // Hairs-Falsified-If: markup set on a void element such as img is refused, where the fragment algorithm gives the element the parsed children
    // Hairs-Human:        PENDING
    public static bool CanHostFragment(string? contextTag)
    {
        if (string.IsNullOrWhiteSpace(contextTag))
            return false;

        var normalized = NormalizeContextTag(contextTag);
        return !HtmlElementNames.VoidElements.Contains(normalized);
    }

    /// <summary>
    /// Attempts to parse an HTML fragment within the context of a tag name. Returns
    /// <see langword="false"/> if the context tag cannot host child content.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=E75EF9
    // Hairs-Falsified-If: this overload turns declarative shadow roots on, so markup with a shadowrootmode template attaches a shadow root
    // Hairs-Human:        PENDING
    public static bool TryBuildFragment(string? contextTag, string? html, [NotNullWhen(true)] out DomDocumentFragment? fragment) =>
        TryBuildFragment(contextTag, html, null, out fragment);

    /// <inheritdoc cref="TryBuildFragment(string, string, out DomDocumentFragment)"/>
    /// <param name="contextTag">The context element's tag name.</param>
    /// <param name="html">The fragment's markup.</param>
    /// <param name="options">
    /// Switches the markup does not answer. Declarative shadow roots belong to <c>setHTMLUnsafe</c>
    /// and not to <c>innerHTML</c>, which is why the overload without this parameter leaves them off.
    /// </param>
    /// <param name="fragment">The parsed fragment, when this returns <see langword="true"/>.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=84F0DA
    // Hairs-Falsified-If: a context tag such as 'div><img src=x onerror=f()' yields a fragment holding the img element spelled in the context name
    // Hairs-Human:        PENDING
    public static bool TryBuildFragment(
        string? contextTag,
        string? html,
        HtmlParseOptions? options,
        [NotNullWhen(true)] out DomDocumentFragment? fragment)
    {
        fragment = null;
        if (!CanHostFragment(contextTag))
            return false;

        var tag = NormalizeContextTag(contextTag);
        fragment = HtmlDocumentParser.ParseFragment(html ?? string.Empty, tag, options).Fragment;
        return true;
    }

    /// <summary>
    /// Attempts to parse an HTML fragment within the context of an existing <see cref="DomElement"/>.
    /// Returns <see langword="false"/> if the element is a void element.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=585F5B
    // Hairs-Falsified-If: this overload turns declarative shadow roots on, so markup with a shadowrootmode template attaches a shadow root
    // Hairs-Human:        PENDING
    public static bool TryBuildFragment(DomElement contextElement, string? html, [NotNullWhen(true)] out DomDocumentFragment? fragment) =>
        TryBuildFragment(contextElement, html, null, out fragment);

    /// <inheritdoc cref="TryBuildFragment(DomElement, string, out DomDocumentFragment)"/>
    /// <param name="contextElement">The element the fragment is parsed in the context of.</param>
    /// <param name="html">The fragment's markup.</param>
    /// <param name="options">Switches the markup does not answer.</param>
    /// <param name="fragment">The parsed fragment, when this returns <see langword="true"/>.</param>
    /// <remarks>
    /// An SVG or MathML context is parsed by its namespace
    /// (<see cref="HtmlDocumentParser.ParseFragment(string, DomElement, HtmlParseOptions)"/>), so
    /// markup set on an SVG <c>g</c> is SVG, and on a <c>foreignObject</c> HTML. It has no void
    /// elements, so it always hosts the fragment. An HTML element that is only called <c>svg</c> or
    /// <c>math</c> is opened as it is too, and holds HTML. Any other context is parsed by its tag name, as
    /// <see cref="TryBuildFragment(string, string, HtmlParseOptions, out DomDocumentFragment)"/>
    /// parses it. That used to be every context, so an SVG context other than <c>svg</c> parsed its
    /// markup as HTML, and an SVG <c>title</c> or <c>style</c> as text.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=BAE84C
    // Hairs-Falsified-If: markup set on a textarea or title element is parsed into elements rather than text, or markup set on an SVG g is parsed into HTML elements
    // Hairs-Human:        PENDING
    public static bool TryBuildFragment(
        DomElement contextElement,
        string? html,
        HtmlParseOptions? options,
        [NotNullWhen(true)] out DomDocumentFragment? fragment)
    {
        ArgumentNullException.ThrowIfNull(contextElement);
        if (!HtmlDocumentParser.IsOpenedAsElement(contextElement))
            return TryBuildFragment(contextElement.TagName, html, options, out fragment);

        fragment = HtmlDocumentParser.ParseFragment(html ?? string.Empty, contextElement, options).Fragment;
        return true;
    }
}
