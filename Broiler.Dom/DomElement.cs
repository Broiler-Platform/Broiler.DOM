// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   41
// Annotated:        41/41
// Exempt:           10
// Human-reviewed:   0/41
// IP risk:          Low
// Security risk:    Medium
// Criteria:         34/0
// Resource impact:  4/10 max
// Unverified:       41
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=0E8724
// Hairs-Falsified-If: an attribute write or removal leaves the document id index disagreeing with the id attribute, so GetElementById returns an element whose Id is not the requested value
// Hairs-Human:        PENDING
public class DomElement : DomNode
{
    // Created on demand, as DomNode's child list is: most elements have no attributes.
    private AttributeMap? _attributes;
    private ReadOnlyDictionary<(string? NamespaceUri, string LocalName), DomAttribute>? _readOnlyAttributes;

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
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=4C4699
    // Hairs-Falsified-If: a view read before the first attribute is set does not show that attribute
    // Hairs-Human:        PENDING
    public IReadOnlyDictionary<(string? NamespaceUri, string LocalName), DomAttribute> Attributes =>
        _readOnlyAttributes ??= new(OwnAttributes());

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
    /// in. A Dictionary keeps it, except that the first entry added after a removal takes the place of the
    /// one removed. This one closes such a gap before it adds.
    /// </summary>
    /// <remarks>
    /// An OrderedDictionary has no gaps to close, but it lacks two things that consumers count on: a
    /// lookup in one allocates until the JIT has optimized it, where selector matching asks for attributes
    /// all the time, and one cannot be removed from while it is listed.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=Low; Security=Medium; Resources=3; Fingerprint=131DDE
    // Hairs-Falsified-If: an attribute added after another one was removed is listed ahead of one that was there before it
    // Hairs-Human:        PENDING
    private sealed class AttributeMap : Dictionary<(string? NamespaceUri, string LocalName), DomAttribute>
    {
        private bool _hasGap;

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D11711
        // Hairs-Human:        PENDING
        public AttributeMap() { }

        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=3; Fingerprint=694827
        // Hairs-Falsified-If: a copy lists the attributes in another order than the original
        // Hairs-Human:        PENDING
        public AttributeMap(AttributeMap other) : base(other.Count)
        {
            foreach (var (key, attribute) in other)
                Add(key, attribute);
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=B3ADFD
        // Hairs-Falsified-If: an attribute that gets a new value is listed in another place than before
        // Hairs-Human:        PENDING
        public void Set((string? NamespaceUri, string LocalName) key, DomAttribute attribute)
        {
            if (_hasGap && !ContainsKey(key))
            {
                var others = this.ToArray();
                Clear();
                foreach (var (otherKey, other) in others)
                    Add(otherKey, other);
                _hasGap = false;
            }

            this[key] = attribute;
        }

        // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=623249
        // Hairs-Falsified-If: removing and setting the last attribute again and again writes the others anew each time
        // Hairs-Human:        PENDING
        public new bool Remove((string? NamespaceUri, string LocalName) key, out DomAttribute attribute)
        {
            if (!TryGetValue(key, out attribute))
                return false;

            // Behind the last attribute there is no gap: its place is where the next one belongs.
            if (!_hasGap)
            {
                (string? NamespaceUri, string LocalName) last = default;
                foreach (var entry in this)
                    last = entry.Key;
                _hasGap = last != key;
            }

            return Remove(key);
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
    /// <paramref name="qualifiedName"/>: the attribute in no namespace with that name lowercased, as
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
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.9; IP=Low; Security=Medium; Resources=2; Fingerprint=EFF1BF
    // Hairs-Falsified-If: on an SVG element holding a viewBox attribute, GetAttribute("viewBox") returns null, or on an element holding an XLink-namespace href GetAttribute("xlink:href") returns null
    // Hairs-Human:        PENDING
    private DomAttribute? FindAttributeByName(string qualifiedName)
    {
        ArgumentNullException.ThrowIfNull(qualifiedName);
        if (_attributes is null)
            return null;

        var lowered = qualifiedName.ToLowerInvariant();
        if (_attributes.TryGetValue((null, lowered), out var attribute))
            return attribute;

        var foreign = !string.Equals(NamespaceUri, DomNamespaces.Html, StringComparison.Ordinal);
        DomAttribute? caseless = null;
        foreach (var candidate in _attributes.Values)
        {
            if (candidate.NamespaceUri is not null && string.Equals(candidate.QualifiedName, lowered, StringComparison.Ordinal))
                return candidate;
            if (foreign && caseless is null && string.Equals(candidate.QualifiedName, qualifiedName, StringComparison.OrdinalIgnoreCase))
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

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=A17E54
    // Hairs-Falsified-If: a name containing U+212A KELVIN SIGN is folded to ASCII k, so onclic followed by that sign is stored as the onclick attribute
    // Hairs-Human:        PENDING
    public void SetAttribute(string qualifiedName, string value) =>
        // Per DOM, Element.setAttribute() does NO namespace splitting: a new attribute's whole
        // qualified name is its local name (no namespace), so a prefixed name like "xlink:href"
        // does not throw. An attribute the name already finds (FindAttributeByName) — a parsed
        // viewBox, or an xlink:href in the XLink namespace — is changed in place under its own
        // name (DOM §4.9) rather than shadowed by a lowercase twin. A new one is stored lowercase.
        SetAttributeCore(
            FindAttributeByName(qualifiedName) is { } existing
                ? existing.Name
                : DomName.CreateLocal(qualifiedName.ToLowerInvariant()),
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
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=AC07A9
    // Hairs-Falsified-If: an attribute whose qualified name differs only in ASCII case from the query is not found
    // Hairs-Human:        PENDING
    private DomAttribute? FindAttributeByQualifiedName(string qualifiedName)
    {
        ArgumentNullException.ThrowIfNull(qualifiedName);
        if (_attributes is null)
            return null;

        foreach (var attribute in _attributes.Values)
        {
            if (string.Equals(attribute.QualifiedName, qualifiedName, StringComparison.OrdinalIgnoreCase))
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

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=75B1D5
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
        if (name.NamespaceUri is null && string.Equals(name.LocalName, "id", StringComparison.OrdinalIgnoreCase))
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

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=806B7E
    // Hairs-Falsified-If: removing a no-namespace attribute named ID in upper case drops the element from the id index while its id attribute still holds that value
    // Hairs-Human:        PENDING
    private bool RemoveAttributeCore(string? namespaceUri, string localName)
    {
        var key = (namespaceUri, localName);
        if (_attributes is null || !_attributes.Remove(key, out var removed))
            return false;

        if (namespaceUri is null && string.Equals(localName, "id", StringComparison.OrdinalIgnoreCase))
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
