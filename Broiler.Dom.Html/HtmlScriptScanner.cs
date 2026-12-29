// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    High
// Criteria:         2/2
// Resource impact:  4/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.Dom.Html;

/// <summary>One discovered <c>&lt;script&gt;</c> element: its parsed (lower-cased)
/// attribute map and its text, which is the code that a browser runs. That of an HTML script is the
/// raw, never-entity-decoded source. In SVG a script is markup like any other element.</summary>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=7D29C4
// Hairs-Human:        PENDING
public readonly record struct HtmlScriptTag(IReadOnlyDictionary<string, string> Attributes, string RawContent);

/// <summary>
/// Locates the <c>&lt;script&gt;</c> elements in HTML source text that a browser runs while it
/// loads the page. A <c>&lt;script&gt;</c> literal inside a comment, an attribute or another
/// element's text is not discovered, nor is a script in the contents of a <c>&lt;template&gt;</c>:
/// it is inert, and never runs. The body of an HTML script is taken verbatim (raw text is never
/// entity-decoded).
/// </summary>
/// <remarks>
/// Pure HTML scanning with no host, policy, or JavaScript coupling — promoted from the
/// HtmlBridge script-extraction service, which now layers CSP/nonce gating, module
/// classification, and external fetching on top of this primitive.
/// <para>
/// The scan parses the source as <see cref="HtmlDocumentParser"/> does, with declarative shadow roots. The tags alone
/// do not say what is a script and what is only text, in an SVG above all.
/// </para>
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=70FE97
// Hairs-Falsified-If: a script in the contents of a template is yielded as a document script although it never runs, or one in "<div><template shadowrootmode=open>" is not, or the script in "<svg><style><a title='</style><script>f()</script>'>" is yielded
// Hairs-Human:        PENDING
public static class HtmlScriptScanner
{
    /// <summary>
    /// Enumerates every <c>&lt;script&gt;</c> element outside of templates in the order of their end
    /// tags, which is the order in which a browser runs them, pairing each start tag with its body
    /// text. An unterminated final script yields its content to end-of-input (matching
    /// parser behaviour), but one in SVG does not.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=CF20BF
    // Hairs-Falsified-If: a script in the contents of a template is yielded as a document script although it never runs, or one in "<div><template shadowrootmode=open>" is not, or the script in "<svg><style><a title='</style><script>f()</script>'>" is yielded
    // Hairs-Human:        PENDING
    public static IEnumerable<HtmlScriptTag> EnumerateScripts(string html)
    {
        // Without this text there is no such tag: the tokenizer lowercases a name but never decodes it.
        ArgumentNullException.ThrowIfNull(html);

        if (!html.Contains("<script", StringComparison.OrdinalIgnoreCase))
            yield break;

        foreach (var (startTag, text) in HtmlDocumentParser.LiveElements(html, "script", HtmlDocumentParser.LiveScope.DocumentAndShadowRoots))
            yield return new HtmlScriptTag(startTag.Attributes, text);
    }
}
