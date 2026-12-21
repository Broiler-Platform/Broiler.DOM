namespace Broiler.Dom;

// Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=TBF
// Broiler-Human:        PENDING
public class DomDocumentFragment : DomNode
{
    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal DomDocumentFragment(DomDocument ownerDocument, DomElement? host = null)
        : base(DomNodeType.DocumentFragment, ownerDocument)
    {
        FragmentHost = host;
    }

    /// <summary>
    /// What the DOM calls this fragment's host: the template whose contents it is, or the element whose
    /// shadow root it is. A fragment that stands for itself has none.
    /// </summary>
    internal DomElement? FragmentHost { get; }

    // Broiler-AI:           Origin=AI; IP=None; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal override DomNode CloneShallow(DomDocument ownerDocument) =>
        new DomDocumentFragment(ownerDocument);
}
