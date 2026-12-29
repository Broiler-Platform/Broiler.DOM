# Human Review: Broiler.DOM

GENERATED - DO NOT EDIT MANUALLY. Regenerate with
`dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance generate --root .`, which rewrites this file,
`CODE-ASSURANCE.md`, `assurance.manifest.json` and every generated source header from the
product tree.

> **Status: PENDING.** Human-reviewed: 0 of 741 relevant units. `dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance check --root . --release`
> fails while any relevant unit is without a decision bound to its current fingerprint.

## 1. How To Use This File

Read it; do not edit it. A decision about a code unit is the `// Hairs-Human:` line on that
unit's declaration, and every table below is read out of those lines. There is nothing here
to fill in and nothing here to leave blank.

## 2. How A Review Is Recorded

In one place: the `// Hairs-Human:` line of the assurance annotation that sits on the
declaration being read. Nothing in this file is edited by hand, no second document carries a
per-item checklist, and no list of permitted aliases exists to be added to.

```csharp
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=4A3BFD
// Hairs-Falsified-If: a negative value reaches the running total
// Hairs-Human:        PENDING
```

The last line has four shapes. A human writes three of them; the generator writes the fourth
and may never invent an alias, which the check asserts in both directions.

| Line | Meaning |
|---|---|
| `PENDING` | Nobody has recorded a decision for this unit. The generator leaves it exactly as it stands. |
| `<alias>` | A human states their own alias and leaves the machine field to the generator, which fills it with the declaration's fingerprint at the next run. |
| `<alias>; Fingerprint=<six hex>` | A decision bound to one exact version of one declaration. |
| `STALE; Previous=<alias>@<fingerprint>` | Written by the generator when the code moved after a decision. Only a human clears it, by stating their alias again. |

A human may state their own `IP=`, `Security=`, `Resources=`, `CS=` and `CL=` assessment beside their alias,
which is how a reader disagrees with the machine assessment on the line above: an assessment is
a comment and moves no fingerprint, so there is nowhere else to say it.

**No branch, commit or tag is recorded in this file.** Each decision names the fingerprint of
the declaration it was made against, and the state machine compares that value with the
declaration as it now stands. A commit says a tree moved; a fingerprint says whether this unit
did, which is the narrower and the more useful of the two.

## 3. Summary

| Metric | Value |
|---|---:|
| Files scanned | 49 |
| Code units | 991 |
| Relevant | 741 |
| Exempt | 250 |
| Assessed | 741 of 741 (100%) |
| Human reviewed | 0 of 741 (0%) |
| Unverified | 741 |
| Aliases naming a decision | 0 |

## 4. Review States

One row per state of the machine that reads the two lines. The states are computed from the
annotations and the current fingerprints; nothing stores them.

| State | Units |
|---|---:|
| NEW | 0 |
| AI_ASSESSED | 0 |
| HUMAN_PENDING | 741 |
| HUMAN_APPROVED_PENDING_FINGERPRINT | 0 |
| VERIFIED | 0 |
| STALE | 0 |
| EXEMPT | 250 |

## 5. Aliases In The Tree

No alias appears on a human line anywhere in the product tree. Nobody has recorded a
decision about any unit of this component.

## 6. Coverage By File

One row per covered file, carrying that file's generated header. `Unverified` counts the
relevant units in a state that blocks a release.

| File | Units | Relevant | Exempt | Unverified | IP risk | Security risk | Criteria |
|---|---:|---:|---:|---:|---|---|---:|
| `Broiler.Dom.Html/HtmlAdjacentPosition.cs` | 12 | 8 | 4 | 8 | Low | High | 7/6 |
| `Broiler.Dom.Html/HtmlCharacterReferences.cs` | 11 | 11 | 0 | 11 | Low | High | 8/6 |
| `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` | 27 | 23 | 4 | 23 | Low | High | 18/14 |
| `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` | 8 | 8 | 0 | 8 | Low | High | 7/7 |
| `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` | 16 | 15 | 1 | 15 | Low | High | 13/12 |
| `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` | 56 | 23 | 33 | 23 | Low | High | 22/21 |
| `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` | 19 | 19 | 0 | 19 | Low | High | 18/18 |
| `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` | 65 | 44 | 21 | 44 | Low | High | 43/42 |
| `Broiler.Dom.Html/HtmlDocumentParser.cs` | 29 | 21 | 8 | 21 | Low | High | 19/18 |
| `Broiler.Dom.Html/HtmlDocumentQueries.cs` | 13 | 13 | 0 | 13 | Low | High | 8/6 |
| `Broiler.Dom.Html/HtmlElementNames.cs` | 4 | 4 | 0 | 4 | Low | High | 4/2 |
| `Broiler.Dom.Html/HtmlElementQueries.cs` | 6 | 6 | 0 | 6 | Low | Medium | 5/0 |
| `Broiler.Dom.Html/HtmlForeignContent.cs` | 14 | 14 | 0 | 14 | Low | High | 14/11 |
| `Broiler.Dom.Html/HtmlFormQueries.cs` | 26 | 23 | 3 | 23 | Low | Medium | 21/0 |
| `Broiler.Dom.Html/HtmlFormState.cs` | 37 | 26 | 11 | 26 | Low | Medium | 25/0 |
| `Broiler.Dom.Html/HtmlFragmentParsing.cs` | 7 | 7 | 0 | 7 | Low | High | 7/7 |
| `Broiler.Dom.Html/HtmlMetaScanner.cs` | 8 | 8 | 0 | 8 | Low | High | 8/8 |
| `Broiler.Dom.Html/HtmlParseErrorSink.cs` | 6 | 4 | 2 | 4 | Low | Medium | 4/0 |
| `Broiler.Dom.Html/HtmlScriptScanner.cs` | 3 | 3 | 0 | 3 | Low | High | 2/2 |
| `Broiler.Dom.Html/HtmlSelectQueries.cs` | 13 | 13 | 0 | 13 | Low | Medium | 12/0 |
| `Broiler.Dom.Html/HtmlSerializer.cs` | 31 | 19 | 12 | 19 | Low | High | 20/15 |
| `Broiler.Dom.Html/HtmlTableOperations.cs` | 25 | 25 | 0 | 25 | Low | Medium | 25/0 |
| `Broiler.Dom.Html/HtmlTokenizer.cs` | 76 | 46 | 30 | 46 | Low | High | 37/35 |
| `Broiler.Dom/DomAttribute.cs` | 4 | 1 | 3 | 1 | None | None | 0/0 |
| `Broiler.Dom/DomCharacterData.cs` | 21 | 20 | 1 | 20 | Low | Medium | 9/0 |
| `Broiler.Dom/DomDocument.cs` | 34 | 31 | 3 | 31 | Low | Medium | 21/0 |
| `Broiler.Dom/DomDocumentFragment.cs` | 4 | 3 | 1 | 3 | None | Medium | 0/0 |
| `Broiler.Dom/DomDocumentPosition.cs` | 8 | 1 | 7 | 1 | None | Low | 1/0 |
| `Broiler.Dom/DomDocumentType.cs` | 5 | 2 | 3 | 2 | None | Medium | 0/0 |
| `Broiler.Dom/DomElement.cs` | 80 | 61 | 19 | 61 | Low | Medium | 46/0 |
| `Broiler.Dom/DomException.cs` | 15 | 14 | 1 | 14 | Low | Low | 14/0 |
| `Broiler.Dom/DomMutation.cs` | 6 | 2 | 4 | 2 | None | Low | 0/0 |
| `Broiler.Dom/DomMutationObserverFilter.cs` | 12 | 5 | 7 | 5 | Low | Medium | 4/0 |
| `Broiler.Dom/DomName.cs` | 21 | 18 | 3 | 18 | Low | High | 16/9 |
| `Broiler.Dom/DomNameComparer.cs` | 7 | 4 | 3 | 4 | None | High | 5/5 |
| `Broiler.Dom/DomNameValidation.cs` | 8 | 8 | 0 | 8 | Low | High | 8/8 |
| `Broiler.Dom/DomNode.Hierarchy.cs` | 7 | 7 | 0 | 7 | Low | Medium | 5/0 |
| `Broiler.Dom/DomNode.Position.cs` | 5 | 4 | 1 | 4 | Low | High | 4/4 |
| `Broiler.Dom/DomNode.TreeMutations.cs` | 16 | 16 | 0 | 16 | Low | Medium | 15/0 |
| `Broiler.Dom/DomNode.Versions.cs` | 17 | 10 | 7 | 10 | None | Medium | 7/0 |
| `Broiler.Dom/DomNode.cs` | 60 | 52 | 8 | 52 | Low | High | 8/7 |
| `Broiler.Dom/DomNodeCollectionExtensions.cs` | 2 | 2 | 0 | 2 | None | Low | 0/0 |
| `Broiler.Dom/DomNodeType.cs` | 7 | 1 | 6 | 1 | Low | None | 0/0 |
| `Broiler.Dom/DomRange.cs` | 52 | 40 | 12 | 40 | Low | Medium | 38/0 |
| `Broiler.Dom/DomRemoval.cs` | 2 | 2 | 0 | 2 | Low | Medium | 2/0 |
| `Broiler.Dom/DomShadowRoot.cs` | 15 | 6 | 9 | 6 | Low | Medium | 3/0 |
| `Broiler.Dom/DomSlotting.cs` | 5 | 5 | 0 | 5 | Low | Medium | 5/0 |
| `Broiler.Dom/DomTokenList.cs` | 17 | 14 | 3 | 14 | Low | Medium | 14/0 |
| `Broiler.Dom/DomTraversal.cs` | 49 | 29 | 20 | 29 | Low | Medium | 26/0 |

## 7. Decisions Recorded

No unit in this component carries a decision on its human line. Every one of them reads
`PENDING`.

## 8. Decisions The Code Has Outrun

No unit carries a decision that the code has since moved past.

## 9. Where A Decision Is Required First

The units at the top of the security vocabulary, with the observation that would show each
one wrong and the human line it carries. The set is read from the assessments rather than
written out, so a unit that becomes `High` joins it at the next generation.

- `Broiler.Dom.Html.HtmlAdjacentPositionResolver` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, Spec=none cited, `82333E`, PENDING
  - Falsified if: a string that is none of the four keywords once trimmed, such as beforebegin2, resolves to an insertion target instead of throwing a SyntaxError DomException
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.TryParse(string?, out HtmlAdjacentPosition)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, Spec=none cited, `76BEA1`, PENDING
  - Falsified if: a string other than the four keywords once trimmed, such as beforebegin2 or one spelled with dotless U+0131, returns true with a position
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.Parse(string?)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, Spec=none cited, `79130B`, PENDING
  - Falsified if: an unrecognised keyword returns a position instead of throwing a SyntaxError DomException
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.ResolveTarget(DomElement, string?)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, Spec=none cited, `80C163`, PENDING
  - Falsified if: an unrecognised keyword yields a parent and index instead of throwing SyntaxError before any target is computed
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.ResolveParsingContext(DomElement, HtmlAdjacentPosition)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, Spec=none cited, `B2AFA6`, PENDING
  - Falsified if: BeforeBegin or AfterEnd returns the element itself instead of its parent element, so adjacent markup is parsed in the element's own context
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.ResolveParsingContext(DomElement, string?)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, Spec=none cited, `5AA11B`, PENDING
  - Falsified if: an unrecognised keyword yields a parsing context instead of throwing SyntaxError
- `Broiler.Dom.Html.HtmlCharacterReferences` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.77, `F09316`, PENDING
  - Falsified if: "&copy 2026" in text stays as it is, or href="?a=1&copy=2" gets a copyright sign
- `Broiler.Dom.Html.HtmlCharacterReferences.Names` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, Spec=WHATWG-HTML s13.5, `CA2187`, PENDING
  - Falsified if: a page can make this grow without end, or change what a name means in another page
- `Broiler.Dom.Html.HtmlCharacterReferences.Decode(string, bool, HtmlParseErrorSink?, int)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.77, `0A81ED`, PENDING
  - Falsified if: "&amp;lt;" is decoded twice, or the text between two references is lost
- `Broiler.Dom.Html.HtmlCharacterReferences.DecodeName(string, int, bool, HtmlParseErrorSink?, int)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.78, `5BADC0`, PENDING
  - Falsified if: &apos or &chi without a semicolon is decoded, or &notin; is read as &not
- `Broiler.Dom.Html.HtmlCharacterReferences.Find(ReadOnlySpan<char>)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, Spec=WHATWG-HTML s13.5, `AFCEA2`, PENDING
  - Falsified if: a name that the platform does not know is remembered, so that a page can fill the memory
- `Broiler.Dom.Html.HtmlCharacterReferences.DecodeNumber(string, int, HtmlParseErrorSink?, int)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.80, `1DDD09`, PENDING
  - Falsified if: "&#169 2026" stays as it is, "&# 65;" is decoded, or a number with a hundred digits overflows
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `CA4D8F`, PENDING
  - Falsified if: an end tag that closes no open element changes the tree other than by the empty paragraph of a </p> or the line break of a </br>
- `Broiler.Dom.Html.HtmlDocumentParser.ScopeBoundaries` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `DEDA64`, PENDING
  - Falsified if: a </div> closes a <div> that lies outside an open <table>, <td> or <template>
- `Broiler.Dom.Html.HtmlDocumentParser.ScopedEndTags` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=none cited, `D84228`, PENDING
  - Falsified if: a </div> whose div still holds an open <p> or <li> is ignored instead of closing them and the div
- `Broiler.Dom.Html.HtmlDocumentParser.Headings` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=none cited, `A7A929`, PENDING
  - Falsified if: a </h2> leaves an open <h1> open instead of closing it
- `Broiler.Dom.Html.HtmlDocumentParser.TableEndTags` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=none cited, `CDF19B`, PENDING
  - Falsified if: a </tr> whose row still holds an open <td> is ignored instead of closing the cell and the row
- `Broiler.Dom.Html.HtmlDocumentParser.SpecialElements` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `803FC6`, PENDING
  - Falsified if: a stray </span> reaches past an open <div> or <td> and closes a <span> outside it
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `5DFCC0`, PENDING
  - Falsified if: an end tag closes the body, or the element that a fragment is parsed for
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessEndTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `85FB4A`, PENDING
  - Falsified if: a </p> before the body starts inserts an empty paragraph
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseByEndTag(string, HtmlToken, HtmlParseErrorSink?)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `31674A`, PENDING
  - Falsified if: a </p> before the body starts inserts an empty paragraph
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Close(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `94FF3D`, PENDING
  - Falsified if: a <b> that is not closed in one cell makes the text of the next cell bold
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseForm(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `82CCBB`, PENDING
  - Falsified if: the b of "<form><div>a</form>b</div>c" is outside of the div, or the c is in the form
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseImplied(string?)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.3, `029FE9`, PENDING
  - Falsified if: an <rt> after an open <rb> goes into that rb
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.PlanEndTag(string)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `9F1A90`, PENDING
  - Falsified if: an end tag closes the context of a fragment, so a div whose innerHTML is set to 'a</div>b' loses its b
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.NearestHeading()` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `A403E1`, PENDING
  - Falsified if: the </h1> of "<h1>a<div><h2>b</h1>" closes the <h1> and not only the <h2>
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `CA4D8F`, PENDING
  - Falsified if: an element written in an <svg> is created in the HTML namespace without being at an integration point or a tag that breaks out
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `5DFCC0`, PENDING
  - Falsified if: a <div> start tag inside an <svg> becomes a child of the svg
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.UsesForeignContentRules(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6, `CA330D`, PENDING
  - Falsified if: a start tag inside <svg><foreignObject> is processed by the rules for foreign content, so a <div> there is created in the SVG namespace
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessForeignContent(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `35BB1B`, PENDING
  - Falsified if: a DOCTYPE inside an <svg> is swallowed without the report the HTML rules make
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessForeignStartTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `44EEEC`, PENDING
  - Falsified if: a self-closing SVG element takes what follows it as children
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessForeignEndTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `E37723`, PENDING
  - Falsified if: a </p> inside an <svg> leaves the svg open
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.PopToHtmlContent()` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `F078F7`, PENDING
  - Falsified if: a <p> in an <svg> inside a <foreignObject> closes the foreignObject too
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `CA4D8F`, PENDING
  - Falsified if: the second paragraph of "<p><b>a<p>b" is not bold
- `Broiler.Dom.Html.HtmlDocumentParser.FormattingElements` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `2161DA`, PENDING
  - Falsified if: a </b> with an open <div> inside the b is ignored, or closes the div with it
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `5DFCC0`, PENDING
  - Falsified if: a formatting element that is open around a table is opened again in each of its cells
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.RememberFormattingElement(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `032011`, PENDING
  - Falsified if: a paragraph after four unclosed <b> tags gets more than three <b> elements, or one after a thousand different <font> tags more than a hundred
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ForgetFormattingElement(int)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `1A40BD`, PENDING
  - Falsified if: an element that is no longer in the list counts as one that is, so the first </b> of "<b><b><b><b>a</b>b" closes another <b> than the last
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ForgetFormattingElementsOfScope()` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `545EDA`, PENDING
  - Falsified if: a <b> that is not closed in the last cell makes the text after the table bold
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindFormattingElement(string)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `A2088D`, PENDING
  - Falsified if: a </b> in a cell closes the <b> that is open around the table
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ReopenFormattingElements()` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `AB47C5`, PENDING
  - Falsified if: in "<p><i><b>a<p>b" the second paragraph is only bold, or its <i> is in the <b>
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CopyOf(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.3, `7ECA16`, PENDING
  - Falsified if: the second <font> of "<p><font color=red>a<p>b" has no color
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseFormattingElement(string, HtmlToken, HtmlParseErrorSink?)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `E12DFC`, PENDING
  - Falsified if: "<b>a<p>b</b>c</p>" puts the c outside of the paragraph, or makes it bold
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.TakeBlockOutOf(OpenElement, OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `3D084F`, PENDING
  - Falsified if: in "<b><i><p>a</b>c" the paragraph stays in the <b>, or its text is not in an <i> any more
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.WrapContent(DomElement, DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `5AA1C1`, PENDING
  - Falsified if: in "<b><p>" with a hundred <br> and then "</b>" the text or the <br> elements change their order, or one of them is not in the new <b>
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `CA4D8F`, PENDING
  - Falsified if: a search of the open elements takes longer when more of them are open
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `50E5E5`, PENDING
  - Falsified if: an open element is nearer to the current node than the one of its kind that the current node knows
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.IsFirst` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.4, `1C9F61`, PENDING
  - Falsified if: it is false for the context of a fragment, so an end tag in the markup closes that
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.IsInside(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `86BAB1`, PENDING
  - Falsified if: it is true for a block and the formatting element that the adoption agency has just moved into it
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.Is(OpenElementKinds)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=none cited, `CC9E96`, PENDING
  - Falsified if: an SVG element that is only called template, table or b is of one of the kinds that the HTML elements of these names are of
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.FindNearest()` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `4F57FF`, PENDING
  - Falsified if: a </form> that ends the form around "<form><span>" leaves the span with the form as its nearest boundary
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `465A38`, PENDING
  - Falsified if: an HTML element whose name is in ScopeBoundaries or SpecialElements does not bound that scope
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.KindsOfNames` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `74ABC7`, PENDING
  - Falsified if: a name in ScopeBoundaries, SpecialElements, TableEndTags or FormattingElements is missing
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.Kinds` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `E9E18C`, PENDING
  - Falsified if: an element with a name of its own, such as x-y, bounds a scope
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.KindsOf(string)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `1914E5`, PENDING
  - Falsified if: an address, a div or a p keeps the list item around it open when another one begins
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.Nearest` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `4E18B1`, PENDING
  - Falsified if: an element that has been closed is returned, or none while one of the name is open further out
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `5D8832`, PENDING
  - Falsified if: after some sequence of tags it holds other elements than the Standard's stack, or holds them in another order
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Push(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `AC8EA4`, PENDING
  - Falsified if: the second <nobr> of "<div><nobr>a</div><nobr>b" goes into the one that was opened again in front of it, or the <form> of "<svg><tr><foreignObject><form>a" stays empty as in a table
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Remove(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `75AA40`, PENDING
  - Falsified if: the <tr> of "<a><table><a><tr>" is ignored, as if the table had gone with the first link
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.MoveInto(OpenElement, OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `D11E18`, PENDING
  - Falsified if: after "<b><p>a</b>" the next text goes into the <b>, or a </p> does not find its paragraph
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Nearest(string)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `7908AF`, PENDING
  - Falsified if: an end tag that is written in another ASCII case than the start tag leaves the element open
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.NearestForeign(string)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `F7DA2E`, PENDING
  - Falsified if: the </path> in "<svg><path><foreignObject><p><svg></path>" finds the path of the outer svg, or a </foreignobject> does not find a foreignObject
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.FindBoundaryIn(OpenElement, Scope)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `7C5D74`, PENDING
  - Falsified if: a </form> or a </b> in a table cell reaches past the cell, or an SVG element named table keeps a </div> from closing the div around the svg
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Innermost(OpenElement?, OpenElement?)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `21BFE0`, PENDING
  - Falsified if: the outer one is returned, so that in "<dl><dt>a<dl><dd>b<dt>c" the c goes into the list around it
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Link(OpenElement, OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `C5991B`, PENDING
  - Falsified if: an element that is pushed has not the greatest order of all that are open
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Unlink(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `BBAA6B`, PENDING
  - Falsified if: the </foreignObject> of "<svg><foreignObject><form><svg></form></foreignObject>" is ignored
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `CA4D8F`, PENDING
  - Falsified if: an element whose end tag HTML allows a page to leave out, such as a cell, a list item or an option, goes into the one before it
- `Broiler.Dom.Html.HtmlDocumentParser.ParagraphClosers` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `B98351`, PENDING
  - Falsified if: a <div> or <table> start tag with a <p> open in button scope nests inside the paragraph instead of closing it
- `Broiler.Dom.Html.HtmlDocumentParser.StartTagsWithoutFormatting` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `FF1FAA`, PENDING
  - Falsified if: a <script> after "<p><b>x</p>" goes into a second <b>
- `Broiler.Dom.Html.HtmlDocumentParser.TableParts` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.9, `8EF712`, PENDING
  - Falsified if: a <tfoot> start tag in an open cell goes into that cell
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `5DFCC0`, PENDING
  - Falsified if: a start tag closes the body, or the element that a fragment is parsed for
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MakeWayFor(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `D36F64`, PENDING
  - Falsified if: in "<ul><li><p>a<li>b</ul>" the second <li> goes into the first, or in "<table><tr><td>a<tr><td>b</table>" the second <tr> into the first
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MakeWayForTablePart(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.9, `705FB2`, PENDING
  - Falsified if: a <tr> in a cell of a nested table closes the row of the outer table, or a <td> straight in a <table> gets no row
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindPlaceForTablePart(string)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.9, `B9A1CC`, PENDING
  - Falsified if: a <tr> goes into an open <colgroup>, a <col> into an open <tbody>, or a <td> in "<template><div><td>" ends the div
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.OpenImplied(string)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.9, `B64598`, PENDING
  - Falsified if: the tbody of "<table><tr>" stays closed, so the row goes into the table itself
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsInTable()` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.1, `F0E456`, PENDING
  - Falsified if: the content of a cell counts as being between the parts of its table, or the answer takes longer the deeper the current node is
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsEmptyInTable(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.9, `2EB0F6`, PENDING
  - Falsified if: the rows of "<table><form><tr>" go into the form, or an <input type=hidden> between two rows is fostered out of the table
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseTable(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.9, `0BFEE2`, PENDING
  - Falsified if: the second table of "<table><tr><table>" goes into the first, or the one of "<table><td><template><tr><table>" ends the first
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseItem(OpenElement?, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `E74F89`, PENDING
  - Falsified if: the first <li> of a nested list closes the item of the outer list that it is in, or an <li> after "<li><div>" goes into that div
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MakeWayForControl(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `EF9ED1`, PENDING
  - Falsified if: the input after "<select><option>a" goes into the option
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseLink(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `5B6EB6`, PENDING
  - Falsified if: the second link of "<a href=1>x<a href=2>y" goes into the first
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindInScope(string, Scope)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `300483`, PENDING
  - Falsified if: the context element of a fragment is found, so a <div> in the innerHTML of a p closes that p
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseEnded(OpenElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=none cited, `09582D`, PENDING
  - Falsified if: the <div> of "<li><div>a<li>b" is closed without a report while parse errors are reported
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseMisplaced(OpenElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, Spec=none cited, `686F18`, PENDING
  - Falsified if: the <h1> of "<h1>a<h2>b" is closed without a report while parse errors are reported
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `CA4D8F`, PENDING
  - Falsified if: two parses at once share state, so that the open elements or flags of one show in the tree of the other
- `Broiler.Dom.Html.HtmlDocumentParser.StructuralTags` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `358985`, PENDING
  - Falsified if: a second <body> start tag creates a new body element, or overwrites an attribute the existing one has, instead of adding the attributes that are missing there
- `Broiler.Dom.Html.HtmlDocumentParser.HeadMetadataElements` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `5D7FF3`, PENDING
  - Falsified if: a <div> or <img> start tag before any body content is appended to the head instead of the body
- `Broiler.Dom.Html.HtmlDocumentParser.TableElements` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `CDAAAB`, PENDING
  - Falsified if: non-whitespace text whose current node is a table, tbody or tr becomes a child of that element instead of being fostered out
- `Broiler.Dom.Html.HtmlDocumentParser.TableChildElements` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `02726E`, PENDING
  - Falsified if: a start tag outside a table's content model, such as <div>, becomes a child of a table, tbody or tr element
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6, `DE0C9D`, PENDING
  - Falsified if: with an <svg> open, a <style> start tag is answered as HTML content, so the tokenizer reads the SVG style's text as RAWTEXT
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.TreeBuilder(DomDocument, HtmlParseOptions, DomElement?)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.4, `E8E7C7`, PENDING
  - Falsified if: a node the document held before the parse is still in it afterwards, or a DOCTYPE in a fragment becomes a node
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IHtmlTokenizerFeedback.AdjustedCurrentNodeIsForeign` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `9A8BF2`, PENDING
  - Falsified if: The feedback reports an HTML current node as foreign, allowing the tokenizer to interpret a CDATA opener as a section in HTML content.
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IHtmlTokenizerFeedback.IsHtmlContent(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `4352E4`, PENDING
  - Falsified if: A start tag that exits foreign-content processing is reported as foreign, so the tokenizer and tree builder disagree on the handling of its text.
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.BuildDocument(string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `C2C7D6`, PENDING
  - Falsified if: markup between a <template>'s tags changes the live document, as a <body onload> start tag inside a template copies onload onto the document's body
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.BuildFragment(string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.4, `7A9841`, PENDING
  - Falsified if: the b of title.innerHTML = "a</title>b" is lost, or markup set on a textarea opens an element, as the img of "</textarea><img src=x onerror=f()>"
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.LiveElements(string, string, LiveScope)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6, `726BDE`, PENDING
  - Falsified if: it returns the script in "<svg><style><a title='</style><script>f()</script>'>" or in "<svg><script>f()</svg>", or f() as the text of "<svg><script><g>f()</g></script>"
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsLive(HtmlToken, bool, LiveScope)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s4.12.3, `A659FF`, PENDING
  - Falsified if: it is true for a base in an svg or for a script in a math element, or false for a script in an svg
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Process(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6, `3FC4C2`, PENDING
  - Falsified if: a U+00A0 before the first tag leaves the parse in the initial insertion mode
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsForColumnGroup(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.12, `7CC525`, PENDING
  - Falsified if: text after "<colgroup>" goes into the column group
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.LeaveInitialInsertionMode(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.1, `07E1C7`, PENDING
  - Falsified if: a source without a DOCTYPE is put in standards mode
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessDoctype(HtmlToken, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.1, `F960D1`, PENDING
  - Falsified if: a DOCTYPE after content becomes the document's DocumentType
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessStartTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `23C438`, PENDING
  - Falsified if: a <meta> or <title> start tag before the body starts leaves the head without that element
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MergeStructuralTag(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `185B22`, PENDING
  - Falsified if: a second <body> or <html> start tag overwrites an attribute the element already has instead of only adding missing ones, or a second <head> adds any
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertTitle(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `23C99C`, PENDING
  - Falsified if: a <title> in the body is moved into the head, or one in a template becomes the document's title
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertMetadata(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.4, `F504E1`, PENDING
  - Falsified if: a <script> or a <template> before the body starts goes into the body, or the <title> after "<template><p></p></template>" does
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertElement(string, HtmlToken, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `D7D811`, PENDING
  - Falsified if: a <tr> directly inside a <table> is not put into a tbody, or a <div> there is not fostered out, or the text in <a/>x</a> is not in the link
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Open(DomElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `211889`, PENDING
  - Falsified if: an element still open at the end of the input is reported there although its start tag was written
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Push(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `91E787`, PENDING
  - Falsified if: the <body class=x> in "<template><div><body class=x>" gives the page's body that class
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.RemoveOpen(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `76C1C8`, PENDING
  - Falsified if: the <body class=x> after "<template></template>" is ignored, as if the template were still open
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CountTemplate(DomElement, int)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `D67D52`, PENDING
  - Falsified if: an SVG element called template counts as one, so the <body class=x> in "<svg><template><foreignObject><body class=x>" is ignored
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessCharacters(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.7, `6C657B`, PENDING
  - Falsified if: text before an implied body, such as "a<p>b", is left out of the body
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessComment(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `06E5D2`, PENDING
  - Falsified if: a comment before any body content goes into the body
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertText(DomNode, DomNode?, string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.1, `5FBB08`, PENDING
  - Falsified if: the text on both sides of a CDATA section in an svg becomes more than one text node
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertClosedElement(string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `486C82`, PENDING
  - Falsified if: the br of a </br> takes what follows it as children
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Insert(DomNode, DomElement, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.1, `C07ED9`, PENDING
  - Falsified if: a <div> between a <table> and its first <tr> goes into the table or behind it
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.PlaceFor(DomElement, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.1, `5C6BB6`, PENDING
  - Falsified if: text between a <table> and its first <tr> goes into the table, or a <tr> there goes in front of it
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertionPoint(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.1, `CBDBE0`, PENDING
  - Falsified if: a node inserted while a <template> or a declarative shadow template is the current node lands in the template element's own child list
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FosterPlace()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.1, `194F14`, PENDING
  - Falsified if: fostered content, such as text between <table> and <tr>, is placed after the table in its parent rather than immediately before it
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsHtmlTablePart(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `E174BD`, PENDING
  - Falsified if: text inside an SVG element named tr is fostered out of the svg instead of becoming that element's child
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsInTemplate()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `C9343C`, PENDING
  - Falsified if: a <title> inside a <template> that is not the current node, as in <template><div><title>, is moved into the document head
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsInHead()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.6, `237DE7`, PENDING
  - Falsified if: it is false for the <title> in "</head><title>" or "<template><p></p></template><title>", or true for the one in "<template><title>" or "x<title>"
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CreateElement(DomDocument, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `2C8DD0`, PENDING
  - Falsified if: a tag name holding U+212A KELVIN SIGN, such as lin followed by that sign, yields an element whose local name is the ASCII link
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CopyAttributes(DomElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `A539B8`, PENDING
  - Falsified if: an attribute of the token is missing on the element, or has another value there
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ShadowRootModes` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=none cited, `FA97CB`, PENDING
  - Falsified if: the value closed maps to an open shadow root, so the host's ShadowRoot property exposes a tree declared closed
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.TryAttachDeclarativeShadowRoot(DomElement, HtmlToken, List<HtmlParseDiagnostic>, out DomShadowRoot?)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.4, `098B1F`, PENDING
  - Falsified if: a shadowrootmode value other than open or closed in any case, such as none or " open", attaches a shadow root instead of leaving an ordinary template
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindTitle()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, Spec=WHATWG-HTML s4.2.2, `6485E4`, PENDING
  - Falsified if: the title of "<table><tr><td><title>a</title></td></tr><title>b</title></table>" is a, or finding it takes four times as long when a page of nested titles is twice as long
- `Broiler.Dom.Html.HtmlParseOptions` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `FDAC26`, PENDING
  - Falsified if: a default-constructed HtmlParseOptions reports AllowDeclarativeShadowRoots as true, so markup of unknown provenance grows declarative shadow trees
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `CA4D8F`, PENDING
  - Falsified if: markup between a <template>'s tags changes the live document, as a <body onload> start tag inside a template sets onload on the document's body
- `Broiler.Dom.Html.HtmlDocumentParser.VoidElements` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `64D7C5`, PENDING
  - Falsified if: an element the serializer writes with no end tag, such as <wbr>, is pushed as an open element here and takes the following content as children
- `Broiler.Dom.Html.HtmlDocumentParser.AsciiWhitespace` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `3910A0`, PENDING
  - Falsified if: the set holds a character beyond tab, LF, FF, CR and space, so a leading U+00A0 or U+000B keeps the initial insertion mode and a later DOCTYPE still counts
- `Broiler.Dom.Html.HtmlDocumentParser.ParseDocument(string, DomDocument?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `996199`, PENDING
  - Falsified if: a template whose shadowrootmode is open attaches a shadow root when parsed through this overload, which passes no options
- `Broiler.Dom.Html.HtmlDocumentParser.ParseDocument(string, DomDocument?, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `C9DFB8`, PENDING
  - Falsified if: a null options, or one whose AllowDeclarativeShadowRoots is false, still lets a template whose shadowrootmode is open attach a shadow root
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, string)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `9ABB0E`, PENDING
  - Falsified if: an innerHTML-style parse through this overload attaches a shadow root for a template in the markup whose shadowrootmode is open
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, string, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `37C405`, PENDING
  - Falsified if: markup that closes the synthetic context element returns an empty fragment, as a p whose innerHTML is set to '<div>x</div>' gets no div
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `EBB72D`, PENDING
  - Falsified if: an innerHTML-style parse through this overload attaches a shadow root for a template in the markup whose shadowrootmode is open
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, DomElement, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=WHATWG-HTML s13.4, `808E0E`, PENDING
  - Falsified if: a fragment parsed for an SVG g holds an HTML rect for '<rect/>', or one parsed for an SVG foreignObject holds an SVG div for '<div>'
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, DomElement, DomDocument, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=WHATWG-HTML s13.4, `B951E1`, PENDING
  - Falsified if: a fragment for a br or an img holds anything, or one for an SVG element called image or link holds nothing
- `Broiler.Dom.Html.HtmlDocumentParser.IsOpenedAsElement(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=WHATWG-HTML s13.4, `5ABC12`, PENDING
  - Falsified if: markup set on an HTML element named svg is parsed into SVG elements
- `Broiler.Dom.Html.HtmlDocumentParser.MoveChildren(DomNode, DomNode)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `4244EF`, PENDING
  - Falsified if: Children reach the result in reverse order, or one remains under the source.
- `Broiler.Dom.Html.HtmlDocumentParser.DefaultOptions` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `98626E`, PENDING
  - Falsified if: DefaultOptions allows declarative shadow roots, so a parse given null options attaches one for a template whose shadowrootmode is open
- `Broiler.Dom.Html.HtmlDocumentParser.StaysInInitialInsertionMode(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.1, `025F54`, PENDING
  - Falsified if: a character token holding U+00A0 or U+FEFF keeps the initial insertion mode, so a later DOCTYPE still becomes the DocumentType
- `Broiler.Dom.Html.HtmlDocumentParser.LiveScope` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `BB22D1`, PENDING
  - Falsified if: a scan of the document finds what is in a declarative shadow root, or one of the head what is in the body
- `Broiler.Dom.Html.HtmlDocumentParser.LiveElements(string, string, LiveScope)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=WHATWG-HTML s13.2.6, `36714C`, PENDING
  - Falsified if: it returns an element that is not in the document that ParseDocument makes of the same source, or that is in a template there
- `Broiler.Dom.Html.HtmlDocumentParser.IsWhitespace(string?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, Spec=none cited, `75D31C`, PENDING
  - Falsified if: a U+00A0 counts as white space, so "<table><tr>&nbsp;<td>" gets a text node in its row
- `Broiler.Dom.Html.HtmlDocumentQueries` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, Spec=none cited, `ECECF1`, PENDING
  - Falsified if: a <base href> inside a <template>, as a DOM element or between <template> and </template> in raw source, is returned as the document's base URL
- `Broiler.Dom.Html.HtmlDocumentQueries.AsciiWhitespace` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, Spec=none cited, `1F9568`, PENDING
  - Falsified if: the constant holds a character beyond tab, LF, FF, CR and space, so source starting with U+00A0 or U+000B before <!DOCTYPE html> reports an html doctype
- `Broiler.Dom.Html.HtmlDocumentQueries.GetEffectiveBaseHref(string)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, Spec=WHATWG-HTML s4.2.3, `5A4B01`, PENDING
  - Falsified if: a <base href> between a <template> start tag and its </template> in the raw source is returned as the base URL
- `Broiler.Dom.Html.HtmlDocumentQueries.TryGetEffectiveBaseHref(string, out string?)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, Spec=none cited, `C15A9D`, PENDING
  - Falsified if: source whose only <base href> sits between <template> and </template> returns true
- `Broiler.Dom.Html.HtmlDocumentQueries.HasHtmlDoctype(string)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.1, `F283E1`, PENDING
  - Falsified if: source whose first token besides comments and ASCII whitespace is text, such as U+00A0, followed by <!DOCTYPE html> returns true
- `Broiler.Dom.Html.HtmlDocumentQueries.IsQuirksMode(string?)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.4.1, `8EAEDD`, PENDING
  - Falsified if: source that HtmlDocumentParser gives no DocumentType, such as text before <!DOCTYPE html>, is reported as not quirks mode
- `Broiler.Dom.Html.HtmlElementNames` in `Broiler.Dom.Html/HtmlElementNames.cs` - Security=High, Spec=none cited, `0C355E`, PENDING
  - Falsified if: the void set omits a void name such as img, so the parser leaves <img> open and the following content becomes its children
- `Broiler.Dom.Html.HtmlElementNames.VoidElements` in `Broiler.Dom.Html/HtmlElementNames.cs` - Security=High, Spec=WHATWG-HTML s13.3, `26AD30`, PENDING
  - Falsified if: a name that takes content, such as template or script, is in the set, so its start tag opens no element and the serializer writes it with no end tag
- `Broiler.Dom.Html.HtmlForeignContent` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `D21F03`, PENDING
  - Falsified if: an <svg><foreignobject> start tag yields an element whose local name is foreignobject, or an <svg viewbox> attribute one named viewbox
- `Broiler.Dom.Html.HtmlForeignContent.BreakoutStartTags` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `8E277B`, PENDING
  - Falsified if: an <svg><img> start tag inserts an SVG element named img instead of closing the svg and inserting an HTML img after it
- `Broiler.Dom.Html.HtmlForeignContent.ForeignAttributes` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.1, `09217C`, PENDING
  - Falsified if: a parsed <svg><use xlink:href> attribute is in no namespace, so GetAttributeNS with the XLink namespace and href misses it
- `Broiler.Dom.Html.HtmlForeignContent.IsHtml(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=none cited, `D09EBB`, PENDING
  - Falsified if: an element in no namespace, or an SVG element, is reported as an HTML element
- `Broiler.Dom.Html.HtmlForeignContent.IsHtml(DomElement, string)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=none cited, `39E4E1`, PENDING
  - Falsified if: an SVG element whose local name is table is reported as an HTML table
- `Broiler.Dom.Html.HtmlForeignContent.IsSvgOrMathMl(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=none cited, `8E1BB9`, PENDING
  - Falsified if: an HTML element, or one in no namespace, is reported as an SVG or MathML element
- `Broiler.Dom.Html.HtmlForeignContent.IsMathMlTextIntegrationPoint(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6, `4C7AF7`, PENDING
  - Falsified if: an HTML element named mi, outside any math, is reported as a MathML text integration point
- `Broiler.Dom.Html.HtmlForeignContent.IsHtmlIntegrationPoint(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6, `77C9D5`, PENDING
  - Falsified if: a MathML annotation-xml with no encoding attribute is reported as an HTML integration point, so a <div> inside it stays HTML instead of breaking out of the math
- `Broiler.Dom.Html.HtmlForeignContent.IsForeignScopeBoundary(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.4.2, `402870`, PENDING
  - Falsified if: an SVG g or a MathML mrow is reported as a scope boundary, so a </div> outside the svg does not close a div that encloses it
- `Broiler.Dom.Html.HtmlForeignContent.IsBreakout(HtmlToken)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `C28921`, PENDING
  - Falsified if: an <svg><font> start tag with no attributes closes the svg, or one with a color attribute is inserted as an SVG font element
- `Broiler.Dom.Html.HtmlForeignContent.CreateElement(DomDocument, HtmlToken, string)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.1, `D9ECD1`, PENDING
  - Falsified if: a foreign start tag named a:b:c throws, or yields an element with a prefix, instead of an element whose local name is a:b:c
- `Broiler.Dom.Html.HtmlFragmentParsing` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, Spec=none cited, `1FF41C`, PENDING
  - Falsified if: markup assigned to a textarea, title, script or style context comes back as elements instead of one run of text
- `Broiler.Dom.Html.HtmlFragmentParsing.NormalizeContextTag(string?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, Spec=none cited, `59BAFD`, PENDING
  - Falsified if: a padded or upper-case text-only name such as ' TEXTAREA ' normalises to a name that no longer selects the text state, or svg and U+00A0 to svg
- `Broiler.Dom.Html.HtmlFragmentParsing.CanHostFragment(string?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, Spec=none cited, `D2E0CB`, PENDING
  - Falsified if: markup set on a void element such as img is refused, where the fragment algorithm gives the element the parsed children
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(string?, string?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, Spec=none cited, `E75EF9`, PENDING
  - Falsified if: this overload turns declarative shadow roots on, so markup with a shadowrootmode template attaches a shadow root
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(string?, string?, HtmlParseOptions?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, Spec=none cited, `84F0DA`, PENDING
  - Falsified if: a context tag such as 'div><img src=x onerror=f()' yields a fragment holding the img element spelled in the context name
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(DomElement, string?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, Spec=none cited, `585F5B`, PENDING
  - Falsified if: this overload turns declarative shadow roots on, so markup with a shadowrootmode template attaches a shadow root
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(DomElement, string?, HtmlParseOptions?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, Spec=none cited, `BAE84C`, PENDING
  - Falsified if: markup set on a textarea or title element is parsed into elements rather than text, or markup set on an SVG g is parsed into HTML elements
- `Broiler.Dom.Html.HtmlMetaScanner` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `7129E3`, PENDING
  - Falsified if: The first-result scan and the all-results scan disagree on the first eligible value for the same document, header name, and matching mode.
- `Broiler.Dom.Html.HtmlMetaScanner.FindHttpEquivContent(string, string, bool)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `0A625C`, PENDING
  - Falsified if: a meta tag in a template, in a comment or in the text of a script, style, textarea or title is returned as the header's content
- `Broiler.Dom.Html.HtmlMetaScanner.FindAllHttpEquivContents(string, string, bool)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `451DCA`, PENDING
  - Falsified if: a meta tag in a template, in a comment or in the text of a script, style, textarea or title is yielded as a header value, or a policy in the body is
- `Broiler.Dom.Html.HtmlMetaScanner.FindCspPolicyContent(string)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `0733C9`, PENDING
  - Falsified if: when a document carries two Content-Security-Policy meta tags only the first policy is returned, so the second is never enforced
- `Broiler.Dom.Html.HtmlMetaScanner.FindMetaRefreshContent(string)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `D23C11`, PENDING
  - Falsified if: a refresh meta spelled inside a noscript, textarea or comment is returned as the page's refresh
- `Broiler.Dom.Html.HtmlMetaScanner.FindMetaColorScheme(DomNode)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `D8C583`, PENDING
  - Falsified if: a color-scheme meta whose content fails validation, such as 'dark;color:red', is returned for the root's style
- `Broiler.Dom.Html.HtmlMetaScanner.IsValidColorSchemeValue(string?)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `08BDE9`, PENDING
  - Falsified if: a content value holding a semicolon, colon or brace, such as 'dark;color:red', is accepted
- `Broiler.Dom.Html.HtmlMetaScanner.IsInShadowTree(DomNode)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, Spec=none cited, `DEB753`, PENDING
  - Falsified if: a meta under a DomShadowRoot or a '#shadow-root' element reached by the scan is reported as outside any shadow tree
- `Broiler.Dom.Html.HtmlScriptScanner` in `Broiler.Dom.Html/HtmlScriptScanner.cs` - Security=High, Spec=none cited, `70FE97`, PENDING
  - Falsified if: a script in the contents of a template is yielded as a document script although it never runs, or one in "<div><template shadowrootmode=open>" is not, or the script in "<svg><style><a title='</style><script>f()</script>'>" is yielded
- `Broiler.Dom.Html.HtmlScriptScanner.EnumerateScripts(string)` in `Broiler.Dom.Html/HtmlScriptScanner.cs` - Security=High, Spec=none cited, `CF20BF`, PENDING
  - Falsified if: a script in the contents of a template is yielded as a document script although it never runs, or one in "<div><template shadowrootmode=open>" is not, or the script in "<svg><style><a title='</style><script>f()</script>'>" is yielded
- `Broiler.Dom.Html.HtmlSerializationAdapter<TNode>` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `D1AF44`, PENDING
  - Falsified if: an adapter's GetRawInnerHtml or GetName hands back character data taken from the tree, and it reaches the output as markup without passing Encode
- `Broiler.Dom.Html.HtmlSerializationAdapter.GetNamespace` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=WHATWG-HTML s13.3, `D128EE`, PENDING
  - Falsified if: an adapter whose GetNamespace returns the SVG namespace for a style element has that element's text child <img src=x onerror=f()> written unescaped
- `Broiler.Dom.Html.HtmlSerializationOptions` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `6049A0`, PENDING
  - Falsified if: a default-constructed options value has EncodeTextNodes false, so text nodes are written without escaping
- `Broiler.Dom.Html.HtmlSerializer` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=WHATWG-HTML s13.3, `FB6D4C`, PENDING
  - Falsified if: Equivalent DOM and adapter trees serialize with different element or attribute boundaries under the same options, so reparsing changes the tree structure for only one entry point.
- `Broiler.Dom.Html.HtmlSerializer.RawTextElements` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `846BD1`, PENDING
  - Falsified if: the set contains title, textarea or another name the tokenizer does not read as RAWTEXT or PLAINTEXT, so literal text under it re-parses as markup or decoded references
- `Broiler.Dom.Html.HtmlSerializer.IsRawTextElement(string)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `938F51`, PENDING
  - Falsified if: IsRawTextElement returns true for textarea, so textarea text holding </textarea><img src=x onerror=f()> is written unescaped and re-parses as an img element
- `Broiler.Dom.Html.HtmlSerializer.IsRawTextElement(string, string?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=WHATWG-HTML s13.3, `B02CB8`, PENDING
  - Falsified if: IsRawTextElement returns true for style in the SVG namespace, so an adapter that consults it writes <img src=x onerror=f()> under an SVG style unescaped
- `Broiler.Dom.Html.HtmlSerializer.Serialize<TNode>(TNode, HtmlSerializationAdapter<TNode>, HtmlSerializationOptions?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=WHATWG-HTML s13.3, `5CAAE8`, PENDING
  - Falsified if: a call with null options writes the less-than signs and ampersands of a text node unescaped
- `Broiler.Dom.Html.HtmlSerializer.Serialize(DomNode, HtmlSerializationOptions?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `B3109B`, PENDING
  - Falsified if: a DomText child of a div whose data is </div><img src=x onerror=f()> is written without its less-than signs escaped
- `Broiler.Dom.Html.HtmlSerializer.Encode(string?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `02E586`, PENDING
  - Falsified if: a double quote inside an attribute value is written as a literal quote character, ending the attribute early when the output is parsed again
- `Broiler.Dom.Html.HtmlSerializer.PendingNode<TNode>` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `EF1831`, PENDING
  - Falsified if: an entry created without the rawText argument, such as the root or a fragment's child, carries RawText true, so its text is written unescaped
- `Broiler.Dom.Html.HtmlSerializer.Append<TNode>(TNode, HtmlSerializationAdapter<TNode>, HtmlSerializationOptions, StringBuilder, int)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=WHATWG-HTML s13.3, `E83C45`, PENDING
  - Falsified if: a text child of an SVG-namespace style element built through the DOM, such as <img src=x onerror=f()>, is written unescaped, so a spec parser reading the output again creates an img element
- `Broiler.Dom.Html.HtmlSerializer.PushChildren<TNode>(Stack<PendingNode<TNode>>, IEnumerable<TNode>, int, bool)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `1936B1`, PENDING
  - Falsified if: a text child of an element that is not raw text is pushed with rawText true, so its data is written unescaped
- `Broiler.Dom.Html.HtmlSerializer.IsHtmlNamespace(string?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `B8BCA7`, PENDING
  - Falsified if: IsHtmlNamespace returns true for null or for the SVG namespace, so an element in no namespace or an SVG element is lowercased and matched against the void and raw-text sets
- `Broiler.Dom.Html.HtmlSerializer.CanonicalAdapter` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, Spec=none cited, `8943B3`, PENDING
  - Falsified if: the canonical adapter returns a non-null GetRawInnerHtml value for some DomNode, so that string is appended to the output with no escaping, or supplies no namespace, so an SVG linearGradient element is written as <lineargradient>
- `Broiler.Dom.Html.IHtmlTokenizerFeedback` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5, `A9AD55`, PENDING
  - Falsified if: The two feedback decisions are treated as interchangeable at an integration point where CDATA handling and the namespace of an incoming start tag require different answers.
- `Broiler.Dom.Html.IHtmlTokenizerFeedback.IsHtmlContent(HtmlToken)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `186EBB`, PENDING
  - Falsified if: An SVG title start tag is reported as creating an HTML element, causing its children to be read as RCDATA.
- `Broiler.Dom.Html.HtmlTokenizer` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5, `5130BD`, PENDING
  - Falsified if: The emitted token sequence loses source order across token kinds, for example when a comment is reported after a start tag that occurs later in the input.
- `Broiler.Dom.Html.HtmlTokenizer.Tokenize(string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `225149`, PENDING
  - Falsified if: <textarea><script>f()</script></textarea> yields a script start tag token instead of textarea text
- `Broiler.Dom.Html.HtmlTokenizer.Tokenize(string, ICollection<HtmlParseDiagnostic>?)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `9F14E0`, PENDING
  - Falsified if: the same input yields a different token sequence when an errors collection is passed than when it is null
- `Broiler.Dom.Html.HtmlTokenizer.TokenizeWith(string, HtmlParseErrorSink?)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `982771`, PENDING
  - Falsified if: enumerating the returned sequence a second time continues from the first enumeration's position instead of restarting at the start of the input
- `Broiler.Dom.Html.HtmlTokenizer.TokenizeWith(string, HtmlParseErrorSink?, IHtmlTokenizerFeedback?, string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `8EA517`, PENDING
  - Falsified if: with a tree builder that reports foreign content, <svg><style><b>x</b></style> yields one character token holding <b>x</b> instead of a b start tag
- `Broiler.Dom.Html.HtmlTokenizer.NormalizeNewlines(string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.3.5, `422F38`, PENDING
  - Falsified if: a CRLF pair becomes two line feeds, or a lone CR survives into a text token
- `Broiler.Dom.Html.HtmlTokenizer.Scanner` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `573DE8`, PENDING
  - Falsified if: a tag or attribute name spelled with U+212A KELVIN SIGN is lowercased to an ASCII k, so a name a spec tokenizer keeps as unknown arrives as onclick or link
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.TextStateFor(string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.2, `6D9F72`, PENDING
  - Falsified if: a textarea or title start tag leaves the tokenizer in the data state, so <title><script> yields a script start tag
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Read()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5, `4FC2DE`, PENDING
  - Falsified if: the input <!-- a --!><img src=x onerror=f()>--> becomes one comment token, so the img a spec tokenizer emits after the --!> is hidden in comment data, or the markup after "</script >" is still read as script text, or markup for a textarea yields a tag
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Characters(int, int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5, `6F75AE`, PENDING
  - Falsified if: RAWTEXT text containing &lt; is emitted decoded as a less-than sign, or a parse error in RCDATA is not placed at its ampersand
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadMarkup()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.6, `E8E47A`, PENDING
  - Falsified if: the '<' of "a < b" or of "a </" is lost, or the text after "</ x>" or "<?x>" begins with what they are made of, or a letter outside ASCII begins a tag
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadTag(bool)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.8, `14CBF3`, PENDING
  - Falsified if: an attribute or the self-closing flag of one tag appears on the next tag token, or an attribute after a '/' inside the tag is lost
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadAttribute()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.33, `9A5FBA`, PENDING
  - Falsified if: a greater-than sign inside a quoted value ends the tag, or the value of "<base href = x>" is lost, or <p ="a"onclick=f()> has an onclick attribute
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.AddAttribute(ReadOnlySpan<char>, int, int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5, `69C275`, PENDING
  - Falsified if: a repeated attribute replaces the first value, so <a href=x href=y> yields an href of y
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Tag(bool)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `26CF85`, PENDING
  - Falsified if: an end tag such as </textarea> switches the tokenizer into RCDATA, so the markup after it is read as text, or the script in "<style/><script>f()</script></style>" is a tag
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.FollowForeignContent(HtmlToken)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.6.5, `789A79`, PENDING
  - Falsified if: an element is still taken for open at the <textarea/> of "<svg><p><textarea/>", "<svg></p><textarea/>" or "<svg><desc><textarea/>", which is HTML content in a browser
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.AppropriateEndTagOrEnd()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.9, `471A2B`, PENDING
  - Falsified if: the text of "<title>a</b></title>" ends at the </b>, or a run without an end tag is not reported at its start tag
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ScriptEndTagOrEnd()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.27, `919861`, PENDING
  - Falsified if: the img is an element in "<script><!--<script></script><img onerror=f()></script>", or the </script> in "<script><!--<script>--></script>" ends nothing, or a page of <script><!--</script> takes four times as long when it is twice as long
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IsAppropriateEndTag(int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `98589D`, PENDING
  - Falsified if: a script run ends at </scriptx> or at </script followed by U+00A0
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IsRunName(int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.11, `BE3B1D`, PENDING
  - Falsified if: scriptx, or script followed by U+00A0, is taken for the name script
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadMarkupDeclaration()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.42, `62ECBD`, PENDING
  - Falsified if: a lower-case <!doctype html> becomes a bogus comment, or a CDATA section in HTML content becomes text
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadCdataSection()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.69, `0C9D23`, PENDING
  - Falsified if: the text of "<svg><![CDATA[a&lt;b]]>" is a<b, or a tag in it opens an element
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadComment()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.43, `C3BC76`, PENDING
  - Falsified if: <!---><img src=x onerror=f()>--> becomes one comment token, so the img a spec tokenizer emits after the <!---> is hidden in comment data
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadBogusComment()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5.41, `89B77F`, PENDING
  - Falsified if: the bogus comment of "<!x>" goes on past its greater-than sign and hides the markup after it
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadDoctype()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `7F4D5F`, PENDING
  - Falsified if: <!DOCTYPE HTML> yields a doctype name other than html, so the tree builder's quirks decision sees a mismatched name
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadDoctypeQuotedString()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `8D7FC3`, PENDING
  - Falsified if: a greater-than sign inside an unterminated quoted public identifier does not end the DOCTYPE, so markup after it is consumed into the identifier
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Name(ReadOnlySpan<char>)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `7768AB`, PENDING
  - Falsified if: a start tag and an end tag that differ in the case of ASCII letters alone get different names
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Shared(ReadOnlySpan<char>)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `DB92F1`, PENDING
  - Falsified if: a tag or attribute name comes back as another name than the one that was read
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Current` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `C48D03`, PENDING
  - Falsified if: a U+0000 after a '<' or in a tag is taken for the end of the input
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IndexOrEnd(char, int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `3F4DB9`, PENDING
  - Falsified if: a tag, a quoted value or a bogus comment that the input ends in is read past the end of the input
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Ahead(string, StringComparison)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `AF72B4`, PENDING
  - Falsified if: Ahead reads past the end of the input when fewer characters remain than the probe string holds
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IsWhiteSpace(char)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=WHATWG-HTML s13.2.5, `637D3F`, PENDING
  - Falsified if: U+00A0 or U+000B is white space here, so "<p title=x" and that character and "onclick=f()>" have an onclick attribute
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.SkipWhitespace()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, Spec=none cited, `2B2717`, PENDING
  - Falsified if: SkipWhitespace moves past a greater-than sign or a quote, so a DOCTYPE's identifiers or its end are missed
- `Broiler.Dom.DomName` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `589172`, PENDING
  - Falsified if: the namespace-aware constructor accepts a qualified name with more than one colon, splitting off a local name that still holds a colon
- `Broiler.Dom.DomName.DomName(string?, string)` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `1CBB02`, PENDING
  - Falsified if: an unprefixed name other than xmlns, such as foo, is accepted in the XMLNS namespace instead of raising NamespaceError
- `Broiler.Dom.DomNamespaces` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `A7BDFB`, PENDING
  - Falsified if: one of the six URIs differs from its published namespace name, so the namespace checks and the parser's namespace decisions disagree with names created by script
- `Broiler.Dom.DomNamespaces.Html` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `728F70`, PENDING
  - Falsified if: Html differs by any character from http://www.w3.org/1999/xhtml, so an element created with that URI through CreateElementNS is not treated as an HTML element
- `Broiler.Dom.DomNamespaces.Svg` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `218A04`, PENDING
  - Falsified if: Svg differs by any character from http://www.w3.org/2000/svg, so an element created with that URI through CreateElementNS is not treated as an SVG element
- `Broiler.Dom.DomNamespaces.MathMl` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `89D463`, PENDING
  - Falsified if: MathMl differs by any character from http://www.w3.org/1998/Math/MathML, so an element created with that URI through CreateElementNS is not treated as a MathML element
- `Broiler.Dom.DomNamespaces.XLink` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `89D8B2`, PENDING
  - Falsified if: XLink differs by any character from http://www.w3.org/1999/xlink, so a parsed xlink:href is not found by GetAttributeNS with that URI
- `Broiler.Dom.DomNamespaces.Xml` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `AC00F0`, PENDING
  - Falsified if: Xml differs by any character from http://www.w3.org/XML/1998/namespace, so the xml prefix is refused with the XML namespace or accepted with another
- `Broiler.Dom.DomNamespaces.Xmlns` in `Broiler.Dom/DomName.cs` - Security=High, Spec=none cited, `E1C5A8`, PENDING
  - Falsified if: Xmlns differs by any character from http://www.w3.org/2000/xmlns/, trailing slash included, so the xmlns prefix is refused with the XMLNS namespace or accepted with another
- `Broiler.Dom.DomNameComparer` in `Broiler.Dom/DomNameComparer.cs` - Security=High, Spec=WHATWG-INFRA s4.7, `14289E`, PENDING
  - Falsified if: two names are equal here and differ in ASCII lowercase, or the other way round
- `Broiler.Dom.DomNameComparer.ToAsciiLower(string)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, Spec=WHATWG-INFRA s4.7, `C733AF`, PENDING
  - Falsified if: a name holding U+212A KELVIN SIGN, such as onclic followed by that sign, comes back as onclick
- `Broiler.Dom.DomNameComparer.ToAsciiLower(char)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, Spec=WHATWG-INFRA s4.7, `1A5ADC`, PENDING
  - Falsified if: any character other than A to Z is changed, such as U+00C9 to U+00E9 or an at sign to a backtick
- `Broiler.Dom.DomNameComparer.Equals(string?, string?)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, Spec=WHATWG-INFRA s4.7, `5CE8CF`, PENDING
  - Falsified if: U+00C9 and U+00E9 are equal, so the second of two attributes with those names is dropped as a duplicate
- `Broiler.Dom.DomNameComparer.GetHashCode(string)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, Spec=none cited, `2E69C1`, PENDING
  - Falsified if: names that differ only in the case of a letter outside ASCII share a hash, or two equal names do not
- `Broiler.Dom.DomNameValidation` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `151FF3`, PENDING
  - Falsified if: a tag name holding a space followed by more text, such as img onerror, passes ValidateElementName and the name carries attribute text into serialized markup
- `Broiler.Dom.DomNameValidation.ValidXmlNamePatternRegex()` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `08426B`, PENDING
  - Falsified if: a name that ends in one line feed, such as div followed by a line feed, matches, because $ also matches before a final newline where \z would not
- `Broiler.Dom.DomNameValidation.ValidXmlQualifiedNamePatternRegex()` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `8FACEF`, PENDING
  - Falsified if: a qualified name that ends in one line feed, such as a:b followed by a line feed, matches, because $ also matches before a final newline where \z would not
- `Broiler.Dom.DomNameValidation.ValidateElementName(string)` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `5E63C6`, PENDING
  - Falsified if: a name with an interior space, such as img src, returns without InvalidCharacterError
- `Broiler.Dom.DomNameValidation.ValidateQualifiedName(string, string?)` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `F0BCEA`, PENDING
  - Falsified if: an unprefixed name such as foo passes in the XMLNS namespace without NamespaceError, because the method returns before its xmlns checks when the name has no colon
- `Broiler.Dom.DomNameValidation.ValidCustomElementNamePatternRegex()` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `0F558F`, PENDING
  - Falsified if: a name that ends in one line feed, such as my-element followed by a line feed, matches, because $ also matches before a final newline where \z would not
- `Broiler.Dom.DomNameValidation.ReservedCustomElementNames` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `5F68B9`, PENDING
  - Falsified if: one of the eight reserved hyphenated names, such as annotation-xml or missing-glyph, is absent, so IsValidCustomElementName reports it valid
- `Broiler.Dom.DomNameValidation.IsValidCustomElementName(string)` in `Broiler.Dom/DomNameValidation.cs` - Security=High, Spec=none cited, `84541D`, PENDING
  - Falsified if: a name holding an upper-case ASCII letter, such as x-Foo, is reported valid
- `Broiler.Dom.DomNode` in `Broiler.Dom/DomNode.Position.cs` - Security=High, Spec=none cited, `8F27BD`, PENDING
  - Falsified if: two disconnected trees are ordered one way by one comparison and the other way by a later one while both roots are alive, including comparisons made on different threads
- `Broiler.Dom.DomNode.DisconnectedOrderKeys` in `Broiler.Dom/DomNode.Position.cs` - Security=High, Spec=none cited, `894CD8`, PENDING
  - Falsified if: a root that is still alive is issued a second, different order key, so the same two trees compare one way and later the other
- `Broiler.Dom.DomNode.DisconnectedOrderKey(DomNode)` in `Broiler.Dom/DomNode.Position.cs` - Security=High, Spec=none cited, `68080E`, PENDING
  - Falsified if: two threads asking at once for the key of the same new root receive different keys
- `Broiler.Dom.DomNode.CompareDocumentPosition(DomNode)` in `Broiler.Dom/DomNode.Position.cs` - Security=High, Spec=WHATWG-DOM s4.4, `718A32`, PENDING
  - Falsified if: for nodes of two different trees, a.CompareDocumentPosition(b) and b.CompareDocumentPosition(a) both carry Following, or both carry Preceding
- `Broiler.Dom.DomNode.InsertBefore(DomNode, DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, Spec=none cited, `619634`, PENDING
  - Falsified if: Inserting an ancestor under one of its descendants changes the tree instead of rejecting the operation before mutation.
- `Broiler.Dom.DomNode.MoveBefore(DomNode, DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, Spec=none cited, `86F5AD`, PENDING
  - Falsified if: Moving a node before a reference in its own parent loses the node or uses the reference index from before detachment.
- `Broiler.Dom.DomNode.EnsurePreMoveValidity(DomNode, DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, Spec=none cited, `BCC591`, PENDING
  - Falsified if: A proposed move between different ordinary roots is accepted even though the node and destination must share a root.
- `Broiler.Dom.DomNode.RemoveChild(DomNode)` in `Broiler.Dom/DomNode.cs` - Security=High, Spec=none cited, `6E9D78`, PENDING
  - Falsified if: GetElementById still finds an element that was removed, or one inside it
- `Broiler.Dom.DomNode.DetachChild(DomNode, bool)` in `Broiler.Dom/DomNode.cs` - Security=High, Spec=none cited, `EA4044`, PENDING
  - Falsified if: After a removal callback reparents the target, removal proceeds against the original parent child list.
- `Broiler.Dom.DomNode.ReplaceAllChildren(DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, Spec=none cited, `D54620`, PENDING
  - Falsified if: Replacing all children removes them from the child list but leaves a removed node pointing to this parent or indexed in its document.
- `Broiler.Dom.DomNode.SetOwnerDocument(DomDocument)` in `Broiler.Dom/DomNode.cs` - Security=High, Spec=none cited, `B7BBCC`, PENDING
  - Falsified if: Adopting an element changes its owner document while a descendant in its template contents or shadow root retains the old owner document.

## 10. What This Record Does Not Say

It is not an approval of the component, and a full table above would not be one either. It
records which declarations somebody stated a decision about, and against which version of
each. It does not record what they read, how long they spent, or whether they were right.

A fingerprint is six hex characters of SHA-256 over a declaration's token texts. It answers
whether a unit changed since a decision was recorded against it. It is not a collision-free
identifier across units and it is not a cryptographic commitment, so it detects a change and
does not resist a forger with commit access.

An assessment is a comment, so changing one moves no fingerprint anywhere, and nothing
mechanical checks that it is right; the check holds its values to their vocabularies and no
further.

710 of the 741 assessed units declare `Origin=AI`. Reading a declaration is the only thing
that makes it read.
