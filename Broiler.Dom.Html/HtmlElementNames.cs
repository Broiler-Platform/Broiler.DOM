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
// Criteria:         3/2
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Frozen;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=0C355E
// Hairs-Falsified-If: the void set omits a void name such as img, so the parser leaves <img> open and the following content becomes its children
// Hairs-Human:        PENDING
internal static class HtmlElementNames
{
    // The void elements plus the legacy names HTML still parses and serializes as void: basefont,
    // bgsound, frame and keygen. Tree construction inserts each and immediately pops it (HTML
    // §13.2.6.4.4 for basefont and bgsound, §13.2.6.4.7 for keygen), and fragment serialization
    // emits no end tag for any of them (§13.3 "serializes as void").
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.3; IP=None; Security=High; Resources=1; Fingerprint=26AD30
    // Hairs-Falsified-If: a name that takes content, such as template or script, is in the set, so its start tag opens no element and the serializer writes it with no end tag
    // Hairs-Human:        PENDING
    internal static readonly FrozenSet<string> VoidElements = new[]
    {
        "area", "base", "basefont", "bgsound", "br", "col", "embed", "frame", "hr", "img", "input",
        "keygen", "link", "meta", "param", "source", "track", "wbr"
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Whether the parser drops a line feed right after the start tag of the HTML element <paramref name="tag"/>
    /// (HTML §13.2.6.4.7). It is there so that the text can begin on a line of its own in the source.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=Low; Resources=0; Fingerprint=1A2AB0
    // Hairs-Falsified-If: it is true for a <div> or an <xmp>, whose text keeps the line feed
    // Hairs-Human:        PENDING
    internal static bool DropsLeadingNewLine(string tag) => tag is "pre" or "listing" or "textarea";
}
