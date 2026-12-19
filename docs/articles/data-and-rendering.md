# Data and rendering

A template is just the layout. The actual values — invoice number, customer name, line items — come from a `DocumentData` instance passed to the `Renderer`. This page covers the data model, the `Renderer`, and the available page formats.

## DocumentData

Build a `DocumentData` and add key/value pairs:

```csharp
var data = new DocumentData();
data.Add("InvoiceNumber", "INV-00042");
data.Add("CustomerName",  "Bob Lablow");
```

Any text element whose `Value` contains `{Key}` tokens will have those tokens replaced at render time:

```csharp
section.Pane.ElementList.Add(new Text { Value = "Invoice {InvoiceNumber}" });
```

This draws `Invoice INV-00042`.

Pass the data to the `Renderer`:

```csharp
var pdf = new Renderer(template, data).GetPdfBinary(PageSize.A4);
```

If a placeholder references a key that is not in the data, `Text` and `TextBox` draw `[Data 'Key' is missing]` in its
place, so the gap is visible in the PDF; only an `Image` whose `Source` names a missing key gets an empty source. Use
`Text.HideValue` to suppress an entire element when a particular key is empty.

A `{` with no closing `}` after it is not a placeholder and is drawn as it is.

> **Changed in 3.1:** a `{` without a closing `}` used to make the render throw `ArgumentOutOfRangeException`.

## Built-in placeholders

The renderer fills these automatically — you don't need to add them to `DocumentData`:

| Token | Resolves to |
|---|---|
| `{PageNumber}` | Current page number |
| `{TotalPages}` | Total pages in the document |

So `"Page {PageNumber} of {TotalPages}"` produces `"Page 1 of 3"`. There is no placeholder for the section name.

## Table data

For `Table` elements, add a `DocumentDataTable` with the same name as the table's `Name`:

```csharp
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
```

Each `DocumentDataTableData` becomes a row. Its dictionary keys are what the `{Key}` placeholders in each column's
display format refer to — the first argument of `Table.AddColumn`, see [Elements](elements.md#table).

For visual grouping, use `DocumentDataTableGroup` between data rows — it renders as a styled separator with its `Content` as the label.

## Renderer

The `Renderer` takes a `Template` plus the optional knobs:

```csharp
var renderer = new Renderer(
    template,
    documentData: data,
    includeBackgroundObjects: true,
    documentProperties: properties,
    debug: false
);

byte[] pdf = renderer.GetPdfBinary(PageSize.A4);
```

- **`documentData`** — placeholder + table data. `null` for templates with no placeholders.
- **`includeBackgroundObjects`** — set `false` to omit elements marked `IsBackground = true`. Useful when the foreground is rendered onto pre-printed paper.
- **`documentProperties`** — fills the PDF metadata: `Author`, `Title`, `Subject`, `Creator`.
- **`debug`** — draws guides for element bounds, reference points, and the page grid. Off for production.
- **`Security`** — an init-only property that encrypts the PDF. See [Document security](#document-security).

A `Renderer` renders one document. Create a new one for each document; the `Template` can be shared.
Rendering never changes the template, so one template can serve many documents, also from several
threads at the same time.

> **Changed in 3.1:** rendering used to store pagination and measured table column widths on the
> template, so renders running at the same time mixed up each other's pages, and a table could keep
> the column widths of an earlier document.

## DocumentProperties

The PDF's metadata, and how a reader opens it. Pass it to the renderer as `documentProperties`:

```csharp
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
```

Every setting is optional; one left unset keeps the PDF default.

- **`Title`, `Author`, `Subject`, `Creator`, `Keywords`** — metadata shown in the reader's document properties and
  used by search.
- **`Language`** — the language of the text, as a tag such as `sv-SE` or `en`. Screen readers use it.
- **`PageLayout`** — how pages are arranged when the document opens: `SinglePage` (the default), `OneColumn`,
  `TwoColumnLeft`, `TwoColumnRight`, `TwoPageLeft` or `TwoPageRight` (odd pages on the right, as a book opens).
- **`PageMode`** — which side panel is open: `None` (the default), `Bookmarks`, `Thumbnails`, `Layers` or
  `Attachments`, or `FullScreen`.
- **`ViewerPreferences`** — `HideToolbar`, `HideMenuBar`, `HideWindowUI`, `FitWindow`, `CenterWindow`,
  `DisplayDocumentTitle` (the title bar shows `Title` instead of the file name) and `ReadingDirection`
  (`LeftToRight` or `RightToLeft`). These are requests to the reader: desktop readers such as Acrobat honour most
  of them, browsers and mobile readers often ignore them.
- **`Version`** — the PDF version as ten times the version number: `14` is PDF 1.4, `17` is PDF 1.7 (the default),
  `20` is PDF 2.0. Only 12 to 17 and 20 are accepted. Encryption set with `Security` raises a version that is too
  old for it: `Aes128` needs PDF 1.6 and `Aes256` needs PDF 2.0.

`Title`, `Author`, `Subject` and `Creator` can be changed after the object is created; the other settings are
set when it is created.

> **New in 3.3:** `Keywords`, `Language`, `PageLayout`, `PageMode`, `ViewerPreferences` and `Version`. Before,
> only the four metadata fields could be set.

## Document security

A PDF is not encrypted unless you set `Security` on the renderer:

```csharp
var renderer = new Renderer(template, data)
{
    Security = new DocumentSecurity
    {
        OwnerPassword = ownerPassword,
        PermitModifyDocument = false
    }
};
```

- **`OwnerPassword`** gives full access, including changing the permissions.
- **`UserPassword`** is needed to open the document at all. Leave it empty to let anyone open and read it.
- **`Permit…`** — `PermitPrint`, `PermitFullQualityPrint`, `PermitExtractContent`, `PermitModifyDocument`,
  `PermitAnnotations`, `PermitFormsFill` and `PermitAssembleDocument`. All are allowed unless you turn them off.
  They are honoured by the PDF reader, so they only restrict anything while the owner password stays secret.
- **`Encryption`** — `Aes128` (the default, read by practically every reader), `Aes256` (stronger, PDF 2.0), or
  `Rc4With128Bits` (weak; only for readers that cannot open AES).

At least one of the two passwords is required.

> **Changed in 3.1:** every PDF used to be encrypted with RC4, fixed permissions and an owner password
> that was published in the source code. See [Upgrading to 3.1](upgrading-to-3.1.md).

## PageFormat

`PageFormat` accepts the PdfSharp `PageSize` enum directly (implicit conversion):

```csharp
renderer.GetPdfBinary(PageSize.A4);
renderer.GetPdfBinary(PageSize.Letter);
renderer.GetPdfBinary(PageSize.A5);
```

For a custom size, pass millimetres:

```csharp
renderer.GetPdfBinary(new PageFormat(customWidth: 100, customHeight: 150));
```

There's also a built-in `PlasticCard` (85x54mm):

```csharp
renderer.GetPdfBinary(PageFormat.PlasticCard);
```

## End-to-end example

A two-page invoice with a header, body table, footer page numbers, and metadata:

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
```
