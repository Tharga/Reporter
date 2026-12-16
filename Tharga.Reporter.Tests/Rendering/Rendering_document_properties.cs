using System.Text;
using AwesomeAssertions;
using PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Xunit;

namespace Tharga.Reporter.Tests.Rendering;

public class Rendering_document_properties
{
    private const string OwnerPassword = "owner-secret";

    [Fact]
    public void The_four_original_properties_are_written()
    {
        //Arrange
        var properties = new DocumentProperties { Author = "Author", Subject = "Subject", Title = "Title", Creator = "Creator" };

        //Act
        using var document = Render(properties);

        //Assert
        document.Info.Author.Should().Be("Author");
        document.Info.Subject.Should().Be("Subject");
        document.Info.Title.Should().Be("Title");
        document.Info.Creator.Should().Be("Creator");
    }

    [Fact]
    public void Settings_left_unset_keep_the_pdf_defaults()
    {
        //Act
        using var document = Render(new DocumentProperties { Title = "Title" });

        //Assert
        document.Version.Should().Be(17);
        document.PageLayout.Should().Be(PdfPageLayout.SinglePage);
        document.PageMode.Should().Be(PdfPageMode.UseNone);
        document.Language.Should().BeNullOrEmpty();
        document.Info.Keywords.Should().BeNullOrEmpty();
        ViewerPreferencesOf(document).Should().BeNull();
    }

    [Fact]
    public void Keywords_are_written()
    {
        //Act
        using var document = Render(new DocumentProperties { Keywords = "invoice, 2026" });

        //Assert
        document.Info.Keywords.Should().Be("invoice, 2026");
    }

    [Fact]
    public void The_language_is_written()
    {
        //Act
        using var document = Render(new DocumentProperties { Language = "sv-SE" });

        //Assert
        document.Language.Should().Be("sv-SE");
    }

    [Theory]
    [InlineData(DocumentPageLayout.SinglePage, PdfPageLayout.SinglePage)]
    [InlineData(DocumentPageLayout.OneColumn, PdfPageLayout.OneColumn)]
    [InlineData(DocumentPageLayout.TwoColumnLeft, PdfPageLayout.TwoColumnLeft)]
    [InlineData(DocumentPageLayout.TwoColumnRight, PdfPageLayout.TwoColumnRight)]
    [InlineData(DocumentPageLayout.TwoPageLeft, PdfPageLayout.TwoPageLeft)]
    [InlineData(DocumentPageLayout.TwoPageRight, PdfPageLayout.TwoPageRight)]
    public void The_page_layout_is_written(DocumentPageLayout layout, PdfPageLayout expected)
    {
        //Act
        using var document = Render(new DocumentProperties { PageLayout = layout });

        //Assert
        document.PageLayout.Should().Be(expected);
    }

    [Fact]
    public void Every_pdf_page_layout_has_a_document_page_layout()
    {
        Enum.GetValues<DocumentPageLayout>().Should().HaveCount(Enum.GetValues<PdfPageLayout>().Length);
    }

    [Theory]
    [InlineData(DocumentPageMode.None, PdfPageMode.UseNone)]
    [InlineData(DocumentPageMode.Bookmarks, PdfPageMode.UseOutlines)]
    [InlineData(DocumentPageMode.Thumbnails, PdfPageMode.UseThumbs)]
    [InlineData(DocumentPageMode.FullScreen, PdfPageMode.FullScreen)]
    [InlineData(DocumentPageMode.Layers, PdfPageMode.UseOC)]
    [InlineData(DocumentPageMode.Attachments, PdfPageMode.UseAttachments)]
    public void The_page_mode_is_written(DocumentPageMode mode, PdfPageMode expected)
    {
        //Act
        using var document = Render(new DocumentProperties { PageMode = mode });

        //Assert
        document.PageMode.Should().Be(expected);
    }

    [Fact]
    public void Every_pdf_page_mode_has_a_document_page_mode()
    {
        Enum.GetValues<DocumentPageMode>().Should().HaveCount(Enum.GetValues<PdfPageMode>().Length);
    }

    [Fact]
    public void Viewer_preferences_are_written()
    {
        //Arrange
        var properties = new DocumentProperties
        {
            ViewerPreferences = new DocumentViewerPreferences
            {
                HideToolbar = true,
                HideMenuBar = true,
                HideWindowUI = true,
                FitWindow = true,
                CenterWindow = true,
                DisplayDocumentTitle = true,
                ReadingDirection = DocumentReadingDirection.RightToLeft
            }
        };

        //Act
        var pdf = RenderBinary(properties);

        //Assert
        Encoding.Latin1.GetString(pdf).Should().Contain("/HideToolbar true");
        using var document = Open(pdf);
        var preferences = ViewerPreferencesOf(document);
        preferences.Should().NotBeNull();
        preferences.Elements.GetBoolean("/HideToolbar").Should().BeTrue();
        preferences.Elements.GetBoolean("/HideMenubar").Should().BeTrue();
        preferences.Elements.GetBoolean("/HideWindowUI").Should().BeTrue();
        preferences.Elements.GetBoolean("/FitWindow").Should().BeTrue();
        preferences.Elements.GetBoolean("/CenterWindow").Should().BeTrue();
        preferences.Elements.GetBoolean("/DisplayDocTitle").Should().BeTrue();
        preferences.Elements.GetName("/Direction").Should().Be("/R2L");
    }

    [Fact]
    public void Viewer_preferences_left_unset_are_false_and_have_no_reading_direction()
    {
        //Act
        using var document = Render(new DocumentProperties { ViewerPreferences = new DocumentViewerPreferences { FitWindow = true } });

        //Assert
        var preferences = ViewerPreferencesOf(document);
        preferences.Elements.GetBoolean("/FitWindow").Should().BeTrue();
        preferences.Elements.GetBoolean("/HideToolbar").Should().BeFalse();
        preferences.Elements.ContainsKey("/Direction").Should().BeFalse();
    }

    [Fact]
    public void A_left_to_right_reading_direction_is_written()
    {
        //Act
        using var document = Render(new DocumentProperties { ViewerPreferences = new DocumentViewerPreferences { ReadingDirection = DocumentReadingDirection.LeftToRight } });

        //Assert
        ViewerPreferencesOf(document).Elements.GetName("/Direction").Should().Be("/L2R");
    }

    [Theory]
    [InlineData(12, "%PDF-1.2")]
    [InlineData(14, "%PDF-1.4")]
    [InlineData(17, "%PDF-1.7")]
    [InlineData(20, "%PDF-2.0")]
    public void The_version_is_written(int version, string expectedHeader)
    {
        //Act
        var pdf = RenderBinary(new DocumentProperties { Version = version });

        //Assert
        Header(pdf).Should().Be(expectedHeader);
        using var document = Open(pdf);
        document.Version.Should().Be(version);
    }

    [Theory]
    [InlineData(11)]
    [InlineData(18)]
    [InlineData(19)]
    [InlineData(21)]
    [InlineData(2)]
    public void A_version_that_is_not_a_pdf_version_is_rejected(int version)
    {
        //Act
        var act = () => new DocumentProperties { Version = version };

        //Assert
        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName(nameof(DocumentProperties.Version));
    }

    [Theory]
    [InlineData(DocumentEncryption.Aes128, 14, 16)]
    [InlineData(DocumentEncryption.Aes256, 14, 20)]
    [InlineData(DocumentEncryption.Rc4With128Bits, 14, 14)]
    [InlineData(DocumentEncryption.Aes128, 17, 17)]
    public void Encryption_raises_a_version_too_old_for_it(DocumentEncryption encryption, int version, int expectedVersion)
    {
        //Arrange
        var renderer = new Renderer(CreateTemplate(), documentProperties: new DocumentProperties { Version = version })
        {
            Security = new DocumentSecurity { OwnerPassword = OwnerPassword, Encryption = encryption }
        };

        //Act
        var pdf = renderer.GetPdfBinary(PageSize.A4);

        //Assert
        Header(pdf).Should().Be($"%PDF-{expectedVersion / 10}.{expectedVersion % 10}");
        using var document = PdfReader.Open(new MemoryStream(pdf), OwnerPassword, PdfDocumentOpenMode.Modify);
        document.Version.Should().Be(expectedVersion);
    }

    private static PdfDocument Render(DocumentProperties properties)
    {
        return Open(RenderBinary(properties));
    }

    private static byte[] RenderBinary(DocumentProperties properties)
    {
        return new Renderer(CreateTemplate(), documentProperties: properties).GetPdfBinary(PageSize.A4);
    }

    private static PdfDocument Open(byte[] pdf)
    {
        return PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Modify);
    }

    // PdfDocument.ViewerPreferences fails on a document read back from a file (PDFsharp 6.2.4), so the
    // dictionary is read from the catalog directly.
    private static PdfDictionary ViewerPreferencesOf(PdfDocument document)
    {
        return document.Internals.Catalog.Elements.GetDictionary("/ViewerPreferences");
    }

    private static string Header(byte[] pdf)
    {
        return Encoding.Latin1.GetString(pdf, 0, 8);
    }

    private static Template CreateTemplate()
    {
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Hello" });
        return new Template(section);
    }
}
