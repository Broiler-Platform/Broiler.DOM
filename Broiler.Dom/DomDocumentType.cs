// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           3
// Human-reviewed:   0/2
// IP risk:          None
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=880EEF
// Hairs-Human:        PENDING
public sealed class DomDocumentType(DomDocument ownerDocument, string name, string publicId, string systemId) :
    DomNode(DomNodeType.DocumentType, ownerDocument)
{
    public string Name { get; } = name;

    public string PublicId { get; } = publicId;

    public string SystemId { get; } = systemId;

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=D894F2
    // Hairs-Human:        PENDING
    internal override DomNode CloneShallow(DomDocument ownerDocument) => new DomDocumentType(ownerDocument, Name, PublicId, SystemId);
}
