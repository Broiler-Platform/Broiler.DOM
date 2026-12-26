// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           4
// Human-reviewed:   0/2
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=627186
// Hairs-Human:        PENDING
public enum DomMutationType
{
    ChildList,
    Attributes,
    CharacterData,
    Adoption,
}

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=6A8776
// Hairs-Human:        PENDING
public sealed record DomMutationRecord(
    DomMutationType Type,
    DomNode Target,
    IReadOnlyList<DomNode>? AddedNodes = null,
    IReadOnlyList<DomNode>? RemovedNodes = null,
    DomNode? PreviousSibling = null,
    DomNode? NextSibling = null,
    string? AttributeName = null,
    string? AttributeNamespace = null,
    string? OldValue = null,
    string? NewValue = null,
    DomDocument? OldDocument = null,
    DomDocument? NewDocument = null);
