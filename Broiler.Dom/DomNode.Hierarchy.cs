using System.Linq;

namespace Broiler.Dom;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
// Broiler-Falsified-If: a node these checks accept becomes its own ancestor through a shadow-host link, as when a shadow host is appended to its own shadow root, and the connectedness walk that follows never returns
// Broiler-Human:        PENDING
public abstract partial class DomNode
{
    private bool CanHaveChildren => this is not (DomText or DomComment or DomDocumentType);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: called on a DomText, DomComment or DomDocumentType node it returns instead of throwing HierarchyRequestError
    // Broiler-Human:        PENDING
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
    // Broiler-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.3; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: an element is not found to be an ancestor of a node in its own shadow tree, or a template of a node in its own contents
    // Broiler-Human:        PENDING
    private bool IsHostIncludingAncestorOf(DomNode other)
    {
        if (ReferenceEquals(this, other))
            return true;

        // Most nodes are inserted with nothing in them yet, and need no walk.
        if (FirstChild is null && this is not DomElement { InternalShadowRoot: not null } and not DomElement { TemplateContents: not null })
            return false;

        for (DomNode? node = other; node is not null; node = node.ParentNode ?? (node as DomDocumentFragment)?.FragmentHost)
        {
            if (ReferenceEquals(node, this))
                return true;
        }
        return false;
    }

    // Broiler-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.3; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a document accepts a second element, a text node, or a doctype behind its element
    // Broiler-Human:        PENDING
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

        if (candidates.Any(static candidate => candidate is DomText))
            throw DomException.HierarchyRequest("Text nodes cannot be direct children of a document.");

        // Validate the resulting child order before removal, adoption, or notifications.
        // Exclude both a moved node and a replaced child when checking document uniqueness.
        var children = document.OwnChildren()
            .Where(child => !ReferenceEquals(child, node) && !ReferenceEquals(child, replacedChild))
            .ToList();
        var insertionIndex = referenceNode is null ? children.Count : children.IndexOf(referenceNode);
        children.InsertRange(insertionIndex, candidates);

        if (children.Count(static child => child is DomElement) > 1 ||
            children.Count(static child => child is DomDocumentType) > 1)
            throw DomException.HierarchyRequest("A document can contain only one element and one document type.");

        var elementIndex = children.FindIndex(static child => child is DomElement);
        var doctypeIndex = children.FindIndex(static child => child is DomDocumentType);
        if (elementIndex >= 0 && doctypeIndex > elementIndex)
            throw DomException.HierarchyRequest("A document type must precede the document element.");
    }
}
