// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           3
// Human-reviewed:   0/4
// IP risk:          None
// Security risk:    High
// Criteria:         5/5
// Resource impact:  2/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.Dom;

/// <summary>
/// Lower-cases and compares the names of elements and attributes as the HTML and DOM Standards do: by their
/// ASCII letters (Infra §4.7, "ASCII lowercase" and "ASCII case-insensitive"). No other letter has a case in a
/// name, so <c>É</c> and <c>é</c> are two names.
/// </summary>
/// <remarks>
/// <para>
/// Names used to be lower-cased with <see cref="string.ToLowerInvariant"/>. That turns U+212A KELVIN SIGN into
/// an ASCII <c>k</c>, so <c>onclic</c> followed by that sign, an unknown attribute in a browser, became an event
/// handler here, and a filter that had looked at the markup before had seen nothing to remove.
/// </para>
/// <para>
/// Public so that the HTML library and bridge/host consumers fold names the same way instead of lower-casing
/// them on their own. A comparison with a name that is known to be ASCII does not need it:
/// <see cref="StringComparison.OrdinalIgnoreCase"/> takes no other letter for an ASCII one.
/// </para>
/// </remarks>
// Hairs-AI:           Origin=AI; Spec=WHATWG-INFRA s4.7; IP=None; Security=High; Resources=2; Fingerprint=14289E
// Hairs-Falsified-If: two names are equal here and differ in ASCII lowercase, or the other way round
// Hairs-Human:        PENDING
public sealed class DomNameComparer : IEqualityComparer<string>
{
    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=E85CC3
    // Hairs-Human:        PENDING
    private DomNameComparer()
    {
    }

    /// <summary>Takes two names for one when they differ in the case of ASCII letters and in nothing else.</summary>
    public static DomNameComparer AsciiIgnoreCase { get; } = new();

    /// <summary>
    /// <paramref name="name"/> with its ASCII letters in lower case: the same string when they already are.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-INFRA s4.7; IP=None; Security=High; Resources=2; Fingerprint=C733AF
    // Hairs-Falsified-If: a name holding U+212A KELVIN SIGN, such as onclic followed by that sign, comes back as onclick
    // Hairs-Human:        PENDING
    public static string ToAsciiLower(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        // Looking an attribute up must not allocate, and ContainsAnyInRange boxes its bounds until the JIT
        // has optimized it.
        var first = 0;
        while (first < name.Length && !char.IsAsciiLetterUpper(name[first]))
            first++;
        if (first == name.Length)
            return name;

        return string.Create(name.Length, name, static (lowered, original) =>
        {
            for (var i = 0; i < lowered.Length; i++)
                lowered[i] = ToAsciiLower(original[i]);
        });
    }

    /// <summary><paramref name="c"/> in lower case when it is an ASCII letter, and as it is otherwise.</summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-INFRA s4.7; IP=None; Security=High; Resources=0; Fingerprint=1A5ADC
    // Hairs-Falsified-If: any character other than A to Z is changed, such as U+00C9 to U+00E9 or an at sign to a backtick
    // Hairs-Human:        PENDING
    public static char ToAsciiLower(char c) => char.IsAsciiLetterUpper(c) ? (char)(c + 0x20) : c;

    /// <inheritdoc/>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-INFRA s4.7; IP=None; Security=High; Resources=1; Fingerprint=5CE8CF
    // Hairs-Falsified-If: U+00C9 and U+00E9 are equal, so the second of two attributes with those names is dropped as a duplicate
    // Hairs-Human:        PENDING
    public bool Equals(string? x, string? y)
    {
        if (ReferenceEquals(x, y))
            return true;
        if (x is null || y is null || x.Length != y.Length)
            return false;

        for (var i = 0; i < x.Length; i++)
        {
            if (ToAsciiLower(x[i]) != ToAsciiLower(y[i]))
                return false;
        }

        return true;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The hash of the lower-cased name itself. <see cref="StringComparer.OrdinalIgnoreCase"/> has one hash for
    /// every spelling of a name in <c>É</c> and <c>é</c>. Those are different names here, so a tag full of them
    /// would have all of its attributes in one bucket and take time quadratic in its length.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=2; Fingerprint=2E69C1
    // Hairs-Falsified-If: names that differ only in the case of a letter outside ASCII share a hash, or two equal names do not
    // Hairs-Human:        PENDING
    public int GetHashCode(string name) => ToAsciiLower(name).GetHashCode();
}
