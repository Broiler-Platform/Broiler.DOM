// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           0
// Human-reviewed:   0/2
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  2/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;

namespace Broiler.Dom;

// Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=2; Fingerprint=281421
// Hairs-Human:        PENDING
public static class DomNodeCollectionExtensions
{
    /// <summary>Index of <paramref name="target"/> in <paramref name="nodes"/> by reference equality,
    /// or -1 if absent. Public so bridge/host consumers can reuse the canonical reference-index scan
    /// (e.g. <c>DomBridge.ChildIndexOf</c>) instead of re-implementing the loop.</summary>
    // Hairs-AI:           Origin=Original; IP=None; Security=Low; Resources=2; Fingerprint=1A8200
    // Hairs-Human:        PENDING
    public static int IndexOfReference(this IReadOnlyList<DomNode> nodes, DomNode target)
    {
        // A node knows its place among its own siblings; any other list is searched.
        if (target?.ParentNode is { } parent && ReferenceEquals(nodes, parent.ChildNodes))
            return target.IndexInParent;

        for (var index = 0; index < nodes.Count; index++)
        {
            if (ReferenceEquals(nodes[index], target))
                return index;
        }

        return -1;
    }
}
