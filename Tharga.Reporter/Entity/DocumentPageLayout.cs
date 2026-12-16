namespace Tharga.Reporter.Entity;

/// <summary>
/// How pages are arranged when the document opens. Set it on <see cref="DocumentProperties.PageLayout"/>.
/// </summary>
public enum DocumentPageLayout
{
    /// <summary>
    /// One page at a time.
    /// </summary>
    SinglePage,

    /// <summary>
    /// The pages in one column, scrolled continuously.
    /// </summary>
    OneColumn,

    /// <summary>
    /// The pages in two columns, scrolled continuously, odd-numbered pages on the left.
    /// </summary>
    TwoColumnLeft,

    /// <summary>
    /// The pages in two columns, scrolled continuously, odd-numbered pages on the right.
    /// </summary>
    TwoColumnRight,

    /// <summary>
    /// Two pages at a time, odd-numbered pages on the left (PDF 1.5).
    /// </summary>
    TwoPageLeft,

    /// <summary>
    /// Two pages at a time, odd-numbered pages on the right, as a printed book opens (PDF 1.5).
    /// </summary>
    TwoPageRight
}
