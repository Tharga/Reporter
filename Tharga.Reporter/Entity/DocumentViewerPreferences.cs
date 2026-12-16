namespace Tharga.Reporter.Entity;

/// <summary>
/// How a PDF reader presents its window for the document. Set it on <see cref="DocumentProperties.ViewerPreferences"/>.
/// </summary>
/// <remarks>
/// These are requests to the reader. Desktop readers such as Adobe Acrobat honour most of them; browsers and mobile
/// readers often ignore them.
/// </remarks>
public sealed class DocumentViewerPreferences
{
    /// <summary>
    /// Hides the reader's toolbars while the document is open.
    /// </summary>
    public bool HideToolbar { get; init; }

    /// <summary>
    /// Hides the reader's menu bar while the document is open.
    /// </summary>
    public bool HideMenuBar { get; init; }

    /// <summary>
    /// Hides the rest of the reader's interface, such as scroll bars and navigation controls, leaving only the
    /// document.
    /// </summary>
    public bool HideWindowUI { get; init; }

    /// <summary>
    /// Sizes the reader's window to fit the first page.
    /// </summary>
    public bool FitWindow { get; init; }

    /// <summary>
    /// Places the reader's window in the centre of the screen.
    /// </summary>
    public bool CenterWindow { get; init; }

    /// <summary>
    /// Shows <see cref="DocumentProperties.Title"/> in the window's title bar instead of the file name.
    /// </summary>
    public bool DisplayDocumentTitle { get; init; }

    /// <summary>
    /// The reading direction, which decides the order of pages shown side by side. Unset, left to right.
    /// </summary>
    public DocumentReadingDirection? ReadingDirection { get; init; }
}

/// <summary>
/// The reading direction of a document. Set it on <see cref="DocumentViewerPreferences.ReadingDirection"/>.
/// </summary>
public enum DocumentReadingDirection
{
    /// <summary>
    /// Left to right, as in English and Swedish.
    /// </summary>
    LeftToRight,

    /// <summary>
    /// Right to left, as in Arabic and Hebrew.
    /// </summary>
    RightToLeft
}
