# Plan: pdf-document-properties

Branch: `feature/pdf-document-properties` (from `master` at fa84914). Issue: Tharga/Reporter#33.

## Steps
- [x] 1. NuGet update — `chore(deps): nuget update` (290656c). Same-major updates: Pkcs 10.0.16 /
      11.0.1, SourceLink 11.0.101, test packages. PDFsharp stays 6.2.4 (held below 6.5, #27).
      182 tests pass on net10.0 and net11.0.
- [x] 2. Tests first: `Rendering_document_properties` (34 tests) — each property read back from the
      PDF, unset properties keep the defaults (PDF 1.7, SinglePage, UseNone, no /ViewerPreferences),
      enum count guards, invalid versions rejected, encryption raising the version.
- [x] 3. Types: `DocumentPageLayout` (PDF names), `DocumentPageMode` (reader names: None, Bookmarks,
      Thumbnails, FullScreen, Layers, Attachments), `DocumentViewerPreferences` + `DocumentReadingDirection`,
      new `init` properties on `DocumentProperties`; XML docs on all, the four old properties included.
- [x] 4. `Renderer.ApplyProperties` / `ApplyViewerPreferences` in `CreatePdfDocument`, each only when set;
      properties before `ApplySecurity` so encryption can raise the version.
- [~] 5. Full test suite on both targets (216 on net10.0 and net11.0, green); commit; push the branch
      for the user to check.
- [ ] 6. Close-out (after the user confirms): NuGet re-check, docs commit, close #33 via PR, archive
      this feature to the Plan directory, remove `plan/`.

## Notes
- CI is GitHub Actions (`build.yml`: push to master releases, PRs build prereleases), so the branch
  comes from `master`. `mission.md` does not say so; worth adding a `- **CI**: GitHub Actions` line.
- Tests run from `Tharga.Reporter.Tests/bin/Release/<tfm>/Tharga.Reporter.Tests.exe`: `global.json`
  opts into Microsoft.Testing.Platform and `dotnet test` only reads it from the current folder.
- `Version` is validated in its `init`: PDFsharp accepts 12–20, but 18 and 19 are not PDF versions,
  so only 12–17 and 20 pass (`ArgumentOutOfRangeException`).
- Probed in PDFsharp 6.2.4: version set *before* encryption is raised by it (1.4 → 1.6 for AES-128,
  → 2.0 for AES-256); set *after*, an AES-256 file got a `%PDF-1.4` header. RC4 keeps 1.4.
- `PdfDocument.ViewerPreferences` throws (NullReferenceException) on a document read back from a
  file, so the tests read `/ViewerPreferences` from the catalog. Writing is unaffected.

## Last session
2026-12-14: steps 2–4 implemented, 216 tests green on both targets, committed and pushed. Next: the
user checks the branch; then close-out (step 6). README + `docs/articles/data-and-rendering.md`
(`## DocumentProperties`) need the new properties; add a `- **CI**: GitHub Actions` line to mission.md.
