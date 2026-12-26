// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           7
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    Low
// Criteria:         1/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Dom;

/// <summary>
/// The bitmask <see cref="DomNode.CompareDocumentPosition"/> returns. The values are the DOM
/// Standard's <c>Node.DOCUMENT_POSITION_*</c> constants, so a script binding passes the number
/// through unchanged.
/// </summary>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=15BFF4
// Hairs-Falsified-If: a member's value differs from the matching DOM Node.DOCUMENT_POSITION constant, such as Following not being 0x04
// Hairs-Human:        PENDING
[Flags]
public enum DomDocumentPosition : ushort
{
    None = 0,
    Disconnected = 0x01,
    Preceding = 0x02,
    Following = 0x04,
    Contains = 0x08,
    ContainedBy = 0x10,
    ImplementationSpecific = 0x20,
}
