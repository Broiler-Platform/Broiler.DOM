// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           7
// Human-reviewed:   0/10
// IP risk:          None
// Security risk:    Medium
// Criteria:         7/0
// Resource impact:  2/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Dom;

// Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=8F27BD
// Hairs-Falsified-If: a change, or a move, leaves the TreeVersion of any node other than what it is when every change adds one to the node and to each of its ancestors
// Hairs-Human:        PENDING
public abstract partial class DomNode
{
    // The version without the changes that a run has counted for this node, while it is in one.
    private ulong _treeVersion;
    private AncestorRun? _run;

    /// <summary>The number of changes made so far to this node and to what was below it at the time.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=0; Fingerprint=2E545F
    // Hairs-Falsified-If: a change to a descendant, read back at once, leaves the TreeVersion of an ancestor where it was
    // Hairs-Human:        PENDING
    public ulong TreeVersion => unchecked(_treeVersion + (_run?.Changes ?? 0));

    /// <summary>Counts a change in the <see cref="TreeVersion"/> of this node and of all its ancestors.</summary>
    /// <remarks>
    /// Telling every ancestor of every change makes building a deep tree take time in the square of its
    /// depth, although most of them are the same ones as for the change before. So ancestors that follow each
    /// other come together in an <see cref="AncestorRun"/>, which counts a change once for all of them.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=159D60
    // Hairs-Falsified-If: two changes to nodes in different branches advance the TreeVersion of a common ancestor by anything but two
    // Hairs-Human:        PENDING
    protected void MarkChanged()
    {
        DomNode lowest = this, root = this;
        int alone = 0, runs = 0, length = 0;
        for (DomNode? node = this; node is not null;)
        {
            node._run?.CutBelow(node);
            if (node._run is { } run)
            {
                run.Changes++;
                runs++;
                length += run.Length;
                if (alone >= AncestorRun.Shortest)
                    run.Extend(lowest, alone);
                alone = 0;
                lowest = node = run.Above;
            }
            else
            {
                node._treeVersion++;
                alone++;
                length++;
                root = node;
                node = node.ParentNode;
            }
        }

        // Changes in many places cut the way up into many runs. Making one of them again takes a step for every
        // node on it, so that waits until there are so many that it is worth it.
        if ((long)runs * runs > 8L * length)
            (lowest, alone) = (this, length);
        if (alone > AncestorRun.Shortest)
            AncestorRun.Start(lowest, alone - 1, root);
    }

    // The only place where a node gets another parent, or none. It leaves its run, and those below it in that
    // run stay together.
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=3594C8
    // Hairs-Falsified-If: a change inside a node that was moved counts for its old ancestors, or not for the new ones
    // Hairs-Human:        PENDING
    private void SetParent(DomNode? parent)
    {
        if (_run is not null && _run == ParentNode!._run)
            _run.CutBelow(ParentNode);
        _run?.CutBelow(this);
        ParentNode = parent;
    }

    /// <summary>
    /// Nodes that are each the parent of the one before, and that every change has reached together since they
    /// are in here. It counts those changes in their place.
    /// </summary>
    /// <remarks>
    /// A change that reaches only the upper part, because it comes from another child of a node in the middle,
    /// cuts the run in two there, and so does a move. The root of a tree is in no run:
    /// <see cref="IsHostIncludingAncestorOf"/> goes from run to run, and has to see the contents of a template,
    /// which lead on to that template.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=8BC598
    // Hairs-Falsified-If: a tree that was removed from a document and dropped stays in memory as long as the document
    // Hairs-Human:        PENDING
    private sealed class AncestorRun
    {
        // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=2F5EED
        // Hairs-Human:        PENDING
        public const int Shortest = 4;

        private DomNode _lowest;

        private AncestorRun(DomNode lowest, int length, DomNode above)
        {
            _lowest = lowest;
            Length = length;
            Above = above;
        }

        /// <summary>The parent of the highest node.</summary>
        public DomNode Above { get; private set; }

        public int Length { get; private set; }

        public ulong Changes { get; set; }

        // Makes a run of nodes that follow each other, or leaves each on its own when they are too few.
        // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=2; Fingerprint=B7377A
        // Hairs-Human:        PENDING
        public static void Start(DomNode lowest, int length, DomNode above) =>
            Put(lowest, length, length < Shortest ? null : new AncestorRun(lowest, length, above));

        // Takes in nodes that are in no run, from the lowest up to the child of the one that was the lowest here.
        // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=2; Fingerprint=12BCFA
        // Hairs-Human:        PENDING
        public void Extend(DomNode lowest, int length)
        {
            Put(lowest, length, this);
            _lowest = lowest;
            Length += length;
        }

        // Parts the nodes below this one from it and those above. The shorter part leaves the run: looking for
        // the ends of both at once finds that of the shorter one in as many steps as it has nodes.
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=D9C879
        // Hairs-Falsified-If: a cut takes steps in proportion to the length of the run when it is next to one of its ends
        // Hairs-Human:        PENDING
        public void CutBelow(DomNode node)
        {
            if (ReferenceEquals(_lowest, node))
                return;

            DomNode low = _lowest, high = node;
            var length = 1;
            for (; !ReferenceEquals(low.ParentNode, node) && !ReferenceEquals(high.ParentNode, Above); length++)
                (low, high) = (low.ParentNode!, high.ParentNode!);

            var (lowest, above) = (node, Above);
            if (ReferenceEquals(low.ParentNode, node))
                (lowest, above, _lowest) = (_lowest, node, node);
            else
                Above = node;

            Length -= length;
            Start(lowest, length, above);
            if (Length < Shortest)
                Put(_lowest, Length, null);
        }

        // Puts nodes that follow each other into a run, or into none, and leaves their versions as they are.
        // Hairs-AI:           Origin=AI; IP=None; Security=Medium; Resources=2; Fingerprint=276A1E
        // Hairs-Falsified-If: the TreeVersion of a node changes when it gets into a run, or out of one
        // Hairs-Human:        PENDING
        private static void Put(DomNode lowest, int length, AncestorRun? run)
        {
            for (var node = lowest; length > 0; node = node.ParentNode!, length--)
            {
                node._treeVersion = unchecked(node.TreeVersion - (run?.Changes ?? 0));
                node._run = run;
            }
        }
    }
}
