// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           1
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    Low
// Criteria:         14/0
// Resource impact:  1/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=9F289E
// Hairs-Falsified-If: a factory-built exception reports the default Name Error instead of its own DOMException name, so script that branches on the name takes the wrong path
// Hairs-Human:        PENDING
public sealed class DomException : InvalidOperationException
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=DEC3EA
    // Hairs-Falsified-If: an exception built from a message alone reports a Name other than Error
    // Hairs-Human:        PENDING
    public DomException(string message) : this("Error", message) { }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=88B9DB
    // Hairs-Falsified-If: the exception reports a Name other than the name it was constructed with
    // Hairs-Human:        PENDING
    private DomException(string name, string message) : base(message) => Name = name;

    /// <summary>
    /// The DOM error name (e.g. <c>"HierarchyRequestError"</c>), per the
    /// <c>DOMException</c> interface. Defaults to <c>"Error"</c> when unspecified.
    /// </summary>
    public string Name { get; }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=C90A74
    // Hairs-Falsified-If: InvalidCharacter returns an exception whose Name is not InvalidCharacterError
    // Hairs-Human:        PENDING
    public static DomException InvalidCharacter(string message) => new("InvalidCharacterError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=D3D5EF
    // Hairs-Falsified-If: HierarchyRequest returns an exception whose Name is not HierarchyRequestError
    // Hairs-Human:        PENDING
    public static DomException HierarchyRequest(string message) => new("HierarchyRequestError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=3D61AA
    // Hairs-Falsified-If: NotFound returns an exception whose Name is not NotFoundError
    // Hairs-Human:        PENDING
    public static DomException NotFound(string message) => new("NotFoundError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=D4E78B
    // Hairs-Falsified-If: Namespace returns an exception whose Name is not NamespaceError
    // Hairs-Human:        PENDING
    public static DomException Namespace(string message) => new("NamespaceError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=FB8F21
    // Hairs-Falsified-If: WrongDocument returns an exception whose Name is not WrongDocumentError
    // Hairs-Human:        PENDING
    public static DomException WrongDocument(string message) => new("WrongDocumentError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=4A37B2
    // Hairs-Falsified-If: InvalidState returns an exception whose Name is not InvalidStateError
    // Hairs-Human:        PENDING
    public static DomException InvalidState(string message) => new("InvalidStateError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=B951FD
    // Hairs-Falsified-If: InvalidNodeType returns an exception whose Name is not InvalidNodeTypeError
    // Hairs-Human:        PENDING
    public static DomException InvalidNodeType(string message) => new("InvalidNodeTypeError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=8C5B96
    // Hairs-Falsified-If: IndexSize returns an exception whose Name is not IndexSizeError
    // Hairs-Human:        PENDING
    public static DomException IndexSize(string message) => new("IndexSizeError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=6D55B8
    // Hairs-Falsified-If: Syntax returns an exception whose Name is not SyntaxError
    // Hairs-Human:        PENDING
    public static DomException Syntax(string message) => new("SyntaxError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=A401A8
    // Hairs-Falsified-If: NoModificationAllowed returns an exception whose Name is not NoModificationAllowedError
    // Hairs-Human:        PENDING
    public static DomException NoModificationAllowed(string message) => new("NoModificationAllowedError", message);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=499C52
    // Hairs-Falsified-If: NotSupported returns an exception whose Name is not NotSupportedError
    // Hairs-Human:        PENDING
    public static DomException NotSupported(string message) => new("NotSupportedError", message);
}
