// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   61
// Annotated:        61/61
// Exempt:           19
// Human-reviewed:   0/61
// IP risk:          Low
// Security risk:    Medium
// Criteria:         46/0
// Resource impact:  4/10 max
// Unverified:       61
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=0E8724
// Hairs-Falsified-If: an attribute write or removal leaves the document id index disagreeing with the id attribute, so GetElementById returns an element whose Id is not the requested value
// Hairs-Human:        PENDING
public class DomElement : DomNode
{
    // Created on demand, as DomNode's child list is: most elements have no attributes.
    private AttributeMap? _attributes;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=768752
    // Hairs-Human:        PENDING
    internal DomElement(DomDocument ownerDocument, DomName name)
        : this(ownerDocument, name, DomNodeType.Element)
    {
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F6B37E
    // Hairs-Falsified-If: an HTML template element is created with null TemplateContents, or a non-template element with a fragment
    // Hairs-Human:        PENDING
    protected DomElement(DomDocument ownerDocument, DomName name, DomNodeType nodeType)
        : base(nodeType, ownerDocument)
    {
        Name = name;
        TemplateContents = IsHtmlTemplateName(name) ? new DomDocumentFragment(ownerDocument, host: this) : null;
    }

    /// <summary>
    /// An HTML <c>&lt;template&gt;</c> element's <em>template contents</em> (HTML §4.12.3): the
    /// <see cref="DomDocumentFragment"/> holding what was written between its tags. Null for every
    /// other element, and deliberately absent from <see cref="DomNode.ChildNodes"/> — a template's
    /// contents are inert, so no walk over the document tree reaches them.
    /// </summary>
    /// <remarks>
    /// Created with the element, not on demand: the HTML tree builder needs somewhere to redirect
    /// insertions the moment the start tag is seen (§13.2.6.1), and the fragment's identity is
    /// observable, so asking a template for its contents twice must give the same node.
    /// <para>
    /// This is the second HTML detail the kernel carries by name, beside the host element list in
    /// <see cref="AttachShadow"/>, and for the same reason: it is part of a node's data model, not a
    /// projection over it. Kept outside, as a table keyed on the element beside the tree, it could
    /// not travel with the node — and every query in the layers above would still be walking into
    /// markup the Standard calls inert, each needing its own template guard.
    /// </para>
    /// </remarks>
    public DomDocumentFragment? TemplateContents { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=38DD0B
    // Hairs-Falsified-If: an SVG or MathML element with local name template is treated as an HTML template
    // Hairs-Human:        PENDING
    private static bool IsHtmlTemplateName(DomName name) =>
        string.Equals(name.NamespaceUri, DomNamespaces.Html, StringComparison.Ordinal) &&
        string.Equals(name.LocalName, "template", StringComparison.Ordinal);

    public DomName Name { get; private set; }

    public string LocalName => Name.LocalName;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=512A9B
    // Hairs-Human:        PENDING
    public string TagName => Name.QualifiedName;

    /// <summary>The namespace prefix of the element's qualified name, or <c>null</c>.</summary>
    public string? Prefix => Name.Prefix;

    public string? NamespaceUri => Name.NamespaceUri;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=526F05
    // Hairs-Human:        PENDING
    protected void SetName(DomName name) => Name = name;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=4; Fingerprint=321B75
    // Hairs-Falsified-If: an empty-string namespace misses an attribute stored with no namespace
    // Hairs-Human:        PENDING
    public bool RemoveAttributeNS(string? namespaceUri, string localName) =>
        RemoveAttributeCore(NormalizeNamespace(namespaceUri), localName);

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=4; Fingerprint=3F518F
    // Hairs-Falsified-If: a prefixed qualified name with no namespace is stored instead of throwing a DomException named NamespaceError
    // Hairs-Human:        PENDING
    public void SetAttributeNS(string? namespaceUri, string qualifiedName, string value) =>
        SetAttributeCore(new DomName(namespaceUri, qualifiedName), value);

    /// <summary>The attributes, as a live read-only view.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=655958
    // Hairs-Falsified-If: a view read before the first attribute is set does not show that attribute
    // Hairs-Human:        PENDING
    public IReadOnlyDictionary<(string? NamespaceUri, string LocalName), DomAttribute> Attributes => OwnAttributes();

    /// <summary>
    /// Whether the element has any attribute (DOM <c>hasAttributes()</c>). Unlike reading
    /// <see cref="Attributes"/>, asking allocates nothing.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=None; Security=Medium; Resources=0; Fingerprint=656BBB
    // Hairs-Falsified-If: an element whose last attribute was removed still reports having attributes
    // Hairs-Human:        PENDING
    public bool HasAttributes => _attributes is { Count: > 0 };

    // The attribute map itself, for a change or a live view. The exchange makes threads that read
    // Attributes for the first time at once agree on one map (see DomNode.OwnChildren).
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=511835
    // Hairs-Falsified-If: two threads reading Attributes of a new element at once leave one of them with a view that misses attributes set later
    // Hairs-Human:        PENDING
    private AttributeMap OwnAttributes() => _attributes ?? Interlocked.CompareExchange(ref _attributes, new AttributeMap(), null) ?? _attributes;

    /// <summary>
    /// The attributes in the order they were added in, which is the order they are listed and serialized
    /// in. Few elements have more than a handful, and looking through an array of those is quicker than
    /// hashing a name, in about a quarter of the memory a Dictionary takes. Beyond
    /// <see cref="LongestUnindexed"/> attributes, there is an index as well.
    /// </summary>
    /// <remarks>
    /// Consumers count on two things: looking an attribute up and toggling one allocate nothing, as
    /// selector matching asks for attributes all the time, and one can be removed while they are listed.
    /// A list therefore goes on over the array it began with, and a removal leaves that one alone.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=None; Security=Medium; Resources=3; Fingerprint=C34955
    // Hairs-Falsified-If: an attribute added after another one was removed is listed ahead of one that was there before it
    // Hairs-Human:        PENDING
    private sealed class AttributeMap : IReadOnlyDictionary<(string? NamespaceUri, string LocalName), DomAttribute>
    {
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=2DABA4
        // Hairs-Human:        PENDING
        private const int LongestUnindexed = 16;

        private DomAttribute[] _items = [];
        private bool _isListed; // whether a list may be going on over _items

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D11711
        // Hairs-Human:        PENDING
        public AttributeMap() { }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=863012
        // Hairs-Falsified-If: a copy lists the attributes in another order than the original
        // Hairs-Human:        PENDING
        public AttributeMap(AttributeMap other)
        {
            _items = other.Items.ToArray();
            Count = _items.Length;
        }

        public int Count { get; private set; }

        /// <summary>
        /// Where the attributes are, by their names. Null while there are few, and also in a copy and after one in
        /// the middle was removed, until the next is added. They are looked for in <see cref="Items"/> then.
        /// </summary>
        public AttributeIndex? Index { get; private set; }

        /// <summary>The attributes, for a caller that changes none of them while it reads.</summary>
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=36EA0F
        // Hairs-Human:        PENDING
        public ReadOnlySpan<DomAttribute> Items => _items.AsSpan(0, Count);

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=6E9B80
        // Hairs-Human:        PENDING
        public IEnumerable<(string? NamespaceUri, string LocalName)> Keys
        {
            get
            {
                foreach (var (key, _) in this)
                    yield return key;
            }
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=DEBF78
        // Hairs-Human:        PENDING
        public IEnumerable<DomAttribute> Values
        {
            get
            {
                foreach (var (_, attribute) in this)
                    yield return attribute;
            }
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=63A551
        // Hairs-Human:        PENDING
        public DomAttribute this[(string? NamespaceUri, string LocalName) key] =>
            TryGetValue(key, out var attribute) ? attribute : throw new KeyNotFoundException($"There is no attribute '{key.LocalName}'.");

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=853E97
        // Hairs-Falsified-If: an attribute is found by its local name in another namespace than its own
        // Hairs-Human:        PENDING
        private int IndexOf((string? NamespaceUri, string LocalName) key)
        {
            if (Index is not null)
                return Index.Find(key);

            var items = Items;
            for (var i = 0; i < items.Length; i++)
            {
                if (string.Equals(items[i].LocalName, key.LocalName, StringComparison.Ordinal) &&
                    string.Equals(items[i].NamespaceUri, key.NamespaceUri, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=664732
        // Hairs-Human:        PENDING
        public bool ContainsKey((string? NamespaceUri, string LocalName) key) => IndexOf(key) >= 0;

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=6BCEB3
        // Hairs-Human:        PENDING
        public bool TryGetValue((string? NamespaceUri, string LocalName) key, out DomAttribute attribute)
        {
            var at = IndexOf(key);
            attribute = at < 0 ? default : _items[at];
            return at >= 0;
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=16B631
        // Hairs-Falsified-If: an attribute that gets a new value is listed in another place than before
        // Hairs-Human:        PENDING
        public void Set((string? NamespaceUri, string LocalName) key, DomAttribute attribute)
        {
            var at = IndexOf(key);
            if (at >= 0)
            {
                // The key is the same, but SetAttributeNS can give an attribute another prefix, and so another name.
                if (_items[at].QualifiedName != attribute.QualifiedName)
                    Index?.Rename(_items[at], attribute, at);
                _items[at] = attribute;
                return;
            }

            if (Count == _items.Length)
                Array.Resize(ref _items, Count < 4 ? Count + 1 : Count * 2);

            _items[Count++] = attribute;
            if (Index is not null)
                Index.AddLast(attribute, Count - 1);
            else if (Count > LongestUnindexed)
                BuildIndex();
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=58CE0C
        // Hairs-Human:        PENDING
        private void BuildIndex()
        {
            Index = new(_items.Length);
            for (var i = 0; i < Count; i++)
                Index.AddLast(_items[i], i);
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=F2753D
        // Hairs-Falsified-If: removing an attribute while the attributes are listed makes the list skip one or show one twice
        // Hairs-Human:        PENDING
        public bool Remove((string? NamespaceUri, string LocalName) key, out DomAttribute attribute)
        {
            var at = IndexOf(key);
            if (at < 0)
            {
                attribute = default;
                return false;
            }

            attribute = _items[at];
            if (_isListed)
            {
                _items = Items.ToArray();
                _isListed = false;
            }

            // The places in the index stay right only when the last one goes. It is built again when it is
            // worth it, with the next attribute added.
            if (at == Count - 1)
                Index?.RemoveLast(attribute, at);
            else
                Index = null;

            Array.Copy(_items, at + 1, _items, at, --Count - at);
            _items[Count] = default;
            return true;
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=35CC72
        // Hairs-Falsified-If: a list that began before an attribute was removed ends without showing the attributes behind it
        // Hairs-Human:        PENDING
        public IEnumerator<KeyValuePair<(string? NamespaceUri, string LocalName), DomAttribute>> GetEnumerator()
        {
            _isListed = true;
            var (items, count) = (_items, Count);
            for (var i = 0; i < count; i++)
                yield return new((items[i].NamespaceUri, items[i].LocalName), items[i]);
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=CA4912
        // Hairs-Human:        PENDING
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>
    /// Where the attributes of an element with many of them are: by their key, which is the namespace and the local
    /// name, and by the qualified name, for those that <see cref="FindAttributeByName"/> finds by that instead.
    /// <see cref="FindAttributeByQualifiedName"/> goes by both.
    /// </summary>
    /// <remarks>
    /// Several attributes can have the same qualified name, and the first of them is found. Attributes are added and
    /// removed at the end only, but any of them can get another name, and the next one with the old name is the
    /// first then.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=None; Security=Medium; Resources=3; Fingerprint=67EC81
    // Hairs-Falsified-If: a name finds another attribute on an element with 17 attributes than on its clone, which has no index
    // Hairs-Human:        PENDING
    private sealed class AttributeIndex(int capacity)
    {
        // The attributes in no namespace, as nearly all are, by their local name: a dictionary with strings for keys
        // can be asked for characters as well, so that FindFirst needs no string. The others, and one under a default
        // DomName, by their key.
        private readonly Dictionary<string, int> _byLocalName = new(capacity);
        private Dictionary<(string? NamespaceUri, string LocalName), int>? _byKey;

        // The first attribute of each qualified name, in ASCII lowercase, among those that a name does not find by
        // their key: the ones in a namespace and the ones with a capital in their name. Few elements have any.
        // Those with a capital are kept apart: they are found after the others, and not on an HTML element.
        private Dictionary<string, int>? _byName;
        private Dictionary<string, int>? _byNameWithCapital;

        // Where all attributes with one of those names are, if more than one has it. They differ in their namespace
        // then, or in the case of a letter. Hardly any element has such attributes.
        private Dictionary<(string Lowered, bool HasCapital), SortedSet<int>>? _sharedNames;

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C82187
        // Hairs-Human:        PENDING
        public int Find((string? NamespaceUri, string LocalName) key) =>
            (key is (null, not null)
                ? _byLocalName.TryGetValue(key.LocalName, out var at)
                : _byKey is not null && _byKey.TryGetValue(key, out at))
                    ? at
                    : -1;

        /// <summary>
        /// Where the attribute is that <paramref name="lowered"/>, a name in ASCII lowercase, finds when it is the
        /// key of none, or -1. One with a capital in its name is found only if <paramref name="ignoreCase"/>.
        /// </summary>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=None; Security=Medium; Resources=1; Fingerprint=D4AC2A
        // Hairs-Falsified-If: asking an element with 10,000 attributes for one that it does not have goes through all of them
        // Hairs-Human:        PENDING
        public int FindBesidesKey(string lowered, bool ignoreCase) =>
            _byName is not null && _byName.TryGetValue(lowered, out var at) ||
            ignoreCase && _byNameWithCapital is not null && _byNameWithCapital.TryGetValue(lowered, out at)
                ? at
                : -1;

        /// <summary>
        /// Where the first attribute is whose qualified name matches <paramref name="name"/> in any ASCII case, in any
        /// namespace, or -1.
        /// </summary>
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=81EBF7
        // Hairs-Falsified-If: of an attribute in a namespace and a later one in none with the same qualified name, the later one is found, or asking for TYPE allocates
        // Hairs-Human:        PENDING
        public int FindFirst(string name)
        {
            // Looking an attribute up must not allocate, but ToAsciiLower makes a string of a name with a capital.
            const int longestOnStack = 128;
            var rented = name.Length <= longestOnStack ? null : ArrayPool<char>.Shared.Rent(name.Length);
            Span<char> lowered = rented is null ? stackalloc char[name.Length] : rented.AsSpan(0, name.Length);
            for (var i = 0; i < name.Length; i++)
                lowered[i] = DomNameComparer.ToAsciiLower(name[i]);

            // Each finds the first of its kind: the one in no namespace, those in one, and those with a capital.
            var first = Math.Min(Place(_byLocalName, lowered), Math.Min(Place(_byName, lowered), Place(_byNameWithCapital, lowered)));
            if (rented is not null)
                ArrayPool<char>.Shared.Return(rented);
            return first == int.MaxValue ? -1 : first;

            static int Place(Dictionary<string, int>? places, ReadOnlySpan<char> name) =>
                places is not null && places.GetAlternateLookup<ReadOnlySpan<char>>().TryGetValue(name, out var at) ? at : int.MaxValue;
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=4B6C59
        // Hairs-Falsified-If: of two attributes with the same qualified name in different namespaces, the second is found by it
        // Hairs-Human:        PENDING
        public void AddLast(DomAttribute attribute, int at)
        {
            if (attribute is { NamespaceUri: null, LocalName: { } localName })
                _byLocalName.Add(localName, at);
            else
                (_byKey ??= []).Add((attribute.NamespaceUri, attribute.LocalName), at);

            AddName(attribute, at);
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=F8CE19
        // Hairs-Falsified-If: when the second of two attributes with the same qualified name is removed, that name does not find the first any more
        // Hairs-Human:        PENDING
        public void RemoveLast(DomAttribute attribute, int at)
        {
            if (attribute is { NamespaceUri: null, LocalName: { } localName })
                _byLocalName.Remove(localName);
            else
                _byKey!.Remove((attribute.NamespaceUri, attribute.LocalName));

            RemoveName(attribute, at);
        }

        /// <summary>For an attribute that keeps its key and its place, and gets another prefix.</summary>
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=6E8EE5
        // Hairs-Falsified-If: changing the prefix of an attribute takes longer the more attributes the element has
        // Hairs-Human:        PENDING
        public void Rename(DomAttribute attribute, DomAttribute renamed, int at)
        {
            RemoveName(attribute, at);
            AddName(renamed, at);
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=DD9C1B
        // Hairs-Falsified-If: an attribute that gets the name of a later one is not found by it
        // Hairs-Human:        PENDING
        private void AddName(DomAttribute attribute, int at)
        {
            if (NameBesidesKey(attribute) is not { } name)
                return;

            var byName = (name.HasCapital ? ref _byNameWithCapital : ref _byName) ??= [];
            if (byName.TryAdd(name.Lowered, at))
                return;

            _sharedNames ??= [];
            if (!_sharedNames.TryGetValue(name, out var places))
                _sharedNames.Add(name, places = [byName[name.Lowered]]);
            places.Add(at);
            byName[name.Lowered] = places.Min;
        }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=8059AB
        // Hairs-Falsified-If: when the first of three attributes with the same name gets another prefix, the name finds none or the last of them
        // Hairs-Human:        PENDING
        private void RemoveName(DomAttribute attribute, int at)
        {
            if (NameBesidesKey(attribute) is not { } name)
                return;

            var byName = (name.HasCapital ? _byNameWithCapital : _byName)!;
            if (_sharedNames is null || !_sharedNames.TryGetValue(name, out var places))
            {
                byName.Remove(name.Lowered);
                return;
            }

            places.Remove(at);
            byName[name.Lowered] = places.Min;
            if (places.Count == 1)
                _sharedNames.Remove(name);
        }

        // Null for an attribute that its name finds by the key, and for a default DomName, which nothing finds.
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=4F8EC3
        // Hairs-Falsified-If: an element with an attribute under a default DomName throws when it gets its seventeenth
        // Hairs-Human:        PENDING
        private static (string Lowered, bool HasCapital)? NameBesidesKey(DomAttribute attribute)
        {
            if (attribute.QualifiedName is not { } name)
                return null;

            var lowered = DomNameComparer.ToAsciiLower(name);
            var hasCapital = lowered != name;
            return hasCapital || attribute.NamespaceUri is not null ? (lowered, hasCapital) : null;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=0D34FC
    // Hairs-Falsified-If: setting Id to null leaves an id attribute in place or the element still findable by GetElementById
    // Hairs-Human:        PENDING
    public string? Id
    {
        get => GetAttribute("id");
        set
        {
            if (value is null)
                RemoveAttribute("id");
            else
                SetAttribute("id", value);
        }
    }

    // The element's ID in the DOM's sense, which GetElementById goes by: the value of the attribute with
    // the local name id and no namespace. Id finds others too, such as a foreign element's ID.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=None; Security=Medium; Resources=1; Fingerprint=EF0532
    // Hairs-Falsified-If: an element is taken out of the id index under another value than it was put in with
    // Hairs-Human:        PENDING
    internal string? IndexedId => GetAttributeNS(null, "id");

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=B5DBC2
    // Hairs-Falsified-If: setting ClassName to null leaves a class attribute on the element
    // Hairs-Human:        PENDING
    public string? ClassName
    {
        get => GetAttribute("class");
        set
        {
            if (value is null)
                RemoveAttribute("class");
            else
                SetAttribute("class", value);
        }
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=D58E1E
    // Hairs-Human:        PENDING
    public bool HasAttribute(string qualifiedName) => GetAttribute(qualifiedName) is not null;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=4E1BE8
    // Hairs-Falsified-If: GetAttribute with a mixed-case name misses an attribute that SetAttribute stored under the same name
    // Hairs-Human:        PENDING
    public string? GetAttribute(string qualifiedName) =>
        FindAttributeByName(qualifiedName) is { } attribute ? attribute.Value : null;

    /// <summary>
    /// The attribute the name-based methods (<see cref="GetAttribute"/>, <see cref="HasAttribute"/>,
    /// <see cref="SetAttribute(string, string)"/>, <see cref="RemoveAttribute"/>) mean by
    /// <paramref name="qualifiedName"/>: the attribute in no namespace with that name in ASCII lowercase, as
    /// before; failing that, one whose qualified name is that name lowercased, which finds an
    /// attribute in a namespace by its prefixed name; and on an element outside the HTML namespace,
    /// failing both, one whose qualified name matches in any ASCII case.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The HTML parser keeps the case of SVG and MathML attribute names and puts their
    /// <c>xlink:</c>, <c>xml:</c> and <c>xmlns</c> attributes in a namespace (HTML §13.2.6.1), so a
    /// parsed SVG element holds <c>viewBox</c> and an <c>href</c> in the XLink namespace. The first
    /// lookup alone, the only one there used to be, found neither of them. The later lookups only
    /// ever find more: every attribute found before is still found, first, by the same name.
    /// </para>
    /// <para>
    /// The Standard's "get an attribute by name" (DOM §4.9) lowercases the name for an HTML element
    /// only and then matches qualified names exactly, so on an SVG element <c>getAttribute("viewbox")</c>
    /// is null in a browser and here finds <c>viewBox</c>. Making the lookup exact for foreign
    /// elements, and the lowercasing HTML-only, is the separate correction <c>docs/roadmap.md</c>
    /// records under D1: it changes what existing callers see, and a new attribute set by name on a
    /// script-built SVG element is still stored lowercase.
    /// </para>
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=Low; Security=Medium; Resources=2; Fingerprint=491CAA
    // Hairs-Falsified-If: on an SVG element holding a viewBox attribute, GetAttribute("viewBox") returns null, or on an element holding an XLink-namespace href GetAttribute("xlink:href") returns null
    // Hairs-Human:        PENDING
    private DomAttribute? FindAttributeByName(string qualifiedName)
    {
        ArgumentNullException.ThrowIfNull(qualifiedName);
        if (_attributes is null)
            return null;

        var lowered = DomNameComparer.ToAsciiLower(qualifiedName);
        if (_attributes.TryGetValue((null, lowered), out var attribute))
            return attribute;

        var foreign = !string.Equals(NamespaceUri, DomNamespaces.Html, StringComparison.Ordinal);
        // Among many attributes, the index knows which one the loop below would find.
        if (_attributes.Index is { } index)
            return index.FindBesidesKey(lowered, ignoreCase: foreign) is >= 0 and var at ? _attributes.Items[at] : null;

        DomAttribute? caseless = null;
        foreach (ref readonly var candidate in _attributes.Items)
        {
            if (candidate.NamespaceUri is not null && string.Equals(candidate.QualifiedName, lowered, StringComparison.Ordinal))
                return candidate;
            if (foreign && caseless is null && DomNameComparer.AsciiIgnoreCase.Equals(candidate.QualifiedName, qualifiedName))
                caseless = candidate;
        }

        return caseless;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=00E303
    // Hairs-Falsified-If: an empty-string namespace misses an attribute stored with no namespace
    // Hairs-Human:        PENDING
    public string? GetAttributeNS(string? namespaceUri, string localName)
    {
        var key = (NormalizeNamespace(namespaceUri), localName);
        return _attributes is not null && _attributes.TryGetValue(key, out var attribute) ? attribute.Value : null;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=789FFF
    // Hairs-Falsified-If: a name containing U+212A KELVIN SIGN is folded to ASCII k, so onclic followed by that sign is stored as the onclick attribute
    // Hairs-Human:        PENDING
    public void SetAttribute(string qualifiedName, string value) =>
        // Per DOM, Element.setAttribute() does NO namespace splitting: a new attribute's whole
        // qualified name is its local name (no namespace), so a prefixed name like "xlink:href"
        // does not throw. An attribute the name already finds (FindAttributeByName) — a parsed
        // viewBox, or an xlink:href in the XLink namespace — is changed in place under its own
        // name (DOM §4.9) rather than shadowed by a lowercase twin. A new one is stored in ASCII lowercase.
        SetAttributeCore(
            FindAttributeByName(qualifiedName) is { } existing
                ? existing.Name
                : DomName.CreateLocal(DomNameComparer.ToAsciiLower(qualifiedName)),
            value);

    /// <summary>
    /// Sets the attribute named exactly <paramref name="name"/> — its namespace and local name — to
    /// <paramref name="value"/>, adding it when there is none: the DOM's "set an attribute value"
    /// with the name already decided, as the HTML parser decides it. Neither the case nor a colon in
    /// the local name is touched, so a parsed SVG <c>viewBox</c> keeps its case and a foreign
    /// <c>foo:bar</c> stays one name in no namespace.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=0E94D3
    // Hairs-Falsified-If: an attribute set from DomName.CreateLocal("viewBox") is stored under the local name viewbox, or one from DomName.CreateLocal("foo:bar") gets a prefix
    // Hairs-Human:        PENDING
    public void SetAttribute(DomName name, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        SetAttributeCore(name, value);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=F1A62B
    // Hairs-Falsified-If: RemoveAttribute with a mixed-case name leaves in place the attribute SetAttribute stored for it
    // Hairs-Human:        PENDING
    public bool RemoveAttribute(string qualifiedName) =>
        FindAttributeByName(qualifiedName) is { } attribute &&
        RemoveAttributeCore(attribute.NamespaceUri, attribute.LocalName);

    /// <summary>
    /// The first attribute whose qualified name matches in any ASCII case, in any namespace: what the
    /// <c>…ByQualifiedName</c> methods mean by a name.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=5D7B92
    // Hairs-Falsified-If: an attribute whose qualified name differs only in ASCII case from the query is not found
    // Hairs-Human:        PENDING
    private DomAttribute? FindAttributeByQualifiedName(string qualifiedName)
    {
        ArgumentNullException.ThrowIfNull(qualifiedName);
        if (_attributes is null)
            return null;

        // Among many attributes, the index knows which one the loop below would find.
        if (_attributes.Index is { } index)
            return index.FindFirst(qualifiedName) is >= 0 and var at ? _attributes.Items[at] : null;

        foreach (ref readonly var attribute in _attributes.Items)
        {
            if (DomNameComparer.AsciiIgnoreCase.Equals(attribute.QualifiedName, qualifiedName))
                return attribute;
        }

        return null;
    }

    /// <summary>
    /// Attempts to retrieve an attribute by its qualified name using ASCII case-insensitive comparison.
    /// Yields <c>string.Empty</c> when absent.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=0A543C
    // Hairs-Falsified-If: an attribute whose qualified name differs only in ASCII case from the query is not found
    // Hairs-Human:        PENDING
    public bool TryGetAttributeByQualifiedName(string qualifiedName, out string value)
    {
        var attribute = FindAttributeByQualifiedName(qualifiedName);
        value = attribute?.Value ?? string.Empty;
        return attribute is not null;
    }

    /// <summary>
    /// Retrieves an attribute value by qualified name using ASCII case-insensitive comparison,
    /// or <c>null</c> if absent.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=1AEE98
    // Hairs-Human:        PENDING
    public string? GetAttributeByQualifiedName(string qualifiedName) =>
        TryGetAttributeByQualifiedName(qualifiedName, out var value) ? value : null;

    /// <summary>
    /// Returns <c>true</c> if an attribute with the given qualified name exists (case-insensitive).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=7CC276
    // Hairs-Human:        PENDING
    public bool HasAttributeByQualifiedName(string qualifiedName) =>
        TryGetAttributeByQualifiedName(qualifiedName, out _);

    /// <summary>
    /// Sets an attribute by qualified name. If an attribute with the same qualified name
    /// already exists (case-insensitive), its value is updated in place preserving its namespace;
    /// otherwise a no-namespace attribute is created.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=3DCC85
    // Hairs-Falsified-If: updating an existing namespaced attribute by its qualified name adds a second no-namespace attribute instead of changing it
    // Hairs-Human:        PENDING
    public void SetAttributeByQualifiedName(string qualifiedName, string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (FindAttributeByQualifiedName(qualifiedName) is { } found)
            SetAttributeCore(found.Name, value);
        else
            SetAttribute(qualifiedName, value);
    }

    /// <summary>
    /// Removes the attribute matching the given qualified name (case-insensitive).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=A5D543
    // Hairs-Falsified-If: removing by a qualified name that matches a namespaced attribute returns true while the attribute stays
    // Hairs-Human:        PENDING
    public bool RemoveAttributeByQualifiedName(string qualifiedName) =>
        FindAttributeByQualifiedName(qualifiedName) is { } found &&
        RemoveAttributeCore(found.NamespaceUri, found.LocalName);

    /// <summary>
    /// Looks up an attribute by namespace URI and local name, yielding its qualified name and value.
    /// The namespace URI is normalized (empty string ≡ null).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=A880C9
    // Hairs-Falsified-If: a lookup with an empty-string namespace misses an attribute stored with no namespace
    // Hairs-Human:        PENDING
    public bool TryGetAttributeNS(string? namespaceUri, string localName, out string qualifiedName, out string value)
    {
        ArgumentNullException.ThrowIfNull(localName);

        var ns = NormalizeNamespace(namespaceUri);
        if (_attributes is not null && _attributes.TryGetValue((ns, localName), out var attribute))
        {
            qualifiedName = attribute.QualifiedName;
            value = attribute.Value;
            return true;
        }

        qualifiedName = string.Empty;
        value = string.Empty;
        return false;
    }

    /// <summary>
    /// Enumerates the qualified names of all attributes present on this element.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=D1CD8B
    // Hairs-Falsified-If: a namespaced attribute is enumerated by its local name instead of its prefixed qualified name
    // Hairs-Human:        PENDING
    public IEnumerable<string> AttributeQualifiedNames
    {
        get
        {
            if (_attributes is null)
                yield break;

            foreach (var attribute in _attributes.Values)
                yield return attribute.QualifiedName;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=EE7BA0
    // Hairs-Falsified-If: a shallow clone shares an attribute store with its source, so an attribute write on one shows on the other
    // Hairs-Human:        PENDING
    internal override DomNode CloneShallow(DomDocument ownerDocument)
    {
        var clone = new DomElement(ownerDocument, Name);
        if (HasAttributes)
            clone._attributes = new(_attributes!);
        return clone;
    }

    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.4; IP=Low; Security=Medium; Resources=3; Fingerprint=16EF3B
    // Hairs-Falsified-If: two elements with the same attributes in a different order compare unequal, or an extra attribute on either goes unnoticed
    // Hairs-Human:        PENDING
    internal bool HasSameAttributesAs(DomElement other)
    {
        if ((_attributes?.Count ?? 0) != (other._attributes?.Count ?? 0))
            return false;

        if (!HasAttributes)
            return true;

        foreach (var (key, attribute) in _attributes!)
        {
            if (!other._attributes!.TryGetValue(key, out var match)
                || !string.Equals(attribute.Value, match.Value, StringComparison.Ordinal)
                || !string.Equals(attribute.QualifiedName, match.QualifiedName, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=AE6352
    // Hairs-Falsified-If: a no-namespace attribute whose local name is ID in upper case updates the document id index, so GetElementById returns an element whose Id is null
    // Hairs-Human:        PENDING
    private void SetAttributeCore(DomName name, string value)
    {
        var attributes = OwnAttributes();
        var key = (name.NamespaceUri, name.LocalName);
        var oldValue = attributes.TryGetValue(key, out var oldAttribute)
            ? oldAttribute.Value
            : null;

        if (string.Equals(oldValue, value, StringComparison.Ordinal) &&
            oldAttribute.Name == name)
        {
            return;
        }

        attributes.Set(key, new DomAttribute(name, value));
        if (name.NamespaceUri is null && name.LocalName == "id")
            OwnerDocument.UpdateElementId(this, oldValue, value);

        MarkChanged();
        OwnerDocument.RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.Attributes,
            this,
            AttributeName: name.QualifiedName,
            AttributeNamespace: name.NamespaceUri,
            OldValue: oldValue,
            NewValue: value));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=4CD167
    // Hairs-Falsified-If: removing a no-namespace attribute named ID in upper case drops the element from the id index while its id attribute still holds that value
    // Hairs-Human:        PENDING
    private bool RemoveAttributeCore(string? namespaceUri, string localName)
    {
        var key = (namespaceUri, localName);
        if (_attributes is null || !_attributes.Remove(key, out var removed))
            return false;

        if (namespaceUri is null && localName == "id")
            OwnerDocument.UpdateElementId(this, removed.Value, null);

        MarkChanged();
        OwnerDocument.RecordMutation()?.Invoke(new DomMutationRecord(
            DomMutationType.Attributes,
            this,
            AttributeName: removed.QualifiedName,
            AttributeNamespace: removed.NamespaceUri,
            OldValue: removed.Value));
        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BC7F52
    // Hairs-Falsified-If: an empty-string namespace is kept as the empty string, so it keys differently from no namespace
    // Hairs-Human:        PENDING
    private static string? NormalizeNamespace(string? namespaceUri) =>
        string.IsNullOrEmpty(namespaceUri) ? null : namespaceUri;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=2DF4C4
    // Hairs-Falsified-If: the set admits a local name that differs in case from a listed name, such as an HTML-namespace element named DIV
    // Hairs-Human:        PENDING
    private static readonly HashSet<string> AllowedShadowHostTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "article", "aside", "blockquote", "body", "div", "footer",
        "h1", "h2", "h3", "h4", "h5", "h6",
        "header", "main", "nav", "p", "section", "span",
    };

    private DomShadowRoot? _shadowRoot;

    /// <summary>
    /// Returns the open shadow root attached to this element, or null if there is none
    /// or if it was attached in closed mode.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D2EC8B
    // Hairs-Falsified-If: an element whose shadow root was attached in closed mode returns that root from ShadowRoot
    // Hairs-Human:        PENDING
    public DomShadowRoot? ShadowRoot => _shadowRoot?.Mode == DomShadowRootMode.Open ? _shadowRoot : null;

    /// <summary>
    /// Returns the shadow root attached to this element regardless of mode.
    /// Intended for engine and bridge internal use.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=6DF70A
    // Hairs-Human:        PENDING
    public DomShadowRoot? InternalShadowRoot => _shadowRoot;

    /// <summary>
    /// Attaches a shadow root to this element (DOM §4.2.1.3).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D68013
    // Hairs-Falsified-If: an element outside the HTML namespace whose local name is on the host list, such as an SVG element named div, is given a shadow root instead of a DomException named NotSupportedError
    // Hairs-Human:        PENDING
    public DomShadowRoot AttachShadow(
        DomShadowRootMode mode,
        bool delegatesFocus = false,
        DomSlotAssignmentMode slotAssignment = DomSlotAssignmentMode.Named,
        bool clonable = false,
        bool serializable = false)
    {
        if (!AllowedShadowHostTags.Contains(LocalName) && !DomNameValidation.IsValidCustomElementName(LocalName))
            throw DomException.NotSupported($"Failed to execute 'attachShadow' on 'Element': This element ('{LocalName}') does not support attachShadow.");

        if (_shadowRoot != null)
            throw DomException.NotSupported("Failed to execute 'attachShadow' on 'Element': Shadow root cannot be created on a host which already hosts a shadow tree.");

        var shadowRoot = new DomShadowRoot(this, mode, delegatesFocus, slotAssignment, clonable, serializable);
        _shadowRoot = shadowRoot;
        return shadowRoot;
    }
}
