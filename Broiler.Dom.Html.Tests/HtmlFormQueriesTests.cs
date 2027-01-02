using System.Collections.Generic;
using System.Text.RegularExpressions;
using Broiler.Dom;
using Xunit;

namespace Broiler.Dom.Html.Tests;

public sealed class HtmlFormQueriesTests
{
    [Theory(Timeout = 600000)]
    [InlineData("button", true)]
    [InlineData("fieldset", true)]
    [InlineData("input", true)]
    [InlineData("object", true)]
    [InlineData("output", true)]
    [InlineData("select", true)]
    [InlineData("textarea", true)]
    [InlineData("BUTTON", true)]
    [InlineData("Input", true)]
    [InlineData("div", false)]
    [InlineData("form", false)]
    [InlineData("span", false)]
    [InlineData("p", false)]
    [InlineData("a", false)]
    public void IsListedFormControl_Identifies_Spec_Tags(string tagName, bool expected)
    {
        var doc = new DomDocument();
        var el = doc.CreateElement(tagName);
        Assert.Equal(expected, HtmlFormQueries.IsListedFormControl(el));
    }

    [Fact(Timeout = 600000)]
    public void IsRadioInput_And_IsCheckboxInput_Identify_Types()
    {
        var doc = new DomDocument();
        var radio = doc.CreateElement("input");
        radio.SetAttribute("type", "radio");

        var checkbox = doc.CreateElement("input");
        checkbox.SetAttribute("type", "checkbox");

        var text = doc.CreateElement("input");
        text.SetAttribute("type", "text");

        var div = doc.CreateElement("div");
        div.SetAttribute("type", "radio");

        Assert.True(HtmlFormQueries.IsRadioInput(radio));
        Assert.False(HtmlFormQueries.IsCheckboxInput(radio));

        Assert.True(HtmlFormQueries.IsCheckboxInput(checkbox));
        Assert.False(HtmlFormQueries.IsRadioInput(checkbox));

        Assert.False(HtmlFormQueries.IsRadioInput(text));
        Assert.False(HtmlFormQueries.IsCheckboxInput(text));

        Assert.False(HtmlFormQueries.IsRadioInput(div));
    }

    [Fact(Timeout = 600000)]
    public void GetFormOwner_Resolves_Ancestor_Form()
    {
        var doc = new DomDocument();
        var root = doc.CreateElement("div");
        doc.AppendChild(root);

        var form = doc.CreateElement("form");
        var div = doc.CreateElement("div");
        var input = doc.CreateElement("input");

        div.AppendChild(input);
        form.AppendChild(div);
        root.AppendChild(form);

        Assert.Same(form, HtmlFormQueries.GetFormOwner(input));
    }

    /// <summary>
    /// The parser gives a control the form that is open in the markup, also if the control does not get into
    /// that form (HTML §13.2.6.1): in old pages one stands between a table and its rows, and is empty.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<table><form><tr><td><input><td><select></select></form></table><input>", "0,0,-", "0,1")]
    [InlineData("<div><form></div><input><button></button></form><input>", "0,0,-", "0,1")]
    [InlineData("<table><form></form><tr><td><input></table>", "-", "")]
    [InlineData("<table><form><tr><td><input form=x><input></form></table><form id=x></form>", "1,0", "1; 0")]
    // The table is in the first form, and the second is open.
    [InlineData("<form><div></form><table><form><tr><td><input></table>", "1", "; 0")]
    // The third form of this page is ignored, being in one.
    [InlineData("<form><input></form><table><form><tr><td><form><input></table>", "0,1", "0; 1")]
    // The first form has ended in front of the </b>, so that takes the div out of it, with all that is open in the div.
    [InlineData("<b><form><div></form></b><table><form><tr><td><input></table>", "1", "; 0")]
    [InlineData("<b><form><i><div></form></b></div><table><form><tr><td><input></table>", "1", "; 0")]
    [InlineData("<div><form><b><section></form></b><table><form><tr><td><input></table>", "1", "; 0")]
    [InlineData("<b><form><div><div><div><div><div><div><div><div><div></form></b><table><form><tr><td><input></table>", "1", "; 0")]
    // It takes no more than eight blocks out, so the ninth stays in the second form.
    [InlineData("<b><form><div></form><div><div><div><div><div><div><div><form><div></form></b><table><form><tr><td><input></table>", "2", "; ; 0")]
    // A form that is still open leaves the <b> itself, with the input in it.
    [InlineData("<b><form><table><td></form></table><table><form></table></b><input>", "1", "; 0")]
    // An SVG element of the name does not take the control from the form.
    [InlineData("<form><svg><form><foreignObject><input>", "0", "0; ")]
    // A form's controls are at any depth, also after one that is nested deeper.
    [InlineData("<form><div><div><input><div><input></div></div><input></div></form><input>", "0,0,0,-", "0,1,2")]
    [InlineData("<form><div></form><form><div><input></div></form><table><form><tr><td><input></table><input>", "1,2,2", "; 0; 1,2")]
    public void The_Parser_Gives_A_Control_The_Form_That_Is_Open(string html, string owners, string elements)
    {
        var all = HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document.Descendants().OfType<DomElement>().ToList();
        var forms = all.Where(element => element.LocalName == "form").ToList();
        var controls = all.Where(HtmlFormQueries.IsListedFormControl).ToList();

        Assert.Equal(owners, string.Join(",", controls.Select(control =>
            HtmlFormQueries.GetFormOwner(control) is { } form ? forms.IndexOf(form).ToString() : "-")));
        Assert.Equal(elements, string.Join("; ", forms.Select(form =>
            string.Join(",", HtmlFormQueries.GetFormElements(form).Select(control => controls.IndexOf(control))))));
    }

    /// <summary>
    /// A query for many controls remembers what it has found out about their tree. Each still has the owner that it has
    /// when it is asked for alone: in a document, in a fragment, and in a copy that is in a document or in none.
    /// </summary>
    [Theory(Timeout = 600000)]
    // Forms in forms, which a page gets by leaving something open in one that ends.
    [InlineData("<r><form><div><r><section><r></form><form><div><r></form><r></div><r></section><r></div><r>", "-,0,0,1,1,0,0,-", "-,0,0,1,1,0,0,-")]
    [InlineData("<form><div></form><table><form><tr><td><r><div><r></form></table><r></div><r><form><r>", "1,1,0,-,2", "1,1,0,-,2")]
    // Two forms have the id that a control names, and none has it.
    [InlineData("<r form=f><form id=f><r><r form=f></form><form id=f><r form=f><r form=g></form><r form=g><form id=g></form><r form=h>",
        "0,0,0,0,2,2,-", "0,0,0,0,2,2,-")]
    // Another element has it before the form does. Only the index of a document finds that one.
    [InlineData("<p id=f></p><r form=f><form id=f><r></form><r form=f>", "-,0,-", "0,0,0")]
    public void Many_Controls_Have_The_Owners_That_Each_Has_Alone(string html, string inDocument, string inFragment)
    {
        AssertAllOwners(html.Replace("<r", "<input type=radio name=r"), inDocument, inFragment);

        // Only what is far from the forms is remembered.
        var (start, end) = (string.Concat(Enumerable.Repeat("<div>", 20)), string.Concat(Enumerable.Repeat("</div>", 20)));
        AssertAllOwners(Regex.Replace(html, "<r([^>]*)>", $"{start}<input type=radio name=r$1>{end}"), inDocument, inFragment);
    }

    private static void AssertAllOwners(string html, string inDocument, string inFragment)
    {
        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document;
        var fragment = HtmlDocumentParser.ParseFragment(html, "div").Fragment;
        var copy = new DomDocument();
        copy.AppendChild(copy.ImportNode(document.DocumentElement!, deep: true));

        AssertOwners(document, inDocument);
        AssertOwners(fragment, inFragment);
        AssertOwners(copy);
        AssertOwners(copy.DocumentElement!.CloneNode(deep: true));

        static void AssertOwners(DomNode tree, string? expected = null)
        {
            var elements = tree.InclusiveDescendants().OfType<DomElement>().ToList();
            var forms = elements.Where(element => element.LocalName == "form").ToList();
            var radios = elements.Where(HtmlFormQueries.IsRadioInput).ToList();
            var owners = radios.Select(HtmlFormQueries.GetFormOwner).ToList();

            if (expected is not null)
                Assert.Equal(expected, string.Join(",", owners.Select(owner => owner is null ? "-" : forms.IndexOf(owner).ToString())));
            Assert.All(forms, form => Assert.Equal(radios.Where((_, i) => owners[i] == form), HtmlFormQueries.GetFormElements(form)));
            Assert.All(radios, (radio, index) =>
                Assert.Equal(radios.Where((_, i) => owners[i] == owners[index]), HtmlFormQueries.GetRadioGroupElements(radio)));
        }
    }

    [Fact(Timeout = 600000)]
    public void A_Control_That_Leaves_The_Tree_Or_Goes_Into_Another_Form_Leaves_The_One_Of_The_Parser()
    {
        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE html><table><form><tr><td><input></form></table><form></form>").Document;
        var forms = document.GetElementsByTagName("form").ToList();
        var input = document.GetElementsByTagName("input").Single();
        Assert.Same(forms[0], HtmlFormQueries.GetFormOwner(input));

        forms[1].AppendChild(input);
        Assert.Same(forms[1], HtmlFormQueries.GetFormOwner(input));
        Assert.Empty(HtmlFormQueries.GetFormElements(forms[0]));

        input.Remove();
        Assert.Null(HtmlFormQueries.GetFormOwner(input));
    }

    /// <summary>What is in a template has nothing to do with the forms of the page, also when a script takes it out.</summary>
    [Fact(Timeout = 600000)]
    public void A_Control_In_A_Template_Has_No_Form_Of_The_Page()
    {
        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE html><form><template><input></template></form>").Document;
        var input = document.GetElementsByTagName("template").Single().TemplateContents!.FirstChild!;

        document.Body!.AppendChild(input);

        Assert.Null(HtmlFormQueries.GetFormOwner((DomElement)input));
    }

    [Fact(Timeout = 600000)]
    public void GetFormOwner_Resolves_Form_Attribute_In_Document_And_Fragment()
    {
        var doc = new DomDocument();
        var root = doc.CreateElement("div");
        doc.AppendChild(root);

        var form1 = doc.CreateElement("form");
        form1.Id = "f1";
        var form2 = doc.CreateElement("form");
        form2.Id = "f2";
        var notAForm = doc.CreateElement("div");
        notAForm.Id = "not-form";

        // input inside form1, but form attribute points to f2
        var input1 = doc.CreateElement("input");
        input1.SetAttribute("form", "f2");
        form1.AppendChild(input1);

        // input referencing nonexistent form
        var input2 = doc.CreateElement("input");
        input2.SetAttribute("form", "missing");

        // input referencing non-form element
        var input3 = doc.CreateElement("input");
        input3.SetAttribute("form", "not-form");

        root.AppendChild(form1);
        root.AppendChild(form2);
        root.AppendChild(notAForm);
        root.AppendChild(input2);
        root.AppendChild(input3);

        Assert.Same(form2, HtmlFormQueries.GetFormOwner(input1));
        Assert.Null(HtmlFormQueries.GetFormOwner(input2));
        Assert.Null(HtmlFormQueries.GetFormOwner(input3));

        // Fragment (non-document root)
        var fragment = doc.CreateDocumentFragment();
        var fragForm = doc.CreateElement("form");
        fragForm.Id = "frag-f";
        var fragInput = doc.CreateElement("input");
        fragInput.SetAttribute("form", "frag-f");
        fragment.AppendChild(fragForm);
        fragment.AppendChild(fragInput);

        Assert.Same(fragForm, HtmlFormQueries.GetFormOwner(fragInput));
    }

    [Fact(Timeout = 600000)]
    public void GetFormElements_Collects_Form_Elements_In_Tree_Order()
    {
        var doc = new DomDocument();
        var root = doc.CreateElement("div");
        doc.AppendChild(root);

        var externalInputBefore = doc.CreateElement("input");
        externalInputBefore.SetAttribute("form", "my-form");

        var form = doc.CreateElement("form");
        form.Id = "my-form";

        var childInput = doc.CreateElement("input");
        var childSelect = doc.CreateElement("select");
        var nonListedSpan = doc.CreateElement("span");
        var otherFormInput = doc.CreateElement("input");
        otherFormInput.SetAttribute("form", "other-form");

        form.AppendChild(childInput);
        form.AppendChild(nonListedSpan);
        form.AppendChild(childSelect);
        form.AppendChild(otherFormInput);

        var externalInputAfter = doc.CreateElement("textarea");
        externalInputAfter.SetAttribute("form", "my-form");

        root.AppendChild(externalInputBefore);
        root.AppendChild(form);
        root.AppendChild(externalInputAfter);

        var elements = HtmlFormQueries.GetFormElements(form);
        Assert.Equal(4, elements.Count);
        Assert.Same(externalInputBefore, elements[0]);
        Assert.Same(childInput, elements[1]);
        Assert.Same(childSelect, elements[2]);
        Assert.Same(externalInputAfter, elements[3]);
    }

    [Fact(Timeout = 600000)]
    public void GetRadioGroupElements_Scopes_By_Form_Owner_And_Name()
    {
        var doc = new DomDocument();
        var root = doc.CreateElement("div");
        doc.AppendChild(root);

        var form1 = doc.CreateElement("form");
        var r1_f1 = doc.CreateElement("input");
        r1_f1.SetAttribute("type", "radio");
        r1_f1.SetAttribute("name", "gender");

        var r2_f1 = doc.CreateElement("input");
        r2_f1.SetAttribute("type", "radio");
        r2_f1.SetAttribute("name", "gender");

        var diffName = doc.CreateElement("input");
        diffName.SetAttribute("type", "radio");
        diffName.SetAttribute("name", "color");

        form1.AppendChild(r1_f1);
        form1.AppendChild(r2_f1);
        form1.AppendChild(diffName);

        var form2 = doc.CreateElement("form");
        var r1_f2 = doc.CreateElement("input");
        r1_f2.SetAttribute("type", "radio");
        r1_f2.SetAttribute("name", "gender");
        form2.AppendChild(r1_f2);

        root.AppendChild(form1);
        root.AppendChild(form2);

        var groupF1 = HtmlFormQueries.GetRadioGroupElements(r1_f1);
        Assert.Equal(2, groupF1.Count);
        Assert.Same(r1_f1, groupF1[0]);
        Assert.Same(r2_f1, groupF1[1]);

        var groupF2 = HtmlFormQueries.GetRadioGroupElements(r1_f2);
        Assert.Single(groupF2);
        Assert.Same(r1_f2, groupF2[0]);

        // Unnamed radio
        var unnamed = doc.CreateElement("input");
        unnamed.SetAttribute("type", "radio");
        form1.AppendChild(unnamed);
        Assert.Single(HtmlFormQueries.GetRadioGroupElements(unnamed));
    }

    [Fact(Timeout = 600000)]
    public void IsFormControlDisabled_Checks_Control_And_Ancestor_Fieldset_And_Legend()
    {
        var doc = new DomDocument();
        var root = doc.CreateElement("div");
        doc.AppendChild(root);

        var fieldset = doc.CreateElement("fieldset");
        fieldset.SetAttribute("disabled", "");

        var firstLegend = doc.CreateElement("legend");
        var inputInFirstLegend = doc.CreateElement("input");
        firstLegend.AppendChild(inputInFirstLegend);

        var secondLegend = doc.CreateElement("legend");
        var inputInSecondLegend = doc.CreateElement("input");
        secondLegend.AppendChild(inputInSecondLegend);

        var normalInputInFieldset = doc.CreateElement("input");

        var selfDisabledInput = doc.CreateElement("input");
        selfDisabledInput.SetAttribute("disabled", "");

        fieldset.AppendChild(firstLegend);
        fieldset.AppendChild(secondLegend);
        fieldset.AppendChild(normalInputInFieldset);
        root.AppendChild(fieldset);
        root.AppendChild(selfDisabledInput);

        Assert.True(HtmlFormQueries.IsFormControlDisabled(selfDisabledInput));
        Assert.True(HtmlFormQueries.IsFormControlDisabled(normalInputInFieldset));
        Assert.False(HtmlFormQueries.IsFormControlDisabled(inputInFirstLegend));
        Assert.True(HtmlFormQueries.IsFormControlDisabled(inputInSecondLegend));
    }

    /// <summary>
    /// A disabled fieldset does not disable what is in its first legend (HTML §4.10.18.5), however deep it is in there
    /// and whatever comes before the legend. <c>:disabled</c> has the same answers in Chromium.
    /// </summary>
    [Theory(Timeout = 600000)]
    [InlineData("<fieldset disabled><legend><label>x <input></label></legend></fieldset>", false)]
    [InlineData("<fieldset disabled><p>text</p><legend><input></legend></fieldset>", false)]
    [InlineData("<fieldset disabled><legend><fieldset><input></fieldset></legend></fieldset>", false)]
    // The first legend is the first that is a child of the fieldset.
    [InlineData("<fieldset disabled><fieldset><legend>x</legend></fieldset><legend><input></legend></fieldset>", false)]
    [InlineData("<fieldset disabled><div><legend><input></legend></div></fieldset>", true)]
    [InlineData("<fieldset disabled><p>text</p><legend>x</legend><legend><label><input></label></legend></fieldset>", true)]
    // Each disabled fieldset around the control has to have it in its own first legend.
    [InlineData("<fieldset disabled><legend><fieldset disabled><legend><input></legend></fieldset></legend></fieldset>", false)]
    [InlineData("<fieldset disabled><legend><fieldset disabled><input></fieldset></legend></fieldset>", true)]
    [InlineData("<fieldset disabled><fieldset disabled><legend><input></legend></fieldset></fieldset>", true)]
    // The attribute counts, and not its value.
    [InlineData("<fieldset><input></fieldset>", false)]
    [InlineData("<fieldset disabled=false><input></fieldset>", true)]
    [InlineData("<fieldset disabled><legend><input disabled=false></legend></fieldset>", true)]
    public void IsFormControlDisabled_Exempts_What_Is_In_The_First_Legend_Of_A_Disabled_Fieldset(string html, bool expected)
    {
        var document = HtmlDocumentParser.ParseDocument("<!DOCTYPE html>" + html).Document;
        var input = document.GetElementsByTagName("input").Single();

        Assert.Equal(expected, HtmlFormQueries.IsFormControlDisabled(input));
    }

    [Fact(Timeout = 600000)]
    public void GetDefaultValue_And_GetDefaultChecked_Reflect_Markup()
    {
        var doc = new DomDocument();
        var input = doc.CreateElement("input");
        input.SetAttribute("value", "initial");
        input.SetAttribute("checked", "");

        Assert.Equal("initial", HtmlFormQueries.GetDefaultValue(input));
        Assert.True(HtmlFormQueries.GetDefaultChecked(input));

        var inputEmpty = doc.CreateElement("input");
        Assert.Equal(string.Empty, HtmlFormQueries.GetDefaultValue(inputEmpty));
        Assert.False(HtmlFormQueries.GetDefaultChecked(inputEmpty));

        var textarea = doc.CreateElement("textarea");
        textarea.AppendChild(doc.CreateTextNode("line 1\nline 2"));
        Assert.Equal("line 1\nline 2", HtmlFormQueries.GetDefaultValue(textarea));
    }
}
