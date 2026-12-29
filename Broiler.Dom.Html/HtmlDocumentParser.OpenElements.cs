// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   23
// Annotated:        23/23
// Exempt:           33
// Human-reviewed:   0/23
// IP risk:          Low
// Security risk:    High
// Criteria:         22/21
// Resource impact:  2/10 max
// Unverified:       23
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=CA4D8F
// Hairs-Falsified-If: a search of the open elements takes longer when more of them are open
// Hairs-Human:        PENDING
public sealed partial class HtmlDocumentParser
{
    /// <summary>
    /// How far a search of the open elements reaches (HTML §13.2.4.2, "has an element in the specific scope"):
    /// up to the nearest one that bounds the scope. The MathML and SVG elements that do
    /// (<see cref="HtmlForeignContent.IsForeignScopeBoundary"/>) bound each of these but the table scope.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=None; Resources=0; Fingerprint=52DE07
    // Hairs-Human:        PENDING
    private enum Scope
    {
        /// <summary>What the Standard only calls "in scope" (<see cref="ScopeBoundaries"/>).</summary>
        Default,

        /// <summary>List item scope, which an <c>ol</c> and a <c>ul</c> bound as well.</summary>
        ListItem,

        /// <summary>Button scope, which a <c>button</c> bounds as well.</summary>
        Button,

        /// <summary>Table scope, which only a <c>table</c> and a <c>template</c> bound.</summary>
        Table,

        /// <summary>Up to a special element (<see cref="SpecialElements"/>), where "any other end tag" stops.</summary>
        Special,

        /// <summary>
        /// Up to a special element that is no <c>address</c>, <c>div</c> or <c>p</c>, where the start tag of a
        /// list item, a term or a description stops that ends the last one.
        /// </summary>
        Item,
    }

    /// <summary>What tree construction has to know of an open element, which it knows by its name.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=5F3B9B
    // Hairs-Human:        PENDING
    [Flags]
    private enum OpenElementKinds : byte
    {
        None = 0,

        /// <summary>It bounds <see cref="Scope.Default"/>, and so the list item and the button scope.</summary>
        BoundsScope = 1,

        /// <summary>It bounds <see cref="Scope.Special"/>.</summary>
        Special = 2,

        /// <summary>It bounds <see cref="Scope.Item"/>.</summary>
        BoundsItems = 4,

        /// <summary>It is a table, a part of one, or a template, which takes the parts of a table too.</summary>
        TablePart = 8,

        /// <summary>It is an SVG or MathML element.</summary>
        Foreign = 16,

        /// <summary>It is a <c>template</c>.</summary>
        Template = 32,

        /// <summary>It is one of the <see cref="FormattingElements"/>.</summary>
        Formatting = 64,

        /// <summary>
        /// A formatting element that is not closed in it ends with it: a cell, a caption, a template, or an
        /// <c>object</c>, <c>applet</c> or <c>marquee</c>. It begins with a marker in the list of those.
        /// </summary>
        Marked = 128,
    }

    /// <summary>
    /// An open element. It knows the nearest elements that a search can end at, from itself outwards, because it
    /// takes them over from the one that it is opened in. So no search goes through what is open in between.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=50E5E5
    // Hairs-Falsified-If: an open element is nearer to the current node than the one of its kind that the current node knows
    // Hairs-Human:        PENDING
    private sealed class OpenElement(DomElement element, OpenElementKinds kinds, OpenElement? outerOfName)
    {
        /// <summary>The element. Where the adoption agency makes a copy of it, that takes its place here.</summary>
        public DomElement Element { get; set; } = element;

        /// <summary>The open element right around this one, or <see langword="null"/> for the first.</summary>
        public OpenElement? Outer { get; set; }

        /// <summary>The open element right inside this one, or <see langword="null"/> for the current node.</summary>
        public OpenElement? Inner { get; set; }

        /// <summary>The next one outwards with the same name. It may have been closed since.</summary>
        public OpenElement? OuterOfName { get; } = outerOfName;

        /// <summary>
        /// Grows from the first open element to the current node. Only a formatting element that the adoption agency
        /// has moved into a block has the same as that block.
        /// </summary>
        public int Order { get; set; }

        /// <summary>Whether it is still open. The list of formatting elements keeps some that are not.</summary>
        public bool IsOpen { get; set; } = true;

        /// <summary>Whether it is in the list of active formatting elements.</summary>
        public bool IsListed { get; set; }

        /// <summary>The nearest one that bounds <see cref="Scope.Default"/>.</summary>
        public OpenElement? ScopeBoundary { get; private set; }

        /// <summary>The nearest one that bounds <see cref="Scope.Item"/>.</summary>
        public OpenElement? ItemBoundary { get; private set; }

        /// <summary>The nearest table, part of a table or template.</summary>
        public OpenElement? TablePart { get; private set; }

        /// <summary>
        /// The outermost of the SVG and MathML elements around this one that have no HTML element in between, or
        /// <see langword="null"/> when this one is HTML.
        /// </summary>
        public OpenElement? ForeignRoot { get; private set; }

        /// <summary>
        /// The nearest form around what goes into this element, which can be the element itself, or
        /// <see langword="null"/>. It can also be a form that a <c>&lt;/form&gt;</c> has ended: what was open in it then
        /// is still in it. What goes into a template belongs to no form, whatever this says there.
        /// </summary>
        public DomElement? Form { get; set; }

        /// <summary>Whether it is the first, which no tag closes: the body, or the context of a fragment.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.4; IP=None; Security=High; Resources=0; Fingerprint=1C9F61
        // Hairs-Falsified-If: it is false for the context of a fragment, so an end tag in the markup closes that
        // Hairs-Human:        PENDING
        public bool IsFirst => Order == 0;

        /// <summary>
        /// Whether it is open inside <paramref name="other"/>. Not for a formatting element, which can have the
        /// same order as the block that it is in.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=0; Fingerprint=86BAB1
        // Hairs-Falsified-If: it is true for a block and the formatting element that the adoption agency has just moved into it
        // Hairs-Human:        PENDING
        public bool IsInside(OpenElement other) => Order > other.Order;

        /// <summary>Whether it is of the kind.</summary>
        // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=0; Fingerprint=CC9E96
        // Hairs-Falsified-If: an SVG element that is only called template, table or b is of one of the kinds that the HTML elements of these names are of
        // Hairs-Human:        PENDING
        public bool Is(OpenElementKinds kind) => (kinds & kind) != 0;

        /// <summary>
        /// Finds the nearest elements again: itself, where it is of the kind, and else those of the element around it.
        /// Returns whether any is another one than before.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=0; Fingerprint=4F57FF
        // Hairs-Falsified-If: a </form> that ends the form around "<form><span>" leaves the span with the form as its nearest boundary
        // Hairs-Human:        PENDING
        public bool FindNearest()
        {
            var before = (ScopeBoundary, ItemBoundary, TablePart, ForeignRoot);
            ScopeBoundary = Is(OpenElementKinds.BoundsScope) ? this : Outer?.ScopeBoundary;
            ItemBoundary = Is(OpenElementKinds.BoundsItems) ? this : Outer?.ItemBoundary;
            TablePart = Is(OpenElementKinds.TablePart) ? this : Outer?.TablePart;
            ForeignRoot = Is(OpenElementKinds.Foreign) ? Outer?.ForeignRoot ?? this : null;
            return before != (ScopeBoundary, ItemBoundary, TablePart, ForeignRoot);
        }
    }

    /// <summary>A name that an open element has or had, and what tree construction has to know of the elements that have it.</summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=465A38
    // Hairs-Falsified-If: an HTML element whose name is in ScopeBoundaries or SpecialElements does not bound that scope
    // Hairs-Human:        PENDING
    private sealed class OpenName(string name)
    {
        private OpenElement? _nearest;

        // The names that are of any kind. All that bounds a scope or is marked is a special element.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=1; Fingerprint=74ABC7
        // Hairs-Falsified-If: a name in ScopeBoundaries, SpecialElements, TableEndTags or FormattingElements is missing
        // Hairs-Human:        PENDING
        private static readonly FrozenDictionary<string, OpenElementKinds> KindsOfNames =
            SpecialElements.Concat(FormattingElements).ToFrozenDictionary(static name => name, KindsOf, StringComparer.Ordinal);

        /// <summary>What an HTML element of the name is. Of an SVG or MathML element the name alone does not say it.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=0; Fingerprint=E9E18C
        // Hairs-Falsified-If: an element with a name of its own, such as x-y, bounds a scope
        // Hairs-Human:        PENDING
        public OpenElementKinds Kinds { get; } = KindsOfNames.GetValueOrDefault(name);

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=0; Fingerprint=1914E5
        // Hairs-Falsified-If: an address, a div or a p keeps the list item around it open when another one begins
        // Hairs-Human:        PENDING
        private static OpenElementKinds KindsOf(string name) => FormattingElements.Contains(name)
            ? OpenElementKinds.Formatting
            : OpenElementKinds.Special |
                (name is "address" or "div" or "p" ? 0 : OpenElementKinds.BoundsItems) |
                (ScopeBoundaries.Contains(name) ? OpenElementKinds.BoundsScope : 0) |
                (TableEndTags.Contains(name) || name is "template" ? OpenElementKinds.TablePart : 0) |
                (name is "template" ? OpenElementKinds.Template : 0) |
                (name is "td" or "th" or "caption" or "template" or "object" or "applet" or "marquee" ? OpenElementKinds.Marked : 0);

        /// <summary>
        /// The nearest open element of the name. One that is closed stays behind it until it would be the nearest,
        /// and is dropped then, so that closing an element does not have to look its name up.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=4E18B1
        // Hairs-Falsified-If: an element that has been closed is returned, or none while one of the name is open further out
        // Hairs-Human:        PENDING
        public OpenElement? Nearest
        {
            get
            {
                while (_nearest is { IsOpen: false })
                    _nearest = _nearest.OuterOfName;
                return _nearest;
            }
            set => _nearest = value;
        }
    }

    /// <summary>
    /// The stack of open elements (HTML §13.2.4.2), from the first one inwards to the current node. No question about
    /// it takes longer when more elements are open: a page can nest them as deep as it likes, and asks with
    /// almost every tag.
    /// </summary>
    /// <remarks>
    /// It was a list, which a search went through from the current node to what it looked for, or to what bounds it.
    /// The elements are linked to each other now, and each knows where a search from it ends. One can also leave the
    /// middle, or move into a block as in the adoption agency algorithm, and the others stay as they are.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=5D8832
    // Hairs-Falsified-If: after some sequence of tags it holds other elements than the Standard's stack, or holds them in another order
    // Hairs-Human:        PENDING
    private sealed class OpenElements
    {
        // The names of the HTML elements. The tokenizer has the ASCII letters of a name in lower case, and two names
        // that still differ, such as É and é, are the names of different elements.
        private readonly Dictionary<string, OpenName> _names = new(StringComparer.Ordinal);

        // The names of the SVG and MathML elements, in any ASCII case, because an SVG element can have capitals in
        // its name. Most of what is parsed has none of these.
        private Dictionary<string, OpenName>? _foreignNames;

        /// <summary>The body, or the context of a fragment. It stays for the whole parse.</summary>
        public OpenElement First { get; private set; } = null!;

        /// <summary>The current node.</summary>
        public OpenElement Current { get; private set; } = null!;

        /// <summary>Opens an element in the current node, and makes it the current node.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=AC8EA4
        // Hairs-Falsified-If: the second <nobr> of "<div><nobr>a</div><nobr>b" goes into the one that was opened again in front of it, or the <form> of "<svg><tr><foreignObject><form>a" stays empty as in a table
        // Hairs-Human:        PENDING
        public OpenElement Push(DomElement element)
        {
            var isHtml = HtmlForeignContent.IsHtml(element);
            var names = isHtml ? _names : _foreignNames ??= new(DomNameComparer.AsciiIgnoreCase);
            var key = isHtml ? element.LocalName : element.TagName;
            ref var name = ref CollectionsMarshal.GetValueRefOrAddDefault(names, key, out _);
            name ??= new OpenName(key);

            var kinds = isHtml ? name.Kinds
                : HtmlForeignContent.IsForeignScopeBoundary(element)
                    ? OpenElementKinds.Foreign | OpenElementKinds.BoundsScope | OpenElementKinds.Special | OpenElementKinds.BoundsItems
                    : OpenElementKinds.Foreign;
            var open = new OpenElement(element, kinds, name.Nearest);
            name.Nearest = open;

            if (Current is null)
            {
                First = Current = open;
                open.FindNearest();
            }
            else
            {
                Link(open, Current);
            }

            return open;
        }

        /// <summary>Takes out an element, but none that is open in it.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=75AA40
        // Hairs-Falsified-If: the <tr> of "<a><table><a><tr>" is ignored, as if the table had gone with the first link
        // Hairs-Human:        PENDING
        public void Remove(OpenElement element)
        {
            element.IsOpen = false;
            Unlink(element);
        }

        /// <summary>
        /// Moves a formatting element right inside of <paramref name="block"/>, which is open in it. No other element
        /// of its name is open between the two, so that its place among those stays the same.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=High; Resources=1; Fingerprint=D11E18
        // Hairs-Falsified-If: after "<b><p>a</b>" the next text goes into the <b>, or a </p> does not find its paragraph
        // Hairs-Human:        PENDING
        public void MoveInto(OpenElement element, OpenElement block)
        {
            Unlink(element);
            Link(element, block);
        }

        /// <summary>
        /// Finds the nearest form of <paramref name="block"/> again, and of what is open in it, after the adoption agency
        /// has taken the block out of a formatting element.
        /// </summary>
        /// <remarks>
        /// A <c>&lt;/form&gt;</c> can have ended a form between the two, and the block leaves that. A form that is still
        /// open is never left: it is a special element, so it would be the block, and takes along what is in it.
        /// </remarks>
        /// <param name="outermost">The outermost of the formatting elements that went with the block, or the block itself.</param>
        /// <param name="block">The block.</param>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.4.7; IP=Low; Security=Medium; Resources=2; Fingerprint=2BFC45
        // Hairs-Falsified-If: after "<b><form><div></form></b><table><form><tr><td><input></table>" the input does not belong to the second form
        // Hairs-Human:        PENDING
        public static void LeaveEndedForms(OpenElement outermost, OpenElement block)
        {
            var form = outermost.Outer!.Form;
            for (var open = outermost; !ReferenceEquals(open, block); open = open.Inner!)
                open.Form = form;

            var left = block.Form;
            if (ReferenceEquals(left, form) || ReferenceEquals(left, block.Element))
                return;

            for (OpenElement? open = block; open is not null && ReferenceEquals(open.Form, left); open = open.Inner)
                open.Form = form;
        }

        /// <summary>The nearest open HTML element of the name, the first one included.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=7908AF
        // Hairs-Falsified-If: an end tag that is written in another ASCII case than the start tag leaves the element open
        // Hairs-Human:        PENDING
        public OpenElement? Nearest(string name) => _names.TryGetValue(name, out var open) ? open.Nearest : null;

        /// <summary>
        /// The nearest open SVG or MathML element whose tag name is this one in any ASCII case, when no HTML element is
        /// open in it, or <see langword="null"/>. Only asked when the current node is an SVG or MathML element.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.5; IP=Low; Security=High; Resources=1; Fingerprint=F7DA2E
        // Hairs-Falsified-If: the </path> in "<svg><path><foreignObject><p><svg></path>" finds the path of the outer svg, or a </foreignobject> does not find a foreignObject
        // Hairs-Human:        PENDING
        public OpenElement? NearestForeign(string tagName) =>
            _foreignNames!.TryGetValue(tagName, out var open) && open.Nearest is { } nearest && !Current.ForeignRoot!.IsInside(nearest)
                ? nearest
                : null;

        /// <summary>
        /// The nearest element inside <paramref name="element"/> that bounds the scope, and so keeps a tag from reaching
        /// that, or <see langword="null"/>.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=7C5D74
        // Hairs-Falsified-If: a </form> or a </b> in a table cell reaches past the cell, or an SVG element named table keeps a </div> from closing the div around the svg
        // Hairs-Human:        PENDING
        public OpenElement? FindBoundaryIn(OpenElement element, Scope scope)
        {
            var boundary = scope switch
            {
                Scope.ListItem => Innermost(Current.ScopeBoundary, Innermost(Nearest("ol"), Nearest("ul"))),
                Scope.Button => Innermost(Current.ScopeBoundary, Nearest("button")),
                Scope.Table => Innermost(Nearest("table"), Nearest("template")),
                Scope.Special => Innermost(Current.ItemBoundary, Innermost(Nearest("div"), Innermost(Nearest("p"), Nearest("address")))),
                Scope.Item => Current.ItemBoundary,
                _ => Current.ScopeBoundary,
            };
            return boundary is not null && boundary.IsInside(element) ? boundary : null;
        }

        /// <summary>The one of two open elements that is nearer to the current node. Either may be missing.</summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=None; Security=High; Resources=0; Fingerprint=21BFE0
        // Hairs-Falsified-If: the outer one is returned, so that in "<dl><dt>a<dl><dd>b<dt>c" the c goes into the list around it
        // Hairs-Human:        PENDING
        public static OpenElement? Innermost(OpenElement? one, OpenElement? other) =>
            one is null || other?.IsInside(one) == true ? other : one;

        // Puts an element right inside of another, between that and what is open in it.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=C5991B
        // Hairs-Falsified-If: an element that is pushed has not the greatest order of all that are open
        // Hairs-Human:        PENDING
        private void Link(OpenElement element, OpenElement outer)
        {
            var inner = outer.Inner;
            element.Order = inner is null ? outer.Order + 1 : outer.Order;
            element.Outer = outer;
            element.Inner = inner;
            element.Form = element.Element.HasTag("form") ? element.Element : outer.Form;
            outer.Inner = element;
            if (inner is null)
                Current = element;
            else
                inner.Outer = element;
            element.FindNearest();
        }

        // Takes an element out from between its neighbours. What is open in it finds the nearest elements again, as
        // far as that makes a difference: a form is the nearest special element of what is right in it, and an HTML
        // element parts the SVG around it from the one in it. It does so once at most for each element, because
        // the next form or link that ends like that began further in.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.4.2; IP=Low; Security=High; Resources=1; Fingerprint=BBAA6B
        // Hairs-Falsified-If: the </foreignObject> of "<svg><foreignObject><form><svg></form></foreignObject>" is ignored
        // Hairs-Human:        PENDING
        private void Unlink(OpenElement element)
        {
            var (outer, inner) = (element.Outer!, element.Inner);
            outer.Inner = inner;
            if (inner is null)
            {
                Current = outer;
                return;
            }

            inner.Outer = outer;
            while (inner is not null && inner.FindNearest())
                inner = inner.Inner;
        }
    }
}
