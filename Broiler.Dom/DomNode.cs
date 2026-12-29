// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   51
// Annotated:        51/51
// Exempt:           11
// Human-reviewed:   0/51
// IP risk:          Low
// Security risk:    High
// Criteria:         8/6
// Resource impact:  5/10 max
// Unverified:       51
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Broiler.Dom;

// Hairs-AI:           Origin=Original; IP=Low; Security=Medium; Resources=4; Fingerprint=7EB440
// Hairs-Human:        PENDING
public abstract partial class DomNode(DomNodeType nodeType, DomDocument? ownerDocument)
{
    // Created on demand: text, comments and doctypes never have a child, and many elements never do. Most of
    // those that do have one, so the list begins with room for that.
    private List<DomNode>? _children;
    private ReadOnlyCollection<DomNode>? _childNodes;
    private DomDocument? _ownerDocument = ownerDocument;

    // Where this node last stood among its siblings. Only a hint: a sibling that comes or goes before
    // the node moves it without touching this, so IndexInParent checks it and looks again when it is off.
    private int _indexHint;

    // The version without the changes that still wait to be counted, and how many of those this node has to
    // count and to pass to its parent (see MarkChanged).
    private ulong _treeVersion;
    private uint _uncountedChanges;

    public DomNodeType NodeType { get; } = nodeType;

    /// <summary>
    /// The character data of a text/comment node (DOM <c>nodeValue</c>); <c>null</c> for
    /// element and document nodes. Lets a consumer read a node's text through the canonical
    /// type without depending on the concrete node class — e.g. a host that represents text
    /// with its own <see cref="DomNodeType.Text"/> node subtype can override this.
    /// </summary>
    public virtual string? NodeValue => null;

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=1; Fingerprint=85E8C8
    // Hairs-Human:        PENDING
    public void Remove() => ParentNode?.RemoveChild(this);

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=0; Fingerprint=B155D0
    // Hairs-Human:        PENDING
    public virtual DomDocument OwnerDocument => _ownerDocument ?? throw new InvalidOperationException("The document node owns itself.");

    public DomNode? ParentNode { get; private set; }

    /// <summary>The children in tree order, as a live read-only view.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=9AC705
    // Hairs-Human:        PENDING
    public IReadOnlyList<DomNode> ChildNodes => _childNodes ??= CanHaveChildren ? OwnChildren().AsReadOnly() : [];

    // The children as they are now, without creating the list to find out there are none. Not to be
    // held across a call that can change them.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=2B8070
    // Hairs-Human:        PENDING
    private ReadOnlySpan<DomNode> Children => CollectionsMarshal.AsSpan(_children);

    // The list itself, for a change or a live view. The exchange makes threads that read ChildNodes
    // for the first time at once agree on one list, so that no view is left on a list of its own.
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=FE9786
    // Hairs-Human:        PENDING
    private List<DomNode> OwnChildren() => _children ?? Interlocked.CompareExchange(ref _children, new List<DomNode>(1), null) ?? _children;

    // This node's place among its siblings; it must have a parent. Looks at the hint first and then
    // outward from it, so it takes as many steps as siblings before it came or went since it was last
    // asked, and a walk from sibling to sibling keeps the hints right as it goes. Every thread reading
    // an unchanging tree stores the same, correct value.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=D2F713
    // Hairs-Human:        PENDING
    internal int IndexInParent
    {
        get
        {
            var siblings = ParentNode!._children!;
            var hint = _indexHint;

            if ((uint)hint < (uint)siblings.Count && ReferenceEquals(siblings[hint], this))
                return hint;

            var above = Math.Clamp(hint, 0, siblings.Count);
            for (var below = above - 1; below >= 0 || above < siblings.Count; below--, above++)
            {
                if (below >= 0 && ReferenceEquals(siblings[below], this))
                    return _indexHint = below;
                if (above < siblings.Count && ReferenceEquals(siblings[above], this))
                    return _indexHint = above;
            }

            return _indexHint = -1;
        }
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=55C36A
    // Hairs-Human:        PENDING
    private DomNode? SiblingAt(int offset)
    {
        if (ParentNode is null)
            return null;

        var siblings = ParentNode.Children;
        var index = IndexInParent + offset;

        if ((uint)index >= (uint)siblings.Length)
            return null;

        var sibling = siblings[index];
        sibling._indexHint = index;

        return sibling;
    }

    // Puts a node that has no parent into the child list at index: only the links, none of the checks,
    // the id index or the notification.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=4BBFED
    // Hairs-Human:        PENDING
    private void LinkChild(int index, DomNode node)
    {
        // What changed inside the node before it came here is no change of its new ancestors, but one of those
        // it had. A node that was not removed first, but moves, still has its old parent here.
        if (node.HasUncountedChanges)
            OwnerDocument.CountChangesIn(node);

        OwnChildren().Insert(index, node);
        node.ParentNode = this;
        node._indexHint = index;
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=587C63
    // Hairs-Human:        PENDING
    private void LinkLastChild(DomNode node) => LinkChild(Children.Length, node);

    // Hairs-AI:           Origin=Original; IP=Low; Security=Medium; Resources=4; Fingerprint=5C8F9E
    // Hairs-Human:        PENDING
    public DomNode ReplaceChild(DomNode node, DomNode child)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(child);

        if (!ReferenceEquals(child.ParentNode, this))
            throw DomException.NotFound("The node to replace is not a child of this node.");

        if (ReferenceEquals(node, child))
            return child;

        var reference = child.NextSibling;
        if (ReferenceEquals(reference, node))
            reference = node.NextSibling;
        EnsurePreInsertValidity(node, reference, child);
        RemoveChild(child);
        InsertBefore(node, reference);
        return child;
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=548839
    // Hairs-Human:        PENDING
    public DomNode? PreviousSibling => SiblingAt(-1);

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=2657BB
    // Hairs-Human:        PENDING
    public DomNode? NextSibling => SiblingAt(+1);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=C69F5E
    // Hairs-Human:        PENDING
    public DomNode? FirstChild => _children is { Count: > 0 } ? _children[0] : null;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=7079E5
    // Hairs-Human:        PENDING
    public DomNode? LastChild => _children is { Count: > 0 } ? _children[^1] : null;

    /// <summary>The DOM <c>parentElement</c>: the parent when it is an element, otherwise <c>null</c>
    /// (a document or fragment parent, or no parent at all).</summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=0; Fingerprint=85508F
    // Hairs-Human:        PENDING
    public DomElement? ParentElement => ParentNode as DomElement;

    // The element-traversal members below are the DOM's ParentNode (children, firstElementChild,
    // lastElementChild, childElementCount) and NonDocumentTypeChildNode (previous/nextElementSibling)
    // mixins. They are declared once here rather than per node class: on a node type the spec does
    // not give them to, the result is simply empty or null.

    /// <summary>
    /// The DOM <c>children</c>: this node's element children in tree order, as a snapshot taken when
    /// read. Text, comment and doctype children are skipped.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=3; Fingerprint=EB608D
    // Hairs-Human:        PENDING
    public IReadOnlyList<DomElement> ChildElements => _children is null ? [] : _children.OfType<DomElement>().ToArray();

    /// <summary>The DOM <c>firstElementChild</c>: the first child that is an element.</summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=2; Fingerprint=41764D
    // Hairs-Human:        PENDING
    public DomElement? FirstElementChild
    {
        get
        {
            foreach (var child in Children)
            {
                if (child is DomElement element)
                    return element;
            }
            return null;
        }
    }

    /// <summary>The DOM <c>lastElementChild</c>: the last child that is an element.</summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=2; Fingerprint=EBE50F
    // Hairs-Human:        PENDING
    public DomElement? LastElementChild
    {
        get
        {
            var children = Children;
            for (var index = children.Length - 1; index >= 0; index--)
            {
                if (children[index] is DomElement element)
                    return element;
            }
            return null;
        }
    }

    /// <summary>The DOM <c>childElementCount</c>: the number of children that are elements.</summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=2; Fingerprint=EFE6D3
    // Hairs-Human:        PENDING
    public int ChildElementCount
    {
        get
        {
            var count = 0;
            foreach (var child in Children)
            {
                if (child is DomElement)
                    count++;
            }
            return count;
        }
    }

    /// <summary>The DOM <c>previousElementSibling</c>: the nearest preceding sibling that is an element.</summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=3; Fingerprint=5B32C1
    // Hairs-Human:        PENDING
    public DomElement? PreviousElementSibling
    {
        get
        {
            for (var node = PreviousSibling; node is not null; node = node.PreviousSibling)
            {
                if (node is DomElement element)
                    return element;
            }
            return null;
        }
    }

    /// <summary>The DOM <c>nextElementSibling</c>: the nearest following sibling that is an element.</summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=3; Fingerprint=7D31B0
    // Hairs-Human:        PENDING
    public DomElement? NextElementSibling
    {
        get
        {
            for (var node = NextSibling; node is not null; node = node.NextSibling)
            {
                if (node is DomElement element)
                    return element;
            }
            return null;
        }
    }

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=2; Fingerprint=DF5AC3
    // Hairs-Human:        PENDING
    public bool IsConnected => GetRootNode(composed: true) is DomDocument;

    // The DOM's "in a document tree": connected, and not only through a shadow host. The walks that keep
    // the document's id index visit every node that enters or leaves the tree, and set this on the way.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=472E25
    // Hairs-Human:        PENDING
    internal bool IsInDocumentTree { get; set; } = nodeType == DomNodeType.Document;

    /// <summary>The number of changes made so far to this node and to what was below it at the time.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=0EE051
    // Hairs-Falsified-If: a change to a descendant, read back at once, leaves the TreeVersion of an ancestor where it was
    // Hairs-Human:        PENDING
    public ulong TreeVersion
    {
        get
        {
            OwnerDocument.CountChanges();
            return _treeVersion;
        }
    }

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=4; Fingerprint=1A832B
    // Hairs-Human:        PENDING
    public DomNode AppendChild(DomNode node) => InsertBefore(node, null);

    // Hairs-AI:           Origin=Original; IP=Low; Security=High; Resources=5; Fingerprint=A6A607
    // Hairs-Falsified-If: Inserting an ancestor under one of its descendants changes the tree instead of rejecting the operation before mutation.
    // Hairs-Human:        PENDING
    public DomNode InsertBefore(DomNode node, DomNode? referenceNode)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (referenceNode is not null && !ReferenceEquals(referenceNode.ParentNode, this))
            throw DomException.NotFound("The reference node is not a child of this node.");

        if (ReferenceEquals(node, referenceNode))
            return node;

        EnsurePreInsertValidity(node, referenceNode);

        if (node is DomDocumentFragment fragment)
        {
            // The children leave from the last to the first: taking the first one out moves all others up.
            var fragmentChildren = fragment.Children.ToArray();
            for (var i = fragmentChildren.Length - 1; i >= 0; i--)
            {
                // A handler of an earlier removal may have moved this one already.
                if (ReferenceEquals(fragmentChildren[i].ParentNode, fragment))
                    fragment.RemoveChild(fragmentChildren[i]);
            }

            foreach (var child in fragmentChildren)
                InsertBefore(child, referenceNode);
            return fragment;
        }

        var targetDocument = OwnerDocument;
        if (!ReferenceEquals(node.OwnerDocument, targetDocument))
            targetDocument.AdoptNode(node);

        if (ReferenceEquals(node.ParentNode, this) && ReferenceEquals(node.NextSibling, referenceNode))
            return node;

        node.ParentNode?.RemoveChild(node);

        // Taking the node from its old parent can run script (DomDocument.Removing), and script can
        // take the reference node away; inserting before a node that is no longer here would put the
        // new one nowhere the caller asked for.
        if (referenceNode is not null && !ReferenceEquals(referenceNode.ParentNode, this))
            throw DomException.NotFound("The reference node is not a child of this node.");

        var index = referenceNode?.IndexInParent ?? Children.Length;
        var previousSibling = index > 0 ? Children[index - 1] : null;
        LinkChild(index, node);

        if (IsInDocumentTree)
            targetDocument.IndexSubtree(node);

        MarkChanged();
        targetDocument.RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.ChildList,
            this,
            AddedNodes: [node],
            PreviousSibling: previousSibling,
            NextSibling: referenceNode));
        return node;
    }

    /// <summary>
    /// The DOM <c>Node.moveBefore()</c> operation: moves <paramref name="node"/> into this parent
    /// before <paramref name="referenceNode"/> <em>atomically</em>, without the
    /// remove-then-insert pair that <see cref="InsertBefore"/> performs.
    /// <para>
    /// The distinction is observable. A removal disconnects the node — an <c>&lt;iframe&gt;</c>
    /// reloads, focus is lost, animations restart, and a render-blocking element stops blocking.
    /// A move never disconnects it: because the spec requires both parents to share a
    /// shadow-including root, the node's connectedness cannot change, so the document's id index
    /// stays valid and is deliberately not churned.
    /// </para>
    /// <para>
    /// DIAGNOSTIC NOTE (WPT issue #1491, problem 27):
    /// <c>dom/nodes/moveBefore/preserve-render-blocking-style.html</c> moves a render-blocking
    /// <c>&lt;style&gt;</c> and asserts the styles survive. With no <c>moveBefore</c> at all the
    /// script threw, the document was never styled, and the test rendered white against
    /// Chromium's 100% green.
    /// </para>
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=86F5AD
    // Hairs-Falsified-If: Moving a node before a reference in its own parent loses the node or uses the reference index from before detachment.
    // Hairs-Human:        PENDING
    public DomNode MoveBefore(DomNode node, DomNode? referenceNode)
    {
        ArgumentNullException.ThrowIfNull(node);

        // Per spec: if the reference IS the node being moved, the move targets the slot after it,
        // which makes moveBefore(n, n) a no-op rather than an error.
        if (ReferenceEquals(referenceNode, node))
            referenceNode = node.NextSibling;

        EnsurePreMoveValidity(node, referenceNode);

        var oldParent = node.ParentNode!;
        if (ReferenceEquals(oldParent, this) && ReferenceEquals(node.NextSibling, referenceNode))
            return node;

        var document = OwnerDocument;

        // Detach from the old parent's child list WITHOUT RemoveChild: that would unindex the
        // subtree and publish a removal record, i.e. exactly the disconnection this operation
        // exists to avoid.
        var oldPreviousSibling = node.PreviousSibling;
        var oldNextSibling = node.NextSibling;
        oldParent._children!.RemoveAt(node.IndexInParent);

        var index = referenceNode?.IndexInParent ?? Children.Length;
        var previousSibling = index > 0 ? Children[index - 1] : null;
        LinkChild(index, node);

        // No Index/UnindexSubtree pair: a move never leaves its tree, so the
        // id index the two would tear down and rebuild is already correct.
        oldParent.MarkChanged();
        if (!ReferenceEquals(oldParent, this))
            MarkChanged();

        // Observers still see the move as a removal from the old parent and an insertion into the
        // new one — the spec queues both records; only the disconnection is skipped.
        document.RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.ChildList,
            oldParent,
            RemovedNodes: [node],
            PreviousSibling: oldPreviousSibling,
            NextSibling: oldNextSibling));
        document.RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.ChildList,
            this,
            AddedNodes: [node],
            PreviousSibling: previousSibling,
            NextSibling: referenceNode));
        return node;
    }

    /// <summary>
    /// The DOM "ensure pre-move validity" steps. Stricter than pre-insert validity in two ways
    /// that matter: the node must <em>already be in the tree</em> (a move has nothing to preserve
    /// otherwise), and it must share this parent's shadow-including root — moving across roots
    /// would change connectedness, which a move is defined never to do.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=BCC591
    // Hairs-Falsified-If: A proposed move between different ordinary roots is accepted even though the node and destination must share a root.
    // Hairs-Human:        PENDING
    private void EnsurePreMoveValidity(DomNode node, DomNode? referenceNode)
    {
        if (this is not (DomDocument or DomDocumentFragment or DomElement))
            throw DomException.HierarchyRequest($"{NodeType} nodes cannot be a moveBefore parent.");

        if (node.IsHostIncludingAncestorOf(this))
            throw DomException.HierarchyRequest("A node cannot be moved into itself or one of its descendants.");

        // Only Element and CharacterData are movable; a fragment has no single identity to
        // preserve, and a doctype/document cannot be repositioned this way.
        if (node is not (DomElement or DomCharacterData))
            throw DomException.HierarchyRequest($"{node.NodeType} nodes cannot be moved with moveBefore.");

        if (node.ParentNode is null)
            throw DomException.HierarchyRequest("The node to move must already be in the tree.");

        if (referenceNode is not null && !ReferenceEquals(referenceNode.ParentNode, this))
            throw DomException.NotFound("The reference node is not a child of this node.");

        if (!ReferenceEquals(node.GetRootNode(), GetRootNode()))
            throw DomException.HierarchyRequest("The node to move must share this node's root.");

        if (this is DomDocument && node is DomText)
            throw DomException.HierarchyRequest("Text nodes cannot be direct children of a document.");
    }

    // Chromium's words for a removal whose node a DomDocument.Removing handler moved first.
    // Hairs-AI:           Origin=Original; IP=None; Security=None; Resources=0; Fingerprint=4E5EF8
    // Hairs-Human:        PENDING
    internal const string MovedWhileRemovingMessage = "The node to be removed is no longer a child of this node. Perhaps it was moved in a 'blur' event handler?";

    // Hairs-AI:           Origin=Original; IP=Low; Security=High; Resources=4; Fingerprint=EC67AA
    // Hairs-Falsified-If: After a removal callback reparents the target, removal proceeds against the original parent child list.
    // Hairs-Human:        PENDING
    public DomNode RemoveChild(DomNode child)
    {
        ArgumentNullException.ThrowIfNull(child);

        if (!ReferenceEquals(child.ParentNode, this))
            throw DomException.NotFound("The node to remove is not a child of this node.");

        var document = OwnerDocument;

        // What has to happen before a node leaves the document -- a browser blurs the focused element
        // there -- happens while it is still connected and still here. Its handlers can run script,
        // and script can move the node; Chromium then refuses the removal rather than taking the node
        // from wherever it went.
        if (document.HasRemovingHandlers && child.IsConnected)
        {
            document.RaiseRemoving(new DomRemoval(child, ChildrenOnly: false));
            if (!ReferenceEquals(child.ParentNode, this))
                throw DomException.NotFound(MovedWhileRemovingMessage);
        }

        var previousSibling = child.PreviousSibling;
        var nextSibling = child.NextSibling;

        if (IsInDocumentTree)
            document.UnindexSubtree(child);

        document.CountChangesIn(child);
        _children!.RemoveAt(child.IndexInParent);
        child.ParentNode = null;
        MarkChanged();
        document.RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.ChildList,
            this,
            RemovedNodes: [child],
            PreviousSibling: previousSibling,
            NextSibling: nextSibling));
        return child;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=97F4E0
    // Hairs-Human:        PENDING
    public DomNode CloneNode(bool deep = false) =>
        deep ? CopyTree(OwnerDocument) : CloneShallow(OwnerDocument);

    /// <summary>
    /// Copies this node and everything below it into <paramref name="document"/>: the deep copy of
    /// both <see cref="CloneNode"/> and <see cref="DomDocument.ImportNode"/>. Each copy gets its
    /// children before it goes into its own parent, and the walk keeps the copies still waiting for
    /// children on a stack of its own, so that a deep tree does not overflow the thread's. The copies
    /// are only linked: nobody has seen them yet, so putting them together is no mutation of the
    /// document, and neither raises <see cref="DomDocument.Mutated"/> nor counts in its version.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=5B4805
    // Hairs-Human:        PENDING
    internal DomNode CopyTree(DomDocument document)
    {
        var source = this;
        var copy = source.CloneShallow(document);
        var parents = new Stack<DomNode>();

        while (true)
        {
            if (source.FirstChild is { } child)
            {
                parents.Push(copy);
                (source, copy) = (child, child.CloneShallow(document));
                continue;
            }

            while (true)
            {
                source.CopyTemplateContentsTo(copy, document);
                if (ReferenceEquals(source, this))
                    return copy;

                parents.Peek().LinkLastChild(copy);
                if (source.NextSibling is { } next)
                {
                    (source, copy) = (next, next.CloneShallow(document));
                    break;
                }

                (source, copy) = (source.ParentNode!, parents.Pop());
            }
        }
    }

    /// <summary>
    /// Copies a template's contents onto its copy (HTML §4.12.3's cloning steps). They are not
    /// children, so <see cref="CopyTree"/>'s walk does not reach them on its own, and a copy without
    /// them would be an empty template. Does nothing for a node that is not an HTML
    /// <c>&lt;template&gt;</c>.
    /// </summary>
    // Hairs-AI:           Origin=Original; IP=Low; Security=Medium; Resources=5; Fingerprint=DFAE66
    // Hairs-Human:        PENDING
    private void CopyTemplateContentsTo(DomNode copy, DomDocument document)
    {
        if (this is not DomElement { TemplateContents: { } contents } ||
            copy is not DomElement { TemplateContents: { } target })
        {
            return;
        }

        foreach (var child in contents.ChildNodes)
            target.LinkLastChild(child.CopyTree(document));
    }

    /// <summary>
    /// The DOM <c>Node.isEqualNode()</c> operation (§4.4): two nodes are equal when they have the
    /// same node type and type-specific identity, and equal children in order. DocumentType nodes
    /// compare name/publicId/systemId; character-data nodes compare their data; elements compare
    /// namespace + qualified name + attribute set (unordered, by namespace/local-name/value) + child
    /// list; document/fragment nodes compare their child list. This is the neutral tree algorithm the
    /// script bridge's <c>isEqualNode</c> binding delegates to.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=B8B8F4
    // Hairs-Human:        PENDING
    public bool IsEqualNode(DomNode? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        // Both trees in step: as long as each pair of nodes has as many children, one walk ends with
        // the other.
        var otherRoot = other;
        DomNode? node = this;

        while (node is not null && other is not null)
        {
            if (!node.IsEqualApartFromChildren(other) || node.Children.Length != other.Children.Length)
                return false;

            node = node.NextInTree(this);
            other = other.NextInTree(otherRoot);
        }

        return true;
    }

    // Hairs-AI:           Origin=Original; IP=Low; Security=Medium; Resources=3; Fingerprint=2A05D8
    // Hairs-Human:        PENDING
    private bool IsEqualApartFromChildren(DomNode other)
    {
        if (NodeType != other.NodeType)
            return false;

        switch (this)
        {
            case DomDocumentType thisDocType when other is DomDocumentType otherDocType:
                return string.Equals(thisDocType.Name, otherDocType.Name, StringComparison.Ordinal)
                    && string.Equals(thisDocType.PublicId, otherDocType.PublicId, StringComparison.Ordinal)
                    && string.Equals(thisDocType.SystemId, otherDocType.SystemId, StringComparison.Ordinal);

            case DomCharacterData thisData when other is DomCharacterData otherData:
                return string.Equals(thisData.Data, otherData.Data, StringComparison.Ordinal);

            case DomElement thisEl when other is DomElement otherEl:
                if (!string.Equals(thisEl.TagName, otherEl.TagName, StringComparison.Ordinal)
                    || !string.Equals(thisEl.NamespaceUri, otherEl.NamespaceUri, StringComparison.Ordinal)
                    || !thisEl.HasSameAttributesAs(otherEl))
                {
                    return false;
                }
                break;
        }

        return true;
    }

    // Hairs-AI:           Origin=Original; IP=Low; Security=Medium; Resources=2; Fingerprint=9A927A
    // Hairs-Human:        PENDING
    public DomNode GetRootNode(bool composed = false)
    {
        DomNode current = this;
        while (true)
        {
            if (current.ParentNode is not null)
                current = current.ParentNode;
            else if (composed && current is DomShadowRoot shadowRoot)
                current = shadowRoot.Host;
            else
                break;
        }
        return current;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=B044E4
    // Hairs-Human:        PENDING
    public IEnumerable<DomNode> Descendants()
    {
        // Snapshot each level: Descendants() is enumerated lazily by long-lived
        // consumers (querySelectorAll, getElementsByTagName, tree walkers) while
        // script — or anchor/style reflection on the bridge — mutates the children
        // between MoveNext calls. Iterating the live list then throws "Collection
        // was modified" and aborts the walk (WPT issue #1143). Snapshotting is the
        // same defensive idiom the bridge uses for its Children walks.
        // A level is snapshotted when the walk reaches it, after the consumer has had its parent. The
        // levels wait on a stack here rather than in nested iterators, where each step would pass
        // through every level above it and a deep tree would overflow the thread's stack.
        var level = Children.ToArray();
        var next = 0;
        var outer = new Stack<(DomNode[] Level, int Next)>();
        while (true)
        {
            if (next < level.Length)
            {
                var node = level[next++];
                yield return node;
                if (node.Children.IsEmpty)
                    continue;

                outer.Push((level, next));
                (level, next) = (node.Children.ToArray(), 0);
            }
            else if (!outer.TryPop(out var parent))
            {
                yield break;
            }
            else
            {
                (level, next) = parent;
            }
        }
    }

    /// <summary>
    /// The node after this one in tree order that is still within <paramref name="root"/>, or
    /// <see langword="null"/> at the end. A walk made of these steps allocates nothing and does not
    /// recurse. It goes on from where its node is by then, so a consumer that can take the node away
    /// between two steps wants <see cref="Descendants"/> instead.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=AE4FA1
    // Hairs-Human:        PENDING
    internal DomNode? NextInTree(DomNode root, bool skipChildren = false)
    {
        if (!skipChildren && FirstChild is { } child)
            return child;

        for (DomNode? node = this; node is not null && !ReferenceEquals(node, root); node = node.ParentNode)
        {
            if (node.NextSibling is { } sibling)
                return sibling;
        }
        return null;
    }

    /// <summary>The node before this one in tree order: <see cref="NextInTree"/> the other way.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=57A1F9
    // Hairs-Human:        PENDING
    internal DomNode? PreviousInTree(DomNode root)
    {
        if (ReferenceEquals(this, root))
            return null;

        if (PreviousSibling is not { } node)
            return ParentNode;

        while (node.LastChild is { } last)
            node = last;
        return node;
    }

    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=4; Fingerprint=60F435
    // Hairs-Human:        PENDING
    public IEnumerable<DomNode> InclusiveDescendants()
    {
        yield return this;
        foreach (var descendant in Descendants())
            yield return descendant;
    }

    /// <summary>
    /// The node's <c>textContent</c> (DOM Standard §4.4): a character-data node's own
    /// <see cref="DomCharacterData.Data"/>, otherwise the concatenated data of every
    /// <see cref="DomNodeType.Text"/> descendant in tree order (comments and processing
    /// instructions contribute nothing). Never <see langword="null"/>.
    /// </summary>
    /// <remarks>
    /// Promoted from the HtmlBridge, which aggregated descendant text itself; the
    /// traversal is pure DOM data-model logic.
    /// <para>
    /// Setting it follows the same section: a character-data node takes the value as its
    /// data (<see langword="null"/> as the empty string); an element or fragment has every
    /// child replaced by one text node holding the value, or by nothing when the value is
    /// <see langword="null"/> or empty; a document or doctype ignores the write.
    /// </para>
    /// </remarks>
    // Hairs-AI:           Origin=Original; IP=Low; Security=Medium; Resources=5; Fingerprint=3E030C
    // Hairs-Human:        PENDING
    [AllowNull]
    public string TextContent
    {
        get
        {
            if (this is DomCharacterData characterData)
                return characterData.Data;

            var builder = new StringBuilder();
            for (DomNode? node = this; node is not null;)
            {
                // A host can represent text with a node class of its own, whose NodeValue is its text.
                var isText = node.NodeType == DomNodeType.Text;
                if (isText)
                    builder.Append(node.NodeValue);
                node = node.NextInTree(this, skipChildren: isText);
            }
            return builder.ToString();
        }
        set
        {
            switch (this)
            {
                case DomCharacterData characterData:
                    characterData.Data = value ?? string.Empty;
                    return;
                case DomDocument or DomDocumentType:
                    return;
            }

            ReplaceAllChildren(string.IsNullOrEmpty(value) ? null : OwnerDocument.CreateTextNode(value));
        }
    }

    /// <summary>
    /// The DOM "replace all" algorithm (§4.2.3): removes every child, inserts <paramref name="node"/>
    /// when given, and publishes <em>one</em> child-list record carrying both lists, as the spec
    /// queues one. That record's removed nodes all sat at index 0 with no siblings left, which is
    /// the shape live ranges and node iterators already resolve exactly as per-child removal would.
    /// </summary>
    // Hairs-AI:           Origin=Original; IP=Low; Security=High; Resources=5; Fingerprint=0F3595
    // Hairs-Falsified-If: Replacing all children removes them from the child list but leaves a removed node pointing to this parent or indexed in its document.
    // Hairs-Human:        PENDING
    private void ReplaceAllChildren(DomNode? node)
    {
        if (Children.IsEmpty && (node is null || (node is DomDocumentFragment frag && frag.Children.IsEmpty)))
            return;

        var document = OwnerDocument;

        // Announced once for all of them, before any goes (see RemoveChild); what goes is whatever
        // children there are once the handlers have run.
        if (!Children.IsEmpty && document.HasRemovingHandlers && IsConnected)
            document.RaiseRemoving(new DomRemoval(this, ChildrenOnly: true));

        // Checked only now, because a handler can move this node into the one that is to go in here.
        if (node?.IsHostIncludingAncestorOf(this) == true)
            throw DomException.HierarchyRequest("The node replacing the children cannot contain the node whose children it replaces.");

        if (this is DomDocument && node is DomDocumentFragment replacement)
            ValidateDocumentChildren(replacement.ChildNodes);

        var isIndexed = IsInDocumentTree;
        var removed = Children.ToArray();

        foreach (var child in removed)
        {
            if (isIndexed)
                document.UnindexSubtree(child);
        
            document.CountChangesIn(child);
            child.ParentNode = null;
        }

        _children?.Clear();

        DomNode[]? added = null;
        
        if (node is DomDocumentFragment fragment)
        {
            var fragChildren = fragment.Children.ToArray();
            fragment._children?.Clear();
        
            foreach (var child in fragChildren)
            {
                LinkChild(Children.Length, child);
            
                if (isIndexed)
                    document.IndexSubtree(child);
            }
            
            added = fragChildren.Length == 0 ? null : fragChildren;
        }
        else if (node is not null)
        {
            LinkChild(0, node);
            
            if (isIndexed)
                document.IndexSubtree(node);
            
            added = [node];
        }

        MarkChanged();
        document.RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.ChildList,
            this,
            AddedNodes: added,
            RemovedNodes: removed.Length == 0 ? null : removed));
    }

    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=2; Fingerprint=D1279A
    // Hairs-Human:        PENDING
    public IEnumerable<DomNode> InclusiveAncestors()
    {
        for (DomNode? current = this; current is not null; current = current.ParentNode)
            yield return current;
    }

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=2; Fingerprint=34B76D
    // Hairs-Human:        PENDING
    public bool IsDescendantOf(DomNode ancestor)
    {
        ArgumentNullException.ThrowIfNull(ancestor);
        for (var current = ParentNode; current is not null; current = current.ParentNode)
        {
            if (ReferenceEquals(current, ancestor))
                return true;
        }
        return false;
    }

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=2; Fingerprint=78F219
    // Hairs-Human:        PENDING
    public bool Contains(DomNode? other) =>
        other is not null && (ReferenceEquals(this, other) || (!Children.IsEmpty && other.IsDescendantOf(this)));

    /// <summary>
    /// The nearest common inclusive ancestor of this node and <paramref name="other"/> — the deepest
    /// node that is an inclusive ancestor of both — or <c>null</c> when they belong to different trees
    /// (or <paramref name="other"/> is <c>null</c>). "Inclusive" means a node is its own ancestor, so
    /// if one node is an ancestor of the other, that node is returned. Unlike
    /// <see cref="DomRange.CommonAncestorContainer"/> (which requires two boundary points in one tree
    /// and throws otherwise), this is a null-tolerant node-level query for arbitrary node pairs.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=9EB5E3
    // Hairs-Human:        PENDING
    public DomNode? CommonAncestorWith(DomNode? other)
    {
        if (other is null)
            return null;

        // Climb from both nodes at once, each going on from the other's start on running out of
        // ancestors. Both have then climbed equally far when they meet: at the common ancestor, or past
        // the two roots, at null.
        DomNode? a = this, b = other;
        while (!ReferenceEquals(a, b))
        {
            a = a is null ? other : a.ParentNode;
            b = b is null ? this : b.ParentNode;
        }
        return a;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=D50640
    // Hairs-Human:        PENDING
    public void Normalize()
    {
        for (var node = NextInTree(this); node is not null;)
        {
            if (node is not DomText text)
            {
                node = node.NextInTree(this);
                continue;
            }

            // DOM §4.4 "normalize": concatenate the node's contiguous exclusive Text siblings'
            // data and set the node's data ONCE, so a characterData observer sees a single
            // record per contiguous text run (not one per merged sibling). The following Text
            // siblings are then removed. (Previously `text.Data += next.Data` per sibling, which
            // published one CharacterData record for each merge step.)
            StringBuilder? merged = null;
            while (text.NextSibling is DomText next)
            {
                merged ??= new StringBuilder(text.Data);
                merged.Append(next.Data);
                next.Remove();
            }

            if (merged is not null)
                text.Data = merged.ToString();

            node = text.NextInTree(this);
            if (text.Length == 0)
                text.Remove();
        }
    }

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=1; Fingerprint=D0FEF5
    // Hairs-Human:        PENDING
    internal abstract DomNode CloneShallow(DomDocument ownerDocument);

    /// <remarks>
    /// Template contents travel with the template (HTML §4.12.3's adopting steps) and a shadow tree
    /// with its host (DOM §4.5 "adopt" covers shadow-including descendants). A child walk reaches
    /// neither — the same reason <see cref="CopyTemplateContentsTo"/> exists for the two copying
    /// paths. Without this, adopting a template or a host left what is inside owned by the document
    /// it came from.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=DBB4C9
    // Hairs-Falsified-If: Adopting an element changes its owner document while a descendant in its template contents or shadow root retains the old owner document.
    // Hairs-Human:        PENDING
    internal void SetOwnerDocument(DomDocument document)
    {
        // The changes that wait in here do so in the document that this leaves.
        OwnerDocument.CountChangesIn(this);

        for (DomNode? node = this; node is not null; node = node.NextInTree(this))
        {
            node._ownerDocument = document;

            if (node is not DomElement element)
                continue;

            element.TemplateContents?.SetOwnerDocument(document);
            element.InternalShadowRoot?.SetOwnerDocument(document);
        }
    }

    /// <summary>Counts a change in the <see cref="TreeVersion"/> of this node and of all its ancestors.</summary>
    /// <remarks>
    /// Telling every ancestor of every change makes building a deep tree take time in the square of its
    /// depth. So a change waits at its node to be counted, and its ancestors only get to know that some wait
    /// below them: up to the first that knows already, because all of its ancestors do too. Changes can wait
    /// in many places, so one in the contents of a template, which are a tree of their own, leaves those in
    /// the document alone. <see cref="DomDocument.CountChanges"/> takes them all up to the root before a
    /// version is read, and <see cref="DomDocument.CountChangesIn"/> those in a node before that node gets
    /// other ancestors.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=416CD4
    // Hairs-Falsified-If: two changes to nodes in different branches advance the TreeVersion of a common ancestor by anything but two
    // Hairs-Human:        PENDING
    protected void MarkChanged()
    {
        if (ParentNode is null)
        {
            _treeVersion++;
            return;
        }

        _uncountedChanges++;
        if (HasUncountedChanges)
            return;

        var length = 0;
        for (DomNode? node = this; node is { HasUncountedChanges: false }; node = node.ParentNode)
        {
            node.HasUncountedChanges = true;
            length++;
        }

        OwnerDocument.AddChangedPath(this, length);
    }

    /// <summary>Whether changes wait to be counted at this node or below it (see <see cref="MarkChanged"/>).</summary>
    internal bool HasUncountedChanges { get; private set; }

    // Counts the changes that wait here, leaves them to the parent to count in turn, and returns it.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=8C9F95
    // Hairs-Human:        PENDING
    internal DomNode? PassChangesUp()
    {
        _treeVersion += _uncountedChanges;
        if (ParentNode is not null)
            ParentNode._uncountedChanges += _uncountedChanges;
        _uncountedChanges = 0;
        HasUncountedChanges = false;
        return ParentNode;
    }
}
