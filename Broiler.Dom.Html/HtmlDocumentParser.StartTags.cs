// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   19
// Annotated:        19/19
// Exempt:           0
// Human-reviewed:   0/19
// IP risk:          Low
// Security risk:    High
// Criteria:         18/18
// Resource impact:  3/10 max
// Unverified:       19
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=CA4D8F
// Hairs-Falsified-If: an element whose end tag HTML allows a page to leave out, such as a cell, a list item or an option, goes into the one before it
// Hairs-Human:        PENDING
public sealed partial class HtmlDocumentParser
{
    /// <summary>
    /// The start tags that end an open paragraph (HTML §13.2.6.4.7). A <c>&lt;table&gt;</c> does so only
    /// outside quirks mode.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=None; Security=High; Resources=1; Fingerprint=B98351
    // Hairs-Falsified-If: a <div> or <table> start tag with a <p> open in button scope nests inside the paragraph instead of closing it
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> ParagraphClosers = new(StringComparer.Ordinal)
    {
        "address", "article", "aside", "blockquote", "center", "dd", "details", "dialog", "dir", "div", "dl",
        "dt", "fieldset", "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header",
        "hgroup", "hr", "li", "listing", "main", "menu", "nav", "ol", "p", "plaintext", "pre", "search",
        "section", "summary", "table", "ul", "xmp",
    };

    /// <summary>
    /// The other start tags in front of which no formatting element is opened again: what the "in body"
    /// mode takes over from the head, and a few elements whose content is not text of the page's.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=None; Security=High; Resources=1; Fingerprint=FF1FAA
    // Hairs-Falsified-If: a <script> after "<p><b>x</p>" goes into a second <b>
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> StartTagsWithoutFormatting = new(StringComparer.Ordinal)
    {
        "base", "basefont", "bgsound", "iframe", "link", "meta", "noembed", "noframes", "noscript", "param",
        "rb", "rp", "rt", "rtc", "script", "source", "style", "template", "textarea", "title", "track",
    };

    /// <summary>The parts of a table, which a page may write only in one, in a template or in a fragment for one.</summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.9; IP=None; Security=High; Resources=1; Fingerprint=8EF712
    // Hairs-Falsified-If: a <tfoot> start tag in an open cell goes into that cell
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> TableParts = new(StringComparer.Ordinal)
    {
        "caption", "col", "colgroup", "tbody", "td", "tfoot", "th", "thead", "tr",
    };

    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=5DFCC0
    // Hairs-Falsified-If: a start tag closes the body, or an element a fragment's wrapper opened
    // Hairs-Human:        PENDING
    private sealed partial class TreeBuilder
    {
        /// <summary>
        /// Closes the open elements that a start tag ends, and opens the ones it needs around its own, by the
        /// rules of the "in body" insertion mode (HTML §13.2.6.4.7) and of the modes for tables (§13.2.6.4.9
        /// to §13.2.6.4.15). Its element then goes into the current node.
        /// </summary>
        /// <remarks>
        /// This used to close the current node, and only that. A page may leave out many end tags, so a
        /// start tag has to end more than one element as a rule: a <c>&lt;tr&gt;</c> the open cell and the
        /// open row, a <c>&lt;li&gt;</c> or a <c>&lt;p&gt;</c> also what is still open inside the last one.
        /// Every row of <c>&lt;table&gt;&lt;tr&gt;&lt;td&gt;a&lt;tr&gt;&lt;td&gt;b&lt;/table&gt;</c> went into
        /// the one before it, because only the cell was closed.
        /// </remarks>
        /// <returns>
        /// Whether the element is to be inserted. A start tag that has no place where it is written — a row
        /// outside of a table, a form in a form — is ignored, and a <c>&lt;select&gt;</c> in a select only
        /// closes that one.
        /// </returns>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=CFA15C
        // Hairs-Falsified-If: in "<ul><li><p>a<li>b</ul>" the second <li> goes into the first, or in "<table><tr><td>a<tr><td>b</table>" the second <tr> into the first
        // Hairs-Human:        PENDING
        private bool MakeWayFor(string tag, HtmlToken token)
        {
            // The markup around a fragment leaves nothing out.
            if (_openElements.Count < _endTagFloor)
                return true;

            if (TableParts.Contains(tag))
                return MakeWayForTablePart(tag, token);

            switch (tag)
            {
                case "li":
                    CloseItem("li", "li", token);
                    break;
                case "dd" or "dt":
                    CloseItem("dd", "dt", token);
                    break;
                case "option" or "optgroup":
                    if (FindInScope("select", ScopeBoundaries) >= 0)
                        CloseImplied(except: tag is "option" ? "optgroup" : null);
                    else if (_openElements.Count > _endTagFloor && HtmlForeignContent.IsHtml(CurrentNode, "option"))
                        CloseFrom(_openElements.Count - 1);
                    break;
                case "rb" or "rtc" or "rp" or "rt" when FindInScope("ruby", ScopeBoundaries) >= 0:
                    CloseImplied(except: tag is "rp" or "rt" ? "rtc" : null);
                    break;
                case "button" when FindInScope("button", ScopeBoundaries) is var button and >= 0:
                    CloseMisplaced(button, token);
                    break;
                case "form" when _form is not null && !IsInTemplate():
                    _errors?.Report("unexpected-start-tag", "<form> is ignored: another form is still open.", token.SourceOffset);
                    return false;
                case "form" or "input" when IsEmptyInTable(tag, token):
                    return true;
                case "input" or "select":
                    if (!MakeWayForControl(tag, token))
                        return false;
                    break;
                case "table" when IsInTable():
                    if (!CloseTable(token))
                        return false;
                    break;
                case "a":
                    CloseLink(token);
                    break;
                case "nobr":
                    ReopenFormattingElements();
                    if (FindInScope("nobr", ScopeBoundaries) >= 0)
                    {
                        ReportMisplaced("nobr", token);
                        CloseFormattingElement("nobr", token, errors: null);
                    }

                    break;
            }

            if (ParagraphClosers.Contains(tag))
            {
                if (!(tag is "table" && _quirksMode && !_isFragment) &&
                    FindInScope("p", ButtonScopeBoundaries) is var paragraph and >= 0)
                {
                    CloseEnded(paragraph, token);
                }

                if (Headings.Contains(tag) && _openElements.Count > _endTagFloor &&
                    HtmlForeignContent.IsHtml(CurrentNode) && Headings.Contains(CurrentNode.LocalName))
                {
                    CloseMisplaced(_openElements.Count - 1, token);
                }
                else if (tag is "hr" && FindInScope("select", ScopeBoundaries) >= 0)
                {
                    CloseImplied();
                }
            }

            if (tag is "xmp" || !ParagraphClosers.Contains(tag) && !StartTagsWithoutFormatting.Contains(tag))
                ReopenFormattingElements();

            return true;
        }

        /// <summary>
        /// Makes the element that takes <paramref name="part"/> the current node: closes what is open inside
        /// it, and opens the row group, row or column group that the page leaves out.
        /// </summary>
        /// <remarks>
        /// The modes for tables each pass a start tag that is not theirs on to the mode around them, after
        /// closing their own element: a <c>&lt;tfoot&gt;</c> in a cell closes the cell, its row and its
        /// group. Where that ends depends only on the open elements, so this looks for it there. Nothing in
        /// a fragment closes its context, and nothing outside of a table takes a part of one: both ignore
        /// the start tag.
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.9; IP=Low; Security=High; Resources=3; Fingerprint=8660B8
        // Hairs-Falsified-If: a <tr> in a cell of a nested table closes the row of the outer table, or a <td> straight in a <table> gets no row
        // Hairs-Human:        PENDING
        private bool MakeWayForTablePart(string part, HtmlToken token)
        {
            var place = FindPlaceForTablePart(part);
            if (place < 0)
            {
                _errors?.Report("unexpected-start-tag", $"<{part}> is ignored outside of a table.", token.SourceOffset);
                return false;
            }

            CloseEnded(place + 1, token);

            if (part is "col" && HtmlForeignContent.IsHtml(CurrentNode, "table"))
                OpenImplied("colgroup");
            if (part is "tr" or "td" or "th" && HtmlForeignContent.IsHtml(CurrentNode, "table"))
                OpenImplied("tbody");
            if (part is "td" or "th" && CurrentNode.LocalName is "tbody" or "tfoot" or "thead")
            {
                _errors?.Report("unexpected-start-tag", $"<{part}> is not in a row, and opens one.", token.SourceOffset);
                OpenImplied("tr");
            }

            return true;
        }

        // Where the open element is that a table part goes into, with the group and row between them that a
        // page may leave out, or -1 when there is none: the nearest table, or a part of it. The context of a
        // fragment can be one of them. A template takes every part, but only between others, and not into
        // some other content that is open in it.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.9; IP=Low; Security=High; Resources=3; Fingerprint=BFEBFB
        // Hairs-Falsified-If: a <tr> goes into an open <colgroup>, a <col> into an open <tbody>, or a <td> in "<template><div><td>" ends the div
        // Hairs-Human:        PENDING
        private int FindPlaceForTablePart(string part)
        {
            for (var i = _openElements.Count - 1; i >= _endTagFloor - 1; i--)
            {
                if (!HtmlForeignContent.IsHtml(_openElements[i]))
                    continue;

                switch (_openElements[i].LocalName)
                {
                    case "table":
                    case "tbody" or "tfoot" or "thead" when part is "tr" or "td" or "th":
                    case "tr" when part is "td" or "th":
                    case "colgroup" when part is "col":
                        return i;
                    case "template":
                        return i == _openElements.Count - 1 || TableParts.Contains(_openElements[i + 1].LocalName) ? i : -1;
                }
            }

            return -1;
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.9; IP=None; Security=High; Resources=1; Fingerprint=1DD622
        // Hairs-Falsified-If: the tbody of "<table><tr>" stays closed, so the row goes into the table itself
        // Hairs-Human:        PENDING
        private void OpenImplied(string name)
        {
            var element = _document.CreateElement(name);
            CurrentNode.AppendChild(element);
            Push(element);
        }

        // Whether the markup is between the parts of a table: the nearest part or table that is open is not
        // a cell or a caption, whose content follows the rules of the body.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.1; IP=Low; Security=High; Resources=3; Fingerprint=37EBA4
        // Hairs-Falsified-If: the content of a cell counts as being between the parts of its table
        // Hairs-Human:        PENDING
        private bool IsInTable()
        {
            for (var i = _openElements.Count - 1; i >= _endTagFloor - 1; i--)
            {
                if (!HtmlForeignContent.IsHtml(_openElements[i]))
                    continue;
                switch (_openElements[i].LocalName)
                {
                    case "table" or "tbody" or "tfoot" or "thead" or "tr" or "colgroup":
                        return true;
                    case "td" or "th" or "caption" or "template":
                        return false;
                }
            }

            return false;
        }

        /// <summary>
        /// Whether a start tag is for one of the two elements that a table takes between its parts, though
        /// they are none of them: a form, or a hidden input (HTML §13.2.6.4.9). Neither ends anything there,
        /// and nothing goes into it: the rows after such a form go on in the table, and the controls in them
        /// belong to the form all the same.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.9; IP=Low; Security=High; Resources=3; Fingerprint=2EB0F6
        // Hairs-Falsified-If: the rows of "<table><form><tr>" go into the form, or an <input type=hidden> between two rows is fostered out of the table
        // Hairs-Human:        PENDING
        private bool IsEmptyInTable(string tag, HtmlToken token)
        {
            var isHiddenInput = tag is "input" && token.HasAttributes &&
                token.Attributes.TryGetValue("type", out var type) && type.Equals("hidden", StringComparison.OrdinalIgnoreCase);
            return (isHiddenInput || tag is "form") && IsInTable();
        }

        // A <table> between the parts of another ends that one (HTML §13.2.6.4.9). In a fragment for a part
        // of a table there is none to end, and the start tag is ignored.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.9; IP=Low; Security=High; Resources=3; Fingerprint=E04E4B
        // Hairs-Falsified-If: the second table of "<table><tr><table>" goes into the first
        // Hairs-Human:        PENDING
        private bool CloseTable(HtmlToken token)
        {
            var table = FindInScope("table", TableScopeBoundaries);
            if (table < 0)
                return false;

            CloseMisplaced(table, token);
            return true;
        }

        // Closes the last list item, or the last term or description, that is still open. A block between
        // it and the new one, such as a list of its own, keeps it open, but not a <div>, <address> or <p>.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=B4BD33
        // Hairs-Falsified-If: the first <li> of a nested list closes the item of the outer list that it is in, or an <li> after "<li><div>" goes into that div
        // Hairs-Human:        PENDING
        private void CloseItem(string name, string otherName, HtmlToken token)
        {
            if (!IsOpen(name) && !IsOpen(otherName))
                return;

            for (var i = _openElements.Count - 1; i >= _endTagFloor; i--)
            {
                var open = _openElements[i];
                var html = HtmlForeignContent.IsHtml(open);
                if (html && (open.LocalName == name || open.LocalName == otherName))
                {
                    CloseEnded(i, token);
                    return;
                }

                if (IsBoundary(open, SpecialElements, foreignBoundaries: true) && !(html && open.LocalName is "address" or "div" or "p"))
                    return;
            }
        }

        // An <input> or a <select> ends an open select, and a <select> does nothing else then. A fragment
        // for a select takes neither.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=1F7B59
        // Hairs-Falsified-If: the input after "<select><option>a" goes into the option
        // Hairs-Human:        PENDING
        private bool MakeWayForControl(string tag, HtmlToken token)
        {
            if (FindInScope("select", ScopeBoundaries) is var select and >= 0)
            {
                CloseMisplaced(select, token);
                return tag is "input";
            }

            return !(_isFragment && HtmlForeignContent.IsHtml(_openElements[_endTagFloor - 1], "select"));
        }

        // A link in a link ends the outer one, wherever that began.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=82A2F9
        // Hairs-Falsified-If: the second link of "<a href=1>x<a href=2>y" goes into the first
        // Hairs-Human:        PENDING
        private void CloseLink(HtmlToken token)
        {
            var entry = FindFormattingElement("a");
            if (entry < 0)
                return;

            ReportMisplaced("a", token);
            var link = _formattingElements[entry]!;
            CloseFormattingElement("a", token, errors: null);
            _formattingElements.Remove(link);
            if (_openElements.LastIndexOf(link) is var open and >= 0)
                RemoveOpen(open);
        }

        /// <summary>
        /// Where the nearest open HTML element of the name is, or -1 when an element that bounds the scope
        /// is open inside it, or none is open at all (HTML §13.2.4.2, "has an element in the specific scope").
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=3; Fingerprint=FF07AC
        // Hairs-Falsified-If: the context element of a fragment is found, so a <div> in the innerHTML of a p closes that p
        // Hairs-Human:        PENDING
        private int FindInScope(string name, HashSet<string> boundaries)
        {
            if (!IsOpen(name))
                return -1;

            var foreignBoundaries = !ReferenceEquals(boundaries, TableScopeBoundaries);
            for (var i = _openElements.Count - 1; i >= _endTagFloor; i--)
            {
                if (HtmlForeignContent.IsHtml(_openElements[i], name))
                    return i;
                if (IsBoundary(_openElements[i], boundaries, foreignBoundaries))
                    return -1;
            }

            return -1;
        }

        // Closes an element whose end tag this start tag stands for, and what is still open in it.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=2352CB
        // Hairs-Falsified-If: the <div> of "<li><div>a<li>b" is closed without a report while parse errors are reported
        // Hairs-Human:        PENDING
        private void CloseEnded(int index, HtmlToken token)
        {
            if (_errors is not null && StillOpenIn(index - 1) is { } stillOpen)
            {
                _errors.Report("start-tag-closes-open-elements",
                    $"<{token.Name}> also closes {ListElements(stillOpen)}, still open inside what it ends.",
                    token.SourceOffset);
            }

            CloseFrom(index);
        }

        // Closes an element that must not be around this start tag's.
        // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=2D3A04
        // Hairs-Falsified-If: the <h1> of "<h1>a<h2>b" is closed without a report while parse errors are reported
        // Hairs-Human:        PENDING
        private void CloseMisplaced(int index, HtmlToken token)
        {
            ReportMisplaced(_openElements[index].LocalName, token);
            CloseFrom(index);
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=F4D0BE
        // Hairs-Human:        PENDING
        private void ReportMisplaced(string closed, HtmlToken token) =>
            _errors?.Report("unexpected-start-tag", $"<{token.Name}> closes the open <{closed}>, as a browser does.", token.SourceOffset);
    }
}
