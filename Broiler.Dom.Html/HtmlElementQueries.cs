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
// Security risk:    Medium
// Criteria:         5/0
// Resource impact:  6/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Broiler.Dom.Html;

/// <summary>
/// HTML-semantic element tree queries over the canonical DOM — the ordered
/// collections that the HTML specification defines for particular elements
/// (a table's rows, a form's listed controls). Pure tree walks with no host,
/// layout, or JavaScript coupling.
/// </summary>
/// <remarks>
/// Promoted from the HtmlBridge glue layer (its <c>CollectTableRows</c> /
/// <c>CollectFormControls</c> helpers), which now call these canonical queries.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=7B9AAC
// Hairs-Falsified-If: a form control nested in other elements of the form is missing from its controls
// Hairs-Human:        PENDING
public static class HtmlElementQueries
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=594CB2
    // Hairs-Human:        PENDING
    private static IEnumerable<DomElement> ChildElements(DomNode node) =>
        node.ChildNodes.OfType<DomElement>();

    /// <summary>
    /// Collects a table's <c>&lt;tr&gt;</c> elements in <c>HTMLTableElement.rows</c> order:
    /// (1) rows inside <c>&lt;thead&gt;</c>, (2) direct <c>&lt;tr&gt;</c> children and rows
    /// inside <c>&lt;tbody&gt;</c> in tree order, then (3) rows inside <c>&lt;tfoot&gt;</c>.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.9.1; IP=Low; Security=Medium; Resources=3; Fingerprint=5D2459
    // Hairs-Falsified-If: a <tr> inside a <tfoot> that precedes the <tbody> is listed ahead of the tbody's rows
    // Hairs-Human:        PENDING
    public static List<DomElement> CollectTableRows(DomElement table)
    {
        var rows = new List<DomElement>();
        AddRowsOf("thead");
        AddRowsOf("tbody", withDirectRows: true);
        AddRowsOf("tfoot");
        return rows;

        void AddRowsOf(string section, bool withDirectRows = false)
        {
            foreach (var child in ChildElements(table))
            {
                if (HasTag(child, section))
                    rows.AddRange(ChildElements(child).Where(static row => HasTag(row, "tr")));
                else if (withDirectRows && HasTag(child, "tr"))
                    rows.Add(child);
            }
        }

        static bool HasTag(DomElement element, string tag) =>
            string.Equals(element.TagName, tag, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Collects the form control elements (<c>input</c>, <c>select</c>, <c>textarea</c>,
    /// <c>button</c>) in a form's subtree, in document order.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=6A4118
    // Hairs-Falsified-If: an input inside a nested div is listed after a select that follows that div in document order
    // Hairs-Human:        PENDING
    public static List<DomElement> CollectFormControls(DomElement form) =>
        form.Descendants().OfType<DomElement>()
            .Where(static element => element.TagName.ToLowerInvariant() is "input" or "select" or "textarea" or "button")
            .ToList();

    /// <summary>
    /// The filled fraction (0..1) of a <c>&lt;progress&gt;</c> or <c>&lt;meter&gt;</c> element,
    /// from its <c>value</c>/<c>max</c> (and, for <c>meter</c>, <c>min</c>) content attributes.
    /// <c>min</c> defaults to 0 and <c>max</c> to 1; a <c>max</c> at or below <c>min</c> is
    /// treated as <c>min + 1</c>, and the result is clamped to the range. Range arithmetic that
    /// overflows the double range, which only extreme finite attributes reach, gives 0.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=DB4988
    // Hairs-Falsified-If: a value, min or max spelled NaN or Infinity yields NaN instead of a ratio clamped to 0..1
    // Hairs-Human:        PENDING
    public static double ResolveProgressLikeValueRatio(DomElement element, string tag)
    {
        var min = tag == "meter" ? ReadNumericAttribute(element, "min", 0) : 0;
        var max = ReadNumericAttribute(element, "max", 1);
        if (max <= min)
            max = min + 1;

        var value = ReadNumericAttribute(element, "value", min);
        var ratio = (value - min) / (max - min);
        return double.IsNaN(ratio) ? 0 : Math.Clamp(ratio, 0, 1);
    }

    /// <summary>
    /// Reads a numeric content attribute, returning <paramref name="fallback"/> when the
    /// attribute is absent, blank, or not a finite number. <c>NaN</c>, <c>Infinity</c> and a
    /// literal too large for a double are not valid floating-point numbers in HTML
    /// (§2.3.4.3), so they take the fallback too.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=8FDD78
    // Hairs-Falsified-If: an attribute value that is not a valid floating-point number, such as NaN or Infinity, is returned as a number instead of the fallback
    // Hairs-Human:        PENDING
    public static double ReadNumericAttribute(DomElement element, string attributeName, double fallback)
    {
        if (element.TryGetAttributeByQualifiedName(attributeName, out var raw))
        {
            return !string.IsNullOrWhiteSpace(raw)
                   && double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
                   && double.IsFinite(parsed)
                ? parsed
                : fallback;
        }

        return fallback;
    }
}
