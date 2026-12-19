# Getting started

## Install

For a .NET 10 or .NET 11 application:

```
dotnet add package Tharga.Reporter
```

Tharga.Reporter targets `net10.0` and `net11.0`. At runtime it uses `PDFsharp` and `ZXing.Net`, both of which are
fully managed, so the same code renders on Windows, Linux and macOS. See [Fonts](fonts.md) if your
templates name a specific font family.

## Namespaces

The core types span three namespaces — import them all at the top of the file that builds your document:

```csharp
using Tharga.Reporter;            // Renderer, PageFormat
using Tharga.Reporter.Entity;     // Template, Section, DocumentData, DocumentProperties
using Tharga.Reporter.Entity.Element;  // Text, TextBox, Image, BarCode, Line, Rectangle, Table
```

- `Tharga.Reporter` — `Renderer` and `PageFormat`, the rendering entry points.
- `Tharga.Reporter.Entity` — the document model: `Template`, `Section`, units, document data, font.
- `Tharga.Reporter.Entity.Element` — the visual elements you stack inside a section's pane, header, or footer.

## Minimal example

The shortest useful program is: build a `Section`, add an element, wrap it in a `Template`, hand it to `Renderer.GetPdfBinary`:

```csharp
using PdfSharp;
using Tharga.Reporter;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;

var section = new Section();
section.Pane.ElementList.Add(new Text { Value = "Hello, world!" });

var template = new Template(section);
var renderer = new Renderer(template);
var pdfBytes = renderer.GetPdfBinary(PageSize.A4);

File.WriteAllBytes("hello.pdf", pdfBytes);
```

`GetPdfBinary` returns the PDF as a `byte[]`, so you can stream it to a HTTP response, save it to disk, or hand it to a print pipeline.

## Adding margins, a header, and a footer

`Section` exposes a `Margin`, a `Header`, a `Pane`, and a `Footer`. Each of the three areas has an `ElementList`:

```csharp
using PdfSharp;
using Tharga.Reporter;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;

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
```

Units accept `cm`, `mm`, `in`, `pt` (points, also used when no unit is given) and `%` (relative to the parent area). See [Units](templates.md#units). The `{PageNumber}` and `{TotalPages}` tokens are built-in placeholders filled by the renderer. A font size is a number of points, set on the element's `Font`.

## Next steps

- [Templates](templates.md) — how `Template`, `Section`, `Header`, `Pane`, and `Footer` fit together; multi-section documents.
- [Elements](elements.md) — the catalog of element types and their key properties.
- [Data and rendering](data-and-rendering.md) — `DocumentData` for placeholder substitution and table data, plus the full `Renderer` and `PageFormat` surface.
