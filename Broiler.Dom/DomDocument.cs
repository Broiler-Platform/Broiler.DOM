// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   34
// Annotated:        34/34
// Exempt:           7
// Human-reviewed:   0/34
// IP risk:          Low
// Security risk:    Medium
// Criteria:         23/0
// Resource impact:  6/10 max
// Unverified:       34
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=C681ED
// Hairs-Falsified-If: templates nested in each other about 8,000 deep end the process with a stack overflow when imported deeply or adopted, because each template's contents are walked by a nested call
// Hairs-Human:        PENDING
public sealed class DomDocument : DomNode
{
    // The element with an id, or a HashSet of them where several have the same one, which is rare.
    private readonly Dictionary<string, object> _elementsById = new(StringComparer.Ordinal);

    // Where changes wait to be counted (see DomNode.MarkChanged). Each path goes from a changed node up to the
    // root of its tree, or to below the first node that is on an earlier path. So a later one can be below an
    // earlier one, but not the other way round, and they are counted from the last to the first.
    private readonly Lock _countingChanges = new();
    private (DomNode? Node, int Length)[] _changedPaths = [];
    private int _changedPathCount;
    private int _longestChangedPath;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D270C2
    // Hairs-Human:        PENDING
    public DomDocument() : base(DomNodeType.Document, null) { }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=2C7B9B
    // Hairs-Human:        PENDING
    public override DomDocument OwnerDocument => this;

    public ulong Version { get; private set; }

    /// <summary>
    /// Adds the path of a change that waits at <paramref name="changed"/>: that node and those of its
    /// ancestors that got to know of it, <paramref name="length"/> nodes together.
    /// </summary>
    /// <remarks>
    /// Once there are more paths than the longest has nodes, all are counted. A deep node then has to tell
    /// all of its ancestors again, but only after as many other changes, which makes a few steps for each.
    /// Without that, the document would keep every tree in memory that was changed and dropped.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=8B1A0D
    // Hairs-Falsified-If: changes that alternate between a deep node and the contents of a template take time in proportion to its depth each
    // Hairs-Human:        PENDING
    internal void AddChangedPath(DomNode changed, int length)
    {
        if (_changedPathCount == _changedPaths.Length)
            Array.Resize(ref _changedPaths, Math.Max(4, _changedPathCount * 2));

        _changedPaths[_changedPathCount++] = (changed, length);
        _longestChangedPath = Math.Max(_longestChangedPath, length);
        if (_changedPathCount > _longestChangedPath)
            CountChanges();
    }

    /// <summary>
    /// Brings the <see cref="DomNode.TreeVersion"/> of every node up to date. Threads may read versions at
    /// the same time, and the first one then counts for the others.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=BF1989
    // Hairs-Falsified-If: two threads that read TreeVersion at once after a change count that change twice
    // Hairs-Human:        PENDING
    internal void CountChanges()
    {
        if (Volatile.Read(ref _changedPathCount) == 0)
            return;

        lock (_countingChanges)
        {
            for (var i = _changedPathCount - 1; i >= 0; i--)
            {
                var (node, length) = _changedPaths[i];
                for (; length > 0; length--)
                    node = node!.PassChangesUp();
                _changedPaths[i] = default;
            }

            _longestChangedPath = 0;
            Volatile.Write(ref _changedPathCount, 0);
        }
    }

    // Counts the changes that wait in a node or below it, before it gets other ancestors or none. Others go
    // on waiting. No thread reads a version while the tree changes, so this takes no lock.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=402AED
    // Hairs-Falsified-If: a change inside a node that is moved before a version is read counts for its new ancestors, or not for the old ones
    // Hairs-Human:        PENDING
    internal void CountChangesIn(DomNode node)
    {
        while (node.HasUncountedChanges)
            CountLastNode();
    }

    // Counts the changes that wait at the node where the last path begins, which then begins at its parent.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=A4606D
    // Hairs-Human:        PENDING
    private void CountLastNode()
    {
        ref var last = ref _changedPaths[_changedPathCount - 1];
        last.Node = last.Node!.PassChangesUp();
        if (--last.Length == 0)
            _changedPaths[--_changedPathCount] = default;
    }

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
    /// is no longer a child of the node removing it, and an insertion that was moving a node throws
    /// when its reference node has gone. A replace-all removes whatever children there are once the
    /// handlers have run.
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

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=0B9C25
    // Hairs-Falsified-If: adopting a shadow root moves it to another document while its host stays in the old one, where the DOM throws HierarchyRequestError
    // Hairs-Human:        PENDING
    public DomNode AdoptNode(DomNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node is DomDocument)
            throw DomException.HierarchyRequest("A document cannot be adopted.");

        var oldDocument = node.OwnerDocument;
        node.ParentNode?.RemoveChild(node);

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

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=85E5C3
    // Hairs-Falsified-If: after a connected element's id changes, GetElementById still returns it for the old id
    // Hairs-Human:        PENDING
    internal void UpdateElementId(DomElement element, string? oldId, string? newId)
    {
        if (!element.IsInDocumentTree)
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

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=309ABA
    // Hairs-Falsified-If: an element inside a subtree that enters the document tree as a whole is not found by GetElementById afterwards
    // Hairs-Human:        PENDING
    internal void IndexSubtree(DomNode root)
    {
        for (DomNode? node = root; node is not null; node = node.NextInTree(root))
        {
            node.IsInDocumentTree = true;
            if (node is DomElement element)
                IndexId(element.IndexedId, element);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=F3B28C
    // Hairs-Falsified-If: an element removed from the document, or one in the shadow tree of a removed host, is kept in memory by the index
    // Hairs-Human:        PENDING
    internal void UnindexSubtree(DomNode root)
    {
        for (DomNode? node = root; node is not null; node = node.NextInTree(root))
        {
            node.IsInDocumentTree = false;
            if (node is DomElement element)
                UnindexId(element.IndexedId, element);
        }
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
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=6; Fingerprint=9BB882
    // Hairs-Falsified-If: an element inside a shadow tree is returned, or the first of two elements with the id in tree order is not
    // Hairs-Human:        PENDING
    public DomElement? GetElementById(string id)
    {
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
