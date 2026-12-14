namespace Tharga.Reporter.Entity;

/// <summary>
/// Which side panel is open when the document opens, or whether it opens in full screen. Set it on
/// <see cref="DocumentProperties.PageMode"/>.
/// </summary>
public enum DocumentPageMode
{
    /// <summary>
    /// No side panel.
    /// </summary>
    None,

    /// <summary>
    /// The bookmarks panel (the document outline).
    /// </summary>
    Bookmarks,

    /// <summary>
    /// The page thumbnails panel.
    /// </summary>
    Thumbnails,

    /// <summary>
    /// Full screen, with no menu bar, window controls or other windows.
    /// </summary>
    FullScreen,

    /// <summary>
    /// The layers panel (optional content groups, PDF 1.5).
    /// </summary>
    Layers,

    /// <summary>
    /// The attachments panel (PDF 1.6).
    /// </summary>
    Attachments
}
