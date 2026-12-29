// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Broiler.Dom.Tests;

/// <summary>
/// What the id index, the attribute map, the tree versions and the insertion of a fragment must still do
/// where they take a shorter way than the obvious one.
/// </summary>
public sealed class DomScalingTests
{
    private static DomDocument CreateDocument(out DomElement root)
    {
        var document = new DomDocument();
        root = document.CreateElement("html");
        document.AppendChild(root);
        return document;
    }

    [Theory(Timeout = 600000)]
    [InlineData(null, "ID")]
    [InlineData("urn:x", "id")]
    public void Only_The_Id_Attribute_Puts_An_Element_In_The_Id_Index(string? namespaceUri, string name)
    {
        var document = CreateDocument(out var root);
        foreach (var elementNamespace in new[] { DomNamespaces.Html, DomNamespaces.Svg })
        {
            var element = document.CreateElementNS(elementNamespace, "a");
            element.SetAttributeNS(namespaceUri, name, "x");
            root.AppendChild(element);
            Assert.Null(document.GetElementById("x"));

            element.SetAttributeNS(namespaceUri, name, "y");
            Assert.Null(document.GetElementById("y"));

            element.SetAttribute(DomName.CreateLocal("id"), "z");
            element.RemoveAttributeNS(namespaceUri, name);
            Assert.Same(element, document.GetElementById("z"));

            element.SetAttributeNS(namespaceUri, name, "x");
            element.Remove();
            Assert.Null(document.GetElementById("x"));
            Assert.Null(document.GetElementById("y"));
            Assert.Null(document.GetElementById("z"));
        }
    }

    [Fact(Timeout = 600000)]
    public void Elements_That_Share_An_Id_Are_Found_In_Tree_Order_As_They_Come_And_Go()
    {
        var document = CreateDocument(out var root);
        var elements = Enumerable.Range(0, 3).Select(_ => document.CreateElement("i")).ToArray();
        foreach (var element in elements)
        {
            element.Id = "x";
            root.InsertBefore(element, root.FirstChild);
            Assert.Same(element, document.GetElementById("x"));
        }

        elements[2].Remove();
        Assert.Same(elements[1], document.GetElementById("x"));
        elements[1].Id = "y";
        Assert.Same(elements[0], document.GetElementById("x"));
        root.AppendChild(elements[2]);
        Assert.Same(elements[0], document.GetElementById("x"));
        elements[0].Remove();
        Assert.Same(elements[2], document.GetElementById("x"));
        elements[2].Remove();
        Assert.Null(document.GetElementById("x"));
    }

    [Fact(Timeout = 600000)]
    public void Many_Attributes_Behave_Like_Few()
    {
        // Crosses the count from which the map has an index, both ways and with removals anywhere.
        var element = new DomDocument().CreateElement("p");
        var expected = new List<(string Name, string Value)>();
        var random = new Random(1);
        for (var step = 0; step < 4000; step++)
        {
            var name = "a" + random.Next(40);
            var at = expected.FindIndex(attribute => attribute.Name == name);
            if (random.Next(1000) < (step / 500 % 2 == 0 ? 750 : 250))
            {
                element.SetAttribute(name, "v" + step);
                if (at < 0)
                    expected.Add((name, "v" + step));
                else
                    expected[at] = (name, "v" + step);
            }
            else
            {
                Assert.Equal(at >= 0, element.RemoveAttribute(name));
                if (at >= 0)
                    expected.RemoveAt(at);
            }

            Assert.Equal(expected.Count, element.Attributes.Count);
            foreach (var attribute in expected)
                Assert.Equal(attribute.Value, element.GetAttribute(attribute.Name));
            if (step % 10 == 0)
            {
                Assert.Equal(expected, element.Attributes.Values.Select(attribute => (attribute.QualifiedName, attribute.Value)));
                Assert.True(element.IsEqualNode(element.CloneNode()));
            }
        }
    }

    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html)]
    [InlineData(DomNamespaces.Svg)]
    public void A_Name_Finds_The_Same_Attribute_Among_Many_As_Among_Few(string elementNamespace)
    {
        // Some of these have the same namespace and local name, so that one takes the place of the other, and
        // some the same qualified name in some case. The first is no name, and nothing finds it.
        DomName[] names =
        [
            default, DomName.CreateLocal("a"), DomName.CreateLocal("A"), DomName.CreateLocal("p:a"), DomName.CreateLocal("P:a"),
            new("urn:1", "a"), new("urn:1", "p:a"), new("urn:1", "P:a"), new("urn:1", "q:a"),
            new("urn:2", "a"), new("urn:2", "A"), new("urn:2", "p:a"), new("urn:2", "p:A"), DomName.CreateLocal("urn:2", "p:a"),
        ];
        var random = new Random(1);
        for (var round = 0; round < 100; round++)
        {
            // With up to 29 others, as the map has an index from 17 attributes on.
            var element = new DomDocument().CreateElementNS(elementNamespace, "a");
            for (var i = random.Next(30); i > 0; i--)
                element.SetAttribute("other" + i, "");

            for (var step = 0; step < 60; step++)
            {
                var name = names[random.Next(names.Length)];
                switch (random.Next(4))
                {
                    case 0:
                        element.RemoveAttributeNS(name.NamespaceUri, name.LocalName);
                        break;
                    case 1 when element.HasAttributes:
                        var last = element.Attributes.Values.Last();
                        element.RemoveAttributeNS(last.NamespaceUri, last.LocalName);
                        break;
                    default:
                        element.SetAttribute(name, "v" + step);
                        break;
                }

                foreach (var asked in new[] { "a", "A", "p:a", "P:a", "q:a", "Q:A", "other1", "OTHER1", "b", "" })
                {
                    Assert.Equal((round, step, asked, Find(asked)), (round, step, asked, element.GetAttribute(asked)));
                    Assert.Equal((round, step, asked, FindFirst(asked)), (round, step, asked, element.GetAttributeByQualifiedName(asked)));
                }
            }

            // What the summary of FindAttributeByName says, by going through all attributes for each part of it.
            string? Find(string asked)
            {
                var (all, lowered) = (element.Attributes.Values, asked.ToLowerInvariant());
                return all.Where(attribute => attribute.NamespaceUri is null && attribute.LocalName == lowered)
                    .Concat(all.Where(attribute => attribute.NamespaceUri is not null && attribute.QualifiedName == lowered))
                    .Concat(all.Where(attribute => elementNamespace != DomNamespaces.Html && lowered.Equals(attribute.QualifiedName, StringComparison.OrdinalIgnoreCase)))
                    .Select(attribute => attribute.Value)
                    .FirstOrDefault();
            }

            // What the one of FindAttributeByQualifiedName says, on an HTML element too.
            string? FindFirst(string asked) => element.Attributes.Values
                .Where(attribute => asked.Equals(attribute.QualifiedName, StringComparison.OrdinalIgnoreCase))
                .Select(attribute => attribute.Value)
                .FirstOrDefault();
        }
    }

    [Fact(Timeout = 600000)]
    public void A_Name_Of_Any_Length_Is_Found_In_Any_Case_Among_Many()
    {
        var element = new DomDocument().CreateElement("p");
        for (var length = 1; length <= 1000; length++)
            element.SetAttribute(new string('a', length), length.ToString());

        for (var length = 1; length <= 1000; length++)
        {
            Assert.Equal(length.ToString(), element.GetAttributeByQualifiedName(new string('a', length)));
            Assert.Equal(length.ToString(), element.GetAttributeByQualifiedName(new string('A', length)));
        }
        Assert.False(element.HasAttributeByQualifiedName(new string('A', 1001)));
    }

    [Fact(Timeout = 600000)]
    public void Attributes_Of_A_Copy_Are_Its_Own()
    {
        var element = new DomDocument().CreateElement("p");
        element.SetAttribute("a", "1");
        var copy = (DomElement)element.CloneNode();
        copy.SetAttribute("a", "2");
        element.SetAttribute("b", "1");

        Assert.Equal("1", element.GetAttribute("a"));
        Assert.Equal(["a"], copy.AttributeQualifiedNames);
    }

    /// <summary>
    /// An attribute that gets another prefix stays in its place. Its old name then finds the next one that has it, and
    /// the new name finds the attribute itself, unless one before it has that name, too.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData(DomNamespaces.Html)]
    [InlineData(DomNamespaces.Svg)]
    public void Another_Prefix_Changes_What_A_Name_Finds_Among_Many_As_Among_Few(string elementNamespace)
    {
        // The same changes to both, but only the one with more than 16 attributes has an index. The names of the ten
        // that change differ in the prefix alone, and some only in its case.
        string[] prefixes = ["p", "P", "q", "pq", "Pq", "pQ"];
        var (few, many) = (new DomDocument().CreateElementNS(elementNamespace, "a"), new DomDocument().CreateElementNS(elementNamespace, "a"));
        for (var i = 0; i < 20; i++)
            many.SetAttribute("other" + i, "");

        var random = new Random(1);
        for (var step = 0; step < 2000; step++)
        {
            var (i, prefix) = (random.Next(10), prefixes[random.Next(prefixes.Length)]);
            foreach (var element in new[] { few, many })
                element.SetAttributeNS("urn:" + i, prefix + ":a", "v" + i);

            foreach (var asked in new[] { "p:a", "q:a", "pq:a" })
            {
                Assert.Equal((step, asked, few.GetAttribute(asked)), (step, asked, many.GetAttribute(asked)));
                Assert.Equal((step, asked, few.GetAttributeByQualifiedName(asked)), (step, asked, many.GetAttributeByQualifiedName(asked)));
            }
        }
    }

    /// <summary>What moves within the document stays in the index, unless somebody looks on. The answers are the same.</summary>
    [Theory(Timeout = 600000)]
    [InlineData(false)]
    [InlineData(true)]
    public void An_Id_Is_Found_Wherever_Its_Element_Moves(bool observed)
    {
        var document = CreateDocument(out var root);
        if (observed)
            document.Mutated += static _ => { };
        var parents = Enumerable.Range(0, 3).Select(_ => (DomElement)root.AppendChild(document.CreateElement("p"))).ToArray();
        var elements = Enumerable.Range(0, 2).Select(_ => document.CreateElement("i")).ToArray();
        var around = document.CreateElement("div");
        around.AppendChild(elements[0]);
        parents[0].AppendChild(around);
        parents[1].AppendChild(elements[1]);
        foreach (var element in elements)
            element.Id = "x";
        Assert.Same(elements[0], document.GetElementById("x"));

        // Behind the other one with the id, in front of it again, and out of the document.
        parents[2].AppendChild(around);
        Assert.Same(elements[1], document.GetElementById("x"));
        root.InsertBefore(around, root.FirstChild);
        Assert.Same(elements[0], document.GetElementById("x"));
        document.CreateElement("template").TemplateContents!.AppendChild(around);
        Assert.Same(elements[1], document.GetElementById("x"));
        elements[1].Remove();
        Assert.Null(document.GetElementById("x"));

        // Moved out there, and back in.
        document.CreateElement("p").AppendChild(around);
        Assert.Null(document.GetElementById("x"));
        parents[1].AppendChild(around);
        Assert.Same(elements[0], document.GetElementById("x"));
        around.Remove();
        Assert.Null(document.GetElementById("x"));

        // Straight from one document into another.
        parents[1].AppendChild(around);
        var other = CreateDocument(out var otherRoot);
        otherRoot.AppendChild(around);
        Assert.Null(document.GetElementById("x"));
        Assert.Same(elements[0], other.GetElementById("x"));
    }

    [Fact(Timeout = 600000)]
    public void Who_Hears_Of_A_Move_Finds_No_Id_Between_The_Two_Places()
    {
        var document = CreateDocument(out var root);
        var element = (DomElement)root.AppendChild(document.CreateElement("i"));
        var parent = root.AppendChild(document.CreateElement("p"));
        element.Id = "x";
        var found = new List<DomElement?>();
        document.Mutated += _ => found.Add(document.GetElementById("x"));

        parent.AppendChild(element);

        Assert.Equal([null, element], found);
    }

    [Fact(Timeout = 600000)]
    public void An_Id_Is_Found_After_A_Move_Whose_Old_Place_A_Handler_Takes_Out_Of_The_Document()
    {
        var document = CreateDocument(out var root);
        var from = root.AppendChild(document.CreateElement("p"));
        var to = root.AppendChild(document.CreateElement("p"));
        var element = (DomElement)from.AppendChild(document.CreateElement("i"));
        element.Id = "x";
        document.Removing += removal =>
        {
            if (ReferenceEquals(removal.Root, element))
                from.Remove();
        };

        to.AppendChild(element);

        Assert.Null(from.ParentNode);
        Assert.Same(element, document.GetElementById("x"));
    }

    /// <summary>
    /// The index is dropped when more has left it since it was built than it covers, and is built again for the
    /// next question.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData(1, true)]
    [InlineData(10, true)]
    [InlineData(10, false)]
    [InlineData(300, true)]
    public void Ids_Are_Found_However_Rarely_Somebody_Asks(int askEvery, bool observed)
    {
        // Compared with going through the whole tree.
        var random = new Random(askEvery);
        var document = CreateDocument(out var root);
        if (observed)
            document.Mutated += static _ => { };
        var elements = Enumerable.Range(0, 60).Select(_ => document.CreateElement("i")).Prepend(root).ToArray();
        for (var step = 1; step <= 6000; step++)
        {
            var (element, place) = (elements[random.Next(1, elements.Length)], elements[random.Next(elements.Length)]);
            switch (random.Next(8))
            {
                case 0:
                    element.Id = "x" + random.Next(8);
                    break;
                case 1:
                    element.RemoveAttribute("id");
                    break;
                case 2 when random.Next(3) == 0:
                    element.Remove();
                    break;
                case 3 when random.Next(6) == 0 && !element.Contains(place):
                    place.ReplaceChildren(element);
                    break;
                case > 3 when !element.Contains(place):
                    place.AppendChild(element);
                    break;
            }

            if (step % askEvery == 0)
            {
                var id = "x" + random.Next(8);
                Assert.Same(document.Descendants().OfType<DomElement>().FirstOrDefault(found => found.Id == id), document.GetElementById(id));
            }
        }
    }

    /// <summary>It can also be dropped while all children of a node are replaced, and then all of it is.</summary>
    [Fact(Timeout = 600000)]
    public void Nothing_Stays_In_The_Index_When_A_Replacement_Drops_It()
    {
        var document = CreateDocument(out var root);
        var place = root.AppendChild(document.CreateElement("div"));
        var after = root.AppendChild(document.CreateElement("div"));
        for (var i = 0; i < 20; i++)
            place.AppendChild(document.CreateElement("p"));
        place.ReplaceChildren();

        var element = document.CreateElement("p");
        element.Id = "x";
        after.AppendChild(element);
        after.Remove();

        Assert.Null(document.GetElementById("x"));
        root.AppendChild(after);
        Assert.Same(element, document.GetElementById("x"));
    }

    [Fact(Timeout = 600000)]
    public void Threads_That_Ask_For_An_Id_At_Once_Find_It()
    {
        var document = CreateDocument(out var root);
        var block = root.AppendChild(document.CreateElement("div"));
        for (var i = 0; i < 2000; i++)
            ((DomElement)block.AppendChild(document.CreateElement("p"))).Id = "p" + i;

        // Nearly all of the document leaves and comes back while the threads wait, which drops the index.
        using var together = new Barrier(4, _ =>
        {
            block.Remove();
            root.AppendChild(block);
        });
        var failures = new ConcurrentQueue<Exception>();
        var threads = Enumerable.Range(0, 4).Select(first => new Thread(() =>
        {
            for (var i = first; i < 400; i += 4)
            {
                together.SignalAndWait();
                if (Record.Exception(() => Assert.Same(block.ChildNodes[i], document.GetElementById("p" + i))) is { } failure)
                    failures.Enqueue(failure);
            }
        })).ToArray();
        foreach (var thread in threads)
            thread.Start();
        foreach (var thread in threads)
            thread.Join();

        Assert.Empty(failures);
    }

    [Theory(Timeout = 600000)]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(1000)]
    public void Tree_Versions_Count_Every_Change_Once_However_Rarely_They_Are_Read(int readEvery)
    {
        // Compared with counting each change at once in the node and all its ancestors.
        var random = new Random(readEvery);
        var documents = new[] { new DomDocument(), new DomDocument() };
        var nodes = new List<DomNode>();
        var expected = new Dictionary<DomNode, ulong>();
        foreach (var document in documents)
        {
            expected[document] = 0;
            for (var i = 0; i < 25; i++)
            {
                DomNode node = i % 8 == 7 ? document.CreateDocumentFragment() : document.CreateElement(i % 8 == 3 ? "template" : "i");
                nodes.Add(node);
                if (node is DomElement { TemplateContents: { } contents })
                    nodes.Add(contents);
            }
        }

        foreach (var node in nodes)
            expected[node] = 0;

        void Count(DomNode? changed)
        {
            foreach (var node in changed?.InclusiveAncestors() ?? [])
                expected[node]++;
        }


        for (var step = 1; step <= 6000; step++)
        {
            var node = nodes[random.Next(nodes.Count)];
            var other = random.Next(20) == 0 ? documents[random.Next(2)] : nodes[random.Next(nodes.Count)];
            switch (random.Next(6))
            {
                case 0 when node is DomElement element:
                    element.SetAttribute("a", step.ToString());
                    Count(element);
                    break;
                case 1 when node.ParentNode is { } parent:
                    node.Remove();
                    Count(parent);
                    break;
                case 2 when node.ParentNode is { } from && node is DomElement && other is not DomDocument &&
                    !node.Contains(other) && ReferenceEquals(node.GetRootNode(), other.GetRootNode()) &&
                    !(ReferenceEquals(from, other) && node.NextSibling is null):
                    Count(from);
                    if (!ReferenceEquals(from, other))
                    {
                        // The two parents each count the move, whichever tree position they have.
                        other.MoveBefore(node, null);
                        Count(other);
                    }
                    else
                    {
                        other.MoveBefore(node, null);
                    }

                    break;
                case 3 when node is DomDocumentFragment && node.ParentNode is null && other is not DomDocument:
                    var children = node.ChildNodes.ToArray();
                    try
                    {
                        other.AppendChild(node);
                    }
                    catch (DomException)
                    {
                        break;
                    }

                    foreach (var _ in children)
                    {
                        Count(node);
                        Count(other);
                    }

                    break;
                case 4 when node.FirstChild is not null && random.Next(10) == 0:
                    node.ReplaceChildren();
                    Count(node);
                    break;
                default:
                    if (node is not DomElement || other is DomDocument { DocumentElement: not null } || ReferenceEquals(node.ParentNode, other))
                        break;
                    var before = node.ParentNode;
                    try
                    {
                        other.AppendChild(node);
                    }
                    catch (DomException)
                    {
                        break;
                    }

                    // The removal was counted before the node had its new parent.
                    var now = node.ParentNode;
                    Count(before);
                    Count(now);
                    break;
            }

            if (step % readEvery == 0)
            {
                foreach (var (counted, version) in expected.OrderBy(_ => random.Next()))
                    Assert.Equal(version, counted.TreeVersion);
            }
        }
    }

    [Theory(Timeout = 600000)]
    [InlineData(1)]
    [InlineData(100)]
    public void Tree_Versions_Count_Changes_That_Alternate_Between_A_Document_And_Template_Contents(int readEvery)
    {
        var document = CreateDocument(out var root);
        var deepest = root;
        for (var i = 0; i < 30; i++)
            deepest = (DomElement)deepest.AppendChild(document.CreateElement("div"));
        var template = (DomElement)deepest.AppendChild(document.CreateElement("template"));
        var contents = template.TemplateContents!;
        var inside = (DomElement)contents.AppendChild(document.CreateElement("p"));
        var counted = new DomNode[] { document, root, deepest, contents, inside }.Select(node => (Node: node, Before: node.TreeVersion)).ToArray();

        for (var round = 1UL; round <= 100; round++)
        {
            deepest.SetAttribute("a", round.ToString());
            inside.SetAttribute("a", round.ToString());
            if (round % (ulong)readEvery == 0)
                Assert.All(counted, node => Assert.Equal(node.Before + round, node.Node.TreeVersion));
        }

        // What is in the contents is no change of the template.
        Assert.Equal(0UL, template.TreeVersion);
    }

    [Theory(Timeout = 600000)]
    [InlineData(1)]
    [InlineData(30)]
    [InlineData(1_000_000)]
    public void Tree_Versions_Count_Every_Change_Once_Wherever_It_Is_In_Deep_Trees(int readEvery)
    {
        // Compared with counting each change at once in the node and all its ancestors.
        var random = new Random(readEvery);
        var expected = new Dictionary<DomNode, ulong>();
        void Count(DomNode? changed)
        {
            foreach (var node in changed?.InclusiveAncestors() ?? [])
                expected[node] = expected.GetValueOrDefault(node) + 1;
        }

        // Each of two documents has a deep tree, one in the contents of a template, one in a shadow tree and
        // one that is not in the document.
        var elements = new List<DomElement>();
        var fragments = new List<DomNode>();
        foreach (var document in new[] { new DomDocument(), new DomDocument() })
        {
            DomElement Append(DomNode place, string name)
            {
                var element = (DomElement)place.AppendChild(document.CreateElement(name));
                elements.Add(element);
                Count(place);
                return element;
            }

            var root = Append(document, "html");
            var contents = Append(root, "template").TemplateContents!;
            var shadowRoot = Append(root, "div").AttachShadow(DomShadowRootMode.Open);
            fragments.AddRange([contents, shadowRoot]);
            foreach (var top in new DomNode[] { root, contents, shadowRoot, document.CreateElement("i") })
            {
                var place = top;
                for (var i = 0; i < 60; i++)
                    place = Append(place, "i");
            }
        }

        for (var step = 1; step <= 20_000; step++)
        {
            var element = elements[random.Next(elements.Count)];
            var parent = element.ParentNode;
            var place = random.Next(20) == 0 ? fragments[random.Next(fragments.Count)] : elements[random.Next(elements.Count)];
            switch (random.Next(20))
            {
                case 0 when parent is not null:
                    element.Remove();
                    Count(parent);
                    break;
                case 1 when parent is not null && !ReferenceEquals(parent, place) && ReferenceEquals(element.GetRootNode(), place.GetRootNode()) && !element.Contains(place):
                    place.MoveBefore(element, null);
                    Count(parent);
                    Count(place);
                    break;
                case 2 when element.FirstChild is not null && random.Next(20) == 0:
                    element.TextContent = "";
                    Count(element);
                    break;
                case 3 or 4:
                    // To the end of a branch, so that the trees stay deep. Only what would be inside itself then is refused.
                    while (place.LastElementChild is { } last)
                        place = last;
                    if (IsInside(place, element))
                    {
                        Assert.Throws<DomException>(() => place.AppendChild(element));
                    }
                    else if (!ReferenceEquals(parent, place))
                    {
                        place.AppendChild(element);
                        Count(parent);
                        Count(place);
                    }

                    break;
                default:
                    element.SetAttribute("a", step.ToString());
                    Count(element);
                    break;
            }

            if (step % readEvery == 0)
            {
                var read = random.Next(2) == 0 ? element : element.GetRootNode();
                Assert.Equal(expected.GetValueOrDefault(read), read.TreeVersion);
            }
        }

        foreach (var node in elements.SelectMany(static element => element.InclusiveAncestors()).Concat(fragments).Distinct().OrderBy(_ => random.Next()))
            Assert.Equal(expected.GetValueOrDefault(node), node.TreeVersion);

        static bool IsInside(DomNode? node, DomNode other)
        {
            while (node is not null && !ReferenceEquals(node, other))
                node = node.ParentNode ?? (node as DomDocumentFragment)?.FragmentHost;
            return node is not null;
        }
    }

    [Fact(Timeout = 600000)]
    public void Tree_Versions_Count_Changes_In_Many_Places_Of_One_Branch()
    {
        // So many that the ancestors they have in common come apart, and together again, dozens of times.
        var document = CreateDocument(out var root);
        var branch = new List<DomElement> { root };
        while (branch.Count < 800)
            branch.Add((DomElement)branch[^1].AppendChild(document.CreateElement("i")));
        var before = branch.Select(static element => element.TreeVersion).ToArray();
        var changes = new ulong[branch.Count];
        var random = new Random(1);

        for (var step = 1; step <= 6000; step++)
        {
            var place = random.Next(branch.Count);
            branch[place].SetAttribute("a", step.ToString());
            changes[place]++;
            if (step % 500 != 0)
                continue;

            var here = 0UL;
            for (var i = branch.Count - 1; i >= 0; i--)
                Assert.Equal(before[i] + (here += changes[i]), branch[i].TreeVersion);
        }
    }

    [Fact(Timeout = 600000)]
    public void Threads_That_Read_Tree_Versions_At_Once_Count_A_Change_Once()
    {
        var document = CreateDocument(out var root);
        DomNode deepest = root;
        for (var i = 0; i < 200; i++)
            deepest = deepest.AppendChild(document.CreateElement("i"));
        var version = document.TreeVersion;

        for (var round = 1UL; round <= 200; round++)
        {
            ((DomElement)deepest).SetAttribute("a", round.ToString());
            Parallel.For(0, 4, _ => Assert.Equal(version + round, document.TreeVersion));
        }
    }

    [Fact(Timeout = 600000)]
    public void Threads_That_Read_The_Versions_Of_Several_Trees_At_Once_Count_A_Change_Once()
    {
        // Each round has a change in every tree, which no thread has read yet.
        var document = CreateDocument(out var root);
        var deepest = Enumerable.Range(0, 8).Select(_ =>
        {
            DomNode place = ((DomElement)root.AppendChild(document.CreateElement("template"))).TemplateContents!;
            for (var i = 0; i < 100; i++)
                place = place.AppendChild(document.CreateElement("i"));
            return (DomElement)place;
        }).Append(root).ToArray();
        var before = deepest.Select(element => element.GetRootNode().TreeVersion).ToArray();

        for (var round = 1UL; round <= 200; round++)
        {
            foreach (var element in deepest)
                element.SetAttribute("a", round.ToString());
            Parallel.For(0, 36, i => Assert.Equal(before[i % 9] + round, deepest[i % 9].GetRootNode().TreeVersion));
        }
    }

    [Fact(Timeout = 600000)]
    public void Trees_That_Were_Changed_And_Dropped_Do_Not_Stay_In_Memory()
    {
        // The nodes of each count some changes together, but the document knows nothing of that.
        var document = CreateDocument(out _);
        var trees = Enumerable.Range(0, 1000).Select(_ => ChangeAndDrop(document)).ToArray();
        GC.Collect();

        Assert.InRange(trees.Count(static tree => tree.IsAlive), 0, 10);
        GC.KeepAlive(document);

        [MethodImpl(MethodImplOptions.NoInlining)]
        static WeakReference ChangeAndDrop(DomDocument document)
        {
            var top = document.DocumentElement!.AppendChild(document.CreateElement("div"));
            var deepest = top;
            for (var i = 0; i < 10; i++)
                deepest = deepest.AppendChild(document.CreateElement("p"));
            ((DomElement)deepest).SetAttribute("a", "1");
            top.Remove();
            return new WeakReference(top);
        }
    }

    [Fact(Timeout = 600000)]
    public void A_Fragments_Children_Keep_Their_Order_And_Each_Report_Leaving_And_Arriving()
    {
        var document = CreateDocument(out var root);
        var last = root.AppendChild(document.CreateElement("last"));
        var fragment = document.CreateDocumentFragment();
        var children = Enumerable.Range(0, 4).Select(i => fragment.AppendChild(document.CreateElement("c" + i))).ToArray();
        var records = new List<DomMutationRecord>();
        document.Mutated += records.Add;

        root.InsertBefore(fragment, last);

        Assert.Equal([.. children, last], root.ChildNodes);
        Assert.Empty(fragment.ChildNodes);
        Assert.Equal(children.Reverse(), records.Take(4).Select(record => record.RemovedNodes!.Single()));
        Assert.Equal(children, records.Skip(4).Select(record => record.AddedNodes!.Single()));
        Assert.All(records.Take(4), record => Assert.Same(fragment, record.Target));
    }

    [Fact(Timeout = 600000)]
    public void A_Fragments_Child_That_A_Handler_Moves_Away_Still_Ends_Up_In_Place()
    {
        var document = CreateDocument(out var root);
        var fragment = document.CreateDocumentFragment();
        var first = fragment.AppendChild(document.CreateElement("a"));
        var second = fragment.AppendChild(document.CreateElement("b"));
        var elsewhere = document.CreateElement("div");
        void MoveFirst(DomMutationRecord record)
        {
            document.Mutated -= MoveFirst;
            elsewhere.AppendChild(first);
        }

        document.Mutated += MoveFirst;
        root.AppendChild(fragment);

        Assert.Equal([first, second], root.ChildNodes);
        Assert.Empty(elsewhere.ChildNodes);
    }
}
