// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   11
// Annotated:        11/11
// Exempt:           0
// Human-reviewed:   0/11
// IP risk:          Low
// Security risk:    High
// Criteria:         8/6
// Resource impact:  3/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Text;

namespace Broiler.Dom.Html;

/// <summary>
/// Decodes the character references in text and in attribute values, by the rules of the character
/// reference states (HTML §13.2.5.77 to §13.2.5.84): by name (<c>&amp;nbsp;</c>) or by number
/// (<c>&amp;#160;</c>, <c>&amp;#xA0;</c>), and without a semicolon where a page may leave it out.
/// </summary>
/// <remarks>
/// <para>
/// The names are the platform's, and no table of them is here (docs/dom-ip-licensing-register.md,
/// DOM-IP-003). It knows the 252 of HTML 4 and <c>&amp;apos;</c>, where the Standard has 2,125. The others
/// stay text, such as <c>&amp;check;</c>.
/// </para>
/// <para>
/// Only a reference with a semicolon used to be decoded, by the platform as a whole. <c>&amp;copy 2026</c>
/// stood in a page as it is written, and <c>&amp;#146;</c>, the apostrophe of many old pages, became a
/// control character that no one sees.
/// </para>
/// </remarks>
// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.77; IP=Low; Security=High; Resources=3; Fingerprint=F09316
// Hairs-Falsified-If: "&copy 2026" in text stays as it is, or href="?a=1&copy=2" gets a copyright sign
// Hairs-Human:        PENDING
internal static class HtmlCharacterReferences
{
    // No name that may stand without a semicolon is longer.
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=708482
    // Hairs-Human:        PENDING
    private const int LongestNameWithoutSemicolon = 6;

    // The names met so far, as the platform decodes them, so that it is asked for each one once. Six that
    // it does not know are written out: the capital forms that the Standard takes over from old browsers.
    // So are two that it gives the characters of HTML 4, which Unicode has replaced since.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.5; IP=Low; Security=High; Resources=2; Fingerprint=CA2187
    // Hairs-Falsified-If: a page can make this grow without end, or change what a name means in another page
    // Hairs-Human:        PENDING
    private static readonly ConcurrentDictionary<string, string> Names = new(StringComparer.Ordinal)
    {
        ["AMP"] = "&",
        ["COPY"] = "\u00A9",
        ["GT"] = ">",
        ["LT"] = "<",
        ["QUOT"] = "\"",
        ["REG"] = "\u00AE",
        ["lang"] = "\u27E8",
        ["rang"] = "\u27E9",
    };

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=4B342B
    // Hairs-Human:        PENDING
    private static readonly ConcurrentDictionary<string, string>.AlternateLookup<ReadOnlySpan<char>> NamesBySpan =
        Names.GetAlternateLookup<ReadOnlySpan<char>>();

    /// <summary>
    /// What the numbers from 128 to 159 stand for: the characters of Windows-1252, and not the control
    /// characters that Unicode has there. The five that Windows-1252 does not define stay what they are.
    /// </summary>
    /// <remarks>In a class of its own, since the code page takes some milliseconds to load, and few pages need it.</remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.84; IP=None; Security=Medium; Resources=1; Fingerprint=8FED2C
    // Hairs-Falsified-If: &#128; is not the euro sign, or &#146; not the right single quotation mark
    // Hairs-Human:        PENDING
    private static class Windows1252
    {
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=19B6BE
        // Hairs-Human:        PENDING
        internal static readonly string Characters = CodePagesEncodingProvider.Instance.GetEncoding(1252)!
            .GetString([.. Enumerable.Range(0x80, 0x20).Select(static number => (byte)number)]);
    }

    /// <summary>Decodes the character references in <paramref name="value"/>.</summary>
    /// <param name="value">The text as it is written in the markup.</param>
    /// <param name="inAttribute">
    /// Whether it is an attribute's value. A name without a semicolon stays as it is there when a letter, a
    /// digit or an <c>=</c> follows: <c>?a=1&amp;copy=2</c> is an address with two parameters.
    /// </param>
    /// <param name="errors">Where to report parse errors, if anywhere.</param>
    /// <param name="offset">Where <paramref name="value"/> begins in the input, for their place.</param>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.77; IP=Low; Security=High; Resources=3; Fingerprint=0A81ED
    // Hairs-Falsified-If: "&amp;lt;" is decoded twice, or the text between two references is lost
    // Hairs-Human:        PENDING
    internal static string Decode(string value, bool inAttribute = false, HtmlParseErrorSink? errors = null, int offset = 0)
    {
        var at = value.IndexOf('&');
        if (at < 0)
            return value;

        // What a reference stands for is never longer than the reference.
        var buffer = ArrayPool<char>.Shared.Rent(value.Length);
        var written = 0;
        var copied = 0;
        while (at >= 0)
        {
            var (length, characters) = at + 1 < value.Length && value[at + 1] == '#'
                ? DecodeNumber(value, at, errors, offset)
                : DecodeName(value, at, inAttribute, errors, offset);
            if (characters is not null)
            {
                value.CopyTo(copied, buffer, written, at - copied);
                written += at - copied;
                characters.CopyTo(0, buffer, written, characters.Length);
                written += characters.Length;
                copied = at + length;
            }

            at = value.IndexOf('&', at + Math.Max(length, 1));
        }

        var decoded = copied == 0 ? value : string.Concat(buffer.AsSpan(0, written), value.AsSpan(copied));
        ArrayPool<char>.Shared.Return(buffer);
        return decoded;
    }

    /// <summary>
    /// Reads the reference by name at the ampersand at <paramref name="at"/>: the longest name that is
    /// there, which without a semicolon can be the beginning of a word (<c>&amp;notit;</c> is <c>¬it;</c>).
    /// </summary>
    /// <remarks>
    /// So a name that only the Standard knows, and that begins with one of these, is read wrongly:
    /// <c>&amp;parallel;</c> as a paragraph sign and <c>llel;</c>. There are 39 of them.
    /// </remarks>
    /// <returns>How long the reference is and what it stands for, or nothing when there is none.</returns>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.78; IP=Low; Security=High; Resources=3; Fingerprint=5BADC0
    // Hairs-Falsified-If: &apos or &chi without a semicolon is decoded, or &notin; is read as &not
    // Hairs-Human:        PENDING
    private static (int Length, string? Characters) DecodeName(string value, int at, bool inAttribute, HtmlParseErrorSink? errors, int offset)
    {
        var start = at + 1;
        var end = start;
        while (end < value.Length && char.IsAsciiLetterOrDigit(value[end]))
            end++;

        var follows = end < value.Length ? value[end] : '\0';
        if (end == start || inAttribute && follows == '=')
            return default;
        if (follows == ';' && Find(value.AsSpan(start, end - start)) is { } whole)
            return (end + 1 - at, whole);

        for (var length = Math.Min(end - start, LongestNameWithoutSemicolon); length > 0; length--)
        {
            // These are the names of HTML 4 for the characters up to U+00FF, but not the later &apos;.
            var characters = Find(value.AsSpan(start, length));
            if (characters is not [<= '\u00FF'] or "'")
                continue;
            if (inAttribute && length < end - start)
                return default;

            errors?.Report("missing-semicolon-after-character-reference",
                $"\"&{value.AsSpan(start, length)}\" has no semicolon and stands for '{characters}' all the same, as in a browser.",
                offset + at);
            return (1 + length, characters);
        }

        if (follows == ';')
        {
            errors?.Report("unknown-named-character-reference",
                $"\"&{value.AsSpan(start, end - start)};\" is no name that this parser knows and stays text; a browser knows more of them.",
                offset + at);
        }

        return default;
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.5; IP=Low; Security=High; Resources=2; Fingerprint=AFCEA2
    // Hairs-Falsified-If: a name that the platform does not know is remembered, so that a page can fill the memory
    // Hairs-Human:        PENDING
    private static string? Find(ReadOnlySpan<char> name)
    {
        if (NamesBySpan.TryGetValue(name, out var characters))
            return characters;

        var reference = $"&{name};";
        characters = WebUtility.HtmlDecode(reference);
        return characters == reference ? null : Names.GetOrAdd(name.ToString(), characters);
    }

    /// <summary>Reads the reference by number at the ampersand at <paramref name="at"/>, which a <c>#</c> follows.</summary>
    /// <returns>How long the reference is and what it stands for, or nothing when no digit is there.</returns>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.80; IP=Low; Security=High; Resources=3; Fingerprint=1DDD09
    // Hairs-Falsified-If: "&#169 2026" stays as it is, "&# 65;" is decoded, or a number with a hundred digits overflows
    // Hairs-Human:        PENDING
    private static (int Length, string? Characters) DecodeNumber(string value, int at, HtmlParseErrorSink? errors, int offset)
    {
        var end = at + 2;
        var hexadecimal = end < value.Length && value[end] is 'x' or 'X';
        if (hexadecimal)
            end++;

        var start = end;
        var number = 0;
        for (; end < value.Length && (hexadecimal ? char.IsAsciiHexDigit(value[end]) : char.IsAsciiDigit(value[end])); end++)
        {
            // One that is too large stays too large, however many digits follow.
            var digit = char.IsAsciiDigit(value[end]) ? value[end] - '0' : (value[end] | 0x20) - 'a' + 10;
            number = Math.Min(number * (hexadecimal ? 16 : 10) + digit, 0x110000);
        }

        if (end == start)
        {
            errors?.Report("absence-of-digits-in-numeric-character-reference",
                $"\"{value.AsSpan(at, end - at)}\" has no number and stays text.", offset + at);
            return default;
        }

        var characters = number switch
        {
            0 or > 0x10FFFF or >= 0xD800 and <= 0xDFFF => "\uFFFD",
            >= 0x80 and <= 0x9F => Windows1252.Characters.Substring(number - 0x80, 1),
            _ => char.ConvertFromUtf32(number),
        };

        if (end < value.Length && value[end] == ';')
            end++;
        else
            errors?.Report("missing-semicolon-after-character-reference",
                $"\"{value.AsSpan(at, end - at)}\" has no semicolon and is decoded all the same, as in a browser.", offset + at);
        if (errors is not null)
            ReportNumber(errors, value[at..end], number, characters, offset + at);
        return (end - at, characters);
    }

    // The parse errors of the numeric character reference end state.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.5.84; IP=Low; Security=Low; Resources=1; Fingerprint=CE39B7
    // Hairs-Falsified-If: a line break written as &#10; is reported
    // Hairs-Human:        PENDING
    private static void ReportNumber(HtmlParseErrorSink errors, string reference, int number, string characters, int offset)
    {
        var (code, what) = number switch
        {
            0 => ("null-character-reference", "is no character and becomes U+FFFD"),
            > 0x10FFFF => ("character-reference-outside-unicode-range", "is no character of Unicode and becomes U+FFFD"),
            >= 0xD800 and <= 0xDFFF => ("surrogate-character-reference", "is half of a character and becomes U+FFFD"),
            >= 0xFDD0 and <= 0xFDEF => ("noncharacter-character-reference", "is a code point that is no character"),
            _ when (number & 0xFFFE) == 0xFFFE => ("noncharacter-character-reference", "is a code point that is no character"),
            >= 0x80 and <= 0x9F when characters[0] != number =>
                ("control-character-reference", $"is a control character, and is read as the '{characters}' of Windows-1252, as in a browser"),
            < 0x20 and not (0x09 or 0x0A or 0x0C) or >= 0x7F and <= 0x9F => ("control-character-reference", "is a control character"),
            _ => (null, null),
        };
        if (code is not null)
            errors.Report(code, $"\"{reference}\" {what}.", offset);
    }
}
