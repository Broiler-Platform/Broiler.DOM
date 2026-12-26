// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   16
// Annotated:        16/16
// Exempt:           0
// Human-reviewed:   0/16
// IP risk:          Low
// Security risk:    Medium
// Criteria:         15/0
// Resource impact:  5/10 max
// Unverified:       16
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=8F27BD
// Hairs-Falsified-If: a node is moved in without the pre-insert checks and ends up as its own ancestor
// Hairs-Human:        PENDING
public abstract partial class DomNode
{
    /// <summary>
    /// Inserts the specified nodes just before this node in its parent's children.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=5; Fingerprint=AF202C
    // Hairs-Falsified-If: the params overload leaves the tree different from what the sequence overload leaves given the same nodes
    // Hairs-Human:        PENDING
    public void Before(params DomNode[] nodes) => Before((IEnumerable<DomNode>)nodes);

    /// <summary>
    /// Inserts the specified nodes just before this node in its parent's children.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=FFCFFB
    // Hairs-Falsified-If: x.Before(b, p), where p is x's previous sibling, leaves b and p anywhere other than directly before x in that order
    // Hairs-Human:        PENDING
    public void Before(IEnumerable<DomNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var parent = ParentNode;
        if (parent is null)
            return;

        var nodesList = nodes.Where(static n => n is not null).ToList();
        if (nodesList.Count == 0)
            return;

        var viablePreviousSibling = PreviousSibling;
        while (viablePreviousSibling is not null && nodesList.Contains(viablePreviousSibling))
            viablePreviousSibling = viablePreviousSibling.PreviousSibling;

        var node = parent.ConvertNodesToNode(nodesList);
        parent.InsertBefore(node, viablePreviousSibling is not null ? viablePreviousSibling.NextSibling : parent.FirstChild);
    }

    /// <summary>
    /// Inserts the specified nodes just after this node in its parent's children.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=5; Fingerprint=7FC985
    // Hairs-Falsified-If: the params overload leaves the tree different from what the sequence overload leaves given the same nodes
    // Hairs-Human:        PENDING
    public void After(params DomNode[] nodes) => After((IEnumerable<DomNode>)nodes);

    /// <summary>
    /// Inserts the specified nodes just after this node in its parent's children.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=8301CA
    // Hairs-Falsified-If: x.After(n, b), where n is x's next sibling, leaves n and b anywhere other than directly after x in that order
    // Hairs-Human:        PENDING
    public void After(IEnumerable<DomNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var parent = ParentNode;
        if (parent is null)
            return;

        var nodesList = nodes.Where(static n => n is not null).ToList();
        if (nodesList.Count == 0)
            return;

        var viableNextSibling = NextSibling;
        while (viableNextSibling is not null && nodesList.Contains(viableNextSibling))
            viableNextSibling = viableNextSibling.NextSibling;

        parent.InsertBefore(parent.ConvertNodesToNode(nodesList), viableNextSibling);
    }

    /// <summary>
    /// Replaces this node with the specified nodes in its parent's children.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=5; Fingerprint=D8175A
    // Hairs-Falsified-If: the params overload leaves the tree different from what the sequence overload leaves given the same nodes
    // Hairs-Human:        PENDING
    public void ReplaceWith(params DomNode[] nodes) => ReplaceWith((IEnumerable<DomNode>)nodes);

    /// <summary>
    /// Replaces this node with the specified nodes in its parent's children.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=5; Fingerprint=3F5E97
    // Hairs-Falsified-If: a ReplaceWith call that throws HierarchyRequestError, such as a doctype replaced by an element in a document that already has one, has already removed this node from its parent
    // Hairs-Human:        PENDING
    public void ReplaceWith(IEnumerable<DomNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var parent = ParentNode;
        if (parent is null)
            return;

        var nodesList = nodes.Where(static n => n is not null).ToList();
        var viableNextSibling = NextSibling;
        while (viableNextSibling is not null && nodesList.Contains(viableNextSibling))
            viableNextSibling = viableNextSibling.NextSibling;

        var node = parent.ConvertNodesToNode(nodesList);
        if (ReferenceEquals(ParentNode, parent))
            parent.ReplaceChild(node, this);
        else
            parent.InsertBefore(node, viableNextSibling);
    }

    /// <summary>
    /// Inserts the specified nodes before the first child of this node.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=5; Fingerprint=C0407B
    // Hairs-Falsified-If: the params overload leaves the tree different from what the sequence overload leaves given the same nodes
    // Hairs-Human:        PENDING
    public void Prepend(params DomNode[] nodes) => Prepend((IEnumerable<DomNode>)nodes);

    /// <summary>
    /// Inserts the specified nodes before the first child of this node.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.6; IP=Low; Security=Medium; Resources=5; Fingerprint=A04815
    // Hairs-Falsified-If: p.Prepend(a, b) leaves a and b anywhere other than ahead of p's former first child, in argument order
    // Hairs-Human:        PENDING
    public void Prepend(IEnumerable<DomNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var nodesList = nodes.Where(static n => n is not null).ToList();
        if (nodesList.Count == 0)
            return;

        InsertBefore(ConvertNodesToNode(nodesList), FirstChild);
    }

    /// <summary>
    /// Inserts the specified nodes after the last child of this node.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=5; Fingerprint=870998
    // Hairs-Falsified-If: the params overload leaves the tree different from what the sequence overload leaves given the same nodes
    // Hairs-Human:        PENDING
    public void Append(params DomNode[] nodes) => Append((IEnumerable<DomNode>)nodes);

    /// <summary>
    /// Inserts the specified nodes after the last child of this node.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.6; IP=Low; Security=Medium; Resources=5; Fingerprint=0C2830
    // Hairs-Falsified-If: p.Append(a, b) leaves a and b anywhere other than after p's former last child, in argument order
    // Hairs-Human:        PENDING
    public void Append(IEnumerable<DomNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var nodesList = nodes.Where(static n => n is not null).ToList();
        if (nodesList.Count == 0)
            return;

        AppendChild(ConvertNodesToNode(nodesList));
    }

    /// <summary>
    /// Replaces all children of this node with the specified nodes.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=5; Fingerprint=E61A81
    // Hairs-Falsified-If: the params overload leaves the tree different from what the sequence overload leaves given the same nodes
    // Hairs-Human:        PENDING
    public void ReplaceChildren(params DomNode[] nodes) => ReplaceChildren((IEnumerable<DomNode>)nodes);

    /// <summary>
    /// Replaces all children of this node with the specified nodes.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.6; IP=Low; Security=Medium; Resources=5; Fingerprint=BDD024
    // Hairs-Falsified-If: an element's own parent passed to its ReplaceChildren is accepted without HierarchyRequestError, leaving the two nodes each other's parent so the next parent-chain walk never ends
    // Hairs-Human:        PENDING
    public void ReplaceChildren(IEnumerable<DomNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var nodesList = nodes.Where(static n => n is not null).ToList();
        if (nodesList.Count > 0)
        {
            EnsureCanHaveChildren();
            if (this is DomDocument)
                ValidateReplacementDocumentChildren(nodesList);
        }

        ReplaceAllChildren(ConvertNodesToFragment(nodesList));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=7D67A0
    // Hairs-Human:        PENDING
    private static void ValidateReplacementDocumentChildren(List<DomNode> nodes)
    {
        var stagedPositions = new Dictionary<DomNode, int>(ReferenceEqualityComparer.Instance);
        var children = new List<DomNode?>();
        foreach (var node in nodes)
        {
            if (node is DomDocumentFragment fragment)
            {
                // A fragment contributes only the children it still holds at this point.
                foreach (var child in fragment.ChildNodes)
                    if (stagedPositions.TryAdd(child, children.Count))
                        children.Add(child);
            }
            else
            {
                // An explicit repeat moves the staged child to the end.
                if (stagedPositions.TryGetValue(node, out var previous))
                    children[previous] = null;

                stagedPositions[node] = children.Count;
                children.Add(node);
            }
        }

        ValidateDocumentChildren(children.OfType<DomNode>());
    }

    // The DOM's "converting nodes into a node": one node stands for itself, any other number goes into
    // a fragment.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.6; IP=Low; Security=Medium; Resources=5; Fingerprint=937446
    // Hairs-Falsified-If: inserting one node publishes more records than its removal from the old parent and its insertion
    // Hairs-Human:        PENDING
    private DomNode ConvertNodesToNode(List<DomNode> nodes) =>
        nodes.Count == 1 ? nodes[0] : ConvertNodesToFragment(nodes);

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.6; IP=Low; Security=Medium; Resources=5; Fingerprint=9403A5
    // Hairs-Falsified-If: called on a DomDocument it reads OwnerDocument and throws instead of creating the fragment in that document
    // Hairs-Human:        PENDING
    private DomDocumentFragment ConvertNodesToFragment(IEnumerable<DomNode> nodes)
    {
        var targetDocument = OwnerDocument;
        var fragment = targetDocument.CreateDocumentFragment();
        foreach (var node in nodes)
        {
            if (node is not null)
                fragment.AppendChild(node);
        }
        return fragment;
    }
}
