// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   20
// Annotated:        20/20
// Exempt:           1
// Human-reviewed:   0/20
// IP risk:          Low
// Security risk:    Medium
// Criteria:         9/0
// Resource impact:  4/10 max
// Unverified:       20
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Text;

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=7AD557
// Hairs-Falsified-If: an offset or count from script reaches string slicing unchecked, so an ArgumentOutOfRangeException escapes instead of a DomException named IndexSizeError
// Hairs-Human:        PENDING
public abstract class DomCharacterData(DomNodeType nodeType, DomDocument ownerDocument, string data) :
    DomNode(nodeType, ownerDocument)
{
    // Shorter text is copied whole for each append, which costs less than a StringBuilder does.
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=24B7A9
    // Hairs-Human:        PENDING
    private const int LongTextLength = 512;

    // The text: a string, or while one append follows another onto a long text something that is not
    // copied whole for each: the text and one piece, then, from the second piece on, a StringBuilder.
    // Reading it makes it a string again, so an append that is read at once costs one copy, as a
    // plain one does; threads that read it at once each make an equal one.
    private object _data = data ?? throw new ArgumentNullException(nameof(data));

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=3; Fingerprint=A0B7AA
    // Hairs-Falsified-If: a long text read right after one append lacks the appended piece
    // Hairs-Human:        PENDING
    private sealed record Appended(string Text, string Piece)
    {
        // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=2; Fingerprint=3F2485
        // Hairs-Human:        PENDING
        public override string ToString() => Text + Piece;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=90AA36
    // Hairs-Falsified-If: a Data write that changes the value publishes no CharacterData mutation record or leaves an ancestor's TreeVersion unchanged
    // Hairs-Human:        PENDING
    public string Data
    {
        get
        {
            if (_data is string text)
                return text;

            text = _data.ToString()!;
            _data = text;
            return text;
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            var oldValue = Data;
            if (string.Equals(oldValue, value, StringComparison.Ordinal))
                return;

            _data = value;
            MarkChanged();
            OwnerDocument.RecordMutation()?.Invoke(new DomMutationRecord(
                DomMutationType.CharacterData,
                this,
                OldValue: oldValue,
                NewValue: value));
        }
    }

    /// <summary>The length of the character data in UTF-16 code units.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=B42C57
    // Hairs-Human:        PENDING
    public int Length => _data switch
    {
        string text => text.Length,
        Appended appended => appended.Text.Length + appended.Piece.Length,
        var pieces => ((StringBuilder)pieces).Length,
    };

    /// <summary>The character data, exposed through the canonical <see cref="DomNode.NodeValue"/>.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=D3CF9E
    // Hairs-Human:        PENDING
    public override string? NodeValue => Data;

    /// <summary>
    /// Returns a substring of the character data starting at <paramref name="offset"/> with
    /// at most <paramref name="count"/> code units.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=67801A
    // Hairs-Falsified-If: an offset equal to the data length with a positive count throws instead of returning the empty string
    // Hairs-Human:        PENDING
    public string SubstringData(int offset, int count) => Data.Substring(offset, CountWithin(offset, count));

    // How many of the count code units from offset on there are.
    // Hairs-AI:           Origin=AI; Spec=WHATWG-DOM s4.10; IP=Low; Security=Medium; Resources=0; Fingerprint=98D0DD
    // Hairs-Falsified-If: an offset past the end of the data, or a negative offset or count, is accepted
    // Hairs-Human:        PENDING
    private int CountWithin(int offset, int count)
    {
        if (offset < 0 || offset > Length || count < 0)
            throw DomException.IndexSize($"The offset {offset} or count {count} is out of bounds (length is {Length}).");

        return Math.Min(count, Length - offset);
    }

    /// <summary>
    /// Appends the specified string to the end of the character data.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=46B6CC
    // Hairs-Falsified-If: an append nobody subscribed to leaves the document's Version or an ancestor's TreeVersion where a subscriber's presence would have moved it
    // Hairs-Human:        PENDING
    public void AppendData(string data)
    {
        // A subscriber's record carries the whole text before and after, so there is nothing to save.
        if (Length < LongTextLength || string.IsNullOrEmpty(data) || OwnerDocument.HasMutationSubscribers)
        {
            ReplaceData(Length, 0, data);
            return;
        }

        _data = _data switch
        {
            string text => new Appended(text, data),
            Appended appended => new StringBuilder(appended.Text).Append(appended.Piece).Append(data),
            var pieces => ((StringBuilder)pieces).Append(data),
        };
        MarkChanged();
        OwnerDocument.RecordMutation();
    }

    /// <summary>
    /// Inserts the specified string at <paramref name="offset"/>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=4; Fingerprint=B1E28C
    // Hairs-Human:        PENDING
    public void InsertData(int offset, string data) => ReplaceData(offset, 0, data);

    /// <summary>
    /// Deletes a range of character data starting at <paramref name="offset"/>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=4; Fingerprint=819699
    // Hairs-Human:        PENDING
    public void DeleteData(int offset, int count) => ReplaceData(offset, count, string.Empty);

    /// <summary>
    /// Replaces <paramref name="count"/> code units at <paramref name="offset"/> with the specified string.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=C94800
    // Hairs-Falsified-If: a count reaching past the end of the data throws or removes code units before the offset instead of deleting through the end
    // Hairs-Human:        PENDING
    public void ReplaceData(int offset, int count, string data)
    {
        var end = offset + CountWithin(offset, count);
        var text = Data;
        Data = string.Concat(text.AsSpan(0, offset), data, text.AsSpan(end));
    }
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=362C42
// Hairs-Falsified-If: SplitText on a node with a parent leaves the returned node anywhere but immediately after the original
// Hairs-Human:        PENDING
public sealed class DomText : DomCharacterData
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=C0D2B8
    // Hairs-Human:        PENDING
    internal DomText(DomDocument ownerDocument, string data) : base(DomNodeType.Text, ownerDocument, data) { }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=27A2C5
    // Hairs-Human:        PENDING
    internal override DomNode CloneShallow(DomDocument ownerDocument) => new DomText(ownerDocument, Data);

    /// <summary>
    /// Splits this text node into two nodes at the specified <paramref name="offset"/>,
    /// keeping both in tree order as siblings (if connected).
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=624A74
    // Hairs-Falsified-If: after SplitText at offset k the original keeps code units past k, or the returned node's data is not exactly the remainder
    // Hairs-Human:        PENDING
    public DomText SplitText(int offset)
    {
        if (offset < 0 || offset > Length)
            throw DomException.IndexSize($"The offset {offset} is out of bounds (length is {Length}).");

        var count = Length - offset;
        var remainingData = SubstringData(offset, count);
        DeleteData(offset, count);

        var newNode = OwnerDocument.CreateTextNode(remainingData);
        if (ParentNode is { } parent)
            parent.InsertBefore(newNode, NextSibling);

        return newNode;
    }
}

// Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=E5883F
// Hairs-Human:        PENDING
public sealed class DomComment : DomCharacterData
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=314732
    // Hairs-Human:        PENDING
    internal DomComment(DomDocument ownerDocument, string data) : base(DomNodeType.Comment, ownerDocument, data) { }

    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=EB0F47
    // Hairs-Human:        PENDING
    internal override DomNode CloneShallow(DomDocument ownerDocument) => new DomComment(ownerDocument, Data);
}
