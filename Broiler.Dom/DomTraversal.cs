// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   29
// Annotated:        29/29
// Exempt:           20
// Human-reviewed:   0/29
// IP risk:          Low
// Security risk:    Medium
// Criteria:         26/0
// Resource impact:  6/10 max
// Unverified:       29
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.3; IP=None; Security=Low; Resources=0; Fingerprint=B25DD3
// Hairs-Falsified-If: a member's bit differs from the DOM Standard's NodeFilter constant of the same name (Element 0x1, Text 0x4, Comment 0x80, Document 0x100, DocumentFragment 0x400), so a script-supplied mask selects another node kind
// Hairs-Human:        PENDING
[Flags]
public enum DomWhatToShow : uint
{
    None = 0,
    Element = 0x1,
    Text = 0x4,
    Comment = 0x80,
    Document = 0x100,
    DocumentFragment = 0x400,
    All = uint.MaxValue
}

// Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.3; IP=None; Security=Low; Resources=0; Fingerprint=AA22D8
// Hairs-Falsified-If: a member's value differs from the NodeFilter constants 1 (accept), 2 (reject) and 3 (skip), so a numeric filter return cast by the script binding is read as another verdict
// Hairs-Human:        PENDING
public enum DomFilterResult
{
    Accept = 1,
    Reject = 2,
    Skip = 3
}

// Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.2; IP=Low; Security=Medium; Resources=6; Fingerprint=102B9A
// Hairs-Falsified-If: nextSibling() on a walker whose current node has been removed from its tree throws NullReferenceException, because the null parent reaches Evaluate, instead of returning null
// Hairs-Human:        PENDING
public sealed class DomTreeWalker
{
    private readonly Func<DomNode, DomFilterResult>? _filter;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=1BD5F5
    // Hairs-Falsified-If: a null root is accepted and the first traversal call throws NullReferenceException instead of the constructor throwing ArgumentNullException
    // Hairs-Human:        PENDING
    public DomTreeWalker(DomNode root, DomWhatToShow whatToShow = DomWhatToShow.All, Func<DomNode, DomFilterResult>? filter = null)
    {
        Root = root ?? throw new ArgumentNullException(nameof(root));
        CurrentNode = root;
        WhatToShow = whatToShow;
        _filter = filter;
    }

    public DomNode Root { get; }

    public DomWhatToShow WhatToShow { get; }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.2; IP=Low; Security=Medium; Resources=3; Fingerprint=DAB08F
    // Hairs-Falsified-If: assigning a node that is neither the root nor its descendant throws, although the DOM Standard's currentNode setter accepts any node and a walk continues from it
    // Hairs-Human:        PENDING
    public DomNode CurrentNode
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.2; IP=Low; Security=Medium; Resources=3; Fingerprint=4DA391
    // Hairs-Falsified-If: starting from a current node inside the root, the walk returns or makes current an accepted node above the root instead of stopping at the root
    // Hairs-Human:        PENDING
    public DomNode? ParentNode()
    {
        var node = CurrentNode;
        
        while (node is not null && !ReferenceEquals(node, Root))
        {
            node = node.ParentNode;
        
            if (node is not null && Evaluate(node) == DomFilterResult.Accept)
                return CurrentNode = node;
        }
        
        return null;
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6; IP=Low; Security=Medium; Resources=1; Fingerprint=4B3EEB
    // Hairs-Falsified-If: a filter that calls this walker's nextNode() re-entrantly is run to completion instead of being refused with InvalidStateError, so the nested call moves CurrentNode mid-traversal
    // Hairs-Human:        PENDING
    private DomFilterResult Evaluate(DomNode node) => Evaluate(node, WhatToShow, _filter);

    /// <summary>What a walker or an iterator does with <paramref name="node"/> (DOM §6 "filter").</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=2FEDDB
    // Hairs-Falsified-If: the filter is called for a node that whatToShow leaves out
    // Hairs-Human:        PENDING
    internal static DomFilterResult Evaluate(DomNode node, DomWhatToShow whatToShow, Func<DomNode, DomFilterResult>? filter)
    {
        if ((whatToShow & ShowFlag(node.NodeType)) == 0)
            return DomFilterResult.Skip;

        return filter?.Invoke(node) ?? DomFilterResult.Accept;
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6; IP=Low; Security=Low; Resources=0; Fingerprint=BEF340
    // Hairs-Falsified-If: a DocumentType node maps to no flag, so a traversal with DomWhatToShow.All never returns the doctype although node type 10 corresponds to bit 0x200
    // Hairs-Human:        PENDING
    private static DomWhatToShow ShowFlag(DomNodeType nodeType) => nodeType switch
    {
        DomNodeType.Element => DomWhatToShow.Element,
        DomNodeType.Text => DomWhatToShow.Text,
        DomNodeType.Comment => DomWhatToShow.Comment,
        DomNodeType.Document => DomWhatToShow.Document,
        DomNodeType.DocumentFragment => DomWhatToShow.DocumentFragment,
        _ => DomWhatToShow.None
    };

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=D8849B
    // Hairs-Falsified-If: the call passes forward: false, so firstChild() returns the last acceptable child instead of the first
    // Hairs-Human:        PENDING
    public DomNode? FirstChild() => TraverseChildren(forward: true);

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.2; IP=Low; Security=Medium; Resources=6; Fingerprint=D0A4A7
    // Hairs-Falsified-If: when a skipped child's descendants are all skipped or rejected, an acceptable later sibling is not found and null is returned, because the walk never climbs back out of the skipped subtree
    // Hairs-Human:        PENDING
    private DomNode? TraverseChildren(bool forward)
    {
        var node = forward ? CurrentNode.FirstChild : CurrentNode.LastChild;
        
        while (node is not null)
        {
            var result = Evaluate(node);
            
            if (result == DomFilterResult.Accept)
                return CurrentNode = node;
        
            if (result == DomFilterResult.Skip)
            {
                var child = forward ? node.FirstChild : node.LastChild;
                if (child is not null)
                {
                    node = child;
                    continue;
                }
            }

            // No acceptable node below this one: move to its next sibling, climbing out of every
            // skipped subtree that has none, and stop on reaching the node the walk started from.
            while (true)
            {
                var sibling = forward ? node.NextSibling : node.PreviousSibling;
                if (sibling is not null)
                {
                    node = sibling;
                    break;
                }
            
                var parent = node.ParentNode;
                if (parent is null || ReferenceEquals(parent, Root) || ReferenceEquals(parent, CurrentNode))
                    return null;
                
                node = parent;
            }
        }
        return null;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=DE8D44
    // Hairs-Falsified-If: the call passes forward: true, so lastChild() returns the first acceptable child instead of the last
    // Hairs-Human:        PENDING
    public DomNode? LastChild() => TraverseChildren(forward: false);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=DC077C
    // Hairs-Falsified-If: the call passes forward: false, so nextSibling() walks toward preceding siblings instead of following ones
    // Hairs-Human:        PENDING
    public DomNode? NextSibling() => TraverseSiblings(forward: true);

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.2; IP=Low; Security=Medium; Resources=6; Fingerprint=028BE6
    // Hairs-Falsified-If: the filter is asked about the root when the walk climbs to it, although the DOM Standard returns null there without filtering it
    // Hairs-Human:        PENDING
    private DomNode? TraverseSiblings(bool forward)
    {
        var node = CurrentNode;
        
        if (ReferenceEquals(node, Root))
            return null;
        
        while (true)
        {
            var sibling = forward ? node.NextSibling : node.PreviousSibling;
            while (sibling is not null)
            {
                node = sibling;
        
                var result = Evaluate(node);
                if (result == DomFilterResult.Accept)
                    return CurrentNode = node;
                
                sibling = forward ? node.FirstChild : node.LastChild;
                
                if (result == DomFilterResult.Reject || sibling is null)
                    sibling = forward ? node.NextSibling : node.PreviousSibling;
            }

            if (node.ParentNode is not { } parent || ReferenceEquals(parent, Root))
                return null;
            
            node = parent;
            
            if (Evaluate(node) == DomFilterResult.Accept)
                return null;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=210752
    // Hairs-Falsified-If: the call passes forward: true, so previousSibling() walks toward following siblings instead of preceding ones
    // Hairs-Human:        PENDING
    public DomNode? PreviousSibling() => TraverseSiblings(forward: false);

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.2; IP=Low; Security=Medium; Resources=6; Fingerprint=4FD95E
    // Hairs-Falsified-If: the filter is asked about the current node before the walk leaves it, or about any node twice in one call, although the DOM Standard starts from an accept result and filters each node it reaches once
    // Hairs-Human:        PENDING
    public DomNode? NextNode()
    {
        var node = CurrentNode;
        var result = DomFilterResult.Accept;

        while (true)
        {
            while (result != DomFilterResult.Reject && node.FirstChild is { } child)
            {
                node = child;
                result = Evaluate(node);

                if (result == DomFilterResult.Accept)
                    return CurrentNode = node;
            }

            DomNode? sibling = null;

            for (DomNode? temporary = node; temporary is not null; temporary = temporary.ParentNode)
            {
                if (ReferenceEquals(temporary, Root))
                    return null;

                sibling = temporary.NextSibling;

                if (sibling is not null)
                    break;
            }

            if (sibling is null)
                return null;

            node = sibling;
            result = Evaluate(node);

            if (result == DomFilterResult.Accept)
                return CurrentNode = node;
        }
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.2; IP=Low; Security=Medium; Resources=6; Fingerprint=D5AD45
    // Hairs-Falsified-If: the filter is asked about a node twice in one call, or, starting from a current node inside the root, the walk returns a node that lies outside the root instead of stopping at the root
    // Hairs-Human:        PENDING
    public DomNode? PreviousNode()
    {
        var node = CurrentNode;

        while (!ReferenceEquals(node, Root))
        {
            var sibling = node.PreviousSibling;

            while (sibling is not null)
            {
                node = sibling;
                var result = Evaluate(node);

                while (result != DomFilterResult.Reject && node.LastChild is { } last)
                {
                    node = last;
                    result = Evaluate(node);
                }

                if (result == DomFilterResult.Accept)
                    return CurrentNode = node;

                sibling = node.PreviousSibling;
            }

            if (ReferenceEquals(node, Root) || node.ParentNode is not { } parent)
                return null;

            node = parent;

            if (Evaluate(node) == DomFilterResult.Accept)
                return CurrentNode = node;
        }

        return null;
    }
}

// Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.1; IP=Low; Security=Medium; Resources=6; Fingerprint=C0B7FF
// Hairs-Falsified-If: a sequence of nextNode() calls returns a node a second time, or passes over one, because a node was removed in between
// Hairs-Human:        PENDING
public sealed class DomNodeIterator : IDisposable
{
    private readonly Func<DomNode, DomFilterResult>? _filter;

    // The document whose removals move the iterator. Kept, because the root can be adopted by another
    // document before the iterator is disposed of.
    private readonly DomDocument _document;

    // Where the iterator is, and where a NextNode or PreviousNode call under way has got to: its filter
    // can remove nodes, the one it is asked about included.
    private Place _reference;
    private Place _candidate;
    private bool _disposed;

    // The gap just before or just after a node in the flat, tree-ordered list of nodes.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.1; IP=None; Security=None; Resources=0; Fingerprint=DFEC39
    // Hairs-Human:        PENDING
    private record struct Place(DomNode? Node, bool IsBefore);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=2; Fingerprint=028822
    // Hairs-Falsified-If: an iterator that is never disposed stays reachable from its document's Mutated event for the lifetime of the document
    // Hairs-Human:        PENDING
    public DomNodeIterator(DomNode root, DomWhatToShow whatToShow = DomWhatToShow.All, Func<DomNode, DomFilterResult>? filter = null)
    {
        Root = root ?? throw new ArgumentNullException(nameof(root));
        WhatToShow = whatToShow;
        _reference = new Place(root, IsBefore: true);
        _document = root.OwnerDocument;
        _document.Mutated += OnMutation;
        _filter = filter;
    }

    public DomNode Root { get; }

    public DomWhatToShow WhatToShow { get; }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=ADF4C6
    // Hairs-Human:        PENDING
    public DomNode ReferenceNode => _reference.Node!;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=41C75B
    // Hairs-Human:        PENDING
    public bool PointerBeforeReferenceNode => _reference.IsBefore;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=ECFD08
    // Hairs-Falsified-If: a disposed iterator is still reachable from a document's Mutated event, as when the root was adopted into another document in the meantime
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _document.Mutated -= OnMutation;
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.1; IP=Low; Security=Medium; Resources=5; Fingerprint=D9AF9D
    // Hairs-Falsified-If: when the removed reference node's previous sibling has children, the reference becomes that sibling itself instead of its last inclusive descendant
    // Hairs-Human:        PENDING
    private void OnMutation(DomMutationRecord mutation)
    {
        if (mutation.Type != DomMutationType.ChildList || mutation.RemovedNodes is not { Count: > 0 } ||
            !Root.Contains(mutation.Target))
        {
            return;
        }

        foreach (var removed in mutation.RemovedNodes)
        {
            _reference = AfterRemoval(_reference, removed, mutation);
            _candidate = AfterRemoval(_candidate, removed, mutation);
        }
    }

    // The DOM's "NodeIterator pre-removing steps" (§6.1), run just after the removal rather than just
    // before it: the record tells where the node was. A moveBefore reports its removal when the node
    // already is in its new place, which may come next to its old one: hence the two comparisons.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.1; IP=Low; Security=Medium; Resources=5; Fingerprint=14EE3D
    // Hairs-Falsified-If: a place inside a removed subtree ends up anywhere but in the gap the subtree left
    // Hairs-Human:        PENDING
    private Place AfterRemoval(Place place, DomNode removed, DomMutationRecord mutation)
    {
        if (!removed.Contains(place.Node))
            return place;

        if (place.IsBefore)
        {
            var next = mutation.NextSibling ?? mutation.Target.NextInTree(Root, skipChildren: true);
            
            if (ReferenceEquals(next, removed))
                next = removed.NextInTree(Root, skipChildren: true);
            
            if (next is not null)
                return new Place(next, IsBefore: true);
        }

        if (mutation.PreviousSibling is not { } previous)
            return new Place(mutation.Target, IsBefore: false);

        while ((ReferenceEquals(previous.LastChild, removed) ? removed.PreviousSibling : previous.LastChild) is { } last)
            previous = last;
        
        return new Place(previous, IsBefore: false);
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.1; IP=Low; Security=Medium; Resources=6; Fingerprint=32E9D8
    // Hairs-Falsified-If: with no mutation between calls, nextNode() returns a node that precedes the reference node in tree order, or returns the reference node again while the pointer is after it
    // Hairs-Human:        PENDING
    public DomNode? NextNode() => Traverse(forward: true);

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.1; IP=Low; Security=Medium; Resources=6; Fingerprint=3BE901
    // Hairs-Falsified-If: with no mutation between calls, previousNode() returns a node that follows the reference node in tree order, or returns the reference node again while the pointer is before it
    // Hairs-Human:        PENDING
    public DomNode? PreviousNode() => Traverse(forward: false);

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6.1; IP=Low; Security=Medium; Resources=6; Fingerprint=C1D6DF
    // Hairs-Falsified-If: a call that finds no node, or whose filter throws, moves the iterator
    // Hairs-Human:        PENDING
    private DomNode? Traverse(bool forward)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        
        var outer = _candidate;
        _candidate = _reference;
        
        try
        {
            while (true)
            {
                // Over the node the gap is next to, if it lies in this direction, or else over the one
                // beyond it.
                var node = _candidate.IsBefore == forward ? _candidate.Node
                    : forward ? _candidate.Node!.NextInTree(Root)
                    : _candidate.Node!.PreviousInTree(Root);
        
                if (node is null)
                    return null;

                _candidate = new Place(node, IsBefore: !forward);
                
                if (Evaluate(node) == DomFilterResult.Accept)
                {
                    // If the filter removed the node, this place has moved to the gap that the node left.
                    _reference = _candidate;
                    return node;
                }
            }
        }
        finally
        {
            _candidate = outer;
        }
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s6; IP=Low; Security=Medium; Resources=1; Fingerprint=87531D
    // Hairs-Falsified-If: a filter that calls this iterator's nextNode() re-entrantly is run to completion instead of being refused with InvalidStateError, so the nested call moves ReferenceNode mid-traversal
    // Hairs-Human:        PENDING
    private DomFilterResult Evaluate(DomNode node) => DomTreeWalker.Evaluate(node, WhatToShow, _filter);
}
