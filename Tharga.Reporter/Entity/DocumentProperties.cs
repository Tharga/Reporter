namespace Tharga.Reporter.Entity;

/// <summary>
/// Document-level settings written to the produced PDF: its metadata and how a reader opens it. Pass it to the
/// <see cref="Renderer"/> constructor. A setting left unset keeps the PDF default.
/// </summary>
public class DocumentProperties
{
    private readonly int? _version;

    /// <summary>
    /// The person or organisation that wrote the document.
    /// </summary>
    public string Author { get; set; }

    /// <summary>
    /// What the document is about.
    /// </summary>
    public string Subject { get; set; }

    /// <summary>
    /// The document title. Readers show it in the document properties, and in the title bar when
    /// <see cref="DocumentViewerPreferences.DisplayDocumentTitle"/> is set.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// The application that created the content the PDF was made from.
    /// </summary>
    public string Creator { get; set; }

    /// <summary>
    /// Words to find the document by, usually separated by commas.
    /// </summary>
    public string Keywords { get; init; }

    /// <summary>
    /// The language of the document text, as a language tag such as <c>sv-SE</c> or <c>en</c>. Screen readers use it
    /// to pronounce the text.
    /// </summary>
    public string Language { get; init; }

    /// <summary>
    /// How pages are arranged when the document opens. Unset, the reader shows one page at a time.
    /// </summary>
    public DocumentPageLayout? PageLayout { get; init; }

    /// <summary>
    /// Which side panel is open when the document opens, or whether it opens in full screen. Unset, no panel is
    /// open.
    /// </summary>
    public DocumentPageMode? PageMode { get; init; }

    /// <summary>
    /// How the reader presents its window: toolbars, menu bar, window size and reading direction. Unset, the
    /// reader's own settings apply.
    /// </summary>
    public DocumentViewerPreferences ViewerPreferences { get; init; }

    /// <summary>
    /// The PDF version, as ten times the version number: <c>14</c> is PDF 1.4, <c>17</c> is PDF 1.7 and <c>20</c> is
    /// PDF 2.0. Valid values are 12 to 17 and 20. Unset, the document is PDF 1.7.
    /// </summary>
    /// <remarks>
    /// Encryption set with <see cref="Renderer.Security"/> raises a version that is too old for it:
    /// <see cref="DocumentEncryption.Aes128"/> needs PDF 1.6 and <see cref="DocumentEncryption.Aes256"/> needs PDF 2.0.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not a PDF version.</exception>
    public int? Version
    {
        get => _version;
        init
        {
            if (value is not (null or (>= 12 and <= 17) or 20))
            {
                throw new ArgumentOutOfRangeException(nameof(Version), value, "A PDF version is 12 to 17 (PDF 1.2 to 1.7) or 20 (PDF 2.0).");
            }

            _version = value;
        }
    }
}
