# Broiler.DOM Code Assurance

GENERATED - DO NOT EDIT MANUALLY. Regenerate with
`dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance generate --root .`, which rewrites this file,
`HUMAN_REVIEW.units.md`, `assurance.manifest.json` and every generated source header from the
product tree.

**No code unit in this component carries a decision on its human line yet.** This report
records that absence precisely. It is not a claim that the code is reviewed, assured or safe,
and the figures below are the measurement of how far from that claim the per-unit record is.

`HUMAN_REVIEW.md` is a separate, hand-written review record of this component. This report
neither reads it nor summarizes it, and nothing in it is counted here.

## Summary

| Metric | Value |
|---|---:|
| Files scanned | 49 |
| Files not covered | 0 |
| Files carrying an annotation | 49 |
| Code units | 991 |
| Relevant | 741 |
| Exempt by predicate | 250 |
| Annotated | 741 of 741 (100%) |
| Human reviewed | 0 of 741 (0%) |
| Unverified | 741 |

## Review states

| State | Count |
|---|---:|
| NEW | 0 |
| AI_ASSESSED | 0 |
| HUMAN_PENDING | 741 |
| HUMAN_APPROVED_PENDING_FINGERPRINT | 0 |
| VERIFIED | 0 |
| STALE | 0 |
| EXEMPT | 250 |

## IP risk

| Value | Units |
|---|---:|
| None | 305 |
| Low | 446 |
| Medium | 0 |
| High | 0 |
| Unknown | 0 |
| *not annotated* | 0 |

## Security risk

| Value | Units |
|---|---:|
| None | 18 |
| Low | 87 |
| Medium | 383 |
| High | 263 |
| Critical | 0 |
| *not annotated* | 0 |

## Resource impact

| Metric | Value |
|---|---:|
| Maximum | 6 / 10 |
| Average over annotated units | 2.4 / 10 |
| Units scored | 741 |

## High-security review areas

- `Broiler.Dom.Html.HtmlAdjacentPositionResolver` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.TryParse(string?, out HtmlAdjacentPosition)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.Parse(string?)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.ResolveTarget(DomElement, string?)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.ResolveParsingContext(DomElement, HtmlAdjacentPosition)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlAdjacentPositionResolver.ResolveParsingContext(DomElement, string?)` in `Broiler.Dom.Html/HtmlAdjacentPosition.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlCharacterReferences` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlCharacterReferences.Names` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlCharacterReferences.Decode(string, bool, HtmlParseErrorSink?, int)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlCharacterReferences.DecodeName(string, int, bool, HtmlParseErrorSink?, int)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlCharacterReferences.Find(ReadOnlySpan<char>)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlCharacterReferences.DecodeNumber(string, int, HtmlParseErrorSink?, int)` in `Broiler.Dom.Html/HtmlCharacterReferences.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ScopeBoundaries` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ScopedEndTags` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.Headings` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TableEndTags` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.SpecialElements` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessEndTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseByEndTag(string, HtmlToken, HtmlParseErrorSink?)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Close(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseForm(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseImplied(string?)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.PlanEndTag(string)` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.NearestHeading()` in `Broiler.Dom.Html/HtmlDocumentParser.EndTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.UsesForeignContentRules(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessForeignContent(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessForeignStartTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessForeignEndTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.PopToHtmlContent()` in `Broiler.Dom.Html/HtmlDocumentParser.ForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.FormattingElements` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.RememberFormattingElement(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ForgetFormattingElement(int)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ForgetFormattingElementsOfScope()` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindFormattingElement(string)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ReopenFormattingElements()` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CopyOf(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseFormattingElement(string, HtmlToken, HtmlParseErrorSink?)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.TakeBlockOutOf(OpenElement, OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.WrapContent(DomElement, DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.FormattingElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.IsFirst` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.IsInside(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.Is(OpenElementKinds)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElement.FindNearest()` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.KindsOfNames` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.Kinds` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.KindsOf(string)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenName.Nearest` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Push(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Remove(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.MoveInto(OpenElement, OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Nearest(string)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.NearestForeign(string)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.FindBoundaryIn(OpenElement, Scope)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Innermost(OpenElement?, OpenElement?)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Link(OpenElement, OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.OpenElements.Unlink(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.OpenElements.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParagraphClosers` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.StartTagsWithoutFormatting` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TableParts` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MakeWayFor(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MakeWayForTablePart(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindPlaceForTablePart(string)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.OpenImplied(string)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsInTable()` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsEmptyInTable(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseTable(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseItem(OpenElement?, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MakeWayForControl(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseLink(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindInScope(string, Scope)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseEnded(OpenElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CloseMisplaced(OpenElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.StartTags.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.StructuralTags` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.HeadMetadataElements` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TableElements` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TableChildElements` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.TreeBuilder(DomDocument, HtmlParseOptions, DomElement?)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IHtmlTokenizerFeedback.AdjustedCurrentNodeIsForeign` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IHtmlTokenizerFeedback.IsHtmlContent(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.BuildDocument(string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.BuildFragment(string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.LiveElements(string, string, LiveScope)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsLive(HtmlToken, bool, LiveScope)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Process(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsForColumnGroup(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.LeaveInitialInsertionMode(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessDoctype(HtmlToken, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessStartTag(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.MergeStructuralTag(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertTitle(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertMetadata(string, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertElement(string, HtmlToken, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Open(DomElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Push(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.RemoveOpen(OpenElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CountTemplate(DomElement, int)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessCharacters(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ProcessComment(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertText(DomNode, DomNode?, string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertClosedElement(string)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.Insert(DomNode, DomElement, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.PlaceFor(DomElement, bool)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.InsertionPoint(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FosterPlace()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsHtmlTablePart(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsInTemplate()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.IsInHead()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CreateElement(DomDocument, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.CopyAttributes(DomElement, HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.ShadowRootModes` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.TryAttachDeclarativeShadowRoot(DomElement, HtmlToken, List<HtmlParseDiagnostic>, out DomShadowRoot?)` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.TreeBuilder.FindTitle()` in `Broiler.Dom.Html/HtmlDocumentParser.TreeBuilder.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlParseOptions` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.VoidElements` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.AsciiWhitespace` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParseDocument(string, DomDocument?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParseDocument(string, DomDocument?, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, string)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, string, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, DomElement, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.ParseFragment(string, DomElement, DomDocument, HtmlParseOptions?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.IsOpenedAsElement(DomElement)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.MoveChildren(DomNode, DomNode)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.DefaultOptions` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.StaysInInitialInsertionMode(HtmlToken)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.LiveScope` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.LiveElements(string, string, LiveScope)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentParser.IsWhitespace(string?)` in `Broiler.Dom.Html/HtmlDocumentParser.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentQueries` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentQueries.AsciiWhitespace` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentQueries.GetEffectiveBaseHref(string)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentQueries.TryGetEffectiveBaseHref(string, out string?)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentQueries.HasHtmlDoctype(string)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlDocumentQueries.IsQuirksMode(string?)` in `Broiler.Dom.Html/HtmlDocumentQueries.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlElementNames` in `Broiler.Dom.Html/HtmlElementNames.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlElementNames.VoidElements` in `Broiler.Dom.Html/HtmlElementNames.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.BreakoutStartTags` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.ForeignAttributes` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.IsHtml(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.IsHtml(DomElement, string)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.IsSvgOrMathMl(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.IsMathMlTextIntegrationPoint(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.IsHtmlIntegrationPoint(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.IsForeignScopeBoundary(DomElement)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.IsBreakout(HtmlToken)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlForeignContent.CreateElement(DomDocument, HtmlToken, string)` in `Broiler.Dom.Html/HtmlForeignContent.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlFragmentParsing` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlFragmentParsing.NormalizeContextTag(string?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlFragmentParsing.CanHostFragment(string?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(string?, string?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(string?, string?, HtmlParseOptions?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(DomElement, string?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlFragmentParsing.TryBuildFragment(DomElement, string?, HtmlParseOptions?, out DomDocumentFragment?)` in `Broiler.Dom.Html/HtmlFragmentParsing.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner.FindHttpEquivContent(string, string, bool)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner.FindAllHttpEquivContents(string, string, bool)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner.FindCspPolicyContent(string)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner.FindMetaRefreshContent(string)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner.FindMetaColorScheme(DomNode)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner.IsValidColorSchemeValue(string?)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlMetaScanner.IsInShadowTree(DomNode)` in `Broiler.Dom.Html/HtmlMetaScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlScriptScanner` in `Broiler.Dom.Html/HtmlScriptScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlScriptScanner.EnumerateScripts(string)` in `Broiler.Dom.Html/HtmlScriptScanner.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializationAdapter<TNode>` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializationAdapter.GetNamespace` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializationOptions` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.RawTextElements` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.IsRawTextElement(string)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.IsRawTextElement(string, string?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.Serialize<TNode>(TNode, HtmlSerializationAdapter<TNode>, HtmlSerializationOptions?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.Serialize(DomNode, HtmlSerializationOptions?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.Encode(string?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.PendingNode<TNode>` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.Append<TNode>(TNode, HtmlSerializationAdapter<TNode>, HtmlSerializationOptions, StringBuilder, int)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.PushChildren<TNode>(Stack<PendingNode<TNode>>, IEnumerable<TNode>, int, bool)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.IsHtmlNamespace(string?)` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlSerializer.CanonicalAdapter` in `Broiler.Dom.Html/HtmlSerializer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.IHtmlTokenizerFeedback` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.IHtmlTokenizerFeedback.IsHtmlContent(HtmlToken)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Tokenize(string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Tokenize(string, ICollection<HtmlParseDiagnostic>?)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.TokenizeWith(string, HtmlParseErrorSink?)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.TokenizeWith(string, HtmlParseErrorSink?, IHtmlTokenizerFeedback?, string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.NormalizeNewlines(string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.TextStateFor(string)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Read()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Characters(int, int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadMarkup()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadTag(bool)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadAttribute()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.AddAttribute(ReadOnlySpan<char>, int, int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Tag(bool)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.FollowForeignContent(HtmlToken)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.AppropriateEndTagOrEnd()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ScriptEndTagOrEnd()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IsAppropriateEndTag(int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IsRunName(int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadMarkupDeclaration()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadCdataSection()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadComment()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadBogusComment()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadDoctype()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.ReadDoctypeQuotedString()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Name(ReadOnlySpan<char>)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Shared(ReadOnlySpan<char>)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Current` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IndexOrEnd(char, int)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.Ahead(string, StringComparison)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.IsWhiteSpace(char)` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.Html.HtmlTokenizer.Scanner.SkipWhitespace()` in `Broiler.Dom.Html/HtmlTokenizer.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomName` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomName.DomName(string?, string)` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNamespaces` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNamespaces.Html` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNamespaces.Svg` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNamespaces.MathMl` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNamespaces.XLink` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNamespaces.Xml` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNamespaces.Xmlns` in `Broiler.Dom/DomName.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameComparer` in `Broiler.Dom/DomNameComparer.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameComparer.ToAsciiLower(string)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameComparer.ToAsciiLower(char)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameComparer.Equals(string?, string?)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameComparer.GetHashCode(string)` in `Broiler.Dom/DomNameComparer.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation.ValidXmlNamePatternRegex()` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation.ValidXmlQualifiedNamePatternRegex()` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation.ValidateElementName(string)` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation.ValidateQualifiedName(string, string?)` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation.ValidCustomElementNamePatternRegex()` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation.ReservedCustomElementNames` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNameValidation.IsValidCustomElementName(string)` in `Broiler.Dom/DomNameValidation.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode` in `Broiler.Dom/DomNode.Position.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.DisconnectedOrderKeys` in `Broiler.Dom/DomNode.Position.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.DisconnectedOrderKey(DomNode)` in `Broiler.Dom/DomNode.Position.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.CompareDocumentPosition(DomNode)` in `Broiler.Dom/DomNode.Position.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.InsertBefore(DomNode, DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.MoveBefore(DomNode, DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.EnsurePreMoveValidity(DomNode, DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.RemoveChild(DomNode)` in `Broiler.Dom/DomNode.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.DetachChild(DomNode, bool)` in `Broiler.Dom/DomNode.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.ReplaceAllChildren(DomNode?)` in `Broiler.Dom/DomNode.cs` - Security=High, human line PENDING
- `Broiler.Dom.DomNode.SetOwnerDocument(DomDocument)` in `Broiler.Dom/DomNode.cs` - Security=High, human line PENDING

## Falsification criteria

| Metric | Value |
|---|---:|
| Units carrying a criterion | 598 |
| Units required to carry one | 263 |
| Required and missing | 0 |

A `// Hairs-Falsified-If:` line states, at the declaration, the observation that would make
the unit wrong. `Security=High` says a unit is risky, which is a set and not a test; the
criterion is the test. It is required where `Security` is `High` or `Critical`, permitted
elsewhere, and `dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance check --root .` names every unit that owes one and carries none.

The line is a comment, so it is outside every fingerprint by construction: rewording a
criterion moves no recorded value here, in a file header or in
`assurance.manifest.json`, and invalidates nothing. That is the intended reading - a
criterion is an instruction to whoever reads the unit, not part of what a review is bound to.

## Exemption

Exemption is decided by one predicate in `CSharpAssuranceScanner`, not per unit, so
that the rule is reviewable in one place rather than in several hundred.

| Case | Units |
|---|---:|
| TrivialPropertyOrAccessor | 67 |
| ParameterAssigningConstructor | 3 |
| TrivialExpressionBodiedMember | 6 |
| CompilerSuppliedRecordOrEnumMember | 8 |
| DelegatingOverrideOrOperator | 1 |
| InsideAssemblyMarker | 0 |
| FieldDeclaringStorage | 90 |
| EnumMemberOfADeclaredVocabulary | 75 |
| DeclaredInSource | 0 |

## Per-unit exemptions

| Metric | Value |
|---|---:|
| Per-unit exemptions | 0 |

A per-unit `EXEMPT=<reason>` line exempts one unit by a reason a human wrote, for what the
predicate cannot see. Nothing mechanical checks that the reason is true, that it describes
the unit it sits on, or that it says anything at all, so every use is counted and named
here.

No unit in this component states a per-unit exemption.

## Files not covered

No file under a covered project's directory, and no file a covered project compiles in
through a `<Compile Include>` it states, is left out of the record.

## Change detection

`assurance.manifest.json` lists **every** code unit in the 2 covered assemblies -
991 of them, exempt and relevant alike - with the fingerprint of its declaration.
This manifest is a change-detection record, not a review. A unit listed there is watched, not reviewed:
the entry records what the declaration's tokens hashed to when the generator last ran, and
nothing else. What the manifest adds is that a unit the exemption predicate treats as
trivial is no longer invisible: a semantic change to one moves a value in a generated file
the check compares byte for byte. `dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance check --root .` holds the manifest to the tree.

Beside the units it lists **every covered file** - 49 of them - with a
fingerprint over the complete token stream of its compilation unit. A unit entry exists only
for a declaration kind the scanner enumerates, and an enumeration is a whitelist: an
`[assembly: ...]` attribute is a member of nothing and can be in no unit at all.
Nothing in a covered file can change without something moving here, whatever kind of declaration it is. Comments are outside the stream, because a token's
text is its own characters, so the generated header above and the annotation lines below move
no file fingerprint - which is what lets one generation be a fixed point.

## Verification

The generator and the check are one computation: `dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance check --root .` works out what the
generator would write and compares it with the tree byte for byte, so a record edited by
hand, or left behind by code that moved, is reported rather than trusted.

| Mode | Command | Effect |
|---|---|---|
| Generate | `dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance generate --root .` | Fills every `Fingerprint=TBF`, refreshes a decision the code has outrun into `STALE; Previous=...`, rewrites the generated headers, `HUMAN_REVIEW.units.md`, `assurance.manifest.json` and this file. |
| Check | `dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance check --root .` | Reports every generated artefact that is not byte-identical to what the generator would produce, every relevant unit with no annotation, every annotation this system cannot read, every fingerprint out of date and every unit at the top of the security vocabulary without a criterion. |
| Release | `dotnet tool exec hairs.cli@0.1.0-preview.2 --yes -- assurance check --root . --release` | The check, and additionally every relevant unit left in a state that blocks a release. |

The fingerprint is six hex characters - 24 bits - of SHA-256 over the declaration's token
texts, joined by single spaces. Trivia is excluded because a token's text is its own
characters and never the comments or whitespace around it, so `dotnet format` moves no
fingerprint and an annotation is never part of what it describes. The value answers whether a
unit changed since it was reviewed. It is not a collision-free identifier across units and it
is not a cryptographic commitment.
