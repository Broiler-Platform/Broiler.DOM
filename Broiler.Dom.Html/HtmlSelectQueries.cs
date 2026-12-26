// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   13
// Annotated:        13/13
// Exempt:           0
// Human-reviewed:   0/13
// IP risk:          Low
// Security risk:    Medium
// Criteria:         12/0
// Resource impact:  5/10 max
// Unverified:       13
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Broiler.Dom.Html;

/// <summary>
/// HTML-semantic select and option operations (HTMLSelectElement and HTMLOptionElement).
/// Stateless option collection, whitespace collapsing, option/select value resolution,
/// and option addition algorithms with no host or JavaScript engine dependencies.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=C3D56A
// Hairs-Falsified-If: the value reported for a select comes from an option other than the one at its resolved selected index
// Hairs-Human:        PENDING
public static class HtmlSelectQueries
{
    // -------- Option Collection --------

    /// <summary>
    /// Collects all descendant &lt;option&gt; elements of <paramref name="select"/> in tree order,
    /// recursing into containers such as &lt;optgroup&gt;.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=667571
    // Hairs-Falsified-If: an option inside an optgroup is missing from the returned list, or an option nested inside another option is in it
    // Hairs-Human:        PENDING
    public static IReadOnlyList<DomElement> GetOptions(DomElement select)
    {
        ArgumentNullException.ThrowIfNull(select);
        
        var options = new List<DomElement>();
        for (var node = select.FirstChild; node is not null;)
        {
            if (node is DomElement element && string.Equals(element.TagName, "option", StringComparison.OrdinalIgnoreCase))
            {
                // Not looked into: an option inside this one is part of it, not an option of the select.
                options.Add(element);
            }
            else if (node.FirstChild is { } child)
            {
                node = child;
                continue;
            }

            while (node.NextSibling is null && !ReferenceEquals(node.ParentNode, select))
                node = node.ParentNode!;

            node = node.NextSibling;
        }

        return options;
    }

    /// <summary>
    /// Returns whether <paramref name="element"/> is an HTML option element:
    /// local name "option" in the HTML namespace (or default namespace).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BDF95D
    // Hairs-Falsified-If: an SVG or MathML element whose local name is option is reported as an HTML option
    // Hairs-Human:        PENDING
    public static bool IsHtmlOption(DomElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return string.Equals(element.LocalName, "option", StringComparison.Ordinal) &&
               element.NamespaceUri == DomNamespaces.Html;
    }

    // -------- Option Text and Value --------

    /// <summary>
    /// Resolves an option's text per HTML §4.10.10: descendant text nodes in tree order,
    /// skipping descendant &lt;script&gt; elements and shadow trees, with ASCII whitespace
    /// stripped from both ends and internal runs collapsed to a single space.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.10.10; IP=Low; Security=Medium; Resources=5; Fingerprint=0B9B73
    // Hairs-Falsified-If: leading or trailing ASCII whitespace survives, or a run of inner whitespace is not collapsed to one space
    // Hairs-Human:        PENDING
    public static string GetOptionText(DomElement option)
    {
        ArgumentNullException.ThrowIfNull(option);
        var builder = new StringBuilder();
        AppendNonScriptText(option, builder);
        var raw = builder.ToString();

        var text = new StringBuilder(raw.Length);
        var pendingSpace = false;
        foreach (var c in raw)
        {
            if (c is '\t' or '\n' or '\f' or '\r' or ' ')
            {
                pendingSpace = text.Length > 0;
                continue;
            }

            if (pendingSpace)
                text.Append(' ');
            pendingSpace = false;
            text.Append(c);
        }

        return text.ToString();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=F49060
    // Hairs-Falsified-If: text inside a script element nested in the option is included in the option's text
    // Hairs-Human:        PENDING
    private static void AppendNonScriptText(DomNode node, StringBuilder text)
    {
        DomElement? skipped = null;
        foreach (var descendant in node.Descendants())
        {
            if (skipped?.Contains(descendant) == true)
                continue;

            if (descendant is DomText textNode)
            {
                text.Append(textNode.Data);
            }
            else if (descendant is DomElement element &&
                     (IsHtmlOrSvgScript(element) ||
                      string.Equals(element.TagName, "#shadow-root", StringComparison.Ordinal)))
            {
                skipped = element;
            }
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C8967F
    // Hairs-Falsified-If: an SVG script element is not recognised, so its text joins the option's text
    // Hairs-Human:        PENDING
    private static bool IsHtmlOrSvgScript(DomElement element) =>
        string.Equals(element.LocalName, "script", StringComparison.Ordinal) &&
        element.NamespaceUri is DomNamespaces.Html or DomNamespaces.Svg;

    /// <summary>
    /// Resolves an option's effective value: the "value" content attribute if present,
    /// falling back to <see cref="GetOptionText"/>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=E7D4C9
    // Hairs-Falsified-If: an option with an empty value attribute reports its text instead of the empty string
    // Hairs-Human:        PENDING
    public static string GetOptionValue(DomElement option)
    {
        ArgumentNullException.ThrowIfNull(option);
        if (option.TryGetAttributeByQualifiedName("value", out var attrValue))
            return attrValue;
        return GetOptionText(option);
    }

    // -------- Selection and Value Resolution --------

    /// <summary>
    /// Resolves the selected index of <paramref name="select"/>:
    /// <paramref name="dirtyIndex"/> if valid, otherwise the first option marked "selected"
    /// or <paramref name="isDefaultSelected"/>, otherwise 0 (or -1 if no options exist).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=6BC4A7
    // Hairs-Falsified-If: a single select with the selected attribute on two options resolves to the first of them, where the later one is the selected option
    // Hairs-Human:        PENDING
    public static int ResolveSelectedIndex(
        DomElement select,
        int? dirtyIndex = null,
        Func<DomElement, bool>? isDefaultSelected = null)
    {
        ArgumentNullException.ThrowIfNull(select);
        return ResolveSelectedIndex(GetOptions(select), dirtyIndex, isDefaultSelected);
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=2; Fingerprint=804F2A
    // Hairs-Human:        PENDING
    private static int ResolveSelectedIndex(
        IReadOnlyList<DomElement> options,
        int? dirtyIndex,
        Func<DomElement, bool>? isDefaultSelected)
    {
        if (options.Count == 0)
            return -1;

        if (dirtyIndex.HasValue)
            return dirtyIndex.Value >= 0 && dirtyIndex.Value < options.Count ? dirtyIndex.Value : -1;

        for (var index = 0; index < options.Count; index++)
        {
            var option = options[index];
            if (option.HasAttributeByQualifiedName("selected") || (isDefaultSelected?.Invoke(option) == true))
                return index;
        }

        return 0;
    }

    /// <summary>
    /// Resolves the current string value of <paramref name="select"/> based on its selected index.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=DC0704
    // Hairs-Falsified-If: an override that returns null makes the select's value empty instead of falling back to the option's own value
    // Hairs-Human:        PENDING
    public static string ResolveSelectValue(
        DomElement select,
        int? dirtyIndex = null,
        Func<DomElement, bool>? isDefaultSelected = null,
        Func<DomElement, string?>? getOptionValueOverride = null)
    {
        ArgumentNullException.ThrowIfNull(select);
        var options = GetOptions(select);
        var selectedIndex = ResolveSelectedIndex(options, dirtyIndex, isDefaultSelected);
        if (selectedIndex < 0)
            return string.Empty;

        var option = options[selectedIndex];
        if (getOptionValueOverride != null && getOptionValueOverride(option) is { } overridden)
            return overridden;

        return GetOptionValue(option);
    }

    /// <summary>
    /// Finds the 0-based index of the first option whose value matches <paramref name="value"/>,
    /// or -1 if no option matches.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=342F4F
    // Hairs-Falsified-If: a value that matches an option only when compared case-insensitively returns that option's index
    // Hairs-Human:        PENDING
    public static int FindOptionIndexByValue(
        DomElement select,
        string value,
        Func<DomElement, string?>? getOptionValueOverride = null)
    {
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(value);
        var options = GetOptions(select);
        for (var index = 0; index < options.Count; index++)
        {
            var option = options[index];
            var optionValue = getOptionValueOverride != null && getOptionValueOverride(option) is { } overridden
                ? overridden
                : GetOptionValue(option);

            if (string.Equals(optionValue, value, StringComparison.Ordinal))
                return index;
        }

        return -1;
    }

    // -------- Option Addition & Attributes --------

    /// <summary>
    /// Adds <paramref name="option"/> to <paramref name="select"/> before <paramref name="reference"/>,
    /// or appends to <paramref name="select"/> if <paramref name="reference"/> is null or not a child.
    /// Detaches <paramref name="option"/> from its previous parent first.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=B9ABC6
    // Hairs-Falsified-If: adding an option that is an ancestor of the select detaches it from its parent before the insert throws
    // Hairs-Human:        PENDING
    public static void AddOption(DomElement select, DomElement option, DomElement? reference = null)
    {
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(option);

        option.Remove();
        if (reference != null && ReferenceEquals(reference.ParentElement, select))
            select.InsertBefore(option, reference);
        else
            select.AppendChild(option);
    }

    /// <summary>
    /// Reads the positive integer value of the "size" attribute on <paramref name="select"/>,
    /// or 0 if missing or invalid.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F0A274
    // Hairs-Falsified-If: a size attribute of zero or a negative number is returned as the select's size
    // Hairs-Human:        PENDING
    public static int GetSize(DomElement select)
    {
        ArgumentNullException.ThrowIfNull(select);
        if (select.TryGetAttributeByQualifiedName("size", out var rawSize) &&
            int.TryParse(rawSize, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedSize) &&
            parsedSize > 0)
        {
            return parsedSize;
        }

        return 0;
    }
}
