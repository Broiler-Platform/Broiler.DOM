// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           0
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    Medium
// Criteria:         5/0
// Resource impact:  3/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=8F27BD
// Hairs-Falsified-If: a node these checks accept becomes its own ancestor through a shadow-host link, as when a shadow host is appended to its own shadow root, and the connectedness walk that follows never returns
// Hairs-Human:        PENDING
public abstract partial class DomNode
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=4CE01B
    // Hairs-Human:        PENDING
    private bool CanHaveChildren => this is not (DomText or DomComment or DomDocumentType);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DF2C2D
    // Hairs-Falsified-If: called on a DomText, DomComment or DomDocumentType node it returns instead of throwing HierarchyRequestError
    // Hairs-Human:        PENDING
    private void EnsureCanHaveChildren()
    {
        if (!CanHaveChildren)
            throw DomException.HierarchyRequest($"{NodeType} nodes cannot have children.");
    }

    /// <summary>
    /// The DOM's "host-including inclusive ancestor": whether <paramref name="other"/> is this node or
    /// lies anywhere inside it, where a shadow tree counts as inside its host and a template's contents
    /// as inside the template. Such a node has no place for this one: it would contain itself.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.3; IP=Low; Security=Medium; Resources=3; Fingerprint=ECC5E6
    // Hairs-Falsified-If: an element is not found to be an ancestor of its own shadow root or of a node in it, or a template of its own contents or of a node in them, also while they are empty
    // Hairs-Human:        PENDING
    private bool IsHostIncludingAncestorOf(DomNode other)
    {
        if (ReferenceEquals(this, other))
            return true;

        // Most nodes are inserted with nothing in them yet, and need no walk. Neither does a template or a
        // shadow host whose fragment is empty, unless that fragment is the node asked about.
        if (FirstChild is null && !(this is DomElement element && (MayHold(element.TemplateContents) || MayHold(element.InternalShadowRoot))))
            return false;

        for (DomNode? node = other; node is not null;)
        {
            if (ReferenceEquals(node, this))
                return true;

            if (node._run is { } run)
            {
                if (run == _run)
                    return IsAbove(node);
                node = run.Above;
            }
            else if (node.ParentNode is not null)
            {
                node = node.ParentNode;
            }
            else
            {
                // The root of the other node's tree. If this node is in that tree too, it is not further outside.
                var host = (node as DomDocumentFragment)?.FragmentHost;
                node = host is null || ReferenceEquals(node, GetRootNode()) ? null : host;
            }
        }

        return false;

        bool MayHold(DomDocumentFragment? fragment) =>
            fragment is not null && (fragment.FirstChild is not null || ReferenceEquals(fragment, other));
    }

    // Whether this node is above the other, when both are in the same run. Going up from both at once ends as soon
    // as the lower one gets to the upper, or the upper one to the root.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=39FF69
    // Hairs-Falsified-If: a node is taken to be above one of its own ancestors, so it cannot be moved there
    // Hairs-Human:        PENDING
    private bool IsAbove(DomNode other)
    {
        DomNode? fromThis = this, fromOther = other;
        while (fromThis is not null && fromOther is not null)
        {
            if (ReferenceEquals(fromOther, this))
                return true;
            if (ReferenceEquals(fromThis, other))
                return false;

            fromThis = fromThis.ParentNode;
            fromOther = fromOther.ParentNode;
        }

        return fromThis is null;
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.3; IP=Low; Security=Medium; Resources=3; Fingerprint=5BC4C7
    // Hairs-Falsified-If: a document accepts a second element, a text node, or a doctype behind its element
    // Hairs-Human:        PENDING
    internal void EnsurePreInsertValidity(DomNode node, DomNode? referenceNode, DomNode? replacedChild = null)
    {
        EnsureCanHaveChildren();

        if (node.IsHostIncludingAncestorOf(this))
            throw DomException.HierarchyRequest("A node cannot be inserted into itself or one of its descendants.");

        if (node is DomDocument)
            throw DomException.HierarchyRequest("A document cannot be inserted into another node.");

        if (this is not DomDocument document)
            return;

        if (ReferenceEquals(referenceNode, node))
            referenceNode = node.NextSibling;

        var candidates = node is DomDocumentFragment
            ? node.ChildNodes
            : [node];

        // Validate the resulting child order before removal, adoption, or notifications.
        // Exclude both a moved node and a replaced child when checking document uniqueness.
        var currentChildren = document.Children;
        var children = new List<DomNode>(currentChildren.Length + candidates.Count);
        foreach (var child in currentChildren)
            if (!ReferenceEquals(child, node) && !ReferenceEquals(child, replacedChild))
                children.Add(child);

        var insertionIndex = referenceNode is null ? children.Count : children.IndexOfReference(referenceNode);
        children.InsertRange(insertionIndex, candidates);

        ValidateDocumentChildren(children);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=FAD1A0
    // Hairs-Human:        PENDING
    private static void ValidateDocumentChildren(IEnumerable<DomNode> children)
    {
        var hasElement = false;
        var hasDoctype = false;
        foreach (var child in children)
        {
            switch (child)
            {
                case DomText:
                    throw DomException.HierarchyRequest("Text nodes cannot be direct children of a document.");
                case DomDocument:
                    throw DomException.HierarchyRequest("A document cannot be inserted into another node.");
                case DomElement when hasElement:
                case DomDocumentType when hasDoctype:
                    throw DomException.HierarchyRequest("A document can contain only one element and one document type.");
                case DomElement:
                    hasElement = true;
                    break;
                case DomDocumentType when hasElement:
                    throw DomException.HierarchyRequest("A document type must precede the document element.");
                case DomDocumentType:
                    hasDoctype = true;
                    break;
            }
        }
    }
}
