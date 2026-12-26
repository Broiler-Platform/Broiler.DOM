// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           0
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Medium
// Criteria:         4/0
// Resource impact:  6/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Dom;

/// <summary>
/// Canonical slot and slottable assignment algorithms (DOM §4.2.2.3).
/// </summary>
// Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.2.3; IP=Low; Security=Medium; Resources=6; Fingerprint=05B828
// Hairs-Falsified-If: a light-tree child is reported assigned to a slot of a shadow tree other than its parent host's own shadow root
// Hairs-Human:        PENDING
public static class DomSlotting
{
    /// <summary>
    /// Checks whether a &lt;slot&gt; element accepts a given slottable node based on their slot names.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.2.3; IP=Low; Security=Medium; Resources=1; Fingerprint=95F0E1
    // Hairs-Falsified-If: a slot whose name attribute differs from the node's slot attribute only in letter case accepts the node
    // Hairs-Human:        PENDING
    public static bool SlotAcceptsNode(DomElement slot, DomNode node)
    {
        ArgumentNullException.ThrowIfNull(slot);
        ArgumentNullException.ThrowIfNull(node);

        var slotName = slot.GetAttribute("name");
        var nodeSlot = (node as DomElement)?.GetAttribute("slot");
        return string.IsNullOrEmpty(slotName)
            ? string.IsNullOrEmpty(nodeSlot)
            : string.Equals(slotName, nodeSlot, StringComparison.Ordinal);
    }

    /// <summary>
    /// Finds the slot in the host's shadow root assigned to <paramref name="node"/>, or <c>null</c>.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.2.3; IP=Low; Security=Medium; Resources=5; Fingerprint=8C3C0C
    // Hairs-Falsified-If: in a shadow root created with Manual slot assignment, a host child whose slot attribute matches a slot's name is returned as assigned without any manual assignment
    // Hairs-Human:        PENDING
    public static DomElement? FindAssignedSlot(DomNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.ParentNode is not DomElement host || host.InternalShadowRoot is null)
            return null;

        var shadowRoot = host.InternalShadowRoot;
        foreach (var element in shadowRoot.Descendants().OfType<DomElement>())
        {
            if (string.Equals(element.LocalName, "slot", StringComparison.OrdinalIgnoreCase) && SlotAcceptsNode(element, node))
                return element;
        }

        return null;
    }

    /// <summary>
    /// Returns the nodes assigned to <paramref name="slot"/>, optionally flattening nested slots
    /// and falling back to slot children if no nodes are assigned.
    /// </summary>
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.2.2.3; IP=Low; Security=Medium; Resources=6; Fingerprint=B0DC07
    // Hairs-Falsified-If: the default slot's assigned nodes include a Comment child of the host, which is not slottable
    // Hairs-Human:        PENDING
    public static IReadOnlyList<DomNode> GetAssignedNodes(DomElement slot, bool flatten = false)
    {
        ArgumentNullException.ThrowIfNull(slot);
        
        if (!string.Equals(slot.LocalName, "slot", StringComparison.OrdinalIgnoreCase))
            return [];

        if (slot.GetRootNode(composed: false) is not DomShadowRoot shadowRoot)
            return [];

        var host = shadowRoot.Host;
        var assigned = new List<DomNode>();

        // The nodes one slot accepts all have the same slot name, so the first slot of that name, which
        // may be another one, gets either all of them or none: finding it once is enough.
        bool? isAssignedSlot = null;
        
        foreach (var child in host.ChildNodes)
        {
            if (SlotAcceptsNode(slot, child) && (isAssignedSlot ??= ReferenceEquals(FindAssignedSlot(child), slot)))
            {
                if (flatten && child is DomElement childSlot &&
                    string.Equals(childSlot.LocalName, "slot", StringComparison.OrdinalIgnoreCase))
                {
                    assigned.AddRange(GetAssignedNodes(childSlot, flatten: true));
                }
                else
                {
                    assigned.Add(child);
                }
            }
        }

        if (assigned.Count == 0 && flatten)
        {
            foreach (var fallbackChild in slot.ChildNodes)
            {
                if (fallbackChild is DomElement childSlot && string.Equals(childSlot.LocalName, "slot", StringComparison.OrdinalIgnoreCase))
                {
                    assigned.AddRange(GetAssignedNodes(childSlot, flatten: true));
                }
                else
                {
                    assigned.Add(fallbackChild);
                }
            }
        }

        return assigned;
    }
}
