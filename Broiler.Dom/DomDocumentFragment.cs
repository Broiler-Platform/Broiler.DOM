// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           1
// Human-reviewed:   0/3
// IP risk:          None
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=98664E
// Hairs-Human:        PENDING
public class DomDocumentFragment : DomNode
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=A19CF1
    // Hairs-Human:        PENDING
    internal DomDocumentFragment(DomDocument ownerDocument, DomElement? host = null)
        : base(DomNodeType.DocumentFragment, ownerDocument)
    {
        FragmentHost = host;
    }

    /// <summary>
    /// What the DOM calls this fragment's host: the template whose contents it is, or the element whose
    /// shadow root it is. A fragment that stands for itself has none.
    /// </summary>
    internal DomElement? FragmentHost { get; }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=DF7879
    // Hairs-Human:        PENDING
    internal override DomNode CloneShallow(DomDocument ownerDocument) => new DomDocumentFragment(ownerDocument);
}
