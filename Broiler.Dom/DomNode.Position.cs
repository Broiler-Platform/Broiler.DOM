// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           1
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  5/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=8F27BD
// Hairs-Falsified-If: two disconnected trees are ordered one way by one comparison and the other way by a later one while both roots are alive, including comparisons made on different threads
// Hairs-Human:        PENDING
public abstract partial class DomNode
{
    // Hairs-AI:           Origin=AI; IP=None; Security=High; Resources=5; Fingerprint=894CD8
    // Hairs-Falsified-If: a root that is still alive is issued a second, different order key, so the same two trees compare one way and later the other
    // Hairs-Human:        PENDING
    private static readonly ConditionalWeakTable<DomNode, object> DisconnectedOrderKeys = [];
    private static long _lastDisconnectedOrderKey;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; Fingerprint=68080E
    // Hairs-Falsified-If: two threads asking at once for the key of the same new root receive different keys
    // Hairs-Human:        PENDING
    private static long DisconnectedOrderKey(DomNode root) =>
        (long)DisconnectedOrderKeys.GetValue(root, static _ => Interlocked.Increment(ref _lastDisconnectedOrderKey));

    /// <summary>
    /// Compares the position of this node relative to <paramref name="other"/> in document order,
    /// returning a bitmask of <see cref="DomDocumentPosition"/> flags.
    /// </summary>
    /// <remarks>
    /// Nodes in different trees are <see cref="DomDocumentPosition.Disconnected"/> |
    /// <see cref="DomDocumentPosition.ImplementationSpecific"/> plus a Preceding or Following bit. The
    /// spec only requires that bit to be consistent, so it comes from a sequence number each root gets
    /// on its first such comparison: two trees order the same way for as long as both are alive.
    /// </remarks>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.4; IP=Low; Security=High; Resources=5; Fingerprint=718A32
    // Hairs-Falsified-If: for nodes of two different trees, a.CompareDocumentPosition(b) and b.CompareDocumentPosition(a) both carry Following, or both carry Preceding
    // Hairs-Human:        PENDING
    public DomDocumentPosition CompareDocumentPosition(DomNode other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (ReferenceEquals(this, other))
            return DomDocumentPosition.None;

        var ancestors = InclusiveAncestors().ToArray();
        var otherAncestors = other.InclusiveAncestors().ToArray();
        if (!ReferenceEquals(ancestors[^1], otherAncestors[^1]))
        {
            return DomDocumentPosition.Disconnected | DomDocumentPosition.ImplementationSpecific |
                (DisconnectedOrderKey(otherAncestors[^1]) < DisconnectedOrderKey(ancestors[^1])
                    ? DomDocumentPosition.Preceding
                    : DomDocumentPosition.Following);
        }

        if (ancestors.IndexOfReference(other) >= 0)
            return DomDocumentPosition.Contains | DomDocumentPosition.Preceding;

        if (otherAncestors.IndexOfReference(this) >= 0)
            return DomDocumentPosition.ContainedBy | DomDocumentPosition.Following;

        // Neither contains the other, so walking down from the shared root the two ancestor chains
        // must diverge before either ends. The diverging nodes are siblings; their order is the answer.
        var depth = 1;
        
        while (ReferenceEquals(ancestors[^(depth + 1)], otherAncestors[^(depth + 1)]))
            depth++;

        return otherAncestors[^(depth + 1)].IndexInParent < ancestors[^(depth + 1)].IndexInParent
            ? DomDocumentPosition.Preceding
            : DomDocumentPosition.Following;
    }
}
