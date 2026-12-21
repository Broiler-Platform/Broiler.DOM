using System.Runtime.CompilerServices;

namespace Broiler.Dom.Tests;

public sealed class DomKernelTests
{
    [Fact(Timeout = 600000)]
    public void Document_Builds_A_Typed_Tree_With_ReadOnly_Children()
    {
        var document = new DomDocument();
        var doctype = document.CreateDocumentType("html");
        var html = document.CreateElement("html");
        var body = document.CreateElement("body");

        document.AppendChild(doctype);
        document.AppendChild(html);
        html.AppendChild(body);

        Assert.Same(document, html.OwnerDocument);
        Assert.Same(document, html.ParentNode);
        Assert.Same(html, body.ParentNode);
        Assert.Same(html, document.DocumentElement);
        Assert.Same(body, document.Body);
        Assert.True(body.IsConnected);
        Assert.IsAssignableFrom<IReadOnlyList<DomNode>>(html.ChildNodes);
        Assert.False(html.ChildNodes is List<DomNode>);
    }

    [Fact(Timeout = 600000)]
    public void Document_Rejects_Invalid_Hierarchy()
    {
        var document = new DomDocument();
        document.AppendChild(document.CreateElement("html"));

        var secondRoot = Assert.Throws<DomException>(
            () => document.AppendChild(document.CreateElement("svg")));
        var textChild = Assert.Throws<DomException>(
            () => document.AppendChild(document.CreateTextNode("nope")));

        Assert.Equal("HierarchyRequestError", secondRoot.Name);
        Assert.Equal("HierarchyRequestError", textChild.Name);
    }

    [Fact(Timeout = 600000)]
    public void InsertBefore_And_RemoveChild_Maintain_Sibling_Invariants()
    {
        var document = CreateHtmlDocument(out var body);
        var first = document.CreateElement("p");
        var second = document.CreateElement("p");
        var middle = document.CreateElement("span");

        body.AppendChild(first);
        body.AppendChild(second);
        body.InsertBefore(middle, second);

        Assert.Equal([first, middle, second], body.ChildNodes);
        Assert.Same(first, middle.PreviousSibling);
        Assert.Same(second, middle.NextSibling);

        body.RemoveChild(middle);

        Assert.Null(middle.ParentNode);
        Assert.Same(second, first.NextSibling);
        Assert.Same(first, second.PreviousSibling);
    }

    [Fact(Timeout = 600000)]
    public void DocumentFragment_Is_Unpacked_And_Emptied()
    {
        var document = CreateHtmlDocument(out var body);
        var fragment = document.CreateDocumentFragment();
        var first = document.CreateElement("span");
        var second = document.CreateTextNode("tail");
        fragment.AppendChild(first);
        fragment.AppendChild(second);

        body.AppendChild(fragment);

        Assert.Empty(fragment.ChildNodes);
        Assert.Equal([first, second], body.ChildNodes);
        Assert.Same(body, first.ParentNode);
        Assert.Same(body, second.ParentNode);
    }

    [Fact(Timeout = 600000)]
    public void Moving_A_Node_Never_Duplicates_It()
    {
        var document = CreateHtmlDocument(out var body);
        var left = document.CreateElement("section");
        var right = document.CreateElement("section");
        var child = document.CreateElement("span");
        body.AppendChild(left);
        body.AppendChild(right);
        left.AppendChild(child);

        right.AppendChild(child);

        Assert.Empty(left.ChildNodes);
        Assert.Equal([child], right.ChildNodes);
        Assert.Same(right, child.ParentNode);
    }

    [Fact(Timeout = 600000)]
    public void CrossDocument_Insert_Adopts_The_Whole_Subtree()
    {
        var source = CreateHtmlDocument(out var sourceBody);
        var target = CreateHtmlDocument(out var targetBody);
        var section = source.CreateElement("section");
        var child = source.CreateElement("span");
        section.AppendChild(child);
        sourceBody.AppendChild(section);

        targetBody.AppendChild(section);

        Assert.Same(target, section.OwnerDocument);
        Assert.Same(target, child.OwnerDocument);
        Assert.Empty(sourceBody.ChildNodes);
        Assert.Same(targetBody, section.ParentNode);
    }

    [Fact(Timeout = 600000)]
    public void ImportNode_Creates_Independent_Deep_Copy()
    {
        var source = CreateHtmlDocument(out var sourceBody);
        var target = CreateHtmlDocument(out _);
        var section = source.CreateElement("section");
        section.Id = "source";
        section.AppendChild(source.CreateTextNode("hello"));
        sourceBody.AppendChild(section);

        var imported = Assert.IsType<DomElement>(target.ImportNode(section, deep: true));
        imported.Id = "copy";

        Assert.Same(target, imported.OwnerDocument);
        Assert.Equal("copy", imported.Id);
        Assert.Equal("source", section.Id);
        Assert.Equal("hello", Assert.IsType<DomText>(imported.FirstChild).Data);
    }

    [Fact(Timeout = 600000)]
    public void Attributes_Are_Reflected_And_Namespace_Aware()
    {
        var document = new DomDocument();
        var element = document.CreateElementNS(DomNamespaces.Svg, "svg:use");

        element.Id = "icon";
        element.ClassName = "glyph";
        element.SetAttributeNS("http://www.w3.org/1999/xlink", "xlink:href", "#shape");

        Assert.Equal("icon", element.GetAttribute("id"));
        Assert.Equal("glyph", element.GetAttribute("class"));
        Assert.Equal("#shape", element.GetAttributeNS("http://www.w3.org/1999/xlink", "href"));
        Assert.Equal("svg", element.Prefix);
        Assert.Equal("use", element.LocalName);
        Assert.Equal(DomNamespaces.Svg, element.NamespaceUri);
        Assert.Throws<DomException>(() => document.CreateElementNS(null, "svg:use"));
    }

    [Fact(Timeout = 600000)]
    public void SetAttribute_Prefixed_Name_Stores_Verbatim_Without_Throwing()
    {
        // Per DOM, Element.setAttribute() performs NO namespace splitting: a
        // prefixed qualified name is the attribute's local name with no
        // namespace. Regression (WPT issue #1100 svg-use-animation-crash): this
        // used to throw "A prefixed name requires a namespace URI", crashing
        // HTML parsing of inline SVG that carries xlink:href.
        var document = new DomDocument();
        var element = document.CreateElementNS(DomNamespaces.Svg, "use");

        element.SetAttribute("xlink:href", "#target");

        Assert.Equal("#target", element.GetAttribute("xlink:href"));
        // Not placed in any namespace — setAttribute does not split the prefix.
        Assert.Null(element.GetAttributeNS("http://www.w3.org/1999/xlink", "href"));
    }

    [Fact(Timeout = 600000)]
    public void CreateElement_Keeps_A_Colon_In_The_Local_Name_Without_Throwing()
    {
        // Per DOM, createElement() takes a LOCAL name, so it performs no prefix
        // splitting and no qualified-name validation — the same element-creation
        // shape the HTML parser needs. Regression (WPT issue #1491
        // navigation-timing/dom-interactive-media-document.html): a tag name the
        // tokeniser legitimately produced ('n\x054͓:', from binary bytes fed
        // to the parser as markup) threw "is not a valid qualified name" here and
        // took down the whole page render.
        var document = new DomDocument();

        var element = document.CreateElement("x::y");

        Assert.Equal("x::y", element.LocalName);
        Assert.Equal("x::y", element.TagName);
        Assert.Null(element.Prefix);
        Assert.Equal(DomNamespaces.Html, element.NamespaceUri);

        // Trailing and leading colons are names too, not errors.
        Assert.Equal("n4͓:", document.CreateElement("n4͓:").LocalName);
        Assert.Equal(":y", document.CreateElement(":y").LocalName);

        // A prefixed name still splits — and still validates — via createElementNS.
        Assert.Equal("svg", document.CreateElementNS(DomNamespaces.Svg, "svg:use").Prefix);
        Assert.Throws<DomException>(() => document.CreateElementNS(DomNamespaces.Svg, "svg:use:"));
    }

    [Fact(Timeout = 600000)]
    public void Id_Index_Tracks_Connection_Mutation_And_Tree_Order()
    {
        var document = CreateHtmlDocument(out var body);
        var first = document.CreateElement("div");
        var second = document.CreateElement("div");
        first.Id = "shared";
        second.Id = "shared";

        Assert.Null(document.GetElementById("shared"));

        body.AppendChild(first);
        body.AppendChild(second);
        Assert.Same(first, document.GetElementById("shared"));

        body.RemoveChild(first);
        Assert.Same(second, document.GetElementById("shared"));

        second.Id = "renamed";
        Assert.Null(document.GetElementById("shared"));
        Assert.Same(second, document.GetElementById("renamed"));
    }

    [Fact(Timeout = 600000)]
    public void Traversal_Is_Deterministic_Preorder()
    {
        var document = CreateHtmlDocument(out var body);
        var section = document.CreateElement("section");
        var text = document.CreateTextNode("one");
        var span = document.CreateElement("span");
        body.AppendChild(section);
        section.AppendChild(text);
        section.AppendChild(span);

        Assert.Equal(
            [body, section, text, span],
            body.InclusiveDescendants().ToArray());
        Assert.Equal(
            [document.DocumentElement!, body, section, span],
            document.GetElementsByTagName("*"));
    }

    [Fact(Timeout = 600000)]
    public void Normalize_Merges_Adjacent_Text_And_Removes_Empty_Text()
    {
        var document = CreateHtmlDocument(out var body);
        body.AppendChild(document.CreateTextNode("hello"));
        body.AppendChild(document.CreateTextNode(""));
        body.AppendChild(document.CreateTextNode(" world"));

        body.Normalize();

        var text = Assert.IsType<DomText>(Assert.Single(body.ChildNodes));
        Assert.Equal("hello world", text.Data);
    }

    [Fact(Timeout = 600000)]
    public void Mutations_Are_Reported_With_Versioning()
    {
        var document = CreateHtmlDocument(out var body);
        var records = new List<DomMutationRecord>();
        document.Mutated += records.Add;
        var initialVersion = document.Version;
        var element = document.CreateElement("div");

        body.AppendChild(element);
        element.SetAttribute("data-state", "ready");
        element.AppendChild(document.CreateTextNode("hello"));
        Assert.IsType<DomText>(element.FirstChild).Data = "updated";

        Assert.Equal(initialVersion + 4, document.Version);
        Assert.Equal(
            [
                DomMutationType.ChildList,
                DomMutationType.Attributes,
                DomMutationType.ChildList,
                DomMutationType.CharacterData,
            ],
            records.Select(static record => record.Type));
        Assert.True(document.TreeVersion > 0);
        Assert.True(body.TreeVersion > 0);
        Assert.True(element.TreeVersion > 0);
    }

    [Fact(Timeout = 600000)]
    public void TreeWalker_Respects_Show_Mask_And_Skip_Traversal()
    {
        var document = CreateHtmlDocument(out var body);
        var section = document.CreateElement("section");
        var text = document.CreateTextNode("value");
        var span = document.CreateElement("span");
        body.AppendChild(section);
        section.AppendChild(text);
        section.AppendChild(span);

        var walker = new DomTreeWalker(
            body,
            DomWhatToShow.Element,
            node => node is DomElement { LocalName: "section" }
                ? DomFilterResult.Skip
                : DomFilterResult.Accept);

        Assert.Same(span, walker.NextNode());
        Assert.Same(body, walker.PreviousNode());
    }

    [Fact(Timeout = 600000)]
    public void NodeIterator_Adjusts_After_Reference_Subtree_Removal()
    {
        var document = CreateHtmlDocument(out var body);
        var first = document.CreateElement("section");
        var child = document.CreateElement("span");
        var second = document.CreateElement("aside");
        body.AppendChild(first);
        first.AppendChild(child);
        body.AppendChild(second);

        using var iterator = new DomNodeIterator(body, DomWhatToShow.Element);
        Assert.Same(body, iterator.NextNode());
        Assert.Same(first, iterator.NextNode());
        Assert.Same(child, iterator.NextNode());

        body.RemoveChild(first);

        Assert.Same(second, iterator.NextNode());
    }

    [Fact(Timeout = 600000)]
    public void Range_Adjusts_Boundaries_After_Subtree_Removal()
    {
        var document = CreateHtmlDocument(out var body);
        var section = document.CreateElement("section");
        var text = document.CreateTextNode("value");
        var aside = document.CreateElement("aside");
        body.AppendChild(section);
        section.AppendChild(text);
        body.AppendChild(aside);

        using var range = new DomRange(body);
        range.SetStart(text, 2);
        range.SetEnd(body, 1);

        body.RemoveChild(section);

        Assert.Same(body, range.StartContainer);
        Assert.Equal(0, range.StartOffset);
        Assert.Same(body, range.EndContainer);
        Assert.Equal(0, range.EndOffset);
        Assert.True(range.Collapsed);
    }

    [Fact(Timeout = 600000)]
    public void Descendants_Survives_Child_Mutation_Mid_Enumeration()
    {
        // Descendants() is enumerated lazily; consumers (querySelectorAll,
        // getElementsByTagName, tree walkers) hold the enumerator open while the
        // tree mutates. Iterating the live child list then threw "Collection was
        // modified" and aborted the walk, crashing whole WPT shards (issue #1143).
        var document = CreateHtmlDocument(out var body);
        var section = document.CreateElement("section");
        body.AppendChild(section);
        for (var i = 0; i < 3; i++)
            section.AppendChild(document.CreateElement("span"));

        // Append a new child to the same level being walked, mid-enumeration.
        var visited = 0;
        foreach (var node in body.Descendants())
        {
            visited++;
            if (node is DomElement { LocalName: "section" })
                section.AppendChild(document.CreateElement("span"));
        }

        Assert.True(visited >= 4);
    }

    [Fact(Timeout = 600000)]
    public void Versions_Advance_Without_A_Subscriber()
    {
        // A mutation record is only worth building for a subscriber; the counters are not.
        var document = CreateHtmlDocument(out var body);
        var text = document.CreateTextNode("a");
        var (version, treeVersion) = (document.Version, document.TreeVersion);

        body.AppendChild(text);
        body.SetAttribute("id", "b");
        text.Data = "b";
        text.AppendData("c");
        body.RemoveAttribute("id");
        body.RemoveChild(text);

        Assert.Equal(version + 6, document.Version);
        Assert.Equal(treeVersion + 6, document.TreeVersion);
    }

    [Fact(Timeout = 600000)]
    public void Views_Read_While_Empty_Show_What_Is_Added_Later()
    {
        var document = CreateHtmlDocument(out var body);
        var children = body.ChildNodes;
        var attributes = body.Attributes;
        Assert.Empty(children);
        Assert.Empty(attributes);
        Assert.Empty(document.CreateTextNode("a").ChildNodes);

        var child = body.AppendChild(document.CreateElement("p"));
        body.SetAttribute("id", "b");

        Assert.Equal([child], children);
        Assert.Equal("b", Assert.Single(attributes).Value.Value);
    }

    [Fact(Timeout = 600000)]
    public void Siblings_Are_Right_After_Changes_Before_Between_And_Behind_Them()
    {
        var document = CreateHtmlDocument(out var body);
        for (var i = 0; i < 6; i++)
            body.AppendChild(document.CreateElement("i" + i));
        AssertSiblings();

        body.RemoveChild(body.ChildNodes[0]);
        AssertSiblings();
        body.InsertBefore(document.CreateTextNode("front"), body.FirstChild);
        body.InsertBefore(document.CreateTextNode("middle"), body.ChildNodes[3]);
        AssertSiblings();
        body.MoveBefore(body.LastChild!, body.ChildNodes[1]);
        body.AppendChild(body.FirstChild!);
        AssertSiblings();

        // Asked from the back, from the front and from the middle: no answer may depend on the last one.
        void AssertSiblings()
        {
            var nodes = body.ChildNodes.ToArray();
            foreach (var i in Enumerable.Range(0, nodes.Length).Reverse().Concat(Enumerable.Range(0, nodes.Length)).Append(nodes.Length / 2))
            {
                Assert.Same(i > 0 ? nodes[i - 1] : null, nodes[i].PreviousSibling);
                Assert.Same(i + 1 < nodes.Length ? nodes[i + 1] : null, nodes[i].NextSibling);
                Assert.Equal(i, body.ChildNodes.IndexOfReference(nodes[i]));
                Assert.Equal(i, nodes.IndexOfReference(nodes[i]));
            }
        }
    }

    [Fact(Timeout = 600000)]
    public void TextContent_Counts_A_Hosts_Own_Text_Node_Class()
    {
        var document = CreateHtmlDocument(out var body);
        var text = new HostText(document, "b");
        body.Append(document.CreateTextNode("a"), text, document.CreateComment("x"), document.CreateTextNode("c"));

        Assert.Equal("abc", body.TextContent);
        Assert.Equal("b", text.TextContent);
    }

    private sealed class HostText(DomDocument document, string value)
        : DomElement(document, new DomName(null, "text"), DomNodeType.Text)
    {
        public override string? NodeValue => value;
    }

    [Fact(Timeout = 600000)]
    public void No_Operation_Needs_Stack_For_Each_Level_Of_A_Deep_Tree()
    {
        // A page can nest elements as deep as it likes, and a stack overflow cannot be caught: it ends
        // the process. The small stack makes one that recurses per level fail here at once.
        Exception? failure = null;
        var thread = new Thread(() => failure = Record.Exception(Exercise), maxStackSize: 256 * 1024);
        thread.Start();
        thread.Join();
        Assert.Null(failure);

        static void Exercise()
        {
            var (tree, same) = (Chain(), Chain());
            var document = tree.OwnerDocument;

            Assert.Equal("x", tree.TextContent);
            Assert.True(tree.IsEqualNode(same));
            Assert.True(tree.IsEqualNode(tree.CloneNode(true)));
            Assert.True(tree.IsEqualNode(document.ImportNode(tree, true)));
            Assert.Equal(20_001, tree.InclusiveDescendants().Count());
            tree.Normalize();
            document.AdoptNode(tree);
            document.AppendChild(tree);
            Assert.Equal(20_000, document.GetElementsByTagName("div").Count);
            document.RemoveChild(tree);
        }

        // Grown from the inside out, which costs the same for every level.
        static DomNode Chain()
        {
            var document = new DomDocument();
            DomNode tree = document.CreateTextNode("x");
            for (var i = 0; i < 20_000; i++)
            {
                var parent = document.CreateElement("div");
                parent.AppendChild(tree);
                tree = parent;
            }
            return tree;
        }
    }

    [Fact(Timeout = 600000)]
    public void A_Document_Keeps_Nothing_That_Has_Left_It()
    {
        var document = CreateHtmlDocument(out var body);
        var gone = Leave(document, body);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Assert.All(gone, static item => Assert.False(item.Reference.IsAlive, item.What));
        GC.KeepAlive(document);

        // Not inlined, so that no local keeps the objects alive.
        [MethodImpl(MethodImplOptions.NoInlining)]
        static (string What, WeakReference Reference)[] Leave(DomDocument document, DomElement body)
        {
            var element = document.CreateElement("p");
            element.SetAttribute("id", "a");
            body.AppendChild(element);
            body.RemoveChild(element);

            // Its shadow tree leaves with the host, without a removal of its own.
            var host = document.CreateElement("div");
            body.AppendChild(host);
            var inner = document.CreateElement("p");
            inner.SetAttribute("id", "b");
            host.AttachShadow(DomShadowRootMode.Open).AppendChild(inner);
            body.RemoveChild(host);

            // Disposed of only once their root belongs to another document.
            var root = document.CreateElement("div");
            var range = new DomRange(root);
            var iterator = new DomNodeIterator(root);
            new DomDocument().AdoptNode(root);
            range.Dispose();
            iterator.Dispose();

            return
            [
                ("removed element", new WeakReference(element)),
                ("element in the shadow tree of a removed host", new WeakReference(inner)),
                ("disposed range", new WeakReference(range)),
                ("disposed iterator", new WeakReference(iterator)),
            ];
        }
    }

    [Fact(Timeout = 600000)]
    public void Attributes_Keep_The_Order_They_Were_Added_In()
    {
        var element = new DomDocument().CreateElement("p");
        element.SetAttribute("a", "1");
        element.SetAttribute("b", "2");
        element.SetAttribute("c", "3");

        element.RemoveAttribute("a");
        element.SetAttribute("d", "4");
        element.SetAttribute("b", "5");

        Assert.Equal(["b", "c", "d"], element.AttributeQualifiedNames);
        Assert.Equal(["5", "3", "4"], element.Attributes.Values.Select(static attribute => attribute.Value));
    }

    [Fact(Timeout = 600000)]
    public void Adopting_A_Shadow_Host_Takes_Its_Shadow_Tree_Along()
    {
        var document = CreateHtmlDocument(out var body);
        var host = document.CreateElement("div");
        body.AppendChild(host);
        var shadow = host.AttachShadow(DomShadowRootMode.Open);
        var inner = shadow.AppendChild(document.CreateElement("b"));

        var other = new DomDocument();
        other.AdoptNode(host);

        Assert.Same(other, shadow.OwnerDocument);
        Assert.Same(other, inner.OwnerDocument);
    }

    [Fact(Timeout = 600000)]
    public void Replacing_Children_Refuses_A_Node_That_Contains_The_Parent()
    {
        // Either would make two nodes each other's parent, and the next walk up the tree endless.
        var document = CreateHtmlDocument(out var body);
        var parent = body.AppendChild(document.CreateElement("p"));
        var child = parent.AppendChild(document.CreateElement("i"));
        Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => child.ReplaceChildren(parent)).Name);

        var target = body.AppendChild(document.CreateElement("div"));
        target.AppendChild(document.CreateElement("b"));
        var replacement = document.CreateElement("section");
        document.Removing += removal =>
        {
            if (removal.ChildrenOnly)
                replacement.AppendChild(target);
        };
        Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => target.ReplaceChildren(replacement)).Name);
    }

    private static DomDocument CreateHtmlDocument(out DomElement body)
    {
        var document = new DomDocument();
        var html = document.CreateElement("html");
        body = document.CreateElement("body");
        document.AppendChild(html);
        html.AppendChild(body);
        return document;
    }
}
