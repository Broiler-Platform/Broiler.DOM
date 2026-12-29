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
using System.Text;

namespace Broiler.Dom.Html;

/// <summary>One discovered <c>&lt;script&gt;</c> element: its parsed (lower-cased)
/// attribute map and its raw, never-entity-decoded body text.</summary>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=7D29C4
// Hairs-Human:        PENDING
public readonly record struct HtmlScriptTag(IReadOnlyDictionary<string, string> Attributes, string RawContent);

/// <summary>
/// Locates <c>&lt;script&gt;</c> elements in HTML source text via the shared
/// <see cref="HtmlTokenizer"/>. Because <c>&lt;script&gt;</c> is a raw-text element, a
/// <c>&lt;script&gt;</c> literal inside a comment or another element's text is not
/// discovered, a <c>&gt;</c> inside a quoted attribute does not truncate the start tag,
/// and the body is taken verbatim (raw text is never entity-decoded). A script in the contents
/// of a <c>&lt;template&gt;</c> is not discovered either: it is inert, and never runs.
/// </summary>
/// <remarks>
/// Pure HTML scanning with no host, policy, or JavaScript coupling — promoted from the
/// HtmlBridge script-extraction service, which now layers CSP/nonce gating, module
/// classification, and external fetching on top of this primitive.
/// <para>
/// The scan builds no tree. Where that leaves a doubt whether a self-closing <c>&lt;title/&gt;</c>,
/// <c>&lt;style/&gt;</c> or <c>&lt;script/&gt;</c> is HTML or SVG, it is HTML to the scan, and what follows is its
/// text: a script that is missed there does less harm than one that is run although a browser only shows it.
/// For the same reason a <c>&lt;template shadowrootmode&gt;</c>, whose scripts run, counts as an inert template where
/// it is not certain that it makes a shadow root.
/// </para>
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=70FE97
// Hairs-Falsified-If: a script in the contents of a template is yielded as a document script although it never runs, or one in "<div><template shadowrootmode=open>" is not
// Hairs-Human:        PENDING
public static class HtmlScriptScanner
{
    /// <summary>
    /// Enumerates every <c>&lt;script&gt;</c> element outside of templates in document order, pairing each start
    /// tag with its raw body text. A start tag is followed by its character content and then
    /// its end tag; an unterminated final script yields its content to end-of-input (matching
    /// parser behaviour).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=CAE81D
    // Hairs-Falsified-If: a script in the contents of a template is yielded as a document script although it never runs, or one in "<div><template shadowrootmode=open>" is not
    // Hairs-Human:        PENDING
    public static IEnumerable<HtmlScriptTag> EnumerateScripts(string html)
    {
        // Without this text there is no such tag: the tokenizer lowercases a name but never decodes it.
        ArgumentNullException.ThrowIfNull(html);

        if (!html.Contains("<script", StringComparison.OrdinalIgnoreCase))
            yield break;

        HtmlToken? open = null;
        var content = new StringBuilder();

        foreach (var token in HtmlDocumentParser.LiveTokens(html, inShadowRoots: true))
        {
            if (open != null)
            {
                if (token.Type == TokenType.Character)
                {
                    content.Append(token.Data);
                    continue;
                }

                // Any non-character token (the </script> end tag) closes the current script.
                yield return new HtmlScriptTag(open.Attributes, content.ToString());
                open = null;
                content.Clear();
            }

            if (token.Type == TokenType.StartTag && string.Equals(token.Name, "script", StringComparison.OrdinalIgnoreCase))
            {
                open = token;
                content.Clear();
            }
        }

        if (open != null)
            yield return new HtmlScriptTag(open.Attributes, content.ToString());
    }
}
