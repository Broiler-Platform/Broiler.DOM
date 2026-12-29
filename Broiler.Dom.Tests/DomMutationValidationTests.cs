namespace Broiler.Dom.Tests;

public sealed class DomMutationValidationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Rejected_Replacement_Preserves_Children_Indexes_And_Mutations(bool cycle)
    {
        var document = new DomDocument();
        var parent = document.CreateElement("div");
        var child = document.CreateElement("span");
        child.Id = "original";
        document.AppendChild(parent);
        parent.AppendChild(child);
        var version = document.Version;
        var mutations = new List<DomMutationRecord>();
        document.Mutated += mutations.Add;

        var error = Assert.Throws<DomException>(() => parent.ReplaceChild(cycle ? parent : document, child));

        Assert.Equal("HierarchyRequestError", error.Name);
        Assert.Same(child, Assert.Single(parent.ChildNodes));
        Assert.Same(parent, child.ParentNode);
        Assert.Same(child, document.GetElementById("original"));
        Assert.Equal(version, document.Version);
        Assert.Empty(mutations);
    }

    // A shadow tree is inside its host and a template's contents are inside the template, although no
    // parent link says so. Accepted, the cycle would keep every walk to the root from ending.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_Element_Cannot_Go_Into_Its_Own_Shadow_Tree_Or_Template_Contents(bool template)
    {
        var document = new DomDocument();
        var element = document.CreateElement(template ? "template" : "div");
        var inside = template ? element.TemplateContents! : element.AttachShadow(DomShadowRootMode.Closed);
        var nested = document.CreateElement("template");
        inside.AppendChild(nested);
        var wrapper = document.CreateElement("div");
        wrapper.AppendChild(element);

        foreach (var parent in new DomNode[] { inside, nested, nested.TemplateContents! })
        {
            foreach (var node in new[] { element, wrapper })
                Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => parent.AppendChild(node)).Name);
        }

        Assert.Same(element, Assert.Single(wrapper.ChildNodes));
        Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => nested.ReplaceChildren(wrapper)).Name);
        Assert.Same(nested, Assert.Single(inside.ChildNodes));
        Assert.Empty(nested.ChildNodes);
    }

    // The same while nothing is in the shadow tree or the contents. Nearly every template is inserted like that, so
    // the check does not climb to the root then, and the empty fragment itself must be refused without it.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_Element_Cannot_Go_Into_Its_Own_Empty_Shadow_Tree_Or_Template_Contents(bool template)
    {
        var document = new DomDocument();
        (DomElement Element, DomDocumentFragment Inside) Create()
        {
            var element = document.CreateElement(template ? "template" : "div");
            return (element, template ? element.TemplateContents! : element.AttachShadow(DomShadowRootMode.Closed));
        }

        var (element, inside) = Create();
        var wrapper = document.CreateElement("div");
        wrapper.AppendChild(element);

        foreach (var node in new[] { element, wrapper })
        {
            Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => inside.AppendChild(node)).Name);
            Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => inside.MoveBefore(node, null)).Name);
        }

        Assert.Empty(inside.ChildNodes);
        Assert.Same(element, Assert.Single(wrapper.ChildNodes));

        // The empty one of another element takes it, and then that element has no place in the first.
        var (other, insideOther) = Create();
        insideOther.AppendChild(element);
        Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => inside.AppendChild(other)).Name);
        Assert.Equal("HierarchyRequestError", Assert.Throws<DomException>(() => inside.ReplaceChildren(other)).Name);

        Assert.Empty(inside.ChildNodes);
        Assert.Same(element, Assert.Single(insideOther.ChildNodes));
        Assert.Same(inside, inside.AppendChild(document.CreateElement("p")).ParentNode);
    }

    // The check goes up in large steps where many ancestors have had the same changes, and only as far as the root
    // of a tree that both nodes are in. Every node in a deep tree is tried on every other.
    [Theory]
    [InlineData("")]
    [InlineData("template")]
    [InlineData("shadow root")]
    public void An_Element_Goes_Anywhere_But_Into_Its_Own_Content(string between)
    {
        var document = new DomDocument();
        var path = new List<DomElement>();
        DomNode place = document;
        for (var i = 1; i <= 40; i++)
        {
            var crosses = between != "" && i % 13 == 0;
            path.Add((DomElement)place.AppendChild(document.CreateElement(crosses && between == "template" ? "template" : "div")));
            place = !crosses ? path[^1] : path[^1].TemplateContents ?? (DomNode)path[^1].AttachShadow(DomShadowRootMode.Closed);
        }

        for (var upper = 0; upper < path.Count; upper++)
        {
            for (var lower = upper; lower < path.Count; lower++)
            {
                Assert.Throws<DomException>(() => path[lower].AppendChild(path[upper]));
                Assert.Throws<DomException>(() => path[lower].MoveBefore(path[upper], null));
                if (lower == upper)
                    continue;

                var parent = path[lower].ParentNode!;
                path[upper].AppendChild(path[lower]);
                Assert.Same(path[upper], path[lower].ParentNode);
                parent.AppendChild(path[lower]);
            }
        }

        Assert.Equal(40, path.Count(static element => element.ParentNode is not null));
    }

    [Fact]
    public void Rejected_Document_Fragment_Replacement_Preserves_Both_Trees()
    {
        var document = new DomDocument();
        var root = document.CreateElement("html");
        document.AppendChild(root);
        var otherDocument = new DomDocument();
        var fragment = otherDocument.CreateDocumentFragment();
        fragment.AppendChild(otherDocument.CreateElement("one"));
        fragment.AppendChild(otherDocument.CreateElement("two"));
        var version = document.Version;
        var otherVersion = otherDocument.Version;

        Assert.Throws<DomException>(() => document.ReplaceChild(fragment, root));

        Assert.Same(root, document.DocumentElement);
        Assert.Equal(2, fragment.ChildNodes.Count);
        Assert.All(fragment.ChildNodes, child => Assert.Same(otherDocument, child.OwnerDocument));
        Assert.Equal(version, document.Version);
        Assert.Equal(otherVersion, otherDocument.Version);
    }

    [Theory]
    [InlineData("text")]
    [InlineData("second root")]
    [InlineData("late doctype")]
    public void Rejected_ReplaceChildren_Preserves_The_Document_And_Inputs(string invalidChild)
    {
        var document = new DomDocument();
        var original = document.CreateElement("html");
        document.AppendChild(original);
        var source = new DomDocument();
        var fragment = source.CreateDocumentFragment();
        var replacement = source.CreateElement("html");
        fragment.AppendChild(replacement);
        DomNode invalid = invalidChild switch
        {
            "text" => source.CreateTextNode("invalid"),
            "second root" => source.CreateElement("other"),
            _ => source.CreateDocumentType("html"),
        };
        fragment.AppendChild(invalid);
        var version = document.Version;
        var sourceVersion = source.Version;

        var error = Assert.Throws<DomException>(() => document.ReplaceChildren(fragment));

        Assert.Equal("HierarchyRequestError", error.Name);
        Assert.Same(original, Assert.Single(document.ChildNodes));
        Assert.Equal(new[] { replacement, invalid }, fragment.ChildNodes);
        Assert.Equal(version, document.Version);
        Assert.Equal(sourceVersion, source.Version);
    }

    [Fact]
    public void ReplaceChildren_Respects_Moves_Of_Children_Also_Supplied_In_A_Fragment()
    {
        var document = new DomDocument();
        var fragment = document.CreateDocumentFragment();
        var root = document.CreateElement("html");
        var doctype = document.CreateDocumentType("html");
        fragment.AppendChild(root);
        fragment.AppendChild(doctype);

        document.ReplaceChildren(root, fragment, root);

        Assert.Equal(new DomNode[] { doctype, root }, document.ChildNodes);
        Assert.Empty(fragment.ChildNodes);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Document_Root_Can_Be_Replaced_With_Element_Or_Fragment(bool useFragment)
    {
        var document = new DomDocument();
        var doctype = document.CreateDocumentType("html");
        var oldRoot = document.CreateElement("html");
        var newRoot = document.CreateElement("html");
        document.AppendChild(doctype);
        document.AppendChild(oldRoot);
        DomNode replacement = newRoot;
        if (useFragment)
        {
            replacement = document.CreateDocumentFragment();
            replacement.AppendChild(newRoot);
        }

        Assert.Same(oldRoot, document.ReplaceChild(replacement, oldRoot));

        Assert.Null(oldRoot.ParentNode);
        Assert.Same(newRoot, document.DocumentElement);
        Assert.Equal(new DomNode[] { doctype, newRoot }, document.ChildNodes);
    }

    [Fact]
    public void Replacement_With_Next_Sibling_Keeps_The_Remaining_Order()
    {
        var document = new DomDocument();
        var parent = document.CreateElement("div");
        var first = document.CreateElement("a");
        var second = document.CreateElement("b");
        var third = document.CreateElement("c");
        parent.AppendChild(first);
        parent.AppendChild(second);
        parent.AppendChild(third);

        parent.ReplaceChild(second, first);

        Assert.Equal(new DomNode[] { second, third }, parent.ChildNodes);
        Assert.Null(first.ParentNode);
    }

    [Fact]
    public void Document_Order_Is_Checked_Before_Moving_Or_Replacing_A_Child()
    {
        var document = new DomDocument();
        var doctype = document.CreateDocumentType("html");
        var root = document.CreateElement("html");
        var comment = document.CreateComment("tail");
        document.AppendChild(doctype);
        document.AppendChild(root);
        document.AppendChild(comment);
        var version = document.Version;

        Assert.Throws<DomException>(() => document.AppendChild(doctype));
        Assert.Throws<DomException>(() => document.InsertBefore(root, doctype));
        Assert.Throws<DomException>(() => document.ReplaceChild(doctype, comment));

        Assert.Equal(new DomNode[] { doctype, root, comment }, document.ChildNodes);
        Assert.Equal(version, document.Version);
    }
}
