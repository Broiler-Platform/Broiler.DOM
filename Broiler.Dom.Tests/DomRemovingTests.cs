namespace Broiler.Dom.Tests;

/// <summary>
/// <see cref="DomDocument.Removing"/>: what a host has to do before nodes leave the document -- a
/// browser blurs the focused element there -- and what a removal does when that host's script moved
/// the node first. Chromium's behaviour, measured: <c>blur</c> and <c>focusout</c> fire while the
/// element is still connected and its parent unchanged; a <c>blur</c> handler that moves it makes the
/// removal throw <c>NotFoundError</c> "The node to be removed is no longer a child of this node.
/// Perhaps it was moved in a 'blur' event handler?".
/// </summary>
public sealed class DomRemovingTests
{
    private static DomDocument CreateHtmlDocument(out DomElement body)
    {
        var document = new DomDocument();
        var html = document.CreateElement("html");
        body = document.CreateElement("body");
        document.AppendChild(html);
        html.AppendChild(body);
        return document;
    }

    [Fact(Timeout = 600000)]
    public void A_Removal_Is_Announced_While_The_Node_Is_Still_Where_It_Was()
    {
        var document = CreateHtmlDocument(out var body);
        var div = document.CreateElement("div");
        var input = document.CreateElement("input");
        body.AppendChild(div);
        div.AppendChild(input);

        var seen = new List<string>();
        document.Removing += removal => seen.Add(
            $"{((DomElement)removal.Root).LocalName} children={removal.ChildrenOnly} " +
            $"connected={input.IsConnected} parent={(input.ParentNode as DomElement)?.LocalName} " +
            $"removes-input={removal.Removes(input)} removes-body={removal.Removes(body)}");

        body.RemoveChild(div);

        Assert.Equal(["div children=False connected=True parent=div removes-input=True removes-body=False"], seen);
        Assert.Null(div.ParentNode);
        Assert.False(input.IsConnected);
    }

    [Fact(Timeout = 600000)]
    public void Replacing_All_Children_Is_Announced_Once_For_The_Children()
    {
        var document = CreateHtmlDocument(out var body);
        body.AppendChild(document.CreateElement("a"));
        body.AppendChild(document.CreateElement("b"));

        var seen = new List<DomRemoval>();
        document.Removing += seen.Add;

        body.TextContent = "text";
        body.ReplaceChildren(document.CreateElement("c"));

        Assert.Equal(2, seen.Count);
        Assert.All(seen, removal =>
        {
            Assert.Same(body, removal.Root);
            Assert.True(removal.ChildrenOnly);
            Assert.False(removal.Removes(body));
        });
        Assert.Equal("c", ((DomElement)body.FirstChild!).LocalName);
    }

    [Fact(Timeout = 600000)]
    public void Replacing_All_Children_Takes_What_The_Handler_Left()
    {
        var document = CreateHtmlDocument(out var body);
        var a = document.CreateElement("a");
        body.AppendChild(a);
        var late = document.CreateElement("late");

        document.Removing += _ =>
        {
            if (late.ParentNode is null)
                body.AppendChild(late);
        };

        body.TextContent = null;

        Assert.Empty(body.ChildNodes);
        Assert.Null(a.ParentNode);
        Assert.Null(late.ParentNode);
    }

    [Fact(Timeout = 600000)]
    public void A_Node_Moved_By_A_Handler_Is_Not_Removed_From_Where_It_Went()
    {
        var document = CreateHtmlDocument(out var body);
        var from = document.CreateElement("from");
        var to = document.CreateElement("to");
        var input = document.CreateElement("input");
        body.AppendChild(from);
        body.AppendChild(to);
        from.AppendChild(input);

        // As a host does it: focus is taken away before the blur handler runs, so the move the handler
        // makes -- itself a removal -- has no focused element left to blur.
        DomElement? focused = input;
        document.Removing += removal =>
        {
            if (focused is null || !removal.Removes(focused))
                return;

            focused = null;
            to.AppendChild(input);
        };

        var error = Assert.Throws<DomException>(() => from.RemoveChild(input));

        Assert.Equal("NotFoundError", error.Name);
        Assert.Equal(
            "The node to be removed is no longer a child of this node. Perhaps it was moved in a 'blur' event handler?",
            error.Message);
        Assert.Same(to, input.ParentNode);
        Assert.True(input.IsConnected);
    }

    [Fact(Timeout = 600000)]
    public void Moving_A_Node_By_Insertion_Announces_Its_Removal()
    {
        var document = CreateHtmlDocument(out var body);
        var from = document.CreateElement("from");
        var to = document.CreateElement("to");
        var input = document.CreateElement("input");
        body.AppendChild(from);
        body.AppendChild(to);
        from.AppendChild(input);

        var seen = new List<DomNode>();
        document.Removing += removal => seen.Add(removal.Root);

        to.AppendChild(input);

        Assert.Equal([input], seen);
        Assert.Same(to, input.ParentNode);
    }

    [Fact(Timeout = 600000)]
    public void An_Insertion_Whose_Reference_A_Handler_Took_Away_Throws()
    {
        var document = CreateHtmlDocument(out var body);
        var from = document.CreateElement("from");
        var to = document.CreateElement("to");
        var reference = document.CreateElement("ref");
        var input = document.CreateElement("input");
        body.AppendChild(from);
        body.AppendChild(to);
        to.AppendChild(reference);
        from.AppendChild(input);

        document.Removing += removal =>
        {
            if (removal.Removes(input) && reference.ParentNode is not null)
                reference.Remove();
        };

        var error = Assert.Throws<DomException>(() => to.InsertBefore(input, reference));

        Assert.Equal("NotFoundError", error.Name);
        Assert.Null(input.ParentNode);
        Assert.Empty(to.ChildNodes);
    }

    /// <summary>
    /// A handler can put the new parent into the node that is on its way there. The insertion checks again and is
    /// refused, as in Chromium, when the node has left its old place already.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("append", "the node")]
    [InlineData("append", "an element in the node")]
    [InlineData("append", "a shadow tree in the node")]
    [InlineData("append", "a template in the node")]
    [InlineData("append", "the node, with all around the parent")]
    [InlineData("append in another document", "the node")]
    [InlineData("insert before", "the node")]
    [InlineData("replace", "the node")]
    [InlineData("append two", "the node")]
    [InlineData("replace children", "the node")]
    public void A_Node_Is_Refused_In_A_Parent_That_A_Handler_Puts_Into_It(string what, string where)
    {
        var document = CreateHtmlDocument(out var body);
        var node = (DomElement)body.AppendChild(document.CreateElement("node"));
        var place = where switch
        {
            "an element in the node" => node.AppendChild(document.CreateElement("p")),
            "a shadow tree in the node" => ((DomElement)node.AppendChild(document.CreateElement("p"))).AttachShadow(DomShadowRootMode.Open),
            "a template in the node" => ((DomElement)node.AppendChild(document.CreateElement("template"))).TemplateContents!,
            _ => (DomNode)node,
        };
        var parentDocument = what == "append in another document" ? CreateHtmlDocument(out body) : document;
        var around = body.AppendChild(parentDocument.CreateElement("around"));
        var parent = around.AppendChild(parentDocument.CreateElement("parent"));
        var child = parent.AppendChild(parentDocument.CreateElement("child"));
        var moves = where == "the node, with all around the parent" ? around : parent;
        Once(document, removal => removal.Removes(node), () => place.AppendChild(moves));

        var error = Assert.IsType<DomException>(ErrorOf(() =>
        {
            _ = what switch
            {
                "insert before" => parent.InsertBefore(node, child),
                "replace" => parent.ReplaceChild(node, child),
                "append two" => Do(() => parent.Append(node, document.CreateElement("p"))),
                "replace children" => Do(() => parent.ReplaceChildren(node)),
                _ => parent.AppendChild(node),
            };
        }));

        Assert.Equal("HierarchyRequestError", error.Name);
        Assert.Same(place, moves.ParentNode);
        Assert.DoesNotContain(node, parent.ChildNodes);
        Assert.False(node.IsConnected);

        static DomNode? Do(Action action)
        {
            action();
            return null;
        }
    }

    /// <summary>The same when the node comes from a document that nobody listens to, and the new one hears of it.</summary>
    [Fact(Timeout = 600000)]
    public void A_Node_Is_Refused_In_A_Parent_That_Goes_Into_It_When_It_Is_Adopted()
    {
        var other = new DomDocument();
        var node = new DomDocument().CreateElement("node");
        var parent = other.CreateElement("parent");
        other.Mutated += record =>
        {
            if (record.Type == DomMutationType.Adoption)
                node.AppendChild(parent);
        };

        var error = Assert.IsType<DomException>(ErrorOf(() => parent.AppendChild(node)));

        Assert.Equal("HierarchyRequestError", error.Name);
        Assert.Same(node, parent.ParentNode);
        Assert.Null(node.ParentNode);
        Assert.Empty(parent.ChildNodes);
    }

    /// <summary>
    /// A handler can also take the new parent into another document. What is inserted follows it there, as in
    /// Chromium, and that document gets to know.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("append")]
    [InlineData("append from there")]
    [InlineData("insert before")]
    [InlineData("replace")]
    [InlineData("append two")]
    [InlineData("replace children")]
    [InlineData("set text")]
    public void A_Node_Follows_A_Parent_That_A_Handler_Takes_Into_Another_Document(string what)
    {
        var document = CreateHtmlDocument(out var body);
        var other = CreateHtmlDocument(out var otherBody);
        var parent = body.AppendChild(document.CreateElement("parent"));
        var child = parent.AppendChild(document.CreateElement("child"));
        var node = (DomElement)(what == "append from there" ? otherBody : body).AppendChild(document.CreateElement("node"));
        node.Id = "x";
        Once(node.OwnerDocument, _ => true, () => otherBody.AppendChild(parent));
        var seen = new List<DomNode?>();
        other.Mutated += record => seen.Add(ReferenceEquals(record.Target, parent) ? record.AddedNodes?.LastOrDefault() : null);

        switch (what)
        {
            case "insert before":
                parent.InsertBefore(node, child);
                break;
            case "replace":
                parent.ReplaceChild(node, child);
                break;
            case "append two":
                parent.Append(document.CreateElement("p"), node);
                break;
            case "replace children":
                parent.ReplaceChildren(node);
                break;
            case "set text":
                parent.TextContent = "text";
                break;
            default:
                parent.AppendChild(node);
                break;
        }

        var inserted = what == "set text" ? Assert.Single(parent.ChildNodes) : node;
        Assert.Same(parent, inserted.ParentNode);
        Assert.Contains(inserted, seen);
        Assert.All(parent.InclusiveDescendants(), found => Assert.Same(other, found.OwnerDocument));
        Assert.Same(what == "set text" ? null : node, other.GetElementById("x"));
        Assert.Same(what == "set text" ? node : null, document.GetElementById("x"));
    }

    /// <summary>The document of the new parent can change once more when it hears of the node.</summary>
    [Fact(Timeout = 600000)]
    public void A_Node_Follows_A_Parent_Through_Several_Documents()
    {
        var document = CreateHtmlDocument(out var body);
        var (other, last) = (new DomDocument(), new DomDocument());
        var node = body.AppendChild(document.CreateElement("node"));
        var parent = other.CreateElement("parent");
        other.Mutated += record =>
        {
            if (record.Type == DomMutationType.Adoption && ReferenceEquals(record.Target, node))
                last.AdoptNode(parent);
        };

        parent.AppendChild(node);

        Assert.Same(parent, node.ParentNode);
        Assert.Same(last, parent.OwnerDocument);
        Assert.Same(last, node.OwnerDocument);
    }

    [Fact(Timeout = 600000)]
    public void A_Document_Refuses_A_Root_When_A_Handler_Has_Added_One()
    {
        var document = CreateHtmlDocument(out var body);
        var other = new DomDocument();
        var node = body.AppendChild(document.CreateElement("node"));
        Once(document, removal => removal.Removes(node), () => other.AppendChild(other.CreateElement("html")));

        var error = Assert.Throws<DomException>(() => other.AppendChild(node));

        Assert.Equal("HierarchyRequestError", error.Name);
        Assert.Equal("html", ((DomElement)Assert.Single(other.ChildNodes)).LocalName);
        Assert.Null(node.ParentNode);
    }

    /// <summary>
    /// A host hears of a removal at once, and can put the node into another place before it gets to the one that it
    /// is on its way to. It stays there, like one that a handler moved before its removal.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("append")]
    [InlineData("append in another document")]
    [InlineData("adopt")]
    public void A_Node_That_A_Host_Puts_Elsewhere_On_Its_Way_Stays_There(string what)
    {
        var document = CreateHtmlDocument(out var body);
        var other = CreateHtmlDocument(out var otherBody);
        var node = body.AppendChild(document.CreateElement("node"));
        var elsewhere = body.AppendChild(document.CreateElement("elsewhere"));
        var parent = what == "append" ? body.AppendChild(document.CreateElement("parent")) : otherBody;
        document.Mutated += record =>
        {
            if (record.RemovedNodes?.Contains(node) == true)
                elsewhere.AppendChild(node);
        };

        var error = Assert.Throws<DomException>(() => what == "adopt" ? other.AdoptNode(node) : parent.AppendChild(node));

        Assert.Equal("NotFoundError", error.Name);
        Assert.Same(elsewhere, node.ParentNode);
        Assert.Same(node, Assert.Single(elsewhere.ChildNodes));
        Assert.Same(document, node.OwnerDocument);
        Assert.Empty(parent.ChildNodes);
    }

    /// <summary>A host can also take the node into another document before it gets to where it is on its way to.</summary>
    [Theory(Timeout = 600000)]
    [InlineData("append")]
    [InlineData("adopt")]
    [InlineData("adopt in another document")]
    public void A_Node_That_A_Host_Adopts_On_Its_Way_Gets_There(string what)
    {
        var document = CreateHtmlDocument(out var body);
        var (between, other) = (new DomDocument(), new DomDocument());
        var node = body.AppendChild(document.CreateElement("node"));
        document.Mutated += record =>
        {
            if (record.RemovedNodes?.Contains(node) == true)
                between.AdoptNode(node);
        };
        var adoptions = new List<DomDocument?>();
        foreach (var watched in new[] { document, other })
        {
            watched.Mutated += record =>
            {
                if (record.Type == DomMutationType.Adoption)
                    adoptions.Add(record.OldDocument);
            };
        }

        var target = what == "adopt in another document" ? other : document;
        if (what == "append")
            body.AppendChild(document.CreateElement("parent")).AppendChild(node);
        else
            target.AdoptNode(node);

        Assert.Same(target, node.OwnerDocument);
        Assert.Same(between, Assert.Single(adoptions));
        Assert.Equal(what == "append", node.IsConnected);
    }

    [Fact(Timeout = 600000)]
    public void A_Removal_Is_One_From_The_Document_That_A_Handler_Took_The_Parent_Into()
    {
        var document = CreateHtmlDocument(out var body);
        var other = CreateHtmlDocument(out var otherBody);
        var parent = body.AppendChild(document.CreateElement("parent"));
        var node = (DomElement)parent.AppendChild(document.CreateElement("node"));
        node.Id = "x";
        Once(document, removal => removal.Removes(node), () => otherBody.AppendChild(parent));
        var seen = new List<string>();
        document.Mutated += record => seen.Add("document " + record.RemovedNodes?.Contains(node));
        other.Mutated += record => seen.Add("other " + record.RemovedNodes?.Contains(node));

        parent.RemoveChild(node);

        Assert.Null(node.ParentNode);
        Assert.Null(other.GetElementById("x"));
        Assert.Null(document.GetElementById("x"));
        Assert.Equal("other True", seen[^1]);
        Assert.DoesNotContain("document True", seen);
    }

    // As a host does it: the handler runs only for the first removal that it is about.
    private static void Once(DomDocument document, Func<DomRemoval, bool> isAbout, Action handler)
    {
        var ran = false;
        document.Removing += removal =>
        {
            if (ran || !isAbout(removal))
                return;

            ran = true;
            handler();
        };
    }

    // In a tree that goes round in a circle, a way up to the root never ends. So that a mistake fails the test and
    // does not keep it running, the insertion gets a thread of its own.
    private static Exception? ErrorOf(Action insertion)
    {
        Exception? error = null;
        var thread = new Thread(() => error = Record.Exception(insertion)) { IsBackground = true };
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The insertion did not return.");
        return error;
    }

    [Fact(Timeout = 600000)]
    public void Detached_Trees_And_Moves_Announce_Nothing()
    {
        var document = CreateHtmlDocument(out var body);
        var detached = document.CreateElement("div");
        var child = document.CreateElement("span");
        detached.AppendChild(child);
        var a = document.CreateElement("a");
        var b = document.CreateElement("b");
        body.AppendChild(a);
        body.AppendChild(b);

        var seen = new List<DomRemoval>();
        document.Removing += seen.Add;

        detached.RemoveChild(child);
        detached.TextContent = "x";
        body.MoveBefore(b, a);

        Assert.Empty(seen);
    }

    [Fact(Timeout = 600000)]
    public void A_Host_Takes_Its_Shadow_Tree_With_It()
    {
        var document = CreateHtmlDocument(out var body);
        var host = document.CreateElement("div");
        body.AppendChild(host);
        var shadow = host.AttachShadow(DomShadowRootMode.Open);
        var inner = document.CreateElement("input");
        shadow.AppendChild(inner);
        var outside = document.CreateElement("p");
        body.AppendChild(outside);

        var removal = new DomRemoval(host, ChildrenOnly: false);
        var childrenOfBody = new DomRemoval(body, ChildrenOnly: true);

        Assert.True(removal.Removes(inner));
        Assert.True(removal.Removes(host));
        Assert.False(removal.Removes(outside));
        Assert.True(childrenOfBody.Removes(inner));
        Assert.False(childrenOfBody.Removes(body));
    }
}
