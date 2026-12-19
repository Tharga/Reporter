# Tharga Reporter

[![GitHub repo Issues](https://img.shields.io/github/issues/Tharga/Reporter?style=flat&logo=github&logoColor=red&label=Issues)](https://github.com/Tharga/Reporter/issues?q=is%3Aopen)
[![NuGet](https://img.shields.io/nuget/v/Tharga.Reporter)](https://www.nuget.org/packages/Tharga.Reporter)
![Nuget](https://img.shields.io/nuget/dt/Tharga.Reporter)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

**Docs:** [reporter.tharga.net](https://reporter.tharga.net) — guides and API reference.

A .NET library for building and rendering PDF documents from declarative templates. Define a `Template` of `Section`s with text, images, barcodes, lines, rectangles, and tables, feed it data, and render to a PDF byte array.

Targets .NET 10 and .NET 11 (`net10.0` and `net11.0`). Runs on Windows, Linux and macOS — rendering uses no platform graphics library.

Upgrading from 2.x? See [Upgrading to 3.0](https://reporter.tharga.net/articles/upgrading-to-3.html). Upgrading from 3.0? See [Upgrading to 3.1](https://reporter.tharga.net/articles/upgrading-to-3.1.html): PDFs are no longer encrypted by default, and colours, font classes and line thickness are now drawn. Upgrading from 3.3? See [Upgrading to 3.4](https://reporter.tharga.net/articles/upgrading-to-3.4.html): trailing spaces in text values are now drawn, and PDFsharp is held below its AGPL release 6.5.
