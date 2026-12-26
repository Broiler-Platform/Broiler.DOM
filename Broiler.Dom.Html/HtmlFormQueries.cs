// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   18
// Annotated:        18/18
// Exempt:           0
// Human-reviewed:   0/18
// IP risk:          Low
// Security risk:    Medium
// Criteria:         16/0
// Resource impact:  6/10 max
// Unverified:       18
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Broiler.Dom.Html;

/// <summary>
/// Queries over HTML form controls and form ownership per HTML §4.10.
/// Includes form owner resolution, form controls collection, radio group discovery,
/// control disablement checks, and default value/checked reflection.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=F43CA9
// Hairs-Falsified-If: a control whose form attribute names another form's id is listed among this form's controls
// Hairs-Human:        PENDING
public static class HtmlFormQueries
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=40C669
    // Hairs-Falsified-If: a button, output or object element is missing from the set and so is left out of its form's controls
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> ListedControlTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "button", "fieldset", "input", "object", "output", "select", "textarea"
    };

    // The keywords of the input element's type attribute (HTML §4.10.5), each naming one state.
    // Matched with OrdinalIgnoreCase, which folds ASCII letters only against these all-ASCII
    // keywords: the KELVIN SIGN in "chec\u212Abox" does not match, where ToLowerInvariant would fold
    // it to k.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.10.5; IP=None; Security=Medium; Resources=0; Fingerprint=45D708
    // Hairs-Falsified-If: a keyword such as datetime-local or image is missing, so an input of that type is reported as text
    // Hairs-Human:        PENDING
    private static readonly FrozenSet<string> InputTypeKeywords = new[]
    {
        "hidden", "text", "search", "tel", "url", "email", "password", "date", "month", "week", "time",
        "datetime-local", "number", "range", "color", "checkbox", "radio", "file", "submit", "image",
        "reset", "button",
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The state of <paramref name="input"/>'s <c>type</c> attribute, as its lowercase keyword
    /// (HTML §4.10.5): the keyword the attribute matches ASCII case-insensitively, or
    /// <c>"text"</c>, the missing value default and the invalid value default. This is what the
    /// <c>type</c> IDL attribute returns.
    /// </summary>
    /// <remarks>
    /// The value is not trimmed: <c>type=" checkbox "</c> is invalid and so a text field, as the
    /// user-agent sheet's <c>input[type="checkbox"]</c> selector also reads it. The element's own
    /// name is not checked; the attribute is read the same way on any element.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.10.5; IP=Low; Security=Medium; Resources=1; Fingerprint=DCD9A9
    // Hairs-Falsified-If: an input with type="Submit" is reported as text, or one with type="foo" or no type as anything but text
    // Hairs-Human:        PENDING
    public static string GetInputType(DomElement input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.GetAttributeByQualifiedName("type") is { } type && InputTypeKeywords.TryGetValue(type, out var keyword)
            ? keyword
            : "text";
    }

    /// <summary>
    /// Checks whether <paramref name="element"/> is a listed form-associated control (HTML §4.10.1.1:
    /// <c>button</c>, <c>fieldset</c>, <c>input</c>, <c>object</c>, <c>output</c>, <c>select</c>, <c>textarea</c>).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2749C2
    // Hairs-Falsified-If: a select or textarea whose tag name is upper case is not reported as a listed control
    // Hairs-Human:        PENDING
    public static bool IsListedFormControl(DomElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return ListedControlTags.Contains(element.TagName);
    }

    /// <summary>
    /// Checks whether <paramref name="element"/> is an <c>&lt;input type="radio"&gt;</c>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=0E7DB8
    // Hairs-Falsified-If: an input whose type attribute is 'RADIO' in upper case is not reported as a radio
    // Hairs-Human:        PENDING
    public static bool IsRadioInput(DomElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return string.Equals(element.TagName, "input", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(element.GetAttributeByQualifiedName("type"), "radio", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Checks whether <paramref name="element"/> is an <c>&lt;input type="checkbox"&gt;</c>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=7A1FF9
    // Hairs-Falsified-If: an input whose type attribute is 'CHECKBOX' in upper case is not reported as a checkbox
    // Hairs-Human:        PENDING
    public static bool IsCheckboxInput(DomElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return string.Equals(element.TagName, "input", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(element.GetAttributeByQualifiedName("type"), "checkbox", StringComparison.OrdinalIgnoreCase);
    }

    // The form that the parser gave a control outside of it: in "<table><form><tr><td><input>" the form is
    // empty, and the input still belongs to it. The second table has those forms, for a quick answer.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=None; Security=Medium; Resources=2; Fingerprint=7F23B2
    // Hairs-Falsified-If: a control keeps its document alive, or an owner shows for a control of another parse
    // Hairs-Human:        PENDING
    private static readonly ConditionalWeakTable<DomElement, ParserFormOwner> ParserFormOwners = new();
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=34725A
    // Hairs-Human:        PENDING
    private static readonly ConditionalWeakTable<DomElement, object> FormsWithOutsideControls = new();

    /// <param name="Form">The form that was open in the markup.</param>
    /// <param name="Around">The nearest form that the control was in, if there was one.</param>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=04BB1C
    // Hairs-Human:        PENDING
    private sealed record ParserFormOwner(DomElement Form, DomElement? Around);

    /// <summary>
    /// Associates a control with the form that is open in the markup, as the parser does for each control
    /// it creates (HTML §13.2.6.1, "create an element for the token"). Only a control outside of the form
    /// needs to be remembered. Its <c>form</c> attribute, if it has one, counts first all the same.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.1; IP=Low; Security=Medium; Resources=3; Fingerprint=5B493D
    // Hairs-Falsified-If: a control whose form attribute names another form is given the one that is open in the markup
    // Hairs-Human:        PENDING
    internal static void SetParserFormOwner(DomElement control, DomElement form)
    {
        var around = GetFormAround(control);
        if (ReferenceEquals(around, form))
            return;

        ParserFormOwners.AddOrUpdate(control, new ParserFormOwner(form, around));
        FormsWithOutsideControls.AddOrUpdate(form, form);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=F94C0E
    // Hairs-Falsified-If: a form that the control is in, but not as a child, is not found
    // Hairs-Human:        PENDING
    private static DomElement? GetFormAround(DomElement control)
    {
        for (var ancestor = control.ParentElement; ancestor != null; ancestor = ancestor.ParentElement)
        {
            if (string.Equals(ancestor.TagName, "form", StringComparison.OrdinalIgnoreCase))
                return ancestor;
        }

        return null;
    }

    /// <summary>
    /// Finds the form owner of <paramref name="control"/> per HTML §4.10.18.3.
    /// Checks the <c>form</c> content attribute first (resolving against document/tree ID), then the form
    /// that the parser associated the control with, falling back to the nearest ancestor
    /// <c>&lt;form&gt;</c> element.
    /// </summary>
    /// <remarks>
    /// The parser's form counts while both are in one tree, and no other form is around the control than
    /// the one that was there then: one that a script moves into another form belongs to that. The
    /// Standard gives up the parser's form as soon as a control is moved at all, which is not seen here.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=9A7D7E
    // Hairs-Falsified-If: a disconnected control that carries a form attribute and sits inside a form gets no owner instead of that ancestor form
    // Hairs-Human:        PENDING
    public static DomElement? GetFormOwner(DomElement control)
    {
        ArgumentNullException.ThrowIfNull(control);

        var formId = control.GetAttributeByQualifiedName("form");
        if (!string.IsNullOrEmpty(formId))
        {
            var root = control.GetRootNode();
            if (root is DomDocument doc)
            {
                var candidate = doc.GetElementById(formId);
                return candidate is not null && string.Equals(candidate.TagName, "form", StringComparison.OrdinalIgnoreCase)
                    ? candidate
                    : null;
            }

            foreach (var el in root.InclusiveDescendants().OfType<DomElement>())
            {
                if (string.Equals(el.TagName, "form", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(el.Id, formId, StringComparison.Ordinal))
                {
                    return el;
                }
            }

            return null;
        }

        var around = GetFormAround(control);
        return ParserFormOwners.TryGetValue(control, out var owner) && ReferenceEquals(owner.Around, around) &&
            ReferenceEquals(owner.Form.GetRootNode(), control.GetRootNode())
            ? owner.Form
            : around;
    }

    /// <summary>
    /// Collects all listed elements associated with <paramref name="form"/> in tree order (HTML §4.10.3).
    /// Includes descendants belonging to the form, external elements referencing this form by id, and those
    /// the parser associated with it from outside.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=878D98
    // Hairs-Falsified-If: a listed control outside the form that names it through its form attribute is left out of the returned list
    // Hairs-Human:        PENDING
    public static List<DomElement> GetFormElements(DomElement form, Func<DomElement, bool>? isCustomFormAssociated = null)
    {
        ArgumentNullException.ThrowIfNull(form);

        // Only a form with an id can own a control outside of it, through the control's form attribute, or
        // one that the parser gave such a control.
        var scope = string.IsNullOrEmpty(form.Id) && !FormsWithOutsideControls.TryGetValue(form, out _) ? form : form.GetRootNode();
        var controls = new List<DomElement>();

        foreach (var element in scope.InclusiveDescendants().OfType<DomElement>())
        {
            if (IsListedFormControl(element) || (isCustomFormAssociated?.Invoke(element) ?? false))
            {
                if (ReferenceEquals(GetFormOwner(element), form))
                    controls.Add(element);
            }
        }

        return controls;
    }

    /// <summary>
    /// Collects all radio buttons in the same radio group as <paramref name="radio"/> in tree order (HTML §4.10.5.1.16).
    /// Members of a radio group share the same non-empty name attribute and the same form owner
    /// (or both have no form owner within the same root tree).
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s4.10.5.1.16; IP=Low; Security=Medium; Resources=6; Fingerprint=4EA74A
    // Hairs-Falsified-If: a radio with the same name but a different form owner is returned as part of the group
    // Hairs-Human:        PENDING
    public static List<DomElement> GetRadioGroupElements(DomElement radio)
    {
        ArgumentNullException.ThrowIfNull(radio);
        if (!IsRadioInput(radio))
            return [radio];

        var name = radio.GetAttributeByQualifiedName("name");
        if (string.IsNullOrEmpty(name))
            return [radio];

        var formOwner = GetFormOwner(radio);
        var root = radio.GetRootNode();
        var group = new List<DomElement>();

        foreach (var element in root.InclusiveDescendants().OfType<DomElement>())
        {
            if (IsRadioInput(element) &&
                string.Equals(element.GetAttributeByQualifiedName("name"), name, StringComparison.Ordinal) &&
                ReferenceEquals(GetFormOwner(element), formOwner))
            {
                group.Add(element);
            }
        }

        return group;
    }

    /// <summary>
    /// Checks whether <paramref name="control"/> is disabled by its own <c>disabled</c> attribute
    /// or by an ancestor <c>&lt;fieldset disabled&gt;</c> (HTML §4.10.15).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=124E11
    // Hairs-Falsified-If: an input inside a span within the first legend of a disabled fieldset is reported disabled
    // Hairs-Human:        PENDING
    public static bool IsFormControlDisabled(DomElement control)
    {
        ArgumentNullException.ThrowIfNull(control);
        if (control.HasAttributeByQualifiedName("disabled"))
            return true;

        for (var ancestor = control.ParentElement; ancestor != null; ancestor = ancestor.ParentElement)
        {
            if (string.Equals(ancestor.TagName, "fieldset", StringComparison.OrdinalIgnoreCase) &&
                ancestor.HasAttributeByQualifiedName("disabled"))
            {
                // Elements inside the first <legend> child of a fieldset are not disabled by that fieldset.
                if (control.ParentElement is DomElement parent &&
                    string.Equals(parent.TagName, "legend", StringComparison.OrdinalIgnoreCase) &&
                    ReferenceEquals(parent.ParentElement, ancestor) &&
                    ReferenceEquals(ancestor.FirstElementChild, parent))
                {
                    continue;
                }

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the default value of <paramref name="control"/>: child text content for <c>&lt;textarea&gt;</c>,
    /// or the <c>value</c> content attribute for other controls (HTML §4.10.11, §4.10.5.1.1).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=AD3643
    // Hairs-Falsified-If: a textarea's default value includes text from a nested element or a comment rather than only its direct text children
    // Hairs-Human:        PENDING
    public static string GetDefaultValue(DomElement control)
    {
        ArgumentNullException.ThrowIfNull(control);
        if (string.Equals(control.TagName, "textarea", StringComparison.OrdinalIgnoreCase))
        {
            var sb = new System.Text.StringBuilder();
            foreach (var child in control.ChildNodes)
            {
                if (child is DomText text)
                    sb.Append(text.Data);
            }
            return sb.ToString();
        }

        return control.GetAttributeByQualifiedName("value") ?? string.Empty;
    }

    /// <summary>
    /// Gets the default checked state of <paramref name="control"/> (whether it carries a <c>checked</c> content attribute).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B264C2
    // Hairs-Falsified-If: an input whose checked attribute is present but empty reports unchecked by default
    // Hairs-Human:        PENDING
    public static bool GetDefaultChecked(DomElement control)
    {
        ArgumentNullException.ThrowIfNull(control);
        return control.HasAttributeByQualifiedName("checked");
    }
}
