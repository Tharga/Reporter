# Feature: pdf-document-properties

## Goal
`DocumentProperties` can set every document-level setting PDFsharp supports, not only Author,
Subject, Title and Creator.

## Source
GitHub issue Tharga/Reporter#33 — "Only four PDF document properties can be set" (filed 2026-10-25
from a removed `//TODO: Add other properties as well` in `Renderer`).

## Scope
Additive properties on `DocumentProperties`, applied in `Renderer.CreatePdfDocument` only when set:

| Property | Type | PDFsharp 6.2.4 target |
|---|---|---|
| `Keywords` | `string` | `PdfDocument.Info.Keywords` |
| `Language` | `string` (e.g. `sv-SE`) | `PdfDocument.Language` |
| `PageLayout` | `DocumentPageLayout?` (own enum) | `PdfDocument.PageLayout` (`PdfPageLayout`) |
| `PageMode` | `DocumentPageMode?` (own enum) | `PdfDocument.PageMode` (`PdfPageMode`) |
| `ViewerPreferences` | `DocumentViewerPreferences` (own class) | `PdfDocument.ViewerPreferences` (hide toolbar / menu bar / window UI, fit window, center window, display title, reading direction) |
| `Version` | `int?` (14 = PDF 1.4, 17 = 1.7, 20 = 2.0) | `PdfDocument.Version` |

- **Own types, not PDFsharp's**, as `DocumentSecurity` already does with `DocumentEncryption`: the
  public API does not expose PDFsharp, which keeps a later move away from it (#27) possible.
- New properties use `init`; the four existing ones keep `set`, since changing them would break
  callers.
- `Version` is applied before `Security`, so the encryption a caller asks for can still raise it.

## Acceptance criteria
- [ ] Each new property, when set, is in the produced PDF (read back with `PdfReader`).
- [ ] Unset properties leave the PDF as today (PDFsharp defaults).
- [ ] Every enum value maps to the matching PDFsharp value (guard test).
- [ ] Existing callers compile unchanged.
- [ ] Full test suite passes on net10.0 and net11.0.
- [ ] Docs updated (README + docs/ where document properties are described).

## Done condition
All acceptance criteria met, branch pushed, user has confirmed, PR opened after close-out. Issue #33
closed through the PR. Purely additive: can ship as a minor version.
