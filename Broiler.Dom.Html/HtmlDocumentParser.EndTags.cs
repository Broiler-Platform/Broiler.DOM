// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   23
// Annotated:        23/23
// Exempt:           4
// Human-reviewed:   0/23
// IP risk:          Low
// Security risk:    High
// Criteria:         18/14
// Resource impact:  3/10 max
// Unverified:       23
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=CA4D8F
// Hairs-Falsified-If: an end tag that closes no open element changes the tree other than by the empty paragraph of a </p> or the line break of a </br>
// Hairs-Human:        PENDING
public sealed partial class HtmlDocumentParser
{
    /// <summary>
    /// Elements whose end tag may be left out: HTML §13.2.6.4.7 reports no parse error when end of
    /// input, or the end tag of an element they are in, closes them — the list the "in body" mode
    /// checks at end of input, and the table parts a <c>&lt;/table&gt;</c> closes.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=ADE4F9
    // Hairs-Falsified-If: a <div> left open at end of input goes unreported as unclosed-element while parse errors are reported
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> OptionalEndTagElements = new(StringComparer.Ordinal)
    {
        "dd", "dt", "li", "optgroup", "option", "p", "rb", "rp", "rt", "rtc",
        "caption", "colgroup", "tbody", "td", "tfoot", "th", "thead", "tr", "body", "html",
    };

    /// <summary>
    /// Elements whose content the tokenizer reads as text up to their end tag. One the input ends
    /// inside is the tokenizer's <c>eof-in-text</c>, so tree construction does not report it again.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=2E814B
    // Hairs-Falsified-If: an unterminated <textarea> is reported twice, as eof-in-text and again as unclosed-element
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> TextElements = new(StringComparer.Ordinal)
    {
        "title", "textarea", "script", "style", "xmp", "iframe", "noembed", "noframes", "noscript", "plaintext",
    };

    /// <summary>
    /// The HTML elements that bound "has an element in scope" (HTML §13.2.4.2), by name. The MathML
    /// and SVG elements that bound it too are tested by namespace
    /// (<see cref="HtmlForeignContent.IsForeignScopeBoundary"/>). The list item, button and table
    /// scopes (<see cref="Scope"/>) extend or replace these, as the Standard's do.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=DEDA64
    // Hairs-Falsified-If: a </div> closes a <div> that lies outside an open <table>, <td> or <template>
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> ScopeBoundaries = new(StringComparer.Ordinal)
    {
        "applet", "caption", "html", "table", "td", "th", "marquee", "object", "select", "template",
    };

    /// <summary>
    /// The end tags the "in body" insertion mode acts on only when an element of that name is in
    /// scope (HTML §13.2.6.4.7); the headings are handled with them, each closing any heading.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=D84228
    // Hairs-Falsified-If: a </div> whose div still holds an open <p> or <li> is ignored instead of closing them and the div
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> ScopedEndTags = new(StringComparer.Ordinal)
    {
        "address", "article", "aside", "blockquote", "button", "center", "details", "dialog", "dir", "div",
        "dl", "fieldset", "figcaption", "figure", "footer", "header", "hgroup", "listing", "main", "menu",
        "nav", "ol", "pre", "search", "section", "select", "summary", "ul", "dd", "dt", "form", "applet",
        "marquee", "object",
    };

    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=A7A929
    // Hairs-Falsified-If: a </h2> leaves an open <h1> open instead of closing it
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> Headings = new(StringComparer.Ordinal)
    {
        "h1", "h2", "h3", "h4", "h5", "h6",
    };

    /// <summary>The table parts, whose end tags look for their element in table scope.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=1; Fingerprint=CDF19B
    // Hairs-Falsified-If: a </tr> whose row still holds an open <td> is ignored instead of closing the cell and the row
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> TableEndTags = new(StringComparer.Ordinal)
    {
        "table", "tbody", "tfoot", "thead", "tr", "td", "th", "caption", "colgroup",
    };

    /// <summary>
    /// The "special" category (HTML §13.2.4.2), by name: the HTML elements an end tag with no rule of
    /// its own — "any other end tag" — does not reach past. Its MathML and SVG members are the
    /// foreign scope boundaries (<see cref="HtmlForeignContent.IsForeignScopeBoundary"/>).
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=803FC6
    // Hairs-Falsified-If: a stray </span> reaches past an open <div> or <td> and closes a <span> outside it
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> SpecialElements = new(StringComparer.Ordinal)
    {
        "address", "applet", "area", "article", "aside", "base", "basefont", "bgsound", "blockquote", "body",
        "br", "button", "caption", "center", "col", "colgroup", "dd", "details", "dir", "div", "dl", "dt",
        "embed", "fieldset", "figcaption", "figure", "footer", "form", "frame", "frameset", "h1", "h2", "h3",
        "h4", "h5", "h6", "head", "header", "hgroup", "hr", "html", "iframe", "img", "input", "keygen", "li",
        "link", "listing", "main", "marquee", "menu", "meta", "nav", "noembed", "noframes", "noscript",
        "object", "ol", "p", "param", "plaintext", "pre", "script", "search", "section", "select", "source",
        "style", "summary", "table", "tbody", "td", "template", "textarea", "tfoot", "th", "thead", "title",
        "tr", "track", "ul", "wbr", "xmp",
    };

    /// <summary>What an end tag does to the stack of open elements.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=06E767
    // Hairs-Human:        PENDING
    private enum EndTagOutcome
    {
        /// <summary>Closes <see cref="EndTagPlan.Element"/>, and what is still open in it.</summary>
        Close,

        /// <summary>Nothing it may close has its name: it is ignored.</summary>
        NoMatch,

        /// <summary>An element of its name is open, beyond an element the end tag does not reach past: it is ignored.</summary>
        OutOfScope,

        /// <summary>A "&lt;/p&gt;" with no paragraph in button scope: an empty &lt;p&gt; is inserted.</summary>
        InsertParagraph,
    }

    /// <param name="Outcome">What the end tag does.</param>
    /// <param name="Element">The open element that a <see cref="EndTagOutcome.Close"/> closes.</param>
    /// <param name="Target">The name of that element, or of the one out of its reach.</param>
    /// <param name="Blocker">The element it does not reach past, for <see cref="EndTagOutcome.OutOfScope"/>.</param>
    /// <param name="StillOpen">The elements without an optional end tag that a close also closes.</param>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=123FCF
    // Hairs-Human:        PENDING
    private readonly record struct EndTagPlan(
        EndTagOutcome Outcome,
        OpenElement? Element = null,
        string? Target = null,
        string? Blocker = null,
        List<string>? StillOpen = null);

    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=5DFCC0
    // Hairs-Falsified-If: an end tag closes the body, or the element that a fragment is parsed for
    // Hairs-Human:        PENDING
    private sealed partial class TreeBuilder
    {
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=85FB4A
        // Hairs-Falsified-If: a </p> before the body starts inserts an empty paragraph
        // Hairs-Human:        PENDING
        private void ProcessEndTag(HtmlToken token)
        {
            var tag = token.Name ?? string.Empty;
            if (tag is "title")
            {
                if (!_openElements.Current.IsFirst && HtmlForeignContent.IsHtml(CurrentNode, "title"))
                    Close(_openElements.Current);
                return;
            }

            // These open what the page has left out in front of them: </head> the head, and the other two the
            // body as well (HTML §13.2.6.4.2 to §13.2.6.4.6). In a template they are ignored.
            if (tag is "head" && !IsInTemplate())
                _headClosed = true;
            else if (tag is "body" or "html" && !IsInTemplate())
                _bodyOpened = true;

            if (StructuralTags.Contains(tag) || VoidElements.Contains(tag))
            {
                // Only HTML content reaches here: in foreign content a void name is an
                // ordinary end tag (§13.2.6.5), and a </br> breaks out of it first.
                if (_errors is not null && VoidElements.Contains(tag))
                    _errors.Report("unexpected-end-tag", VoidEndTagMessage(tag), token.SourceOffset);

                // HTML §13.2.6.4.7: "</br>" is a <br>. Every other void end tag is dropped.
                if (tag is "br")
                {
                    ReopenFormattingElements();
                    InsertClosedElement("br");
                }

                return;
            }

            if (FormattingElements.Contains(tag))
                CloseFormattingElement(tag, token, _errors);
            else if (tag is "form" && !IsInTemplate())
                CloseForm(token);
            else
                CloseByEndTag(tag, token, _errors);
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=31674A
        // Hairs-Falsified-If: a </p> before the body starts inserts an empty paragraph
        // Hairs-Human:        PENDING
        private void CloseByEndTag(string tag, HtmlToken token, HtmlParseErrorSink? errors)
        {
            var plan = PlanEndTag(tag);

            // Before the body, "</p>" is "any other end tag" of the head and body-less modes:
            // ignored, not an empty paragraph.
            if (plan.Outcome == EndTagOutcome.InsertParagraph && IsInHead())
                plan = plan with { Outcome = EndTagOutcome.NoMatch };

            if (errors is not null)
                ReportEndTag(errors, plan, tag, token.SourceOffset);

            if (plan.Outcome == EndTagOutcome.Close)
                Close(plan.Element!);
            else if (plan.Outcome == EndTagOutcome.InsertParagraph)
                InsertClosedElement("p");
        }

        /// <summary>
        /// Closes an open element, and what is still open in it. The formatting elements that began in a cell,
        /// caption, object or template end with it.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=3; Fingerprint=94FF3D
        // Hairs-Falsified-If: a <b> that is not closed in one cell makes the text of the next cell bold
        // Hairs-Human:        PENDING
        private void Close(OpenElement element)
        {
            var marked = false;
            while (element.IsOpen)
            {
                marked |= _openElements.Current.Is(OpenElementKinds.Marked);
                RemoveOpen(_openElements.Current);
            }

            if (marked)
                ForgetFormattingElementsOfScope();
        }

        /// <summary>
        /// Handles a <c>&lt;/form&gt;</c> outside of a template (HTML §13.2.6.4.7). It ends the form, but not
        /// a block that is still open in it, which goes on inside.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=82CCBB
        // Hairs-Falsified-If: the b of "<form><div>a</form>b</div>c" is outside of the div, or the c is in the form
        // Hairs-Human:        PENDING
        private void CloseForm(HtmlToken token)
        {
            // The form is the nearest open one, or not open at all: one between the parts of a table never is, and
            // any other can end with an element around it. None is opened in it but in a template, which has ended.
            var form = _openElements.Nearest("form") is { IsFirst: false } nearest && ReferenceEquals(nearest.Element, _form) ? nearest : null;
            _form = null;
            if (form is null || _openElements.FindBoundaryIn(form, Scope.Default) is not null)
            {
                _errors?.Report("unexpected-end-tag", "</form> matches no open element and is ignored.", token.SourceOffset);
                return;
            }

            CloseImplied();
            if (_errors is not null && StillOpenIn(form) is { } stillOpen)
            {
                _errors.Report("unexpected-end-tag",
                    $"</form> ends the form, but not {ListElements(stillOpen)}, still open inside it, as in a browser.",
                    token.SourceOffset);
            }

            RemoveOpen(form);
        }

        /// <summary>
        /// Closes the current node while it is one whose end tag may be left out (HTML §13.2.6.3, "generate
        /// implied end tags"), but no element of the name <paramref name="except"/>. Called with a form, a
        /// select or a ruby open that is none of them, so it never gets to the context of a fragment.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.3; IP=Low; Security=High; Resources=3; Fingerprint=029FE9
        // Hairs-Falsified-If: an <rt> after an open <rb> goes into that rb
        // Hairs-Human:        PENDING
        private void CloseImplied(string? except = null)
        {
            while (HtmlForeignContent.IsHtml(CurrentNode) && CurrentNode.LocalName != except &&
                CurrentNode.LocalName is "dd" or "dt" or "li" or "optgroup" or "option" or "p" or "rb" or "rp" or "rt" or "rtc")
            {
                Close(_openElements.Current);
            }
        }

        /// <summary>The names of what is open in <paramref name="element"/> and needs an end tag, innermost first.</summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=9EA9E8
        // Hairs-Falsified-If: an open <li> or <td>, whose end tag is optional, is among them
        // Hairs-Human:        PENDING
        private List<string>? StillOpenIn(OpenElement element)
        {
            List<string>? stillOpen = null;
            for (var open = _openElements.Current; !ReferenceEquals(open, element); open = open.Outer!)
            {
                if (!(HtmlForeignContent.IsHtml(open.Element) && OptionalEndTagElements.Contains(open.Element.LocalName)))
                    (stillOpen ??= []).Add(open.Element.LocalName);
            }

            return stillOpen;
        }

        /// <summary>
        /// Decides what an end tag does, by the rules of the "in body" insertion mode (HTML §13.2.6.4.7),
        /// and says so once for both the tree and the parse error report.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The nearest element of the name counts, but never the first of all. What
        /// stops the search depends on the end tag: the block elements', <c>&lt;/dd&gt;</c>'s,
        /// <c>&lt;/dt&gt;</c>'s and the headings' look for their element in scope, <c>&lt;/li&gt;</c>'s in
        /// list item scope, <c>&lt;/p&gt;</c>'s in button scope and the table parts' in table scope; an end
        /// tag with no rule of its own ("any other end tag") does not reach past a special element. A
        /// heading's end tag closes any heading. <c>&lt;/template&gt;</c> closes the nearest template,
        /// wherever it is. The end tags of the formatting elements have an algorithm of their own
        /// (<see cref="CloseFormattingElement"/>), and come here only when none of theirs is left.
        /// </para>
        /// <para>
        /// This used to pop elements until one had the end tag's name, and an end tag that matched no
        /// open element emptied the stack down to the body on the way. A single stray <c>&lt;/span&gt;</c>
        /// or <c>&lt;/div&gt;</c> closed every container it was in, and the rest of the page rendered
        /// outside them, where a browser ignores the tag.
        /// </para>
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=3; Fingerprint=9F1A90
        // Hairs-Falsified-If: an end tag closes the context of a fragment, so a div whose innerHTML is set to 'a</div>b' loses its b
        // Hairs-Human:        PENDING
        private EndTagPlan PlanEndTag(string tag)
        {
            // Only an HTML element answers an end tag here: the rules for HTML content look for "an HTML
            // element with the same tag name", so </title> does not close an SVG title. Mostly it is the
            // current node, and nothing has to be looked up.
            var heading = false;
            OpenElement? element = _openElements.Current;
            if (CurrentNode.LocalName != tag || !HtmlForeignContent.IsHtml(CurrentNode))
            {
                heading = Headings.Contains(tag);
                element = heading ? NearestHeading() : _openElements.Nearest(tag);
            }

            if (element is not { IsFirst: false })
                return new EndTagPlan(tag is "p" ? EndTagOutcome.InsertParagraph : EndTagOutcome.NoMatch);

            // Nothing is open in the current node, so nothing can be in the way to it.
            var name = element.Element.LocalName;
            if (element.Inner is not null && tag is not "template")
            {
                var scope =
                    tag is "p" ? Scope.Button
                    : tag is "li" ? Scope.ListItem
                    : heading || ScopedEndTags.Contains(tag) ? Scope.Default
                    : TableEndTags.Contains(tag) ? Scope.Table
                    : Scope.Special;
                if (_openElements.FindBoundaryIn(element, scope) is { } blocker)
                {
                    return tag is "p"
                        ? new EndTagPlan(EndTagOutcome.InsertParagraph)
                        : new EndTagPlan(EndTagOutcome.OutOfScope, Target: name, Blocker: blocker.Element.LocalName);
                }
            }

            // What it closes besides its element matters only to the report of an error.
            return new EndTagPlan(EndTagOutcome.Close, element, name, StillOpen: _errors is null ? null : StillOpenIn(element));
        }

        // The nearest open heading, of any level.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=1; Fingerprint=A403E1
        // Hairs-Falsified-If: the </h1> of "<h1>a<div><h2>b</h1>" closes the <h1> and not only the <h2>
        // Hairs-Human:        PENDING
        private OpenElement? NearestHeading()
        {
            OpenElement? nearest = null;
            foreach (var name in Headings)
                nearest = OpenElements.Innermost(nearest, _openElements.Nearest(name));
            return nearest;
        }

        /// <summary>
        /// Reports the parse errors of an end tag as <paramref name="plan"/> handles it: one that closes
        /// elements still open inside the one it names, one that closes another heading, and one the
        /// builder ignores or stands in for. Elements with an optional end tag are closed without a
        /// report, as the Standard's implied end tags close them.
        /// </summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=A8B4F8
        // Hairs-Falsified-If: an end tag that closes exactly its own element with nothing else open inside it is reported as a parse error
        // Hairs-Human:        PENDING
        private static void ReportEndTag(HtmlParseErrorSink errors, EndTagPlan plan, string tag, int offset)
        {
            switch (plan.Outcome)
            {
                case EndTagOutcome.Close when plan.StillOpen is { } stillOpen:
                    errors.Report("end-tag-closes-open-elements",
                        $"</{tag}> also closes {ListElements(stillOpen)}, still open inside it.",
                        offset);
                    break;
                case EndTagOutcome.Close when plan.Target != tag:
                    errors.Report("unexpected-end-tag", $"</{tag}> closes the open <{plan.Target}>, as a browser does.", offset);
                    break;
                case EndTagOutcome.NoMatch:
                    errors.Report("unexpected-end-tag", $"</{tag}> matches no open element and is ignored.", offset);
                    break;
                case EndTagOutcome.OutOfScope:
                    errors.Report("unexpected-end-tag",
                        $"</{tag}> is ignored: the open <{plan.Target}> is outside the <{plan.Blocker}> it would have to close first.",
                        offset);
                    break;
                case EndTagOutcome.InsertParagraph:
                    errors.Report("unexpected-end-tag", "</p> matches no open <p> and stands for an empty one, as in a browser.", offset);
                    break;
            }
        }

        /// <summary>
        /// Reports each element still open at end of input whose end tag is not optional, at its start
        /// tag — outermost first — or at the end of the input for one whose start tag was implied.
        /// </summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=4CC9B2
        // Hairs-Human:        PENDING
        private void ReportUnclosedElements(int endOfInput)
        {
            if (_errors is null)
                return;

            for (var open = _openElements.First; open is not null; open = open.Inner)
            {
                var element = open.Element;
                if (HtmlForeignContent.IsHtml(element) &&
                    (OptionalEndTagElements.Contains(element.LocalName) || TextElements.Contains(element.LocalName)))
                {
                    continue;
                }

                _errors.Report("unclosed-element",
                    $"<{element.LocalName}> is still open at the end of the input.",
                    _startTags!.TryGetValue(element, out var start) ? start : endOfInput);
            }
        }
    }

    /// <summary>A few element names for a message: the first five, and how many more.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=2B95A2
    // Hairs-Human:        PENDING
    private static string ListElements(List<string> names)
    {
        var shown = string.Join(", ", names.Take(5).Select(name => $"<{name}>"));
        return names.Count > 5 ? $"{shown} and {names.Count - 5} more" : shown;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=EDC480
    // Hairs-Human:        PENDING
    private static string VoidEndTagMessage(string tag) =>
        tag is "br"
            ? "</br> is read as <br>, a line break, as a browser reads it."
            : $"</{tag}> ends a void element, which has no end tag; it is ignored.";
}
