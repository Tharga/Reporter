# Upgrading to 3.4

Version 3.4 fixes several bugs, accepts `pt` as a unit and pins PDFsharp below its AGPL release. Nothing was removed and
no code has to change to compile against it. Two of the changes alter output, so check the items below that apply to
your templates.

## Trailing spaces in a text value are drawn

Up to 3.3 every trailing space was removed from the value of a `Text` or `TextBox`, and from a table cell, before it was
drawn. A line that mixes styles has to be drawn as several `Text` elements side by side, and without the spaces between
them the PDF text read as one word when it was copied, searched or extracted: `"Choose "` followed by `"wisely"` read as
`Choosewisely`.

From 3.4 the spaces written in the value are kept. Spaces left at the end only because a placeholder resolved to
nothing are still removed, so `"{First} {Last}"` with an empty `Last` still draws `John` without a trailing space.

Check templates that end a value with spaces on purpose or by accident. A right-aligned value that ends with a space is
now drawn one space further to the left.

## Document data keys that are not XML names can be saved

`DocumentData.ToXml()` used each key as an XML element name, so a key such as `Customer name` or `R&D` made it throw
`XmlException`. Such a key is now written as `<Item Key="Customer name">…</Item>`; every other key is written exactly as
before. `DocumentData.Load` reads both forms, skips comments, and no longer reads a data key named `Table` as a table.

An older version reads such an entry as a key named `Item`, so read XML with such keys with 3.4 or later. XML without
such keys is unchanged.

## HideValue works without document data

A `Text` or `TextBox` with `HideValue` set threw `NullReferenceException` when the renderer had no document data, for
example when previewing a layout. It is now hidden, the same as when the key is empty.

## `pt` is accepted as a unit

`"12pt"` is a size in points, the same as `"12"` and `"12px"`. Before, it threw `InvalidOperationException` although the
documentation listed it. See [Units](templates.md#units).

## PDFsharp is held below 6.5

PDFsharp 6.5.0 changed its licence from MIT to AGPL-3.0-only and throws `PdfSharpLicenseException` on every new
document unless a licence is loaded. Tharga.Reporter now declares `PDFsharp` as `[6.2.4, 6.5.0)`, so a project that
references PDFsharp 6.5 or later itself gets a restore warning (`NU1608`) instead of a failure at run time. Keep
PDFsharp below 6.5 in your own project too.

## Documentation

The examples in the documentation used properties, units and placeholders that do not exist (`FontSize`,
`DataTableName`, `TableColumn`, `{Page}`, `{Section}`). They are rewritten against the current API, and every example is
now compiled and run as a test of this repository.
