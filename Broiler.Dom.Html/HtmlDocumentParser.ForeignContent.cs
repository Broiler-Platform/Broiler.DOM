// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   8
// Annotated:        8/8
// Exempt:           0
// Human-reviewed:   0/8
// IP risk:          Low
// Security risk:    High
// Criteria:         7/7
// Resource impact:  3/10 max
// Unverified:       8
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.Dom.Html;

// Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.5; IP=Low; Security=High; Resources=3; Fingerprint=CA4D8F
// Hairs-Falsified-If: an element written in an <svg> is created in the HTML namespace without being at an integration point or a tag that breaks out
// Hairs-Human:        PENDING
public sealed partial class HtmlDocumentParser
{
    // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.5; IP=Low; Security=High; Resources=3; Fingerprint=5DFCC0
    // Hairs-Falsified-If: a <div> start tag inside an <svg> becomes a child of the svg
    // Hairs-Human:        PENDING
    private sealed partial class TreeBuilder
    {
        /// <summary>
        /// Whether the tree construction dispatcher (HTML §13.2.6) sends <paramref name="token"/> to the
        /// rules for foreign content: the adjusted current node is an SVG or MathML element, and neither
        /// integration point rule makes the token HTML content again.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The adjusted current node is the current node here. The Standard substitutes the context
        /// element when a fragment's stack holds only the html element; this builder opens the context
        /// element itself — through the string wrapper, or, for an SVG or MathML context, as a copy in
        /// its own namespace (<see cref="ParseFragment(string, DomElement, HtmlParseOptions)"/>) — so it
        /// is already the current node.
        /// </para>
        /// <para>
        /// This used to be decided from the open elements' names: an <c>svg</c> or <c>math</c> open
        /// below the nearest integration point made it foreign content. It only switched the parse error
        /// report and the <c>&lt;/br&gt;</c> rule, because every element was created in the HTML
        /// namespace whatever the answer.
        /// </para>
        /// </remarks>
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6; IP=Low; Security=High; Resources=3; Fingerprint=CA330D
        // Hairs-Falsified-If: a start tag inside <svg><foreignObject> is processed by the rules for foreign content, so a <div> there is created in the SVG namespace
        // Hairs-Human:        PENDING
        private bool UsesForeignContentRules(HtmlToken token)
        {
            if (token.Type == TokenType.EndOfFile)
                return false;

            var node = CurrentNode;
            if (HtmlForeignContent.IsHtml(node))
                return false;

            var startTag = token.Type == TokenType.StartTag;
            var name = token.Name;

            if (HtmlForeignContent.IsMathMlTextIntegrationPoint(node) && (token.Type == TokenType.Character || startTag && name is not ("mglyph" or "malignmark")))
                return false;

            if (startTag && name == "svg" && string.Equals(node.NamespaceUri, DomNamespaces.MathMl, StringComparison.Ordinal) && node.LocalName == "annotation-xml")
                return false;

            return !(HtmlForeignContent.IsHtmlIntegrationPoint(node) && (startTag || token.Type == TokenType.Character));
        }

        // The rules for parsing tokens in foreign content (HTML §13.2.6.5). Returns false for a token
        // that is to be reprocessed under the rules for HTML content: a start tag or end tag that
        // breaks out of foreign content (after the foreign elements are popped), an end tag that
        // reaches an HTML element before an element of its name, and a DOCTYPE, which the HTML rules
        // already ignore and report.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.5; IP=Low; Security=High; Resources=3; Fingerprint=6537DB
        // Hairs-Falsified-If: a DOCTYPE inside an <svg> is swallowed without the report the HTML rules make
        // Hairs-Human:        PENDING
        private bool ProcessForeignContent(HtmlToken token)
        {
            switch (token.Type)
            {
                case TokenType.Character:
                    if (!string.IsNullOrEmpty(token.Data))
                        InsertText(CurrentNode, null, token.Data.Replace('\0', '\uFFFD'));
                    return true;
                case TokenType.Comment:
                    CurrentNode.AppendChild(_document.CreateComment(token.Data ?? string.Empty));
                    return true;
                case TokenType.StartTag:
                    return ProcessForeignStartTag(token);
                case TokenType.EndTag:
                    return ProcessForeignEndTag(token);
                default:
                    return false;
            }
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.5; IP=Low; Security=High; Resources=3; Fingerprint=32236D
        // Hairs-Falsified-If: a self-closing SVG element takes what follows it as children
        // Hairs-Human:        PENDING
        private bool ProcessForeignStartTag(HtmlToken token)
        {
            if (HtmlForeignContent.IsBreakout(token))
            {
                _errors?.Report("unexpected-html-element-in-foreign-content",
                    $"<{token.Name}> is an HTML element and ends the <{ForeignRootName()}> it is written in, as in a browser.",
                    token.SourceOffset);
                PopToHtmlContent();
                return false;
            }

            // "Any other start tag": an element in the adjusted current node's namespace. A
            // self-closing flag is acknowledged — the element is inserted and popped at once,
            // an SVG <script/> included, which this builder does not run.
            var current = CurrentNode;
            var element = HtmlForeignContent.CreateElement(_document, token, current.NamespaceUri!);
            current.AppendChild(element);
            if (!token.SelfClosing)
                Open(element, token);
            return true;
        }

        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.5; IP=Low; Security=High; Resources=3; Fingerprint=527983
        // Hairs-Falsified-If: a </p> inside an <svg> leaves the svg open
        // Hairs-Human:        PENDING
        private bool ProcessForeignEndTag(HtmlToken token)
        {
            var tag = token.Name ?? string.Empty;
            if (tag is "br" or "p")
            {
                _errors?.Report("unexpected-html-element-in-foreign-content",
                    $"</{tag}> is an HTML end tag and ends the <{ForeignRootName()}> it is written in, as in a browser.",
                    token.SourceOffset);
                PopToHtmlContent();
                return false;
            }

            // "Any other end tag": the nearest open element whose tag name, lowercased, is the
            // end tag's — unless an HTML element comes first, which hands the end tag to the
            // rules for HTML content. An SVG </script> is this case too: it pops the script.
            List<string>? stillOpen = null;
            for (var index = _openElements.Count - 1; index >= 0; index--)
            {
                var open = _openElements[index];
                if (index < _openElements.Count - 1 && HtmlForeignContent.IsHtml(open))
                    return false;
                if (index < _endTagFloor)
                    return true;

                if (string.Equals(open.TagName, tag, StringComparison.OrdinalIgnoreCase))
                {
                    if (stillOpen is not null)
                    {
                        _errors?.Report("end-tag-closes-open-elements",
                            $"</{tag}> also closes {ListElements(stillOpen)}, still open inside it.",
                            token.SourceOffset);
                    }

                    CloseFrom(index);
                    return true;
                }

                if (_errors is not null)
                    (stillOpen ??= []).Add(open.LocalName);
            }

            return true;
        }

        // Pops the open SVG and MathML elements a breakout token leaves (HTML §13.2.6.5): down to an
        // HTML element, an HTML integration point or a MathML text integration point. Never below the
        // floor — in a fragment whose context is an SVG or MathML element, that context element.
        // Hairs-AI:           Origin=AI; Spec=WHATWG-HTML s13.2.6.5; IP=Low; Security=High; Resources=3; Fingerprint=D2A0D4
        // Hairs-Falsified-If: a <p> in an <svg> inside a <foreignObject> closes the foreignObject too
        // Hairs-Human:        PENDING
        private void PopToHtmlContent()
        {
            while (_openElements.Count > _endTagFloor &&
                !HtmlForeignContent.IsHtml(CurrentNode) &&
                !HtmlForeignContent.IsHtmlIntegrationPoint(CurrentNode) &&
                !HtmlForeignContent.IsMathMlTextIntegrationPoint(CurrentNode))
            {
                CloseFrom(_openElements.Count - 1);
            }
        }

        /// <summary>The name of the outermost open <c>svg</c> or <c>math</c> element, for a message.</summary>
        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=F5D8B1
        // Hairs-Human:        PENDING
        private string ForeignRootName()
        {
            var root = "svg";
            for (var i = _openElements.Count - 1; !HtmlForeignContent.IsHtml(_openElements[i]); i--)
            {
                if (_openElements[i].LocalName is "svg" or "math")
                    root = _openElements[i].LocalName;
            }

            return root;
        }
    }
}
