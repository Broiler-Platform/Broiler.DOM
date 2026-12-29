// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   18
// Annotated:        18/18
// Exempt:           1
// Human-reviewed:   0/18
// IP risk:          Low
// Security risk:    High
// Criteria:         15/13
// Resource impact:  5/10 max
// Unverified:       18
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=3; Fingerprint=CA4D8F
// Hairs-Falsified-If: the second paragraph of "<p><b>a<p>b" is not bold
// Hairs-Human:        PENDING
public sealed partial class HtmlDocumentParser
{
    /// <summary>
    /// The formatting elements (HTML §13.2.4.3): one that ends with the block around it, and not by an end
    /// tag of its own, is opened again where the next content goes.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=2161DA
    // Hairs-Falsified-If: a </b> with an open <div> inside the b is ignored, or closes the div with it
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> FormattingElements = new(StringComparer.Ordinal)
    {
        "a", "b", "big", "code", "em", "font", "i", "nobr", "s", "small", "strike", "strong", "tt", "u",
    };

    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=3; Fingerprint=5DFCC0
    // Hairs-Falsified-If: a formatting element that is open around a table is opened again in each of its cells
    // Hairs-Human:        PENDING
    private sealed partial class TreeBuilder
    {
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=16E174
        // Hairs-Human:        PENDING
        private const int MaxFormattingElements = 100;

        // The list of active formatting elements (HTML §13.2.4.3): those that no end tag has closed yet, in
        // the order of their start tags, whether they are still open or ended with the block around them.
        // An entry without an element is a marker: what is in front of it is not opened again inside the cell,
        // caption, object or template that begins there.
        private readonly List<FormattingElement> _formattingElements = [];

        /// <param name="Element">The element, or <see langword="null"/> for a marker.</param>
        /// <param name="Place">Its place on the stack of open elements, as long as it is open.</param>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=Low; Resources=0; Fingerprint=5618C2
        // Hairs-Human:        PENDING
        private readonly record struct FormattingElement(DomElement? Element, int Place);

        // Whether the element of an entry is still open. When it is not, another one can have its place.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=0; Fingerprint=AC6287
        // Hairs-Falsified-If: in "<p><b>a</p><div><div>b" the text b is not bold, because the second <div> has the place that the <b> had
        // Hairs-Human:        PENDING
        private bool IsOpen(FormattingElement entry) =>
            entry.Place < _openElements.Count && ReferenceEquals(_openElements[entry.Place], entry.Element);

        // Whether the element is one of those that begin with a marker.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=1; Fingerprint=FFB372
        // Hairs-Falsified-If: a <b> that is not closed in one cell makes the text of the next cell bold
        // Hairs-Human:        PENDING
        private static bool IsMarked(DomElement element) =>
            element.LocalName is "td" or "th" or "caption" or "template" or "object" or "applet" or "marquee" &&
            HtmlForeignContent.IsHtml(element);

        /// <summary>
        /// Adds an element to the list, of which at most three have the same tag since the last marker: the
        /// first of them goes for a fourth (HTML §13.2.4.3, "push onto the list of active formatting elements").
        /// </summary>
        /// <remarks>
        /// So does the first of a hundred, whatever their tags. The Standard has no such limit, but lets a
        /// parser set one: with a thousand different fonts that are never closed, every paragraph after
        /// them would get a thousand elements, and a page of a few kilobytes takes all the memory there is.
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=3; Fingerprint=FE7299
        // Hairs-Falsified-If: a paragraph after four unclosed <b> tags gets more than three <b> elements, or one after a thousand different <font> tags more than a hundred
        // Hairs-Human:        PENDING
        private void RememberFormattingElement(DomElement element)
        {
            var same = 0;
            var firstSame = 0;
            var i = _formattingElements.Count - 1;
            for (; i >= 0 && _formattingElements[i].Element is { } earlier; i--)
            {
                if (HasSameTag(earlier, element))
                {
                    same++;
                    firstSame = i;
                }
            }

            var first = same >= 3 ? firstSame : i + 1;
            if (same >= 3 || _formattingElements.Count - first >= MaxFormattingElements)
            {
                var forgotten = _formattingElements[first];
                if (IsOpen(forgotten))
                    _openLinks[forgotten.Place] = _openLinks[forgotten.Place] with { IsForgotten = true };
                _formattingElements.RemoveAt(first);
            }

            _formattingElements.Add(new FormattingElement(element, _openElements.Count - 1));
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=Low; Resources=3; Fingerprint=FBEB22
        // Hairs-Falsified-If: <font color=red size=2> and <font size=2 color=red> count as different tags, or <font size=2> and <font size=3> as the same
        // Hairs-Human:        PENDING
        private static bool HasSameTag(DomElement one, DomElement other)
        {
            if (one.LocalName != other.LocalName || one.HasAttributes != other.HasAttributes)
                return false;
            if (!one.HasAttributes)
                return true;

            var attributes = other.Attributes;
            if (one.Attributes.Count != attributes.Count)
                return false;

            foreach (var (name, attribute) in one.Attributes)
            {
                if (!attributes.TryGetValue(name, out var same) || same.Value != attribute.Value)
                    return false;
            }

            return true;
        }

        // HTML §13.2.4.3, "clear the list of active formatting elements up to the last marker".
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=3; Fingerprint=0D667A
        // Hairs-Falsified-If: a <b> that is not closed in the last cell makes the text after the table bold
        // Hairs-Human:        PENDING
        private void ForgetFormattingElementsOfScope()
        {
            var from = Math.Max(_formattingElements.FindLastIndex(static entry => entry.Element is null), 0);
            _formattingElements.RemoveRange(from, _formattingElements.Count - from);
        }

        /// <summary>Where the last element of the name is in the list, or -1 when there is none after the last marker.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=3; Fingerprint=C468A5
        // Hairs-Falsified-If: a </b> in a cell closes the <b> that is open around the table
        // Hairs-Human:        PENDING
        private int FindFormattingElement(string tag)
        {
            for (var i = _formattingElements.Count - 1; i >= 0 && _formattingElements[i].Element is { } element; i--)
            {
                if (element.LocalName == tag)
                    return i;
            }

            return -1;
        }

        /// <summary>Where the element is in the list, or -1 when it is not there after the last marker.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=Medium; Resources=3; Fingerprint=6221F7
        // Hairs-Falsified-If: it takes steps in proportion to the objects that are open around the element
        // Hairs-Human:        PENDING
        private int FindFormattingElement(DomElement element)
        {
            for (var i = _formattingElements.Count - 1; i >= 0 && _formattingElements[i].Element is { } listed; i--)
            {
                if (ReferenceEquals(listed, element))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Opens again the formatting elements that ended with the block around them, at the current node
        /// (HTML §13.2.4.3, "reconstruct the active formatting elements"): copies of them, with the same
        /// attributes.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=4; Fingerprint=560385
        // Hairs-Falsified-If: in "<p><i><b>a<p>b" the second paragraph is only bold, or its <i> is in the <b>
        // Hairs-Human:        PENDING
        private void ReopenFormattingElements()
        {
            var entry = _formattingElements.Count;
            while (entry > 0 && _formattingElements[entry - 1] is { Element: not null } earlier && !IsOpen(earlier))
                entry--;

            for (; entry < _formattingElements.Count; entry++)
            {
                var copy = CopyOf(_formattingElements[entry].Element!);
                Insert(copy, CurrentNode);
                Push(copy);
                _formattingElements[entry] = new FormattingElement(copy, _openElements.Count - 1);
            }
        }

        // A formatting element as its start tag made it, reported at that start tag if it stays open.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.3; IP=Low; Security=High; Resources=3; Fingerprint=7ECA16
        // Hairs-Falsified-If: the second <font> of "<p><font color=red>a<p>b" has no color
        // Hairs-Human:        PENDING
        private DomElement CopyOf(DomElement element)
        {
            var copy = (DomElement)element.CloneNode();
            if (_startTags is not null && _startTags.TryGetValue(element, out var start))
                _startTags.Add(copy, start);
            return copy;
        }

        /// <summary>
        /// What the end tag of a formatting element does, wherever it is written (HTML §13.2.6.4.7, "the
        /// adoption agency algorithm"): it closes the last element of its name. A block that is open in that
        /// element stays open, and goes on without it.
        /// </summary>
        /// <remarks>
        /// <c>&lt;b&gt;a&lt;p&gt;b&lt;/b&gt;c&lt;/p&gt;</c> has a bold "a", and a paragraph with a bold "b" and a
        /// plain "c". An end tag used to close the nearest element of its name, wherever it was, and
        /// everything open inside it: the "c" was outside of the paragraph, and a stray
        /// <c>&lt;/font&gt;</c> in a cell closed the whole table that the font was around.
        /// </remarks>
        /// <param name="tag">The name of the end tag, or of the start tag that stands for one.</param>
        /// <param name="token">The token, for the place of an error.</param>
        /// <param name="errors">Where to report the errors of an end tag; <see langword="null"/> for a start tag.</param>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=5; Fingerprint=F5ED8D
        // Hairs-Falsified-If: "<b>a<p>b</b>c</p>" puts the c outside of the paragraph, or makes it bold
        // Hairs-Human:        PENDING
        private void CloseFormattingElement(string tag, HtmlToken token, HtmlParseErrorSink? errors)
        {
            // The current node can have the name without being in the list, which it then does not concern.
            if (_openLinks[^1].IsForgotten && HtmlForeignContent.IsHtml(CurrentNode, tag))
            {
                CloseFrom(_openElements.Count - 1);
                return;
            }

            // Eight rounds at most, as in the Standard: each moves the rest of one block out of the element.
            for (var round = 0; round < 8; round++)
            {
                var entry = FindFormattingElement(tag);
                if (entry < 0)
                {
                    CloseByEndTag(tag, token, errors);
                    return;
                }

                if (!IsOpen(_formattingElements[entry]))
                {
                    errors?.Report("unexpected-end-tag", $"</{tag}> matches no open element and is ignored.", token.SourceOffset);
                    _formattingElements.RemoveAt(entry);
                    return;
                }

                var open = _formattingElements[entry].Place;
                var blocker = FindScopeBoundaryIn(open);
                if (blocker >= 0)
                {
                    if (errors is not null)
                        ReportEndTag(errors, new EndTagPlan(EndTagOutcome.OutOfScope, Target: tag, Blocker: _openElements[blocker].LocalName), tag, token.SourceOffset);
                    return;
                }

                var block = _openElements.FindIndex(open + 1, static inside => inside is not null && IsBoundary(inside, SpecialElements, foreignBoundaries: true));
                if (round == 0 && errors is not null)
                    ReportFormattingEndTag(errors, tag, open, block, token.SourceOffset);

                if (block < 0)
                {
                    CloseFrom(open);
                    _formattingElements.RemoveAt(entry);
                    return;
                }

                TakeBlockOutOf(entry, block);
            }
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=B71BFD
        // Hairs-Human:        PENDING
        private void ReportFormattingEndTag(HtmlParseErrorSink errors, string tag, int open, int block, int offset)
        {
            if (block >= 0)
            {
                errors.Report("unexpected-end-tag",
                    $"</{tag}> closes the <{tag}> around the open <{_openElements[block].LocalName}>, which goes on without it, as in a browser.",
                    offset);
            }
            else if (StillOpenIn(open) is { } stillOpen)
            {
                ReportEndTag(errors, new EndTagPlan(EndTagOutcome.Close, Target: tag, StillOpen: stillOpen), tag, offset);
            }
        }

        /// <summary>
        /// One round of the adoption agency algorithm: moves the outermost block that is open in a formatting
        /// element out of it, and gives what is in the block already a copy of the element.
        /// </summary>
        /// <param name="entry">Where the element is in the list of formatting elements.</param>
        /// <param name="block">Where the block is among the open elements.</param>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=5; Fingerprint=049401
        // Hairs-Falsified-If: in "<b><i><p>a</b>c" the paragraph stays in the <b>, or its text is not in an <i> any more
        // Hairs-Human:        PENDING
        private void TakeBlockOutOf(int entry, int block)
        {
            var element = _formattingElements[entry].Element!;
            var open = _formattingElements[entry].Place;
            var (below, scope, _) = _openLinks[open];
            var parent = _openElements[below];
            var blockElement = _openElements[block];

            // The formatting elements between the two go around the block again, as copies. Of a deep nest
            // of them only the innermost three do.
            List<DomElement> moved = [blockElement];
            for (int i = Below(block), count = 1; i > open; i = Below(i), count++)
            {
                var between = _openElements[i];
                _openElements[i] = null!;
                var listed = FindFormattingElement(between);
                if (listed >= 0 && count <= 3)
                {
                    moved.Add(CopyOf(between));
                    _formattingElements[listed] = new FormattingElement(moved[^1], block - moved.Count);
                    continue;
                }

                CountOpen(between, -1);
                if (listed >= 0)
                    _formattingElements.RemoveAt(listed);
            }

            // The copy in the block comes after the formatting elements around the block, in both lists. The
            // next round closes it, but in a block that is nested deeper than there are rounds it goes on.
            var inside = CopyOf(element);
            entry = FindFormattingElement(element);
            _formattingElements.RemoveAt(entry);
            if (moved.Count > 1)
                entry = FindFormattingElement(moved[1]) + 1;
            _formattingElements.Insert(entry, new FormattingElement(inside, block));

            _openElements[open] = null!;
            _openElements[block] = inside;
            for (var i = 0; i < moved.Count; i++)
            {
                _openElements[block - 1 - i] = moved[i];
                _openLinks[block - i] = (block - 1 - i, scope, false);
            }

            _openLinks[block - moved.Count] = (below, scope, false);

            // From the outside in, so that the block never leaves the document. All that is still open is in it,
            // which can be most of the page.
            Insert(moved[^1], parent);
            for (var i = moved.Count - 1; i > 0; i--)
                moved[i].AppendChild(moved[i - 1]);
            WrapContent(blockElement, inside);
        }

        // Puts an element around all that is in a block. The children go straight from one to the other, and the
        // last, in which other elements can be open, stays in the document that way. But taking the first one out
        // moves up all that follow, so when there are many, all but the last few leave from the back before that.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=5AA1C1
        // Hairs-Falsified-If: in "<b><p>" with a hundred <br> and then "</b>" the text or the <br> elements change their order, or one of them is not in the new <b>
        // Hairs-Human:        PENDING
        private static void WrapContent(DomElement block, DomElement wrapper)
        {
            var content = block.ChildNodes.ToArray();
            var leaving = Math.Max(content.Length - 64, 0);
            for (var i = leaving - 1; i >= 0; i--)
                block.RemoveChild(content[i]);
            for (var i = 0; i < leaving; i++)
                wrapper.AppendChild(content[i]);

            block.AppendChild(wrapper);
            for (var i = leaving; i < content.Length; i++)
                wrapper.AppendChild(content[i]);
        }
    }
}
