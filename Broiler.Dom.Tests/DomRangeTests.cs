namespace Broiler.Dom.Tests;

public sealed class DomRangeTests
{
    [Theory]
    [InlineData("element", -1)]
    [InlineData("element", 2)]
    [InlineData("text", -1)]
    [InlineData("text", 4)]
    [InlineData("comment", 4)]
    public void Invalid_Boundaries_Are_Rejected_Before_Changing_The_Range(string kind, int offset)
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("abc");
        body.AppendChild(text);
        DomNode container = kind switch
        {
            "text" => text,
            "comment" => document.CreateComment("abc"),
            _ => body
        };
        using var range = new DomRange(body);
        range.SelectNodeContents(text);

        Assert.Equal("IndexSizeError", Assert.Throws<DomException>(() => range.SetStart(container, offset)).Name);
        Assert.Equal("IndexSizeError", Assert.Throws<DomException>(() => range.SetEnd(container, offset)).Name);

        Assert.Same(text, range.StartContainer);
        Assert.Same(text, range.EndContainer);
        Assert.Equal(0, range.StartOffset);
        Assert.Equal(3, range.EndOffset);
        Assert.Equal("abc", range.ToString());
    }

    [Fact]
    public void Doctype_Cannot_Be_A_Boundary_Container()
    {
        var document = new DomDocument();
        var doctype = document.CreateDocumentType("html");
        using var range = new DomRange(document);
        Assert.Equal("InvalidNodeTypeError", Assert.Throws<DomException>(() => range.SetStart(doctype, 0)).Name);
        Assert.Equal("InvalidNodeTypeError", Assert.Throws<DomException>(() => range.SetEnd(doctype, 0)).Name);
        Assert.Same(document, range.StartContainer);
        Assert.Same(document, range.EndContainer);
    }

    [Fact]
    public void Rejected_Insert_Does_Not_Split_The_Text_Boundary()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("abc");
        body.AppendChild(text);
        using var range = new DomRange(body);
        range.SetStart(text, 1);
        var version = document.Version;

        Assert.Throws<DomException>(() => range.InsertNode(document));

        Assert.Same(text, Assert.Single(body.ChildNodes));
        Assert.Equal("abc", text.Data);
        Assert.Equal(version, document.Version);
        Assert.Equal(1, range.StartOffset);
        Assert.True(range.Collapsed);
    }

    [Fact]
    public void CloneContents_Preserves_Partial_Ancestor_Structure_And_The_Original_Tree()
    {
        var document = HtmlDocument(out var body);
        var first = document.CreateElement("p");
        var last = document.CreateElement("p");
        var startText = document.CreateTextNode("hello");
        var endText = document.CreateTextNode("world");
        first.AppendChild(startText);
        last.AppendChild(endText);
        body.AppendChild(first);
        body.AppendChild(document.CreateElement("hr"));
        body.AppendChild(last);
        using var range = new DomRange(body);
        range.SetStart(startText, 2);
        range.SetEnd(endText, 3);

        var clone = range.CloneContents();

        Assert.Equal(new[] { "p", "hr", "p" }, clone.ChildNodes.Cast<DomElement>().Select(element => element.TagName));
        Assert.Equal("llowor", clone.TextContent);
        Assert.Equal("helloworld", body.TextContent);
        Assert.Same(startText, range.StartContainer);
        Assert.Same(endText, range.EndContainer);
        Assert.Equal(3, body.ChildNodes.Count);
    }

    private static DomDocument HtmlDocument(out DomElement body)
    {
        var document = new DomDocument();
        var html = document.CreateElement("html");
        body = document.CreateElement("body");
        document.AppendChild(html);
        html.AppendChild(body);
        return document;
    }

    [Fact(Timeout = 600000)]
    public void SetStart_And_SetEnd_Expose_The_Boundary_Points()
    {
        var document = HtmlDocument(out var body);
        var a = document.CreateElement("a");
        var b = document.CreateElement("b");
        body.AppendChild(a);
        body.AppendChild(b);

        using var range = new DomRange(body);
        range.SetStart(body, 0);
        range.SetEnd(body, 2);

        Assert.Same(body, range.StartContainer);
        Assert.Equal(0, range.StartOffset);
        Assert.Same(body, range.EndContainer);
        Assert.Equal(2, range.EndOffset);
        Assert.False(range.Collapsed);
    }

    [Fact(Timeout = 600000)]
    public void SetStart_After_End_Collapses_Onto_The_New_Start()
    {
        var document = HtmlDocument(out var body);
        var span = document.CreateElement("span");
        body.AppendChild(span);

        using var range = new DomRange(body);
        // Default end is (body, 0); a start after it collapses the range.
        range.SetStart(body, 1);

        Assert.Same(body, range.StartContainer);
        Assert.Equal(1, range.StartOffset);
        Assert.Same(body, range.EndContainer);
        Assert.Equal(1, range.EndOffset);
        Assert.True(range.Collapsed);
    }

    [Fact(Timeout = 600000)]
    public void SetEnd_Before_Start_Collapses_Onto_The_New_End()
    {
        var document = HtmlDocument(out var body);
        body.AppendChild(document.CreateElement("a"));
        body.AppendChild(document.CreateElement("b"));

        using var range = new DomRange(body);
        range.SetStart(body, 2);
        range.SetEnd(body, 1); // before start -> collapses onto (body, 1)

        Assert.Equal(1, range.StartOffset);
        Assert.Equal(1, range.EndOffset);
        Assert.True(range.Collapsed);
    }

    [Fact(Timeout = 600000)]
    public void Removing_A_Subtree_Adjusts_Boundaries_Per_The_Range_Removing_Steps()
    {
        var document = HtmlDocument(out var body);
        var section = document.CreateElement("section");
        var text = document.CreateTextNode("value");
        var aside = document.CreateElement("aside");
        body.AppendChild(section);
        section.AppendChild(text);
        body.AppendChild(aside);

        using var range = new DomRange(body);
        range.SetStart(text, 2); // start inside the subtree to be removed
        range.SetEnd(body, 1);   // end after section

        body.RemoveChild(section);

        // Start (inside removed subtree) moves to (parent, index); end (in parent,
        // offset past the removed index) decrements. Both land at (body, 0).
        Assert.Same(body, range.StartContainer);
        Assert.Equal(0, range.StartOffset);
        Assert.Same(body, range.EndContainer);
        Assert.Equal(0, range.EndOffset);
        Assert.True(range.Collapsed);
    }

    [Fact(Timeout = 600000)]
    public void Removing_An_Earlier_Sibling_Decrements_A_Following_Offset()
    {
        var document = HtmlDocument(out var body);
        var first = document.CreateElement("i");
        var second = document.CreateElement("j");
        body.AppendChild(first);
        body.AppendChild(second);

        using var range = new DomRange(body);
        range.SetStart(body, 1);
        range.SetEnd(body, 2);

        body.RemoveChild(first); // index 0 removed; offsets past it shift down

        Assert.Equal(0, range.StartOffset);
        Assert.Equal(1, range.EndOffset);
    }

    // ---- Selection helpers ----------------------------------------------------

    [Fact(Timeout = 600000)]
    public void SelectNode_Sets_Boundaries_Around_The_Node()
    {
        var document = HtmlDocument(out var body);
        var a = document.CreateElement("a");
        var b = document.CreateElement("b");
        body.AppendChild(a);
        body.AppendChild(b);

        using var range = new DomRange(body);
        range.SelectNode(b);

        Assert.Same(body, range.StartContainer);
        Assert.Equal(1, range.StartOffset);
        Assert.Same(body, range.EndContainer);
        Assert.Equal(2, range.EndOffset);
    }

    [Fact(Timeout = 600000)]
    public void SelectNodeContents_Spans_All_Children()
    {
        var document = HtmlDocument(out var body);
        body.AppendChild(document.CreateElement("a"));
        body.AppendChild(document.CreateElement("b"));

        using var range = new DomRange(body);
        range.SelectNodeContents(body);

        Assert.Same(body, range.StartContainer);
        Assert.Equal(0, range.StartOffset);
        Assert.Equal(2, range.EndOffset);
    }

    [Fact(Timeout = 600000)]
    public void CommonAncestorContainer_Is_The_Deepest_Shared_Ancestor()
    {
        var document = HtmlDocument(out var body);
        var section = document.CreateElement("section");
        var a = document.CreateElement("a");
        var b = document.CreateElement("b");
        body.AppendChild(section);
        section.AppendChild(a);
        section.AppendChild(b);

        using var range = new DomRange(body);
        range.SetStart(a, 0);
        range.SetEnd(b, 0);

        Assert.Same(section, range.CommonAncestorContainer);
    }

    // ---- deleteContents -------------------------------------------------------

    [Fact(Timeout = 600000)]
    public void DeleteContents_Within_One_Text_Node_Removes_The_Substring()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("Hello world");
        body.AppendChild(text);

        using var range = new DomRange(body);
        range.SetStart(text, 5); // after "Hello"
        range.SetEnd(text, 11);  // end of " world"
        range.DeleteContents();

        Assert.Equal("Hello", text.Data);
        Assert.True(range.Collapsed);
        Assert.Same(text, range.StartContainer);
        Assert.Equal(5, range.StartOffset);
    }

    [Fact(Timeout = 600000)]
    public void DeleteContents_Removes_Whole_And_Trims_Partial_Text_Across_Nodes()
    {
        var document = HtmlDocument(out var body);
        var t1 = document.CreateTextNode("aaaa");
        var mid = document.CreateElement("span");
        var t3 = document.CreateTextNode("bbbb");
        body.AppendChild(t1);
        body.AppendChild(mid);
        body.AppendChild(t3);

        using var range = new DomRange(body);
        range.SetStart(t1, 2);
        range.SetEnd(t3, 2);
        range.DeleteContents();

        Assert.Equal("aa", t1.Data);
        Assert.Equal("bb", t3.Data);
        Assert.Null(mid.ParentNode); // fully-contained middle element removed
        Assert.Equal(2, body.ChildNodes.Count);
        Assert.True(range.Collapsed);
    }

    // ---- extractContents ------------------------------------------------------

    [Fact(Timeout = 600000)]
    public void ExtractContents_Within_One_Text_Node_Returns_The_Substring()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("Hello world");
        body.AppendChild(text);

        using var range = new DomRange(body);
        range.SetStart(text, 0);
        range.SetEnd(text, 5);
        var fragment = range.ExtractContents();

        Assert.Equal(" world", text.Data);
        Assert.Single(fragment.ChildNodes);
        Assert.Equal("Hello", ((DomText)fragment.ChildNodes[0]).Data);
        Assert.True(range.Collapsed);
    }

    [Fact(Timeout = 600000)]
    public void ExtractContents_Splits_Partial_Boundaries_And_Moves_Whole_Nodes()
    {
        var document = HtmlDocument(out var body);
        var p1 = document.CreateElement("p");
        var p1Text = document.CreateTextNode("hello");
        p1.AppendChild(p1Text);
        var mid = document.CreateElement("hr");
        var p2 = document.CreateElement("p");
        var p2Text = document.CreateTextNode("world");
        p2.AppendChild(p2Text);
        body.AppendChild(p1);
        body.AppendChild(mid);
        body.AppendChild(p2);

        using var range = new DomRange(body);
        range.SetStart(p1Text, 2); // "he|llo"
        range.SetEnd(p2Text, 3);   // "wor|ld"
        var fragment = range.ExtractContents();

        // Original tree keeps the un-selected remainders.
        Assert.Equal("he", p1Text.Data);
        Assert.Equal("ld", p2Text.Data);
        Assert.Equal(2, body.ChildNodes.Count); // p1, p2 remain; <hr> moved out

        // Fragment holds: <p>llo</p>, <hr>, <p>wor</p>.
        Assert.Equal(3, fragment.ChildNodes.Count);
        var fp1 = Assert.IsType<DomElement>(fragment.ChildNodes[0]);
        Assert.Equal("llo", ((DomText)fp1.ChildNodes[0]).Data);
        // The fully-contained <hr> is moved (not cloned) into the fragment.
        Assert.Same(mid, fragment.ChildNodes[1]);
        Assert.Same(fragment, mid.ParentNode);
        var fp2 = Assert.IsType<DomElement>(fragment.ChildNodes[2]);
        Assert.Equal("wor", ((DomText)fp2.ChildNodes[0]).Data);

        // Extracted clones are distinct from the originals left in the tree.
        Assert.NotSame(p1, fp1);
        Assert.NotSame(p2, fp2);
        Assert.True(range.Collapsed);
    }

    // ---- cloneContents --------------------------------------------------------

    [Fact(Timeout = 600000)]
    public void CloneContents_Copies_Without_Mutating_The_Tree()
    {
        var document = HtmlDocument(out var body);
        var p = document.CreateElement("p");
        var text = document.CreateTextNode("abcdef");
        p.AppendChild(text);
        body.AppendChild(p);

        using var range = new DomRange(body);
        range.SetStart(text, 1);
        range.SetEnd(text, 4);
        var fragment = range.CloneContents();

        // Source untouched.
        Assert.Equal("abcdef", text.Data);
        Assert.False(range.Collapsed);
        // Clone holds "bcd".
        Assert.Single(fragment.ChildNodes);
        Assert.Equal("bcd", ((DomText)fragment.ChildNodes[0]).Data);
    }

    // ---- insertNode -----------------------------------------------------------

    [Fact(Timeout = 600000)]
    public void InsertNode_At_Element_Offset_Places_Node_And_Extends_Collapsed_Range()
    {
        var document = HtmlDocument(out var body);
        var a = document.CreateElement("a");
        var b = document.CreateElement("b");
        body.AppendChild(a);
        body.AppendChild(b);

        using var range = new DomRange(body);
        range.SetStart(body, 1); // between a and b (collapsed)
        range.SetEnd(body, 1);

        var inserted = document.CreateElement("span");
        range.InsertNode(inserted);

        Assert.Equal(3, body.ChildNodes.Count);
        Assert.Same(inserted, body.ChildNodes[1]); // a, span, b
        // Collapsed range's end extends to include the inserted node.
        Assert.Same(body, range.EndContainer);
        Assert.Equal(2, range.EndOffset);
    }

    [Fact(Timeout = 600000)]
    public void InsertNode_Inside_Text_Splits_The_Text_Node()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("abcd");
        body.AppendChild(text);

        using var range = new DomRange(body);
        range.SetStart(text, 2);
        range.SetEnd(text, 2);

        var inserted = document.CreateElement("img");
        range.InsertNode(inserted);

        // "abcd" split into "ab" + inserted + "cd".
        Assert.Equal(3, body.ChildNodes.Count);
        Assert.Equal("ab", ((DomText)body.ChildNodes[0]).Data);
        Assert.Same(inserted, body.ChildNodes[1]);
        Assert.Equal("cd", ((DomText)body.ChildNodes[2]).Data);
    }

    [Fact(Timeout = 600000)]
    public void InsertNode_Rejects_A_Comment_Start_Container()
    {
        var document = HtmlDocument(out var body);
        var comment = document.CreateComment("note");
        body.AppendChild(comment);

        using var range = new DomRange(body);
        range.SetStart(comment, 0);
        range.SetEnd(comment, 0);

        Assert.Throws<DomException>(() => range.InsertNode(document.CreateElement("span")));
    }

    // ---- surroundContents -----------------------------------------------------

    [Fact(Timeout = 600000)]
    public void SurroundContents_Wraps_The_Selected_Content()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("abcdef");
        body.AppendChild(text);

        using var range = new DomRange(body);
        range.SetStart(text, 1);
        range.SetEnd(text, 4);

        var wrapper = document.CreateElement("em");
        range.SurroundContents(wrapper);

        // "a" + <em>bcd</em> + "ef"
        Assert.Equal(3, body.ChildNodes.Count);
        Assert.Equal("a", ((DomText)body.ChildNodes[0]).Data);
        var em = Assert.IsType<DomElement>(body.ChildNodes[1]);
        Assert.Same(wrapper, em);
        Assert.Equal("bcd", ((DomText)em.ChildNodes[0]).Data);
        Assert.Equal("ef", ((DomText)body.ChildNodes[2]).Data);
    }

    [Fact(Timeout = 600000)]
    public void SurroundContents_Throws_When_A_Non_Text_Node_Is_Partially_Selected()
    {
        var document = HtmlDocument(out var body);
        var p = document.CreateElement("p");
        var inner = document.CreateElement("span");
        p.AppendChild(inner);
        var outside = document.CreateElement("b");
        body.AppendChild(p);
        body.AppendChild(outside);

        using var range = new DomRange(body);
        range.SetStart(inner, 0);  // start deep inside <p>
        range.SetEnd(body, 2);     // end after <p> — <p> is partially selected
        Assert.Throws<DomException>(() => range.SurroundContents(document.CreateElement("em")));
    }

    [Fact(Timeout = 600000)]
    public void SurroundContents_Throws_When_A_Comment_Boundary_Is_Partially_Selected()
    {
        // A Comment is a non-Text node; a range that starts inside one and ends elsewhere
        // partially selects it and cannot be surrounded (Acid3 test 11 semantics).
        var document = HtmlDocument(out var body);
        var comment = document.CreateComment("hello");
        var after = document.CreateElement("b");
        body.AppendChild(comment);
        body.AppendChild(after);

        using var range = new DomRange(body);
        range.SetStart(comment, 2); // inside the comment's data
        range.SetEnd(body, 2);      // after <b>
        Assert.Throws<DomException>(() => range.SurroundContents(document.CreateElement("em")));
    }

    // ---- Node-factory seams ---------------------------------------------------

    private sealed class RecordingRange(DomNode root) : DomRange(root, trackMutations: true)
    {
        public int FragmentsCreated { get; private set; }
        public int Clones { get; private set; }

        protected override DomNode CreateResultFragment()
        {
            FragmentsCreated++;
            return base.CreateResultFragment();
        }

        protected override DomNode CloneForRange(DomNode node, bool deep)
        {
            Clones++;
            return base.CloneForRange(node, deep);
        }

        protected override DomRange CreateSubRange(DomNode root) => new RecordingRange(root);
    }

    [Fact(Timeout = 600000)]
    public void Content_Operations_Route_Node_Creation_Through_The_Overridable_Seams()
    {
        var document = HtmlDocument(out var body);
        var p = document.CreateElement("p");
        p.AppendChild(document.CreateTextNode("abcdef"));
        body.AppendChild(p);

        using var range = new RecordingRange(body);
        range.SetStart(p.FirstChild!, 1);
        range.SetEnd(p.FirstChild!, 4);
        var fragment = range.CloneContents();

        Assert.Equal("bcd", ((DomText)fragment.ChildNodes[0]).Data);
        Assert.Equal(1, range.FragmentsCreated); // the result fragment came from the seam
        Assert.True(range.Clones > 0);           // the character-data clone came from the seam
    }

    // ---- Non-tracking construction + host-driven removal ----------------------

    private sealed class UntrackedRange(DomNode root) : DomRange(root, trackMutations: false);

    [Fact(Timeout = 600000)]
    public void Non_Tracking_Range_Does_Not_Self_Adjust_But_Honors_NotifyNodeRemoved()
    {
        var document = HtmlDocument(out var body);
        var first = document.CreateElement("i");
        var second = document.CreateElement("j");
        body.AppendChild(first);
        body.AppendChild(second);

        using var range = new UntrackedRange(body);
        range.SetStart(body, 1);
        range.SetEnd(body, 2);

        body.RemoveChild(first); // index 0 removed — a tracking range would auto-decrement
        Assert.Equal(1, range.StartOffset); // untracked: unchanged by the raw removal
        Assert.Equal(2, range.EndOffset);

        // Host drives the DOM "removing steps" explicitly.
        range.NotifyNodeRemoved(body, first, 0);
        Assert.Equal(0, range.StartOffset);
        Assert.Equal(1, range.EndOffset);
    }

    /// <summary>
    /// A host that moves nodes itself can let the end of a range come in front of its start. Nothing is between
    /// the two then, so no node leaves the tree.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void A_Range_Whose_End_Comes_First_Takes_No_Node()
    {
        foreach (var operation in new Action<DomRange>[] { range => range.DeleteContents(), range => range.ExtractContents(), range => range.CloneContents() })
        {
            var document = HtmlDocument(out var body);
            foreach (var name in new[] { "a", "b", "c", "d" })
            {
                body.AppendChild(document.CreateElement(name));
                body.LastChild!.AppendChild(document.CreateElement("i"));
                body.LastChild.AppendChild(document.CreateElement("j"));
            }

            using var range = new UntrackedRange(body);
            range.SetStart(body.ChildNodes[1], 1);
            range.SetEnd(body.ChildNodes[2], 1);
            body.AppendChild(body.ChildNodes[1]);
            var nodes = body.Descendants().ToArray();

            operation(range);

            Assert.Equal(nodes, body.Descendants());
        }
    }

    /// <summary>A doctype has no place in a fragment, so the operation is refused before anything is moved.</summary>
    [Fact(Timeout = 600000)]
    public void A_Doctype_Is_Not_Extracted()
    {
        var document = HtmlDocument(out _);
        document.InsertBefore(document.CreateDocumentType("html"), document.FirstChild);
        document.InsertBefore(document.CreateComment("a"), document.FirstChild);
        var children = document.ChildNodes.ToArray();
        using var range = new DomRange(document);
        range.SelectNodeContents(document);

        Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => range.ExtractContents()).Name);
        Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => range.CloneContents()).Name);
        Assert.Equal(children, document.ChildNodes);
    }

    // ---- Against the definitions of the Standard ------------------------------

    // A tree of a few nodes, the same for the same seed.
    private static DomElement RandomTree(int seed)
    {
        var random = new Random(seed);
        HtmlDocument(out var body);
        Grow(body, 0);
        return body;

        void Grow(DomNode parent, int depth)
        {
            for (var i = random.Next(depth == 0 ? 1 : 0, 5 - depth); i > 0; i--)
            {
                parent.AppendChild(random.Next(5) switch
                {
                    0 or 1 => parent.OwnerDocument.CreateTextNode("abcdef"[..random.Next(4)]),
                    2 => parent.OwnerDocument.CreateComment("xyz"[..random.Next(3)]),
                    _ => parent.OwnerDocument.CreateElement("e" + random.Next(9)),
                });
                if (parent.LastChild is DomElement element)
                    Grow(element, depth + 1);
            }
        }
    }

    private static int Length(DomNode node) => node is DomCharacterData data ? data.Length : node.ChildNodes.Count;

    // All boundary points in a node, in their order: that in which its markup is read.
    private static IEnumerable<(DomNode Container, int Offset)> BoundaryPoints(DomNode node)
    {
        for (var offset = 0; offset <= Length(node); offset++)
        {
            yield return (node, offset);
            if (node is not DomCharacterData && offset < Length(node))
            {
                foreach (var point in BoundaryPoints(node.ChildNodes[offset]))
                    yield return point;
            }
        }
    }

    private static string? Data(DomNode node) => (node as DomCharacterData)?.Data ?? "";

    // The nodes as markup. The function gives what to write of character data, and null for a node to leave out.
    private static string Write(DomNode node, Func<DomNode, string?> data) => data(node) is not { } written ? "" : node switch
    {
        DomText => $"'{written}'",
        DomComment => $"{{{written}}}",
        _ => $"<{(node as DomElement)?.TagName}>{string.Concat(node.ChildNodes.Select(child => Write(child, data)))}</>",
    };

    /// <summary>
    /// The operations for random ranges, against what the Standard says a range contains and contains partially
    /// (DOM §5.2 to §5.5), worked out here from the place that each point has among all of them.
    /// </summary>
    [Fact(Timeout = 600000)]
    public void Operations_Do_What_The_Definitions_Say()
    {
        for (var seed = 0; seed < 3000; seed++)
        {
            var random = new Random(-seed);
            var body = RandomTree(seed);
            var nodes = body.InclusiveDescendants().ToList();
            var points = BoundaryPoints(body).ToList();
            var (from, to) = (random.Next(points.Count), random.Next(points.Count));
            Assert.Equal(from.CompareTo(to),
                DomRange.CompareBoundaryPoints(points[from].Container, points[from].Offset, points[to].Container, points[to].Offset));
            if (from > to)
                (from, to) = (to, from);

            var ((start, startOffset), (end, endOffset)) = (points[from], points[to]);
            bool IsContained(DomNode node) => points.IndexOf((node, 0)) > from && points.IndexOf((node, Length(node))) < to;
            bool GoesWith(DomNode node) => node.InclusiveAncestors().Any(IsContained);
            bool IsPartial(DomNode node) => node.Contains(start) != node.Contains(end);

            // What the range has of the data of a node, and what it leaves there.
            var common = start.CommonAncestorWith(end)!;
            int First(DomNode node) => ReferenceEquals(node, start) ? startOffset : 0;
            int Last(DomNode node) => ReferenceEquals(node, end) ? endOffset : Data(node)!.Length;
            string? Taken(DomNode node) =>
                GoesWith(node) || ReferenceEquals(node, common) && node is DomElement ? Data(node)
                : IsPartial(node) || node.Contains(start) && node.Contains(end) ? node is DomCharacterData ? Data(node)![First(node)..Last(node)] : ""
                : null;
            string? Left(DomNode node) =>
                GoesWith(node) ? null
                : node is DomCharacterData && (IsPartial(node) || ReferenceEquals(node, common)) ? Data(node)!.Remove(First(node), Last(node) - First(node))
                : Data(node);

            var taken = from == to ? "" : common is DomCharacterData ? Write(common, Taken) : string.Concat(common.ChildNodes.Select(child => Write(child, Taken)));
            var left = from == to ? Write(body, Data) : Write(body, Left);
            var (place, offset) = from == to || start.Contains(end) ? (start, startOffset)
                : (common, common.ChildNodes.ToList().FindIndex(child => child.Contains(start)) + 1);
            var isSurroundable = !nodes.Exists(node => node is not DomText && IsPartial(node));

            foreach (var operation in new[] { "clone", "extract", "delete", "surround" })
            {
                // The same tree again, with a node at each place that the first one has one at.
                var tree = RandomTree(seed);
                var same = tree.InclusiveDescendants().ToList();
                using var range = new DomRange(tree);
                range.SetStart(same[nodes.IndexOf(start)], startOffset);
                range.SetEnd(same[nodes.IndexOf(end)], endOffset);

                var newParent = tree.OwnerDocument.CreateElement("s");
                if (operation == "surround" && (!isSurroundable || start is DomComment))
                {
                    if (!isSurroundable)
                        Assert.Equal("InvalidStateError", Assert.Throws<DomException>(() => range.SurroundContents(newParent)).Name);
                    continue;
                }

                DomNode? result = null;
                switch (operation)
                {
                    case "clone": result = range.CloneContents(); break;
                    case "extract": result = range.ExtractContents(); break;
                    case "delete": range.DeleteContents(); break;
                    case "surround": range.SurroundContents(result = newParent); break;
                }

                if (result is not null)
                    Assert.Equal((seed, operation, taken), (seed, operation, string.Concat(result.ChildNodes.Select(child => Write(child, Data)))));
                if (operation == "clone")
                    Assert.Equal((seed, Write(body, Data)), (seed, Write(tree, Data)));
                if (operation is not ("extract" or "delete"))
                    continue;

                // What stays is not copied, and what goes is neither when it is contained.
                Assert.Equal((seed, left), (seed, Write(tree, Data)));
                Assert.All(same.Zip(nodes), pair => Assert.Equal(!GoesWith(pair.Second), tree.Contains(pair.First)));
                Assert.All(same.Zip(nodes), pair => Assert.True(!GoesWith(pair.Second) || operation == "delete" || result!.Contains(pair.First)));
                Assert.Equal((same[nodes.IndexOf(place)], offset, true), (range.StartContainer, range.StartOffset, range.Collapsed));
            }
        }
    }

    /// <summary>
    /// Whether a node is selected used to be asked of all nodes in the common ancestor of the boundaries, so taking
    /// one paragraph out of a long page took as long as going through the page several times.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("delete")]
    [InlineData("extract")]
    [InlineData("clone")]
    [InlineData("surround")]
    public void An_Operation_Leaves_Alone_What_Is_Not_Selected(string operation)
    {
        Allocated(3);
        Assert.InRange(Allocated(5000), 0, 20_000);

        // For one of the paragraphs of a page.
        long Allocated(int paragraphs)
        {
            var document = HtmlDocument(out var body);
            for (var i = 0; i < paragraphs; i++)
            {
                body.AppendChild(document.CreateElement("p"));
                body.LastChild!.AppendChild(document.CreateTextNode("a"));
            }

            using var range = new DomRange(body);
            range.SetStart(body, paragraphs / 2);
            range.SetEnd(body, paragraphs / 2 + 1);
            var before = GC.GetAllocatedBytesForCurrentThread();
            switch (operation)
            {
                case "delete": range.DeleteContents(); break;
                case "extract": range.ExtractContents(); break;
                case "clone": range.CloneContents(); break;
                case "surround": range.SurroundContents(document.CreateElement("div")); break;
            }

            return GC.GetAllocatedBytesForCurrentThread() - before;
        }
    }

    // ---- Host element-fragment (no DocumentFragment "append moves children" semantics) --------

    // A range whose result fragment is a plain element rather than a DocumentFragment — as the
    // HtmlBridge uses (its fragment is a "#document-fragment" element). Exercises the code path
    // that must move a sub-range fragment's children individually instead of appending the
    // fragment node itself (which for an element would nest a wrapper).
    private sealed class ElementFragmentRange(DomNode root) : DomRange(root, trackMutations: true)
    {
        protected override DomNode CreateResultFragment() => Root.OwnerDocument.CreateElement("x");
        protected override DomRange CreateSubRange(DomNode root) => new ElementFragmentRange(root);
    }

    [Fact(Timeout = 600000)]
    public void Content_Operations_Move_Children_Into_A_Host_Element_Fragment()
    {
        var document = HtmlDocument(out var body);
        var p1 = document.CreateElement("p");
        var p1Text = document.CreateTextNode("hello");
        p1.AppendChild(p1Text);
        var mid = document.CreateElement("hr");
        var p2 = document.CreateElement("p");
        p2.AppendChild(document.CreateTextNode("world"));
        body.AppendChild(p1);
        body.AppendChild(mid);
        body.AppendChild(p2);

        using var range = new ElementFragmentRange(body);
        range.SetStart(p1Text, 2);
        range.SetEnd(p2.FirstChild!, 3);
        var fragment = range.ExtractContents();

        Assert.Equal("x", ((DomElement)fragment).TagName); // host element fragment, not a DocumentFragment
        Assert.Equal(3, fragment.ChildNodes.Count);
        var fp1 = Assert.IsType<DomElement>(fragment.ChildNodes[0]);
        // The partial clone must hold the moved child text directly — not a nested fragment wrapper.
        Assert.Equal("llo", ((DomText)fp1.ChildNodes[0]).Data);
        var fp2 = Assert.IsType<DomElement>(fragment.ChildNodes[2]);
        Assert.Equal("wor", ((DomText)fp2.ChildNodes[0]).Data);
    }

    // ---- insertNode split boundary adjustment ---------------------------------

    [Fact(Timeout = 600000)]
    public void InsertNode_In_Text_Keeps_Start_And_Moves_End_Into_The_Split_Node()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("12345");
        body.AppendChild(text);

        using var range = new DomRange(body);
        range.SetStart(text, 2);
        range.SetEnd(text, 3); // selects "3"

        range.InsertNode(document.CreateElement("ins"));

        // body: "12", <ins>, "345". Per the split's live-range steps, the start stays in the
        // original (now "12") node and the end follows the split into the new "345" node.
        Assert.Equal("12", text.Data);
        Assert.Same(text, range.StartContainer);
        Assert.Equal(2, range.StartOffset);
        Assert.Equal("345", ((DomText)range.EndContainer).Data);
        Assert.Equal(1, range.EndOffset);
    }

    // ---- Stringifier (DOM Standard §4.5 Range.toString()) ---------------------

    [Fact(Timeout = 600000)]
    public void ToString_Within_One_Text_Node_Returns_The_Selected_Substring()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("hello world");
        body.AppendChild(text);

        using var range = new DomRange(body);
        range.SetStart(text, 2);
        range.SetEnd(text, 7);

        Assert.Equal("llo w", range.ToString());
    }

    [Fact(Timeout = 600000)]
    public void ToString_Over_Element_Contents_Concatenates_Contained_Text()
    {
        var document = HtmlDocument(out var body);
        var s1 = document.CreateElement("span");
        s1.AppendChild(document.CreateTextNode("hello"));
        var s2 = document.CreateElement("span");
        s2.AppendChild(document.CreateTextNode("world"));
        body.AppendChild(s1);
        body.AppendChild(s2);

        using var range = new DomRange(body);
        range.SelectNodeContents(body);

        Assert.Equal("helloworld", range.ToString());
    }

    [Fact(Timeout = 600000)]
    public void ToString_Across_Text_Nodes_Includes_Start_Tail_Contained_And_End_Head()
    {
        // p1 "hello" / <hr> / p2 "world"; range from "he|llo" to "wor|ld".
        var document = HtmlDocument(out var body);
        var p1 = document.CreateElement("p");
        var p1Text = document.CreateTextNode("hello");
        p1.AppendChild(p1Text);
        var mid = document.CreateElement("b");
        mid.AppendChild(document.CreateTextNode("MID"));
        var p2 = document.CreateElement("p");
        var p2Text = document.CreateTextNode("world");
        p2.AppendChild(p2Text);
        body.AppendChild(p1);
        body.AppendChild(mid);
        body.AppendChild(p2);

        using var range = new DomRange(body);
        range.SetStart(p1Text, 2); // start-node tail: "llo"
        range.SetEnd(p2Text, 3);   // end-node head: "wor"

        // "llo" (start tail) + "MID" (fully-contained text) + "wor" (end head).
        Assert.Equal("lloMIDwor", range.ToString());
    }

    [Fact(Timeout = 600000)]
    public void ToString_Stops_At_Element_Offsets_Inside_Different_Branches()
    {
        var document = HtmlDocument(out var body);
        var first = document.CreateElement("p");
        first.AppendChild(document.CreateTextNode("before"));
        var middle = document.CreateElement("b");
        middle.AppendChild(document.CreateTextNode("middle"));
        var last = document.CreateElement("p");
        last.AppendChild(document.CreateTextNode("head"));
        last.AppendChild(document.CreateTextNode("after"));
        body.AppendChild(first);
        body.AppendChild(middle);
        body.AppendChild(last);

        using var range = new DomRange(body);
        range.SetStart(first, 1);
        range.SetEnd(last, 1);

        Assert.Equal("middlehead", range.ToString());
    }

    [Fact(Timeout = 600000)]
    public void ToString_Walks_Distinct_Siblings_That_Compare_Equal_After_Their_Indexes_Shift()
    {
        var document = HtmlDocument(out var body);
        var first = new EqualElement(document);
        var second = new EqualElement(document);
        second.AppendChild(document.CreateTextNode("selected"));
        var after = document.CreateComment("boundary");
        body.AppendChild(first);
        body.AppendChild(second);
        body.AppendChild(after);
        body.InsertBefore(document.CreateElement("aside"), first);

        Assert.Same(after, second.NextSibling);

        using var range = new DomRange(body);
        range.SetStart(body, 2);
        range.SetEnd(body, 3);

        Assert.Equal("selected", range.ToString());
    }

    private sealed class EqualElement(DomDocument document)
        : DomElement(document, DomName.CreateLocal(DomNamespaces.Html, "p"), DomNodeType.Element)
    {
        public override bool Equals(object? obj) => obj is EqualElement;

        public override int GetHashCode() => 0;
    }

    [Fact(Timeout = 600000)]
    public void ToString_Ignores_Non_Text_And_Partially_Contained_Nodes()
    {
        // A Comment is not a Text node, so a range within it stringifies to empty (per spec).
        var document = HtmlDocument(out var body);
        var comment = document.CreateComment("ABCDEFGHIJ");
        body.AppendChild(comment);

        using var range = new DomRange(body);
        range.SetStart(comment, 3);
        range.SetEnd(comment, 7);

        Assert.Equal(string.Empty, range.ToString());
    }

    [Fact(Timeout = 600000)]
    public void ToString_Of_Collapsed_Range_Is_Empty()
    {
        var document = HtmlDocument(out var body);
        var text = document.CreateTextNode("hello");
        body.AppendChild(text);

        using var range = new DomRange(body);
        range.SetStart(text, 2);
        range.SetEnd(text, 2);

        Assert.Equal(string.Empty, range.ToString());
    }
}
