// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   8
// Annotated:        8/8
// Exempt:           0
// Human-reviewed:   0/8
// IP risk:          Low
// Security risk:    High
// Criteria:         8/8
// Resource impact:  5/10 max
// Unverified:       8
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom.Html;

/// <summary>
/// Scanners for document-level metadata declared in HTML <c>&lt;meta&gt;</c> tags,
/// including pre-parse token scans (<c>http-equiv</c>, CSP, refresh) and parsed DOM
/// color-scheme discovery.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=7129E3
// Hairs-Falsified-If: The first-result scan and the all-results scan disagree on the first eligible value for the same document, header name, and matching mode.
// Hairs-Human:        PENDING
public static class HtmlMetaScanner
{
    /// <summary>
    /// Finds the <c>content</c> attribute of the first <c>&lt;meta http-equiv="..."&gt;</c> tag
    /// in <paramref name="html"/> matching <paramref name="headerName"/> (case-insensitive).
    /// If <paramref name="trimHeader"/> is false (the default), the attribute value must match without trimming
    /// (e.g. CSP requires exact header name matching with no leading or trailing whitespace).
    /// Returns <see langword="null"/> if none is present or if its <c>content</c> is whitespace.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=0A625C
    // Hairs-Falsified-If: a meta tag in a template, in a comment or in the text of a script, style, textarea or title is returned as the header's content
    // Hairs-Human:        PENDING
    public static string? FindHttpEquivContent(string html, string headerName, bool trimHeader = false) =>
        FindAllHttpEquivContents(html, headerName, trimHeader).FirstOrDefault();

    /// <summary>
    /// Enumerates the <c>content</c> attribute values of all <c>&lt;meta http-equiv="..."&gt;</c>
    /// tags in <paramref name="html"/> matching <paramref name="headerName"/> (case-insensitive).
    /// One in a template or in a declarative shadow root has no effect, and is left out. So is a
    /// <c>Content-Security-Policy</c> that is not in the head (HTML §4.2.5.3).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=890231
    // Hairs-Falsified-If: a meta tag in a template, in a comment or in the text of a script, style, textarea or title is yielded as a header value, or a policy in the body is
    // Hairs-Human:        PENDING
    public static IEnumerable<string> FindAllHttpEquivContents(string html, string headerName, bool trimHeader = false)
    {
        ArgumentNullException.ThrowIfNull(headerName);

        // Most sources have no such attribute, and need no tokenizing to tell: the tokenizer lowercases
        // an attribute's name but never decodes it, so the name is there as text or not at all.
        if (html?.Contains("http-equiv", StringComparison.OrdinalIgnoreCase) != true)
            yield break;

        // A policy counts in the head only. All others, such as a refresh, count in the body as well.
        var tokens = HtmlDocumentParser.LiveTokens(html, inShadowRoots: false);
        if (string.Equals(headerName, "Content-Security-Policy", StringComparison.OrdinalIgnoreCase))
            tokens = HtmlDocumentParser.HeadTokens(tokens);

        foreach (var token in tokens)
        {
            if (token.Type != TokenType.StartTag ||
                !string.Equals(token.Name, "meta", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!token.Attributes.TryGetValue("http-equiv", out var httpEquiv))
                continue;

            var matchValue = trimHeader ? httpEquiv?.Trim() : httpEquiv;
            if (!string.Equals(matchValue, headerName, StringComparison.OrdinalIgnoreCase))
                continue;

            if (token.Attributes.TryGetValue("content", out var content) &&
                !string.IsNullOrWhiteSpace(content))
            {
                yield return content;
            }
        }
    }

    /// <summary>
    /// Returns the directive string (<c>content</c> value) of the first
    /// <c>&lt;meta http-equiv="Content-Security-Policy" content="..."&gt;</c> tag in the head of <paramref name="html"/>,
    /// or <see langword="null"/> when none is present. Does not trim the header name attribute, per CSP §8.1.1.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=0733C9
    // Hairs-Falsified-If: when a document carries two Content-Security-Policy meta tags only the first policy is returned, so the second is never enforced
    // Hairs-Human:        PENDING
    public static string? FindCspPolicyContent(string html) => FindHttpEquivContent(html, "Content-Security-Policy", trimHeader: false);

    /// <summary>
    /// Returns the <c>content</c> value of the first
    /// <c>&lt;meta http-equiv="refresh" content="..."&gt;</c> tag in <paramref name="html"/>,
    /// or <see langword="null"/> when none is present. Trims the header name attribute per HTML refresh steps.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=D23C11
    // Hairs-Falsified-If: a refresh meta spelled inside a noscript, textarea or comment is returned as the page's refresh
    // Hairs-Human:        PENDING
    public static string? FindMetaRefreshContent(string html) => FindHttpEquivContent(html, "refresh", trimHeader: true);

    /// <summary>
    /// Finds the effective document <c>color-scheme</c> value from the first valid
    /// <c>&lt;meta name="color-scheme" content="..."&gt;</c> element in the document tree.
    /// Ignores elements inside shadow trees per HTML §4.2.5.3.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=D8C583
    // Hairs-Falsified-If: a color-scheme meta whose content fails validation, such as 'dark;color:red', is returned for the root's style
    // Hairs-Human:        PENDING
    public static string? FindMetaColorScheme(DomNode root)
    {
        ArgumentNullException.ThrowIfNull(root);

        foreach (var element in root.InclusiveDescendants().OfType<DomElement>())
        {
            if (!element.HasTag("meta"))
                continue;

            var name = element.GetAttributeByQualifiedName("name");
            if (!string.Equals(name?.Trim(), "color-scheme", StringComparison.OrdinalIgnoreCase))
                continue;

            if (IsInShadowTree(element))
                continue;

            var content = element.GetAttributeByQualifiedName("content");
            if (IsValidColorSchemeValue(content))
            {
                return content!.Trim();
            }
        }

        return null;
    }

    /// <summary>
    /// Whether <paramref name="content"/> is a valid CSS <c>&lt;'color-scheme'&gt;</c> value:
    /// a whitespace-separated list of CSS identifiers (<c>normal</c>, <c>light</c>, <c>dark</c>,
    /// <c>only</c>, or a custom ident per CSS Color Adjust §2).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=08BDE9
    // Hairs-Falsified-If: a content value holding a semicolon, colon or brace, such as 'dark;color:red', is accepted
    // Hairs-Human:        PENDING
    public static bool IsValidColorSchemeValue(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        var tokens = content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0)
            return false;

        foreach (var token in tokens)
        {
            foreach (var ch in token)
            {
                if (!(char.IsLetterOrDigit(ch) || ch == '-' || ch == '_' || ch > 0x7F))
                    return false;
            }
        }

        return true;
    }

    /// <remarks>
    /// Two shapes of shadow root reach this. <see cref="DomShadowRoot"/> is the canonical one, which
    /// the HTML parser now produces for <c>&lt;template shadowrootmode&gt;</c>; the
    /// <c>#shadow-root</c> element is the synthetic sentinel a compatibility layer puts in the tree
    /// in its place. A scan rooted at the document reaches neither — a shadow root is not a child of
    /// its host — but one rooted inside a shadow tree walks up into it, and that is the case
    /// HTML §4.2.5.3 is about.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DEB753
    // Hairs-Falsified-If: a meta under a DomShadowRoot or a '#shadow-root' element reached by the scan is reported as outside any shadow tree
    // Hairs-Human:        PENDING
    private static bool IsInShadowTree(DomNode node)
    {
        for (var current = node.ParentNode; current != null; current = current.ParentNode)
        {
            if (current is DomShadowRoot)
                return true;

            if (current is DomElement el && string.Equals(el.TagName, "#shadow-root", StringComparison.Ordinal))
                return true;
        }

        return false;
    }
}
