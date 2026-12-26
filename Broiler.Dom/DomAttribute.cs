// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           3
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    None
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=7A3CF3
// Hairs-Human:        PENDING
public readonly record struct DomAttribute(DomName Name, string Value)
{
    public string QualifiedName => Name.QualifiedName;

    public string LocalName => Name.LocalName;

    public string? NamespaceUri => Name.NamespaceUri;
}
