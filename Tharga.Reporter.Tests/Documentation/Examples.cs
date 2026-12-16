using System.Drawing;
using System.Xml;
using PdfSharp;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Tharga.Reporter.Entity.Element.Base;
using Tharga.Reporter.Fonts;
using Rectangle = Tharga.Reporter.Entity.Element.Rectangle;

namespace Tharga.Reporter.Tests.Documentation;

/// <summary>
/// The code examples of the documentation, copied as they are, so they have to compile. They are not run: some write files
/// or download images. <see cref="Documentation_Tests"/> checks that every example in the documentation is here.
/// </summary>
internal static class Examples
{
    // docs/index.md

    internal static void Quick_start()
    {
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Hello, world!" });

        var template = new Template(section);
        var renderer = new Renderer(template);
        var pdfBytes = renderer.GetPdfBinary(PageSize.A4);

        File.WriteAllBytes("hello.pdf", pdfBytes);
    }

    // docs/articles/getting-started.md

    internal static void Minimal_example()
    {
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Hello, world!" });

        var template = new Template(section);
        var renderer = new Renderer(template);
        var pdfBytes = renderer.GetPdfBinary(PageSize.A4);

        File.WriteAllBytes("hello.pdf", pdfBytes);
    }

    internal static void Margins_header_and_footer()
    {
        var section = new Section
        {
            Margin = new UnitRectangle { Left = "1cm", Top = "2cm", Right = "1cm", Bottom = "2cm" }
        };
        section.Header.Height = "2cm";
        section.Header.ElementList.Add(new Text { Value = "Invoice", Font = new Font { Size = 18 } });

        section.Pane.ElementList.Add(new Text { Value = "Body content here." });

        section.Footer.Height = "1cm";
        section.Footer.ElementList.Add(new Text { Value = "Page {PageNumber} of {TotalPages}" });

        var pdf = new Renderer(new Template(section)).GetPdfBinary(PageSize.A4);
    }

    // docs/articles/templates.md

    internal static void Template_with_one_section()
    {
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Hello" });

        var template = new Template(section);
    }

    internal static void Template_with_two_sections()
    {
        var first  = new Section();
        var second = new Section();

        var template = new Template(first);
        template.SectionList.Add(second);
    }

    internal static void Section_areas()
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
    }

    internal static void Margins()
    {
        var section = new Section();

        section.Margin = new UnitRectangle
        {
            Left   = "1cm",
            Top    = "2cm",
            Right  = "1cm",
            Bottom = "2cm",
        };
    }

    internal static void Default_font()
    {
        var section = new Section();

        section.DefaultFont = new Font
        {
            FontName = "Arial",
            Size = 12,
            Color = Color.Black
        };
    }

    internal static void Font_classes()
    {
        var section = new Section();

        section.FontClasses["Heading"] = new Font { Size = 18, Bold = true };
        section.FontClasses["Small"]   = new Font { Size = 8, Color = Color.Gray };

        section.Pane.ElementList.Add(new Text { Value = "Invoice", FontClass = "Heading" });

        var table = new Table { HeaderFontClass = "Heading", ContentFontClass = "Small" };
    }

    internal static void Xml_round_trip()
    {
        var template = new Template(new Section());

        XmlDocument xml = template.ToXml();
        // ... persist xml ...

        Template loaded = Template.Load(xml);
    }

    // docs/articles/elements.md

    internal static void Text_element()
    {
        var section = new Section();

        section.Pane.ElementList.Add(new Text
        {
            Value = "Invoice {InvoiceNumber}",
            Font = new Font { Size = 14 },
            TextAlignment = TextBase.Alignment.Right
        });
    }

    internal static void TextBox_element()
    {
        var section = new Section();

        section.Pane.ElementList.Add(new TextBox
        {
            Value = "Long descriptive copy that needs to wrap across many lines.",
            Width = "100%",
            Top   = "5cm"
        });
    }

    internal static void Image_element()
    {
        var section = new Section();

        section.Header.ElementList.Add(new Image
        {
            Source = "https://example.com/logo.png",
            Left = "0", Top = "0",
            Width = "5cm"
        });
    }

    internal static void BarCode_element()
    {
        var section = new Section();

        section.Pane.ElementList.Add(new BarCode
        {
            Code   = "1234567890",
            Left   = "8mm",
            Right  = "8mm",
            Top    = "18mm",
            Bottom = "18mm"
        });
    }

    internal static void Line_element()
    {
        var section = new Section();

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
    }

    internal static void Rectangle_element()
    {
        var section = new Section();

        section.Pane.ElementList.Add(new Rectangle
        {
            Left   = "25%",  Top    = "25%",
            Width  = "50%",  Height = "50%",
            BorderColor      = Color.Green,
            BackgroundColor  = Color.LightYellow
        });
    }

    internal static void Table_element()
    {
        var section = new Section();

        var table = new Table
        {
            Name = "InvoiceLines",
            Width = "100%"
        };
        table.AddColumn("{Item}",  "Item",  "60%");
        table.AddColumn("{Qty}",   "Qty",   "20%", alignment: Table.Alignment.Right);
        table.AddColumn("{Price}", "Price", "20%", alignment: Table.Alignment.Right);

        section.Pane.ElementList.Add(table);
    }

    internal static void ReferencePoint_element()
    {
        var section = new Section();

        var rp = new ReferencePoint
        {
            Stack = ReferencePoint.StackMethod.Vertical,
            Top   = "3cm"
        };
        rp.ElementList.Add(new Text { Value = "First line" });
        rp.ElementList.Add(new TextBox { Value = "Body paragraph that wraps." });
        rp.ElementList.Add(new Text { Value = "Final line" });

        section.Pane.ElementList.Add(rp);
    }

    // docs/articles/data-and-rendering.md

    internal static void Document_data()
    {
        var data = new DocumentData();
        data.Add("InvoiceNumber", "INV-00042");
        data.Add("CustomerName",  "Bob Lablow");
    }

    internal static void Placeholder()
    {
        var section = new Section();

        section.Pane.ElementList.Add(new Text { Value = "Invoice {InvoiceNumber}" });
        // renders as: "Invoice INV-00042"
    }

    internal static void Render_with_data()
    {
        var template = new Template(new Section());
        var data = new DocumentData();

        var pdf = new Renderer(template, data).GetPdfBinary(PageSize.A4);
    }

    internal static void Table_data()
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
    }

    internal static void Renderer_with_every_option()
    {
        var template = new Template(new Section());
        var data = new DocumentData();
        var properties = new DocumentProperties();

        var renderer = new Renderer(
            template,
            documentData: data,
            includeBackgroundObjects: true,
            documentProperties: properties,
            debug: false
        );

        byte[] pdf = renderer.GetPdfBinary(PageSize.A4);
    }

    internal static void Document_properties()
    {
        var template = new Template(new Section());
        var data = new DocumentData();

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
    }

    internal static void Document_security()
    {
        var template = new Template(new Section());
        var data = new DocumentData();
        var ownerPassword = "secret";

        var renderer = new Renderer(template, data)
        {
            Security = new DocumentSecurity
            {
                OwnerPassword = ownerPassword,
                PermitModifyDocument = false
            }
        };
    }

    internal static void Page_sizes()
    {
        var template = new Template(new Section());
        var renderer = new Renderer(template);

        renderer.GetPdfBinary(PageSize.A4);
        renderer.GetPdfBinary(PageSize.Letter);
        renderer.GetPdfBinary(PageSize.A5);
    }

    internal static void Custom_page_size()
    {
        var template = new Template(new Section());
        var renderer = new Renderer(template);

        renderer.GetPdfBinary(new PageFormat(customWidth: 100, customHeight: 150));
    }

    internal static void Plastic_card()
    {
        var template = new Template(new Section());
        var renderer = new Renderer(template);

        renderer.GetPdfBinary(PageFormat.PlasticCard);
    }

    internal static void End_to_end()
    {
        var section = new Section
        {
            Margin = new UnitRectangle { Left = "1cm", Top = "2cm", Right = "1cm", Bottom = "2cm" }
        };

        section.Header.Height = "2cm";
        section.Header.ElementList.Add(new Text { Value = "Invoice {InvoiceNumber}", Font = new Font { Size = 18 } });

        var table = new Table { Name = "Lines", Width = "100%" };
        table.AddColumn("{Item}",  "Item",  "60%");
        table.AddColumn("{Qty}",   "Qty",   "20%");
        table.AddColumn("{Price}", "Price", "20%");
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
    }

    // docs/articles/fonts.md

    internal static void Register_a_font()
    {
        ReporterFontResolver.Register("Verdana", false, false, File.ReadAllBytes("fonts/verdana.ttf"));
        ReporterFontResolver.Register("Verdana", true, false, File.ReadAllBytes("fonts/verdanab.ttf"));
    }
}
