using System.Collections.Concurrent;
using System.Drawing;
using System.Xml;
using AwesomeAssertions;
using PdfSharp;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Tharga.Reporter.Entity.Element.Base;
using Tharga.Reporter.Tests.Rendering;
using Xunit;
using Font = Tharga.Reporter.Entity.Font;
using Image = Tharga.Reporter.Entity.Element.Image;
using Rectangle = Tharga.Reporter.Entity.Element.Rectangle;

namespace Tharga.Reporter.Tests.Docs;

/// <summary>
/// Holds every C# example of the documentation, copied line for line, so an example that stops compiling or rendering
/// fails the build. <see cref="Docs_examples_match_the_docs"/> checks that the documentation still shows exactly this code.
/// </summary>
public class Docs_examples
{
    [Fact]
    public void Index_minimal_example()
    {
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Hello, world!" });

        var template = new Template(section);
        var renderer = new Renderer(template);
        var pdfBytes = renderer.GetPdfBinary(PageSize.A4);

        File.WriteAllBytes("hello.pdf", pdfBytes);

        File.Written("hello.pdf").Should().StartWith("%PDF"u8.ToArray());
    }

    [Fact]
    public void Getting_started_margins_header_and_footer()
    {
        var section = new Section
        {
            Margin = new UnitRectangle { Left = "1cm", Top = "2cm", Right = "1cm", Bottom = "2cm" }
        };
        section.Header.Height = "2cm";
        section.Header.ElementList.Add(new Text { Value = "Invoice", Font = { Size = 18 } });

        section.Pane.ElementList.Add(new Text { Value = "Body content here." });

        section.Footer.Height = "1cm";
        section.Footer.ElementList.Add(new Text { Value = "Page {PageNumber} of {TotalPages}" });

        var pdf = new Renderer(new Template(section)).GetPdfBinary(PageSize.A4);

        pdf.Should().NotBeEmpty();
        DrawnStrings(new Template(section)).Should().Contain(["Invoice", "Page 1 of 1"]);
    }

    [Fact]
    public void Templates_template_and_sections()
    {
        {
            var section = new Section();
            section.Pane.ElementList.Add(new Text { Value = "Hello" });

            var template = new Template(section);

            Render(template);
        }
        {
            var first  = new Section();
            var second = new Section();

            var template = new Template(first);
            template.SectionList.Add(second);

            Render(template);
        }
    }

    [Fact]
    public void Templates_section_areas_margins_and_fonts()
    {
        var section = new Section();

        section.Header.Height = "2cm";
        section.Header.ElementList.Add(new Text { Value = "Statement of Account" });

        section.Pane.ElementList.Add(new TextBox
        {
            Value = "Body text that wraps across lines and pages.",
            Width = "100%"
        });

        section.Footer.Height = "1cm";
        section.Footer.ElementList.Add(new Text { Value = "Page {PageNumber} of {TotalPages}" });

        section.Margin = new UnitRectangle
        {
            Left   = "1cm",
            Top    = "2cm",
            Right  = "1cm",
            Bottom = "2cm",
        };

        section.DefaultFont = new Font
        {
            FontName = "Arial",
            Size = 12,
            Color = Color.Black
        };

        section.FontClasses["Heading"] = new Font { Size = 18, Bold = true };
        section.FontClasses["Small"]   = new Font { Size = 8, Color = Color.Gray };

        section.Pane.ElementList.Add(new Text { Value = "Invoice", FontClass = "Heading" });

        var table = new Table { HeaderFontClass = "Heading", ContentFontClass = "Small" };

        section.Pane.ElementList.Add(table);
        DrawnStrings(new Template(section)).Should().Contain(["Statement of Account", "Invoice", "Page 1 of 1"]);
    }

    [Fact]
    public void Templates_xml_round_trip()
    {
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Hello" });
        var template = new Template(section);

        XmlDocument xml = template.ToXml();

        Template loaded = Template.Load(xml);

        loaded.ToXml().OuterXml.Should().Be(xml.OuterXml);
    }

    [Fact]
    public void Elements()
    {
        var section = new Section();

        section.Pane.ElementList.Add(new Text
        {
            Value = "Invoice {InvoiceNumber}",
            Font = { Size = 14 },
            TextAlignment = TextBase.Alignment.Right
        });

        section.Pane.ElementList.Add(new TextBox
        {
            Value = "Long descriptive copy that needs to wrap across many lines.",
            Width = "100%",
            Top   = "5cm"
        });

        section.Pane.ElementList.Add(new BarCode
        {
            Code   = "1234567890",
            Left   = "8mm",
            Right  = "8mm",
            Top    = "18mm",
            Bottom = "18mm"
        });

        section.Pane.ElementList.Add(new Line
        {
            Thickness = "1mm",
            Color = Color.MidnightBlue
        });

        section.Pane.ElementList.Add(new Line
        {
            Top       = "10cm",
            Thickness = "0.5mm",
            Color     = Color.Black
        });

        section.Pane.ElementList.Add(new Rectangle
        {
            Left   = "25%",  Top    = "25%",
            Width  = "50%",  Height = "50%",
            BorderColor      = Color.Green,
            BackgroundColor  = Color.LightYellow
        });

        var table = new Table { Name = "InvoiceLines", Width = "100%" };
        table.AddColumn("{Item}", "Item", widthMode: Table.WidthMode.Spring);
        table.AddColumn("{Qty}", "Qty", "2cm", alignment: Table.Alignment.Right);
        table.AddColumn("{Price}", "Price", "3cm", alignment: Table.Alignment.Right);

        section.Pane.ElementList.Add(table);

        var rp = new ReferencePoint
        {
            Stack = ReferencePoint.StackMethod.Vertical,
            Top   = "3cm"
        };
        rp.ElementList.Add(new Text { Value = "First line" });
        rp.ElementList.Add(new TextBox { Value = "Body paragraph that wraps." });
        rp.ElementList.Add(new Text { Value = "Final line" });

        section.Pane.ElementList.Add(rp);

        var data = new DocumentData();
        data.Add("InvoiceNumber", "INV-00042");
        var lines = new DocumentDataTable("InvoiceLines");
        lines.AddRow(new Dictionary<string, string> { { "Item", "Widget" }, { "Qty", "2" }, { "Price", "10.00" } });
        data.Add(lines);
        DrawnStrings(new Template(section), data).Should().Contain(["Invoice INV-00042", "Widget", "10.00", "First line", "Final line"]);
    }

    [Fact]
    public void Elements_image()
    {
        var section = new Section();

        section.Header.ElementList.Add(new Image
        {
            Source = "https://example.com/logo.png",
            Left = "0", Top = "0",
            Width = "5cm"
        });

        section.Header.ElementList.Should().ContainSingle().Which.Should().BeOfType<Image>();
    }

    [Fact]
    public void Data_and_rendering_document_data()
    {
        var section = new Section();
        var template = new Template(section);

        var data = new DocumentData();
        data.Add("InvoiceNumber", "INV-00042");
        data.Add("CustomerName",  "Bob Lablow");

        section.Pane.ElementList.Add(new Text { Value = "Invoice {InvoiceNumber}" });

        var pdf = new Renderer(template, data).GetPdfBinary(PageSize.A4);

        pdf.Should().NotBeEmpty();
        DrawnStrings(template, data).Should().Contain("Invoice INV-00042");
    }

    [Fact]
    public void Data_and_rendering_table_data()
    {
        var lines = new DocumentDataTable("InvoiceLines");
        lines.Rows.Add(new DocumentDataTableData(new Dictionary<string, string>
        {
            { "Item", "Widget" }, { "Qty", "2" }, { "Price", "10.00" }
        }));
        lines.Rows.Add(new DocumentDataTableData(new Dictionary<string, string>
        {
            { "Item", "Gadget" }, { "Qty", "1" }, { "Price", "25.00" }
        }));

        var data = new DocumentData();
        data.Add(lines);

        data.GetDataTable("InvoiceLines").Rows.Should().HaveCount(2);
    }

    [Fact]
    public void Data_and_rendering_renderer_properties_and_security()
    {
        var template = new Template(new Section());
        var data = new DocumentData();
        var properties = new DocumentProperties { Title = "Title" };
        var ownerPassword = "owner";

        {
            var renderer = new Renderer(
                template,
                documentData: data,
                includeBackgroundObjects: true,
                documentProperties: properties,
                debug: false
            );

            byte[] pdf = renderer.GetPdfBinary(PageSize.A4);

            pdf.Should().NotBeEmpty();
        }
        {
            var props = new DocumentProperties
            {
                Title    = "Invoice INV-00042",
                Author   = "Acme Corp",
                Subject  = "Customer invoice",
                Creator  = "MyApp 1.2.0",
                Keywords = "invoice, 2026",
                Language = "sv-SE",
                PageLayout = DocumentPageLayout.TwoPageRight,
                PageMode   = DocumentPageMode.Bookmarks,
                ViewerPreferences = new DocumentViewerPreferences { DisplayDocumentTitle = true, FitWindow = true },
                Version = 17
            };

            var pdf = new Renderer(template, data, documentProperties: props).GetPdfBinary(PageSize.A4);

            pdf.Should().NotBeEmpty();
        }
        {
            var renderer = new Renderer(template, data)
            {
                Security = new DocumentSecurity
                {
                    OwnerPassword = ownerPassword,
                    PermitModifyDocument = false
                }
            };

            renderer.GetPdfBinary(PageSize.A4).Should().NotBeEmpty();
        }
    }

    [Fact]
    public void Data_and_rendering_page_formats()
    {
        var template = new Template(new Section());
        var renderer = new Renderer(template);

        renderer.GetPdfBinary(PageSize.A4);
        renderer.GetPdfBinary(PageSize.Letter);
        renderer.GetPdfBinary(PageSize.A5);

        renderer.GetPdfBinary(new PageFormat(customWidth: 100, customHeight: 150));

        renderer.GetPdfBinary(PageFormat.PlasticCard);
    }

    [Fact]
    public void Data_and_rendering_end_to_end()
    {
        var section = new Section
        {
            Margin = new UnitRectangle { Left = "1cm", Top = "2cm", Right = "1cm", Bottom = "2cm" }
        };

        section.Header.Height = "2cm";
        section.Header.ElementList.Add(new Text { Value = "Invoice {InvoiceNumber}", Font = { Size = 18 } });

        var table = new Table { Name = "Lines", Width = "100%" };
        table.AddColumn("{Item}", "Item", widthMode: Table.WidthMode.Spring);
        table.AddColumn("{Qty}", "Qty", "2cm", alignment: Table.Alignment.Right);
        table.AddColumn("{Price}", "Price", "3cm", alignment: Table.Alignment.Right);
        section.Pane.ElementList.Add(table);

        section.Footer.Height = "1cm";
        section.Footer.ElementList.Add(new Text { Value = "Page {PageNumber} of {TotalPages}" });

        var data = new DocumentData();
        data.Add("InvoiceNumber", "INV-00042");

        var lines = new DocumentDataTable("Lines");
        lines.Rows.Add(new DocumentDataTableData(new Dictionary<string, string>
        {
            { "Item", "Widget" }, { "Qty", "2" }, { "Price", "10.00" }
        }));
        data.Add(lines);

        var props = new DocumentProperties
        {
            Title  = "Invoice INV-00042",
            Author = "Acme Corp"
        };

        var pdf = new Renderer(new Template(section), data, documentProperties: props)
            .GetPdfBinary(PageSize.A4);

        File.WriteAllBytes("invoice.pdf", pdf);

        File.Written("invoice.pdf").Should().StartWith("%PDF"u8.ToArray());
        DrawnStrings(new Template(section), data).Should().Contain(["Invoice INV-00042", "Item", "Widget", "2", "10.00", "Page 1 of 1"]);
    }

    private static void Render(Template template)
    {
        new Renderer(template).GetPdfBinary(PageSize.A4).Should().NotBeEmpty();
    }

    private static IEnumerable<string> DrawnStrings(Template template, DocumentData data = null)
    {
        var graphics = new RecordingGraphicsFactory();
        new Renderer(graphics, template, data).GetPdfBinary(PageSize.A4);
        return graphics.Strings.Select(x => x.Text).ToArray();
    }

    /// <summary>
    /// Stands in for <see cref="System.IO.File"/> inside the examples, so an example that saves its PDF keeps its
    /// own wording while the test writes nothing to disk.
    /// </summary>
    private static class File
    {
        private static readonly ConcurrentDictionary<string, byte[]> Files = new();

        public static void WriteAllBytes(string path, byte[] bytes) => Files[path] = bytes;

        public static byte[] Written(string path) => Files[path];
    }
}
