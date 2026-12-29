# Broiler.DOM roadmap

The canonical DOM and HTML parser extraction is complete, and the old bridge-owned
`DomElement`/`HtmlTreeBuilder` compatibility surfaces have already been removed from the
main Broiler pipeline. What remains open is narrower and specific: a set of
specification-defined algorithms that HtmlBridge still implements because this component
exposes no equivalent API. Each one is engine-neutral — independent of JavaScript
identity, computed style, layout, and host policy — so it belongs here.

The bridge assembly that adapts `Broiler.Dom` and `Broiler.Dom.Html` is much larger than both
together. That gap is not a size target: closing the items below moves roughly 2,000 lines of
neutral algorithm into this component and lets the bridge delete roughly 500 lines of
compatibility shims outright.

This file owns the API design, unit tests, and component exit gates. The consumer-side
cutover order, deletions, and guard changes are sequenced by the aggregate Broiler
repository, in the "DOM component rehoming" section of its root roadmap
(`docs/ROADMAP.md`), as waves 1–6 over the items below.

## Admission rules

An algorithm is admissible here only when all of the following hold. Anything failing a
rule stays in the bridge or belongs to another component.

- `Broiler.Dom` acquires no project or package dependency. This is enforced by
  `Future_Dom_Kernel_Project_Must_Remain_Dependency_Free` in the aggregate repository's
  `HtmlBridgeBoundaryGuardTests`.
- `Broiler.Dom.Html` references `Broiler.Dom` and nothing else, enforced by
  `Dom_Html_Depends_Only_On_The_Canonical_Dom_Component`.
- The API signature contains no JavaScript, style, layout, resource, or host type, and
  takes no callback into bridge-owned mutable state. Value and `DomNode` parameters only.
- Failure is reported as a `DomException` carrying the spec error name, or as a return
  value. Callers marshal it into `DOMException`; this component never constructs one.
- Behavior is pinned by owner-local tests in `Broiler.Dom.Tests` or
  `Broiler.Dom.Html.Tests` before any consumer cuts over.

## D1 — element attribute access by qualified name

**Owner:** `Broiler.Dom`.

**Current evidence:** `DomElement.GetAttribute` lowercases the qualified name before the
lookup, so it cannot retrieve `viewBox`, `preserveAspectRatio`, or `xlink:href`. Three
independent case-insensitive scans over `Attributes.Values` exist to work around it: the
bridge's `DomBridge/Attributes.cs` helper set (~195 call sites in the bridge),
`HtmlElementQueries.ReadNumericAttribute` here, and `CssSelectorMatcher.MatchesAttribute`
in `Broiler.CSS.Dom`. Three copies of one lookup is the largest single duplication
standing against this component.

**API:** add to `DomElement`, keyed by qualified name with ASCII case-insensitive
matching over the namespace-keyed attribute set:

- `bool TryGetAttributeByQualifiedName(string qualifiedName, out string value)`
- `string? GetAttributeByQualifiedName(string qualifiedName)`
- `bool HasAttributeByQualifiedName(string qualifiedName)`
- `void SetAttributeByQualifiedName(string qualifiedName, string value)` — updates a
  matched attribute in place, preserving its namespace; otherwise creates a
  no-namespace attribute
- `bool RemoveAttributeByQualifiedName(string qualifiedName)`
- `bool TryGetAttributeNS(string? namespaceUri, string localName, out string qualifiedName, out string value)`
  — yields the possibly-prefixed name together with the value
- `IEnumerable<string> AttributeQualifiedNames { get; }`

**Next actions:**

1. Add the accessors with the bridge helpers' exact semantics (ASCII case-insensitive
   scan, namespace preserved on update, empty-string `out` value when absent) so the
   cutover is behavior-preserving.
2. Cover attribute-name case, prefixed names, SVG mixed-case names, namespace
   preservation across an update, removal by qualified name, and a no-namespace attribute
   colliding with a namespaced one of the same local name.
3. Route `HtmlElementQueries.ReadNumericAttribute` and `CssSelectorMatcher`
   `MatchesAttribute` through the new accessor and delete their local scans.
4. Record, but do not yet perform, the related spec correction: `getAttribute` should
   lowercase only for an HTML element in an HTML document. Changing the existing
   `GetAttribute` alters behavior for every consumer and needs its own pixel and WPT
   baseline, so it is a separate item gated on D1 landing first. Foreign-content parsing
   added only lookups that find more: the name-based methods now also find an attribute
   in a namespace by its qualified name (`xlink:href`), and on an element outside the
   HTML namespace one whose name differs in ASCII case (a parsed `viewBox`), and
   `SetAttribute(string, string)` changes such an attribute in place. A new attribute set
   by name is still stored lowercase, and `getAttribute("viewbox")` on an SVG element
   still finds `viewBox`, where a browser returns null.

**Exit gate:** one case-insensitive qualified-name lookup exists in the tree and it is in
`Broiler.Dom`; the bridge's `Attributes.cs` accessor set and the `Broiler.CSS.Dom` and
`Broiler.Dom.Html` local scans are deleted; the attribute suites pass unchanged.

## D2 — CharacterData mutation methods

**Owner:** `Broiler.Dom`.

**Current evidence:** `DomCharacterData` is 54 lines and exposes only the `Data`
property. DOM §4.10's mutation methods and `Text.splitText` are implemented in the
bridge's `Features/CharacterDataBinding.cs` as string arithmetic plus a sibling insert,
raising `INDEX_SIZE_ERR` as a raw JavaScript exception string. `DomException` has no
`IndexSize` factory.

**API:**

- `DomCharacterData.Length { get; }`
- `string SubstringData(int offset, int count)`
- `void AppendData(string data)`
- `void InsertData(int offset, string data)`
- `void DeleteData(int offset, int count)`
- `void ReplaceData(int offset, int count, string data)`
- `DomText DomText.SplitText(int offset)`
- `DomException.IndexSize(string message)`

**Next actions:**

1. Add the methods with spec offset validation (`IndexSizeError` when `offset` exceeds
   `Length`) and `count` clamped to the remaining length.
2. Keep each operation a single `Data` write so exactly one `CharacterData` mutation
   record reaches `DomDocument.Mutated`, matching what observers and live ranges see
   today.
3. Implement `SplitText` as: truncate the node, create the new `DomText` from the owner
   document, insert it as the next sibling. Confirm against a tracked `DomRange` that
   boundary points inside the split node move as the spec requires, and add that test
   whether or not current behavior already satisfies it.
4. Reduce the bridge binding to argument coercion, `DOMException` marshalling, and
   wrapper-cache invalidation.

**Exit gate:** the character-data methods are canonical and spec-validated; the bridge
binding contains no string arithmetic; the mutation-record count per operation is pinned
by test.

## D3 — node relationship and traversal gaps

**Owner:** `Broiler.Dom`.

**Current evidence:** the component side has landed; the consumers have not cut over.
The bridge still keeps `SetElementTextContent`, `DomBridge.GetElementTextContent`, and
`CompareTreeOrder` (which returns `-1`/`0`/`1` rather than the spec bitmask), and
recomputes the element-only traversal accessors in `Features/ElementTraversalBinding.cs`.
`Broiler.CSS.Dom` and `Broiler.Documents.Html` carry their own `textContent` and
element-sibling helpers because the published `Broiler.Dom 0.1.0-preview.1` predates
`DomNode.TextContent`; they can delete them once a preview with this API is published.

**API (in `Broiler.Dom`, pinned by `DomNodeRelationshipTests`):**

- a `DomNode.TextContent` setter: character data takes the value as its data; an element or
  fragment has all children replaced by a single `DomText`, or removed for a null or empty
  value, in one child-list record as the spec's "replace all" queues; a document or doctype
  ignores the write
- `DomNode.CompareDocumentPosition(DomNode other)` returning the spec bitmask as
  `DomDocumentPosition` (`Disconnected`, `Preceding`, `Following`, `Contains`,
  `ContainedBy`, `ImplementationSpecific`), with a consistent order between disconnected
  trees
- `DomNode.ParentElement`, `ChildElements`, `FirstElementChild`, `LastElementChild`,
  `NextElementSibling`, `PreviousElementSibling`, `ChildElementCount` — declared once on
  `DomNode`, empty or null on node types the spec does not give them to

**Next actions:**

1. Delete `DomBridge.GetElementTextContent`, `SetElementTextContent`, and
   `CompareTreeOrder`, routing their call sites to the canonical members; the bridge maps
   the bitmask to the IDL number, and the tri-state contract is not preserved.
2. After the next preview is published, delete the `TextContentOf` bridge and the
   element-sibling helpers in `Broiler.CSS.Dom`, and the inline text aggregation in
   `Broiler.Documents.Html`.
3. Take this change into the bridge only together with, or after, its change to
   `CloneDomElement` that upgrades the custom elements of a copy itself
   (`CustomElementsBinding.UpgradeTree`). `CloneNode(deep)` and `ImportNode(deep)` no longer
   raise `Mutated` or advance `Version` while they put the copy together: a copy nobody has
   seen is no mutation of the document, and each one used to drop every cache keyed on
   `Version`. The bridge upgraded the elements inside a copy on those records. Without them and
   without its own change, `importNode(template.content, true)` gives elements whose own
   members are missing until they are inserted. `HtmlTokenizer.Tokenize` is static since the
   last preview as well, so the two bridge calls on an instance (`ContentSecurityPolicy`,
   `PreloadScanner`) have to change in the pin bump itself.

**Exit gate:** no bridge copy of `textContent`, document-order comparison, or
element-traversal accessors remains, and the returned position is a spec bitmask.

## D4 — tree-mutation mixins and shim retirement

**Owner:** `Broiler.Dom` for the API; the bridge owns the call-site cleanup.

**Current evidence:** `Features/ChildNodeBinding.cs` and `Features/TreeMutationBinding.cs`
implement the `ChildNode` and `ParentNode` mixins over a block of bridge helpers in
`DomBridge.cs` (`ChildElements`, `ChildAt`, `InsertChildAt`, `RemoveChildFrom`,
`RemoveNthChild`, `ClearChildren`, `SetParent`, `ParentEl`, `IsText`, `IsComment`,
`BridgeText`). Those helpers are self-documented as shims for a removed legacy facade and
account for roughly 490 occurrences in the bridge. Most are one-line paraphrases of
canonical members and need no promotion at all — only `Before`, `After`, `ReplaceWith`,
`Append`, and `Prepend` are missing API.

**API:** `DomNode.Before(params DomNode[] nodes)`, `After(...)`, `ReplaceWith(...)`,
`Append(...)`, and `Prepend(...)`, each performing the spec's pre-insert validity checks
and throwing `DomException.HierarchyRequest` on a cycle.

**Next actions:**

1. Add the five mixin methods taking `DomNode` parameters only. Converting a string
   argument into a text node is IDL behavior and stays in the bridge.
2. Cover the move-within-same-parent index adjustment, cycle rejection, a
   `DomDocumentFragment` argument expanding to its children, and the record count per
   operation.
3. Classify each shim in `DomBridge.cs` as *delete and inline the canonical member* or
   *keep, with a documented bridge-specific reason*, then retire the first group. This
   step is mechanical but large, and it is what makes the remaining bridge readable.

**Exit gate:** the mixins are canonical; the shim block in `DomBridge.cs` retains only
helpers with a stated bridge-specific reason; no call site paraphrases a canonical member.

## D5 — HTML element operations

**Owner:** `Broiler.Dom.Html`.

**Current evidence:** `HtmlElementQueries.CollectTableRows` and `CollectFormControls` are
already canonical, which proves the seam, but the neighboring operations never followed.
`Features/TableBinding.cs` owns caption/section/row/cell creation, insertion, deletion,
and index resolution; `Features/SelectBinding.cs` owns option collection,
`selectedIndex`, and value resolution. Both are pure tree work over the owner document's
element factories.

**API:** two stateless static classes beside `HtmlElementQueries`:

- `HtmlTableOperations` — `GetCaption`, `CreateCaption`, `DeleteCaption`, `GetSection`,
  `CreateSection`, `DeleteSection`, `GetTableBodies`,
  `InsertRow(DomElement table, int index)`, `DeleteRow`, `SectionInsertRow`,
  `GetRowIndex`, `GetSectionRowIndex`, `GetRowCells`, `InsertCell`, `DeleteCell`.
  Elements are created from `table.OwnerDocument`, so no host contract or factory
  delegate is required.
- `HtmlSelectQueries` — `GetOptions`, `GetSelectedIndex`, `SetSelectedIndex`, `GetSize`,
  `ResolveValue`, `TrySelectValue`, `AddOption(select, option, reference)`.

**Next actions:**

1. Add the table operations with the spec ordering rules, pinning the cases the current
   implementation gets subtly right: `insertRow(-1)` on a table with no sections creating
   a `tbody`, a negative `deleteRow` index counting from the end, `rowIndex` spanning
   `thead`/`tbody`/`tfoot`, `sectionRowIndex` counting only `tr` siblings, and
   `insertCell` positioning against `td`/`th` children rather than all children.
2. Add the select queries, including the value fallback to an option's text content and
   the first-non-disabled-option default.
3. Report index failures as `DomException.IndexSize` or a `bool`, never as a bridge
   exception type, so the binding maps them to the IDL error.
4. Reduce `TableBinding` and `SelectBinding` to wrapper installation, argument coercion,
   and JavaScript collection identity.

**Exit gate:** the table and select algorithms have one owner with owner-local tests; the
two bindings contain no tree arithmetic; the bridge's `IsTableCellElement` predicate is
canonical or deleted.

## D6 — fragment, document metadata, and adjacency semantics

**Owner:** `Broiler.Dom.Html`.

**Current evidence:** four HTML-semantic rules are bridge-private today.

- `TryBuildInnerHtmlFragmentContainer` in `DomBridge/HtmlFragmentMutation.cs` decides the
  fragment parsing context: it rejects void elements using `HtmlSerializer.VoidElements`
  and substitutes a neutral context for a `#`-prefixed bridge sentinel.
- `TryFindDocumentBaseHref` in `DomBridge/StyleBaseHref.cs` finds the document's
  effective `<base href>`.
- `<meta>` discovery exists twice, in two shapes: `ApplyMetaColorScheme` scans the parsed
  tree, and `CspMetaDiscovery.FindPolicyContent` in `Broiler.HtmlBridge.Core` tokenizes
  raw text before parsing, because it must run before script execution.
- `Features/InsertAdjacentBinding.cs` resolves `beforebegin`/`afterbegin`/`beforeend`/
  `afterend` to a parent and index.

Tokenizer fixes change what the pre-parse token scans see. The bridge's `CspMetaDiscovery`,
`MetaRefreshDiscovery`, and `HtmlBaseHref` read `HtmlTokenizer` output, so they pick up a
fix once the package is bumped.

- The abruptly closed empty comment `<!--->` now ends at its `>` (HTML §13.2.5.44 comment
  start dash state), as `<!-->` already did (§13.2.5.43 comment start state); only
  `<!--->` changed. It used to swallow everything up to the next `-->`. A `<base>`, CSP
  `<meta>`, or refresh `<meta>` after it was invisible to the token scans and to the
  parsed tree, and a fragment lost its wrapper's closing tags as well. Both paths now find
  those elements.
  The `<!--->` rewrite in the bridge's `HasHtmlDoctype`
  (`Broiler.HtmlBridge.DomBridgeUtils/Serialization.cs`) becomes redundant. Removing it
  is the bridge's follow-up.
- Whitespace before an attribute's `=` no longer empties the value, in the token stream or
  the DOM: the tokenizer now has the after attribute name state (HTML §13.2.5.34), so
  `<base href = "x/">`, `<meta http-equiv = … content = …>`, and a spaced `nonce` or
  `src` read as the Standard reads them. The whitespace used to end the name and turn the
  `=` into the start of the next attribute, which committed the name with an empty value
  and dropped the real one; for a duplicate, that empty value won. The bridge's
  `HtmlSourceAttributes.CloseSpaceBeforeEquals`, which `TryFindBaseHref` and
  `ExtractNonceFromAttributes` apply before tokenizing, becomes redundant. Removing it is
  the bridge's follow-up.
- The elements that contain only text (HTML §13.2.6.2) now all switch the tokenizer:
  `title` and `textarea` to RCDATA (references decoded), `style`, `xmp`, `iframe`,
  `noembed`, `noframes`, and `noscript` to RAWTEXT (not decoded), and `plaintext` to
  PLAINTEXT, which runs to the end of the input. Only `script`, `style`, and `noscript`
  used to. A `<base>`, `<meta>`, `<link>`, or `<script>` spelled inside that text is no
  longer a start tag for the token scans, `HtmlScriptScanner`, or the tree, so the planned
  `GetEffectiveBaseHref` and `HtmlMetaScanner` will inherit the rule once added. The bridge's
  `HtmlBaseHref` remarks describe the old departure, and its skipped
  `TryFindBaseHref_IgnoresABaseInsideAnIframesText` test can run after the bump. An end tag
  leaves the text only when it is the appropriate one: the same name in any ASCII case,
  then tab, LF, FF, space, `/`, or `>`. Script text uses the same test now, so
  `</script\v>` no longer ends a script. Tokenized on its own, the switch is still keyed by
  tag name, so a token scan reads `<svg><title>` as RCDATA and `<svg><style>` as RAWTEXT.
  A parse asks the tree builder first (next item).
- `HtmlDocumentParser` builds foreign content (HTML §13.2.6.5): `<svg>` and `<math>` and
  their descendants are created in the SVG and MathML namespaces, with the SVG tag names in
  their camel case (`foreignObject`, `linearGradient`, …), the SVG and MathML attribute
  names in theirs (`viewBox`, `definitionURL`, …) and the `xlink:`, `xml:` and `xmlns`
  attributes in their namespaces. Every element used to be an HTML element with a lowercase
  name. HTML integration points (`foreignObject`, `desc`, `title`, an `annotation-xml` with
  an HTML encoding) and MathML text integration points hold HTML content again; the HTML
  start tags that cannot appear in foreign content (`<p>`, `<div>`, `<img>`, …, and
  `</p>`, `</br>`) close it; a self-closing start tag there opens nothing. The tokenizer asks
  the tree builder whether a start tag is HTML content, so `<svg><style>`, `<svg><title>`
  and `<svg><script>` read as markup, with character references decoded, and a CDATA
  section in foreign content is text rather than a bogus comment. Parsed inline SVG now
  round-trips through `HtmlSerializer`. The tree builder's scope and end-tag rules match
  elements by namespace as well as name. The tokenizer on its own, as the bridge's pre-parse
  scans use it, still reads SVG `style` and `script` text as raw text. The scans of this
  component run with the tree builder, and no longer do.
  **A consumer must serialize by namespace before it takes this parser.** Parsed SVG
  `style` and `script` text is now decoded, so `&lt;/style&gt;` in it is a literal end tag.
  A serialization adapter without `GetNamespace` writes that text raw, and a re-parse
  closes the element there: HtmlBridge's `innerHTML` turns
  `<svg><style>&lt;/style&gt;&lt;img …&gt;</style>` into a live `img` after one round trip.
  The bridge needs its `GetNamespace` opt-in (and a namespace-aware raw-text check) in the
  same pin bump. Its `getElementsByTagName` (lowercases the query, compares `TagName`
  ordinally, so `foreignObject` matches nothing) and `localName` (lowercased) also need
  fixing for parsed SVG.
- A fragment is parsed for its context element by namespace as well as name (HTML §13.4):
  `HtmlDocumentParser.ParseFragment(string, DomElement[, HtmlParseOptions])`. An SVG or
  MathML context is opened ahead of the markup as a copy in its namespace, with its
  attributes, so it is the adjusted current node and the rules for foreign content apply:
  `g.innerHTML = '<rect/>'` gives an SVG `rect`, with
  the SVG name adjustments. A `foreignObject`, `desc`, `title`, HTML-encoded
  `annotation-xml`, `mi`, `mo`, `mn`, `ms` or `mtext` context holds HTML; a tag that breaks
  out of foreign content (`<p>`, `</p>`, `<font color>`, …) is an HTML child of the
  fragment, as in a browser; a CDATA section is text; and an SVG `style`, `title` or
  `script` context starts the tokenizer in the data state. `HtmlFragmentParsing.TryBuildFragment(DomElement, …)`
  now routes SVG and MathML elements there; it used to pass `TagName`, so every such
  context but `svg` parsed as HTML. The string overloads still take an HTML element of the
  name (but `svg` and `math` are the SVG and the MathML one), and so does a context in
  another namespace or none, which the Standard would also treat as foreign content.
  HtmlBridge's `innerHTML`, `outerHTML`, `insertAdjacentHTML`, shadow-root
  `innerHTML` and `createContextualFragment` all reach `TryBuildFragment(DomElement)`, so
  they change with the pin bump and need no code of their own; its `document.write` passes
  `TagName.ToLowerInvariant()` and needs the element overload. The serializer opt-in
  above applies here too: `svgStyle.innerHTML = '&lt;/style&gt;…'` now leaves decoded text
  in an SVG `style`.
- An HTML `<title>` goes in the head only before the body has started. After that, "in
  body" processes it with the "in head" rules (HTML §13.2.6.4.7), which insert it at the
  current node, or foster it out of a table; every fragment whose context is not the `html`
  element is past that point. Every title outside a template used to go in the
  head, so `div.innerHTML = '<title>t</title>x'` gave just `x` — the title went to the head
  of the synthetic document the fragment is parsed in, and was lost — in an HTML context and
  at an integration point (`foreignObject`, `desc`, an SVG `title`, `mi`, …) alike, and a
  `<title>` in a document's body moved into its head. A `<title/>` is opened like any other,
  since the flag is not acknowledged on a non-void HTML element. The result's `Title` is
  still the text of the first HTML title element in tree order, which is now settled after
  the parse: a title fostered out of a table is placed in front of it, and so comes before one
  in an earlier cell.
- `ParseFragment` no longer appends closing tags after the input. Unterminated input used
  to absorb them: an unclosed `script`, `style`, `noscript`, or comment read them as its
  text. With the new text states an unclosed `textarea`, `title`, `xmp`, `iframe`,
  `noembed`, `noframes`, or `plaintext` would have too, and a `plaintext` context always.
  A tag the input leaves unfinished is now dropped (eof-in-tag), as browsers drop it,
  instead of being completed by the wrapper's closing tags: `<img src="a.png"` gives an
  empty fragment where it used to give an `img` with junk attributes, and `<a href=x` in a
  `div` no longer gives `href="x</div"`. This reaches `innerHTML`, `outerHTML`,
  `insertAdjacentHTML`, and each `document.write` call the bridge parses on its own. The
  fragment context sets the text state (`textarea.innerHTML` reads RCDATA).
- Every fragment is parsed with its context open and nothing in front of the input, as an SVG
  or MathML one was. An HTML context used to be opened by the start tag of its name, in a
  wrapper of markup around the input, so the fragment held what that start tag gives: an
  `img` for an `image`, and the text `<_x>` for an element of that name. The end tag of a
  `title` closed the wrapper early and lost what follows.
- A `<template>`'s children are now its *template contents* (HTML §4.12.3): a separate
  `DomDocumentFragment`, reachable as `DomElement.TemplateContents`, that the tree builder
  inserts into per §13.2.6.1 and that is not in the element's child list. Every walk over a
  parsed document therefore stops at a template, which is what the Standard means by inert.
  `DomDocument.GetElementById` and `GetElementsByTagName` no longer answer with a node from
  inside one, `HtmlMetaScanner.FindMetaColorScheme` no longer honours a
  `<meta name=color-scheme>` written there, `HtmlFormQueries.GetFormElements` no longer lists
  controls from one, and the two `GetEffectiveBaseHref` overloads agree: both get the rule
  from the model. A `<title>` inside a template is no longer the document's title.
  Serialization reads the contents fragment, so `<template>` round-trips unchanged, and
  `cloneNode(deep)` and `importNode(deep)` copy the contents, which no child walk reaches.
  This is not opt-in: it is what the tree should always have been, and the bridge's
  `DivertTemplateContents` pass (`DomBridge/HtmlParsing.cs`) exists only because it was not.
  Removing that pass is the bridge's follow-up.
- `<html>`, `<head>` and `<body>` start tags between a `<template>`'s tags, a declarative shadow
  root's included, are ignored (HTML §13.2.6.4.7). They used to hand their attributes to the
  document's own elements, so `<template><body onload=…>` put that `onload` on the page's body.
  Outside a template, a second `<html>` or `<body>` start tag now only adds the attributes its
  element does not have; it used to overwrite the ones it has. A second `<head>` start tag, which
  the Standard ignores, adds none.
- A `head` context is parsed "in body" (HTML §13.2.4.1), so `head.innerHTML = '<div>a</div>b'` holds all of
  it. What does not belong in a head was lost. An HTML element that is only called `svg` or `math`, as
  `document.createElement('svg')` makes one, holds HTML and not a drawing; the string overloads still take
  the two names for foreign content. HtmlBridge parses for these three by way of the `body`
  (`ContextsParsedAsBody` in `FragmentParsing.cs`), and can drop that with the pin bump.
- What a table does not take goes in front of it (HTML §13.2.6.1), where it used to go behind it.
  A no-break space between two rows is such content: only ASCII white space stays in the table.
- `HtmlFormQueries.GetFormOwner` and `GetFormElements` know the form that the parser gives a control
  outside of it (HTML §13.2.6.1), as in `<div><form></div><input></form>`. A consumer that looks for
  the ancestor or the descendants itself misses these. A `</form>` leaves open what is still open in
  the form, and a form in a form is ignored.
- A start tag closes every element that it ends, and opens the row, the row group or the column group
  that a page leaves out, by the rules of the "in body" mode and of the modes for tables (HTML
  §13.2.6.4.7 to §13.2.6.4.15). It used to close the current node only, so in
  `<table><tr><td>a<tr><td>b</table>` the second row went into the first one. A form between a table
  and its rows is empty, a table part outside of a table is ignored, and in quirks mode a table stays
  in an open paragraph.
- The parser keeps the list of active formatting elements (HTML §13.2.4.3) and runs the adoption
  agency algorithm for their end tags, so in `<p><b>a<p>b</b>c</p>` the bold text ends where it does in
  a browser. At most a hundred of them go on into the next block, which is no rule of the Standard's:
  a small page with thousands of different `<font>` tags that are never closed would take all the
  memory there is.
- Not modelled yet: the "in template" and "in frameset" modes, and a `<template>` in the head.
- Character references are read by the rules of the Standard (HTML §13.2.5.77 to §13.2.5.84), in text and
  in attribute values. Only those with a semicolon were. `&copy 2026` and `&#169` need none, but
  `?a=1&copy=2` in an attribute stays an address. The numbers from 128 to 159 are the characters of
  Windows-1252: `It&#146;s` had lost its apostrophe. The names are still the platform's, the 252 of
  HTML 4 and `&apos;`. The others stay text, such as `&check;` or `&Tab;`, and need a table that is not
  in this repository (DOM-IP-003). 39 of them begin with a name that needs no semicolon, so `&parallel;`
  becomes a paragraph sign and `llel;`. A consumer that reads values out of the markup itself, as
  `Broiler.Cli` does for the addresses of scripts, still decodes them by the platform's rules.
- A line feed right after the start tag of a `<pre>`, a `<listing>` or a `<textarea>` is dropped (HTML
  §13.2.6.4.7). It used to stay, so a code block whose text begins on the line after the tag began with an
  empty line. The context of a fragment has no start tag, so `pre.innerHTML = "\na"` keeps its line feed.
  Three consumers have to follow:
  - The bridge's `SerializeToHtml`, whose output is parsed again, has to set
    `HtmlSerializationOptions.RepeatLeadingNewLine`. Otherwise a code block that begins with an empty line
    on purpose loses it there, also if a script has set the text. `innerHTML` returns what the serializer
    writes without that option.
  - `Broiler.Layout` puts the text of a plain text frame into a `<pre>`, and has to write a line feed in
    front of it, as the Standard does (HTML §7.5.4).
  - `Broiler.HTML` need not take a text area with nothing but a line feed for empty (`FieldPlaceholder`).
- `--!>` ends a comment, as `-->` does (HTML §13.2.5.52). The comment used to go on to the next `-->`, so
  the markup between them was missing, and all the rest of the page if there was no other one.
- An `<image>` start tag stands for an `<img>`, except in SVG and MathML (HTML §13.2.6.4.7). It used to be
  an unknown element that took what follows it as its content, so there was no picture.
- The names of tags, attributes and DOCTYPEs keep every letter that is not an ASCII one (HTML §13.2.5), and so
  do the names that `CreateElement`, `GetAttribute` and `SetAttribute` take (DOM §4.5 and §4.9). All letters
  used to be lower-cased, which made a `k` of U+212A KELVIN SIGN: an attribute and an element that a browser
  does not know came out as an `onclick` and a `link`, after a filter had let both pass. Two names are the
  same in any ASCII case and in no other, so `<p É=1 é=2>` has two attributes, where the second was dropped as
  a duplicate. `DomNameComparer` has both rules. It is public for the consumers that have to follow:
  - `Broiler.HTML` collects the attributes of a box with `InvariantCultureIgnoreCase` (`HtmlParser`), and
    `Broiler.Layout` copies them with `OrdinalIgnoreCase` (`HtmlTag`). Five pairs of letters, such as U+0345
    and U+03B9, are two keys to the first and one to the second, and the copy throws, so a page that has both
    on one element is not laid out. To the first, the KELVIN SIGN is a `k` as well, so the unknown attribute
    overwrites the value of an `onclick` beside it. Both have to use the comparer before the renderer takes
    this parser, and `HtmlTag` first: with `HtmlParser` alone, the copy would throw for `É` and `é` too.
  - HtmlBridge lower-cases the names of elements itself, with `ToLowerInvariant`, in about thirty places. It
    still gives the unknown element the properties of a `link` (`NodeInterfaces.cs`).
- White space in a tag and in a DOCTYPE is tab, line feed, form feed and space, and a tag begins with one of the
  letters A to Z (HTML §13.2.5). The tokenizer went by `char.IsWhiteSpace` and `char.IsLetter`, which take many
  more. In `<p title=x onclick=f()>` with a no-break space (U+00A0) in front of `onclick`, a browser reads all
  of the rest as the title, and here it was a title and a handler. `<é onclick=f()>` is text, and was an
  element with a handler. A page that has such a space between two attributes loses the second one, as in a
  browser: its name begins with the space now. A consumer sees names with such characters in them, and also
  names that are one of these spaces alone, which `DomName.CreateLocal` takes. It must not go by
  `string.IsNullOrWhiteSpace` to find out whether there is a name, nor `Trim()` one: `svg` with such a space
  at its end is an unknown element.
  - `</é>` is a comment. It was an end tag, after which a DOCTYPE did not count.
  - A DOCTYPE is not named `html` when such a space is next to the name, which is quirks mode. One that has it
    in front of `PUBLIC` or of the identifier has no identifier now. In a browser that is quirks mode too, by
    the force-quirks flag. There is no such flag here, so an HTML 4.0 page with that mistake is in standards
    mode.
  - HtmlBridge reads the `nonce` of a script with this tokenizer (`ExtractNonceFromAttributes`). One behind a
    no-break space no longer counts. The remarks there still say that any Unicode white space divides
    attributes.
  - `Broiler.Cli` finds scripts and their `src` with regular expressions (`CaptureService.cs`), whose `\s` takes
    a no-break space for white space. It still loads the file when such a space is all that divides `src` from
    the attribute before it, where a browser and this parser see no `src`. `HtmlScriptScanner` reads it right.
- An `=` where the name of an attribute begins is the first character of the name (HTML §13.2.5.32). It was
  dropped, and what follows it was taken for a value, so `<p ="a"onclick=f()>` had an `onclick`. A browser reads
  `="a"onclick` as one name, and so does the tokenizer now. A quote after such an `=` quotes nothing, so
  `<p =">" onclick=f()>` ends at its first `>`, and there is an image in `</p ="><img src=x>">`.
- The end tag that ends a text element is read as any other tag (HTML §13.2.5.11, §13.2.5.14 and §13.2.5.17). It
  used to end at the first `>`, also at one in the quotes of an attribute, so what follows that one in
  `</style x="><img onerror=f()>">` became markup, where a browser drops it with the tag.
- A script can have another one in it (HTML §13.2.5.15 to §13.2.5.31). Between a `<!--` in a script and the next
  `-->`, a `<script>` takes the next `</script>` for itself. The first `</script>` used to end the outer script in
  any case, so the image in `<script><!--<script></script><img onerror=f()></script>` was an element.
  `HtmlScriptScanner` finds one script there now, where it found one that ends too early. A script whose text is set
  to `<!--<script` takes the rest of the page when that is written and read again, as the output of the bridge's
  `SerializeToHtml` is. A browser does the same.
- A `/>` closes an element in SVG and MathML only (HTML §13.2.6). On an HTML element it has no effect, so
  `<a href="…"/>FAQ</a>` is a link with a text, and what follows a `<style/>`, a `<title/>` or a `<template/>` is in
  that element. It used to close every element at once, as in XML: the link was empty, and an image with a
  handler after a `<style/>` was an element. 18 of 258 real pages have such a tag. The scans of the source
  follow, so `HtmlScriptScanner` no longer finds the script in `<style/><script>…</script></style>`.
  - A consumer that gives XHTML to this parser gets the tree now that a browser makes of the file as
    `text/html`. A `<div/>` there has to be written as `<div></div>`, or closed before the parse.
  - A consumer that reads `HtmlToken.SelfClosing` must not take it for the end of an HTML element.
  - A scan that reads the tokens without a tree, as the bridge's own do, cannot always tell an SVG `<title/>` from
    an HTML one. Where the tags leave a doubt, the tokenizer now takes it for HTML, and what follows is its text, up
    to the next `</title>`. An icon as drawing programs write them leaves no doubt.
- A `<head>` start tag counts only where nothing has opened the head or the body yet (HTML §13.2.6.4.3). Any later
  one added its attributes, so `x<head onclick=f()>` put a handler on the head. A `</body>` or `</html>` opens the
  body now if nothing has, so what follows goes there and not into the head.
- `HtmlScriptScanner` leaves out the scripts in a template, whose contents are inert (HTML §4.12.3). It found them, and
  a host runs what the scan finds, so scripts ran that no browser runs. Those in a declarative shadow root do run in a
  browser, and are found.
  - A page that puts a copy of the contents into the document runs the scripts in it then. That is for the bridge to
    do, as with any other script that a page inserts.
- `HtmlMetaScanner` leaves out what is in a template too, as the `GetEffectiveBaseHref` for source text did already. It
  returned the refresh and the policy in there, and `FindCspPolicyContent` returned such a policy in place of the
  page's own where it came first. A meta element counts in the tree of the document only, so one in a declarative
  shadow root is left out as well.
- `HtmlMetaScanner` returns a `Content-Security-Policy` from the head only (HTML §4.2.5.3). It returned one from the
  body too, so a host blocked what a browser allows. The head goes on after its end tag, up to the first text or tag
  that opens the body, and the scan ends there. A refresh counts in the body as well, and is found there as before.
- The scans of the source (`HtmlScriptScanner`, `HtmlMetaScanner` and the `GetEffectiveBaseHref` for source text) run
  with the tree builder, so they find what is in the tree of the same source. They went by the tags alone, which do not
  say whether a `<style>` is HTML or SVG. In `<svg><style><a title="</style><script>f()</script>">` they found a script
  that is the text of an attribute in a browser, and a host ran it. A scan takes twice the time now.
  - `HtmlScriptScanner` returns a script when it is complete. One in SVG has the text that a browser runs, in which
    `1 &lt; 2` is `1 < 2`. One in MathML or in a frameset is none.
  - A consumer that scans the tokens of `HtmlTokenizer.Tokenize` on its own still goes by the tags. It should use these
    scans, or look into the tree.
  - Both `GetEffectiveBaseHref` count an HTML `<base>` only. The one for the tree took an SVG one as well.
- A `<template>` and a `<noframes>` before the body go into the head (HTML §13.2.6.4.4), and so does what belongs there
  behind them. They opened the body, so the title, the style sheets or a policy behind one went into that, and a
  declarative shadow root at the top of a page became the one of the body. A null character opens no body either. It is
  dropped in HTML content, and is a U+FFFD in an element that contains only text, as a title or a script does.
- The spaces around the value of a `shadowrootmode` count (HTML §2.3.3). They were trimmed, so a template with
  `shadowrootmode=" open"` made a shadow root. It is an ordinary template now, as in a browser.
- All markup that is set on an element that contains only text is its text, the element's own end tag too: no end tag
  ends the text of a fragment's context (HTML §13.4). It used to end there, and what follows became elements, so
  `textarea.innerHTML = "</textarea><img src=x onerror=f()>"` made an image with a handler, where a browser never makes
  an element in a text area. The bridge gets this with the pin bump and needs no code of its own. A `style` or a
  `script` can have its own end tag in its text now, as `textContent` could put it there before. It ends at that one
  when the page is written and read again, as the output of the bridge's `SerializeToHtml` is, and what follows is
  markup then, as in a browser. The text of a `textarea` and a `title` is written escaped, and stays text.

**API:**

- `HtmlFragmentParsing.TryGetFragmentParsingContext(DomElement contextElement, out string contextTagName)`
- `HtmlDocumentQueries.GetEffectiveBaseHref(DomNode root)`,
  `TryGetMetaContent(DomNode root, string name, out string content)`, and
  `TryGetMetaHttpEquivContent(DomNode root, string httpEquiv, out string content)`
- `HtmlMetaScanner.TryFindMetaContent(string html, string httpEquiv, out string content)`
  for the pre-parse token-based path
- `HtmlAdjacentPosition.TryResolve(DomElement element, string position, out DomNode parent, out int index)`

**Next actions:**

1. Add the four APIs. Keep both meta shapes — the tree walk and the token scan are
   different phases of the document lifecycle, not a duplication to collapse — but let
   them share the token and attribute reading already in this component.
2. Keep policy out. `HtmlMetaScanner` returns a directive string; CSP parsing,
   enforcement, and nonce handling stay in the bridge.
3. Delete `DomBridge/HtmlTreeBuilding.cs` once its callers use `HtmlDocumentParser`
   directly; its own comments already record it as retired.
4. Leave the `innerHTML`/`outerHTML` orchestration in the bridge. Only the context rules
   move; the surrounding wrapper-cache teardown and style-scope invalidation are bridge
   state.

**Exit gate:** the bridge holds no `<base>` or `<meta>` scan and no fragment-context
rule; `HtmlTreeBuilding.cs` is deleted; CSP discovery uses the canonical scanner while
policy stays in the bridge.

**Document mode.** `HtmlDocumentQueries.IsQuirksMode(string html)` and
`IsQuirksDoctype(name, publicId, systemId)` take over the quirks-mode classification that
Broiler.Layout's `DocumentModeContext.IsQuirksHtml` and `IsQuirksDoctype` did with a
hand-written mirror of this tokenizer. `IsQuirksMode` reads the same tokens through the
tree builder's initial-insertion-mode predicate, so it is quirks mode exactly when the
parsed tree's DocumentType is missing or one `IsQuirksDoctype` calls quirks.
`HasHtmlDoctype` is not a substitute: a legacy DOCTYPE named `html` can still select
quirks mode. Open:

- Broiler.HTML, HtmlBridge and the Browser CLI call these instead of Layout's, and Layout
  drops its copies.
- Limited-quirks mode is not reported. A three-state document mode is a separate API
  change.

## D7 — form control state companion

**Owner:** `Broiler.Dom.Html`, blocked on characterization.

**Current evidence:** `Features/FormControlBinding.cs` mixes two kinds of behavior.
Content-attribute reflection (`type`, `name`, `disabled`, `hidden`, `tabIndex`,
`required`) is neutral and admissible now. The dirty IDL `value` and `checked` state is
per-element bridge runtime state reached through `IFormControlHost`, and radio-group
mutual exclusion is a bridge tree walk. `HtmlElementQueries.CollectFormControls` is
already canonical.

Promoting the state as it stands would make unverified behavior canonical: the default,
dirty-flag, and `reset()` rules are not currently pinned against a reference browser.

**Next actions:**

1. Write characterization tests first, against the recorded Chromium baseline, for
   `value`/`defaultValue`, `checked`/`defaultChecked`, the dirty-flag transitions on
   attribute versus property writes, `form.reset()`, and radio-group exclusion across
   nested and `form`-attribute-associated controls.
2. Correct whatever the baseline shows to be wrong while the code is still bridge-local
   and cheap to change.
3. Then add a document-scoped `HtmlFormState` owning the dirty value/checked flags, plus
   `HtmlFormQueries` for listed elements, reset behavior, and radio-group resolution.
   Document-scoped, never process-static.
4. Move the neutral reflectors independently; they do not need to wait for the state work.

**Exit gate:** form control state has one documented owner, the reset/default/radio rules
match the recorded baseline, and the binding keeps only IDL plumbing and conversions.

## D8 — canonical shadow tree model

**Owner:** `Broiler.Dom`, coordinated with `Broiler.CSS.Dom`, `Broiler.HTML.Dom`, and
Layout through Phase 3 of the aggregate repository's root roadmap.

**Current evidence:** the model landed in a5afd51 — `DomShadowRoot`, `DomElement.AttachShadow`
and `ShadowRoot`, slot assignment and composed traversal — so the line this section used to
open with, that there is no shadow model here at all, is out of date. What remains is the
consumer side and the part of the model the consumers reach it through. The bridge still
represents a shadow root as a synthetic `#shadow-root` element, and rendering hides light
children, unwraps the sentinel, and rewrites selectors onto marker attributes
(`DomBridge/ShadowDom.cs`, `ShadowHostSelectors.cs`, `ShadowSlotRendering.cs`). Promoting
that shape would still do real harm: it would make the workaround permanent.

The parser half is now here too. `HtmlDocumentParser` attaches a declarative shadow root for
`<template shadowrootmode>` during tree construction (HTML §13.2.6.4.4), reading all four
`shadowroot*` attributes, gated on `HtmlParseOptions.AllowDeclarativeShadowRoots` as the
Standard gates it on the document's "allow declarative shadow roots" flag — off by default,
and on the fragment path meant for `setHTMLUnsafe` rather than `innerHTML`. The bridge's
`AttachDeclarativeShadowRoots`/`TryTakeDeclarativeShadowRoot` post-parse pass
(`DomBridge/HtmlParsing.cs`) is what this replaces; it reads `shadowrootmode` only, which is
the drift a hand-rolled second implementation invites. Retiring it is the bridge's follow-up.

**API:**

- `DomShadowRoot : DomDocumentFragment` with `Host` and `Mode`
- `DomElement.AttachShadow(DomShadowRootMode mode)` and `DomElement.ShadowRoot`
- slot assignment: `DomSlotAssignment`, plus `DomElement.AssignedSlot` and
  `DomElement.AssignedNodes`
- composed-tree traversal: `DomNode.ComposedChildNodes`, `ComposedParent`,
  `ComposedAncestors`, and `GetRootNode(bool composed)`

**Next actions:**

1. ~~Add the model and traversal with no rendering or selector concern~~ — done in a5afd51,
   tested against the cases the synthetic root encodes: closed versus open mode, nested
   shadow roots, default and named slots, fallback content, and slot reassignment on
   mutation. The declarative parser path followed.
2. Coordinate the consumer cutover through that Phase 3. Scoped selector matching is
   `Broiler.CSS` work and composed-tree painting is `Broiler.HTML`/Layout work; neither
   belongs in this component.
3. Decide what a shadow root's `Clonable` and `Serializable` are for here. The parser
   records both from the markup, and nothing reads them: cloning a host does not carry its
   shadow tree (`DomShadowRoot.CloneShallow` refuses), and `HtmlSerializer` walks the light
   tree only. Cloning steps and `getHTML` are the two pieces of behaviour that would give
   them meaning, and both are still open.

**Exit gate:** the canonical model expresses every case the bridge sentinel does, with
owner-local tests. Deleting the bridge's selector stamping, marker attributes, and
light-child hiding is gated on the consumers listed in that Phase 3.

## Explicitly not owned here

These are frequently mistaken for DOM work. Accepting any of them would violate the
admission rules above.

- Layout, anchor positioning, sticky, scroll snap, transforms, hit testing, and used
  geometry — `Broiler.Layout`.
- CSS import and URL resolution, cascade, keyframe interpolation, and view-transition
  pseudo-style resolution — `Broiler.CSS` and `Broiler.CSS.Dom`.
- Replaced-element, top-layer, and composed-tree painting — `Broiler.HTML`.
- Regex HTML post-processing (`HtmlPostProcessor`) and the render-time serialization
  transforms — retired or moved to `Broiler.Wpt`, never promoted.
- JavaScript wrapper identity, callbacks, promises, event dispatch, timers, networking,
  origins, and CSP enforcement — HtmlBridge and the host.

## Preview review

Human review is tied to the revision recorded in `HUMAN_REVIEW.md`. A new preview claim
requires review of subsequent changes and an updated commit-scoped record. Until then,
this is the only open release gate tracked here.

The review should rerun the DOM, parser, serializer, mutation-observer, range, traversal,
and architecture suites and confirm that:

- `Broiler.Dom` remains free of non-BCL project dependencies;
- `Broiler.Dom.Html` remains the only HTML parse/serialize owner; and
- the main Broiler pipeline still uses one canonical mutable document.

## Rights and claims

This component has a rights record:
[the DOM IP and licensing register](dom-ip-licensing-register.md). It exists
because `Broiler.Documents`' HTML register explicitly could not cover the parsing
half of HTML, which lives here rather than there.

**Every row is decided** as of 2026-09-03. Decided is not cleared, and the
distinction is the point: no legal review, no patent-freedom claim, no
freedom-to-operate determination.

- The patent position rests on two independent royalty-free policies, which is
  the strongest starting point of any format the platform reads — and it is a
  commitment mechanism rather than a finding that no claim exists, because both
  policies let a participant exclude patents during a disclosure window.
- The question the register was opened for has a clean answer: the named
  character reference table is the platform's, not this repository's, and
  `DomClaimGuardTests` fails the build if that changes.
- Worth carrying to any future register: WHATWG publishes its standards under
  CC BY 4.0, and BSD-3 where text is incorporated into source. The transcription
  question that gates the PDF fax decoder under SRC-017 has a published answer
  for HTML. This component does not need it, and knowing it exists is worth more
  than the row it closes.
- The governance discipline is stated in a repository that depends on this one
  (`Broiler.Documents` ADR 0013), which is backwards. If the platform ever wants
  one governance document it belongs above both.
