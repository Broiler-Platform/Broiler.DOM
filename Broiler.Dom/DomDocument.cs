// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   33
// Annotated:        33/33
// Exempt:           6
// Human-reviewed:   0/33
// IP risk:          Low
// Security risk:    Medium
// Criteria:         23/0
// Resource impact:  6/10 max
// Unverified:       33
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=C681ED
// Hairs-Falsified-If: templates nested in each other about 8,000 deep end the process with a stack overflow when imported deeply or adopted, because each template's contents are walked by a nested call
// Hairs-Human:        PENDING
public sealed class DomDocument : DomNode
{
    // The element with an id, or a HashSet of them where several have the same one, which is rare.
    private readonly Dictionary<string, object> _elementsById = new(StringComparer.Ordinal);

    // How many nodes the index covers, and how many were taken out of it since it was built. When those are more,
    // it is dropped until somebody asks for an id.
    private volatile bool _hasIndex = true;
    private int _indexedNodes = 1;
    private int _unindexedNodes;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D270C2
    // Hairs-Human:        PENDING
    public DomDocument() : base(DomNodeType.Document, null) { }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=2C7B9B
    // Hairs-Human:        PENDING
    public override DomDocument OwnerDocument => this;

    public ulong Version { get; private set; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=44F544
    // Hairs-Falsified-If: a document whose doctype follows a comment child returns null from DocumentType
    // Hairs-Human:        PENDING
    public DomDocumentType? DocumentType => ChildNodes.OfType<DomDocumentType>().FirstOrDefault();

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=53C0FC
    // Hairs-Human:        PENDING
    public event Action<DomMutationRecord>? Mutated;

    /// <summary>
    /// Raised before nodes leave this document's tree, while they are still connected and still
    /// where they were: the moment a host runs what has to happen first. A browser takes focus from
    /// a focused element that is going there, and fires its <c>blur</c> and <c>focusout</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A handler can run script, and script can change the tree. A removal checks again afterwards:
    /// <see cref="DomNode.RemoveChild"/> throws a <c>NotFoundError</c>, as Chromium does, when the node
    /// is no longer a child of the node removing it. A replace-all removes whatever children there are
    /// once the handlers have run.
    /// </para>
    /// <para>
    /// An insertion that was moving a node checks all of it again, as Chromium does as well. It throws when
    /// its reference node has gone, and a <c>HierarchyRequestError</c> when the new parent is in the node
    /// by then. The node has left its old parent in either case. A new parent that a handler has taken into
    /// another document gets the node there.
    /// </para>
    /// <para>
    /// Raised only for connected nodes: what a host has to do before a removal concerns nodes in a
    /// document, a focused element always is one, and a detached tree has nothing to announce.
    /// <c>moveBefore</c> raises nothing, because it never disconnects what it moves.
    /// </para>
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.3; IP=Low; Security=Medium; Resources=3; Fingerprint=E67E97
    // Hairs-Falsified-If: a handler sees the node already detached or its parent changed, or a removal from a detached tree raises it
    // Hairs-Human:        PENDING
    public event Action<DomRemoval>? Removing;

    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=0; Fingerprint=C26A5F
    // Hairs-Human:        PENDING
    internal bool HasRemovingHandlers => Removing is not null;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=3A3931
    // Hairs-Human:        PENDING
    internal bool HasMutationSubscribers => Mutated is not null;

    /// <summary>Whether anybody can change the tree while a node is on its way from one place to another.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=C08E3B
    // Hairs-Falsified-If: it is false while somebody listens to Removing or Mutated
    // Hairs-Human:        PENDING
    internal bool HasHandlers => HasRemovingHandlers || HasMutationSubscribers;

    // Hairs-AI:           Origin=Original; IP=None; Security=Medium; Resources=1; Fingerprint=E11470
    // Hairs-Human:        PENDING
    internal void RaiseRemoving(DomRemoval removal) => Removing?.Invoke(removal);

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=B9FD53
    // Hairs-Human:        PENDING
    public DomDocumentType CreateDocumentType(string name, string publicId = "", string systemId = "") => new(this, name, publicId, systemId);

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=AC7E10
    // Hairs-Human:        PENDING
    public DomText CreateTextNode(string data) => new(this, data);

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=58E1B2
    // Hairs-Human:        PENDING
    public DomComment CreateComment(string data) => new(this, data);

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=F008DE
    // Hairs-Human:        PENDING
    public DomDocumentFragment CreateDocumentFragment() => new(this);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=B4CE52
    // Hairs-Falsified-If: a document whose first child is a doctype or comment returns null although an element child follows
    // Hairs-Human:        PENDING
    public DomElement? DocumentElement => FirstElementChild;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=B1420D
    // Hairs-Falsified-If: Head returns an element outside the HTML namespace, such as an SVG element named head placed before the HTML head
    // Hairs-Human:        PENDING
    public DomElement? Head => ChildOfDocumentElement("head");

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=E4DC09
    // Hairs-Falsified-If: a document element whose first body-or-frameset child is a frameset makes Body return null instead of that frameset
    // Hairs-Human:        PENDING
    public DomElement? Body => ChildOfDocumentElement("body");

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=C80B5C
    // Hairs-Falsified-If: a second body element is returned instead of the first
    // Hairs-Human:        PENDING
    private DomElement? ChildOfDocumentElement(string localName)
    {
        for (var child = DocumentElement?.FirstElementChild; child is not null; child = child.NextElementSibling)
        {
            if (string.Equals(child.LocalName, localName, StringComparison.OrdinalIgnoreCase))
                return child;
        }

        return null;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=37E94A
    // Hairs-Falsified-If: adopting a shadow root moves it to another document while its host stays in the old one, where the DOM throws HierarchyRequestError
    // Hairs-Human:        PENDING
    public DomNode AdoptNode(DomNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node is DomDocument)
            throw DomException.HierarchyRequest("A document cannot be adopted.");

        node.ParentNode?.RemoveChild(node);
        if (node.ParentNode is not null)
            throw DomException.NotFound(DomNode.MovedOnItsWayMessage);

        var oldDocument = node.OwnerDocument;
        if (ReferenceEquals(oldDocument, this))
            return node;

        node.SetOwnerDocument(this);
        RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.Adoption,
            node,
            OldDocument: oldDocument,
            NewDocument: this));
        return node;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=189F39
    // Hairs-Falsified-If: a deep import of a template leaves its contents out, or in the document it came from
    // Hairs-Human:        PENDING
    public DomNode ImportNode(DomNode node, bool deep = false)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node is DomDocument)
            throw DomException.HierarchyRequest("A document cannot be imported.");

        return deep ? node.CopyTree(this) : node.CloneShallow(this);
    }

    /// <summary>
    /// Creates an HTML-namespace element whose local name is <paramref name="localName"/>
    /// in ASCII lowercase. Per DOM, <c>createElement</c> takes a local name, so the whole name is
    /// kept verbatim — a ':' in it is an ordinary character, not a prefix separator, and
    /// never an error. That is also what the HTML parser needs: its tokeniser accepts any
    /// character but whitespace, '/' and '&gt;' in a tag name, so markup as unremarkable as
    /// <c>&lt;x::y&gt;</c> — or a resource mistakenly fed to the parser as markup — would
    /// otherwise throw here and take down the whole page. Prefix splitting and
    /// namespace validation belong to <see cref="CreateElementNS"/>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=6EECA9
    // Hairs-Falsified-If: a name containing U+212A KELVIN SIGN is folded to ASCII k, so LIN followed by that sign yields an element whose local name is link
    // Hairs-Human:        PENDING
    public DomElement CreateElement(string localName) => new(this, DomName.CreateLocal(DomNamespaces.Html, DomNameComparer.ToAsciiLower(localName)));

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=8C8E1C
    // Hairs-Falsified-If: a prefixed qualified name with no namespace yields an element instead of a DomException named NamespaceError
    // Hairs-Human:        PENDING
    public DomElement CreateElementNS(string? namespaceUri, string qualifiedName) => new(this, new DomName(namespaceUri, qualifiedName));

    /// <summary>
    /// Creates an element named exactly <paramref name="name"/>, with no case folding and no
    /// validation beyond what built the name. This is the DOM's "create an element" algorithm with
    /// the name already decided, which is how the HTML parser runs it: it creates an SVG
    /// <c>foreignObject</c> in the SVG namespace with its camel case, and a foreign element named
    /// <c>a:b:c</c> under that whole local name (<see cref="DomName.CreateLocal(string?, string)"/>),
    /// where <see cref="CreateElementNS"/> would split off a prefix or throw.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=C66621
    // Hairs-Falsified-If: an element created from DomName.CreateLocal in the SVG namespace with local name foreignObject reports a local name or namespace other than those
    // Hairs-Human:        PENDING
    public DomElement CreateElement(DomName name) => new(this, name);

    internal override DomNode CloneShallow(DomDocument ownerDocument) =>
        throw new InvalidOperationException("Document cloning is not supported by the Phase 1 kernel.");

    /// <summary>
    /// Counts a mutation and returns the subscribers to its record, or <see langword="null"/> when there
    /// are none: <c>RecordMutation()?.Invoke(new DomMutationRecord(…))</c> then builds no record at all.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2CC934
    // Hairs-Falsified-If: a subscriber observes a record while Version still holds its value from before the mutation, or a mutation nobody subscribed to leaves Version unchanged
    // Hairs-Human:        PENDING
    internal Action<DomMutationRecord>? RecordMutation()
    {
        Version++;
        return Mutated;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=92F2E1
    // Hairs-Falsified-If: after a connected element's id changes, GetElementById still returns it for the old id
    // Hairs-Human:        PENDING
    internal void UpdateElementId(DomElement element, string? oldId, string? newId)
    {
        if (!element.IsIndexed)
            return;

        UnindexId(oldId, element);
        IndexId(newId, element);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=31D1F6
    // Hairs-Falsified-If: an element with an empty id attribute is found by GetElementById with the empty string
    // Hairs-Human:        PENDING
    private void IndexId(string? id, DomElement element)
    {
        if (string.IsNullOrEmpty(id))
            return;

        if (!_elementsById.TryGetValue(id, out var elements))
            _elementsById.Add(id, element);
        else if (elements is HashSet<DomElement> several)
            several.Add(element);
        else if (!ReferenceEquals(elements, element))
            _elementsById[id] = new HashSet<DomElement> { (DomElement)elements, element };
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=16A774
    // Hairs-Falsified-If: taking one of two elements with the same id out of the index takes the other out with it
    // Hairs-Human:        PENDING
    private void UnindexId(string? id, DomElement element)
    {
        if (string.IsNullOrEmpty(id) || !_elementsById.TryGetValue(id, out var elements))
            return;

        if (elements is HashSet<DomElement> several)
        {
            several.Remove(element);
            if (several.Count == 1)
                _elementsById[id] = several.First();
        }
        else if (ReferenceEquals(elements, element))
        {
            _elementsById.Remove(id);
        }
    }

    /// <summary>
    /// Builds the index again after it was dropped. Threads may ask for an id at the same time, and the first
    /// one then does this for the others.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=6; Fingerprint=E2CA0C
    // Hairs-Falsified-If: a thread that asks for an id while another builds the index does not find an element that is in the tree
    // Hairs-Human:        PENDING
    private void BuildIndex()
    {
        lock (_elementsById)
        {
            if (!_hasIndex)
                IndexSubtree(this);
            _hasIndex = true;
        }
    }

    /// <summary>Drops the index, because keeping it takes more than building it when somebody asks.</summary>
    /// <remarks>
    /// All that is in a node leaves the index with it, and comes back. When somebody listens to
    /// <see cref="Mutated"/> or <see cref="Removing"/>, that is so for a move within the document too. A page
    /// can have a block with nearly all of the page in it move for every few characters, while nobody asks for
    /// an id. That took time in the square of its length.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=6; Fingerprint=C2C4E5
    // Hairs-Falsified-If: a node still counts as indexed afterwards, so that its element is not taken out of the next index when it leaves
    // Hairs-Human:        PENDING
    private void DropIndex()
    {
        for (DomNode? node = this; node is not null;)
        {
            var wasIndexed = node.IsIndexed;
            node.IsIndexed = false;
            node = node.NextInTree(this, skipChildren: !wasIndexed);
        }

        _elementsById.Clear();
        _indexedNodes = _unindexedNodes = 0;
        _hasIndex = false;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=6E4E55
    // Hairs-Falsified-If: an element inside a subtree that enters the document tree as a whole is not found by GetElementById afterwards
    // Hairs-Human:        PENDING
    internal void IndexSubtree(DomNode root)
    {
        for (DomNode? node = root; node is not null; node = node.NextInTree(root))
        {
            node.IsIndexed = true;
            _indexedNodes++;
            if (node is DomElement element)
                IndexId(element.IndexedId, element);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=04B740
    // Hairs-Falsified-If: an element removed from the document, or one in the shadow tree of a removed host, is kept in memory by the index
    // Hairs-Human:        PENDING
    internal void UnindexSubtree(DomNode root)
    {
        for (DomNode? node = root; node is not null; node = node.NextInTree(root))
        {
            node.IsIndexed = false;
            _indexedNodes--;
            _unindexedNodes++;
            if (node is DomElement element)
                UnindexId(element.IndexedId, element);
        }

        if (_unindexedNodes > _indexedNodes)
            DropIndex();
    }

    /// <summary>
    /// Returns the element in this document's tree whose id is <paramref name="id"/>, in tree
    /// order, or <see langword="null"/> (DOM <c>getElementById</c>).
    /// </summary>
    /// <remarks>
    /// <c>getElementById</c> searches this document's own descendants, which the elements of a shadow
    /// tree are not. The index behind it therefore holds the elements in the document tree and no
    /// others: a shadow tree leaves with its host, without passing through here.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=AB200A
    // Hairs-Falsified-If: an element inside a shadow tree is returned, or the first of two elements with the id in tree order is not
    // Hairs-Human:        PENDING
    public DomElement? GetElementById(string id)
    {
        if (!_hasIndex)
            BuildIndex();

        if (!_elementsById.TryGetValue(id, out var elements))
            return null;

        if (elements is not HashSet<DomElement> several)
            return (DomElement)elements;

        for (var node = NextInTree(this); node is not null; node = node.NextInTree(this))
        {
            if (node is DomElement element && several.Contains(element))
                return element;
        }

        return null;
    }

    /// <summary>
    /// Returns the document's element descendants whose qualified name matches
    /// <paramref name="qualifiedName"/> in tree order (DOM Standard
    /// <c>getElementsByTagName</c>). The special value <c>"*"</c> matches every
    /// element; matching is otherwise ASCII case-insensitive.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=469C29
    // Hairs-Falsified-If: a lowercase query matches an SVG element whose qualified name differs in case, such as foreignObject
    // Hairs-Human:        PENDING
    public IReadOnlyList<DomElement> GetElementsByTagName(string qualifiedName)
    {
        ArgumentNullException.ThrowIfNull(qualifiedName);

        var matchAll = qualifiedName == "*";
        var result = new List<DomElement>();
        for (var node = NextInTree(this); node is not null; node = node.NextInTree(this))
        {
            if (node is DomElement element &&
                (matchAll || DomNameComparer.AsciiIgnoreCase.Equals(element.TagName, qualifiedName)))
                result.Add(element);
        }

        return result;
    }
}
