// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           0
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    High
// Criteria:         6/4
// Resource impact:  1/10 max
// Unverified:       6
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

    /// <summary>
    /// The name of an element or attribute as the Standard puts it in lower case ("ASCII lowercase"): the letters
    /// A to Z change, and nothing else.
    /// </summary>
    /// <remarks>
    /// <see cref="string.ToLowerInvariant"/> also makes a k of U+212A KELVIN SIGN, and so an onclick or a link of
    /// a name that means nothing to a browser. The kernel does the same for the names that a script gives, with a
    /// method of its own: its internals are not visible here.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=None; Security=High; Resources=1; Fingerprint=7E8B5E
    // Hairs-Falsified-If: a letter outside ASCII changes, such as U+212A KELVIN SIGN or U+00C9
    // Hairs-Human:        PENDING
    internal static string ToLower(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name.AsSpan().ContainsAnyInRange('A', 'Z')
            ? string.Create(name.Length, name, static (lowered, name) => ToLower(name, lowered))
            : name;
    }

    /// <inheritdoc cref="ToLower(string)"/>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5; IP=None; Security=High; Resources=1; Fingerprint=88E7E3
    // Hairs-Falsified-If: a letter outside ASCII changes, such as U+212A KELVIN SIGN or U+00C9
    // Hairs-Human:        PENDING
    internal static void ToLower(ReadOnlySpan<char> name, Span<char> lowered)
    {
        for (var i = 0; i < name.Length; i++)
            lowered[i] = char.IsAsciiLetterUpper(name[i]) ? (char)(name[i] + ('a' - 'A')) : name[i];
    }

    /// <summary>Whether the qualified name of <paramref name="element"/> is <paramref name="tag"/> in any case, whatever its namespace.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=ADFDC2
    // Hairs-Falsified-If: an element whose name was given in upper case, such as INPUT, does not have the tag input
    // Hairs-Human:        PENDING
    internal static bool HasTag(this DomElement element, string tag) =>
        string.Equals(element.TagName, tag, StringComparison.OrdinalIgnoreCase);
}
