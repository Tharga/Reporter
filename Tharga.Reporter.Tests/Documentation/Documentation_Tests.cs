using System.Text.RegularExpressions;
using AwesomeAssertions;
using PdfSharp;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Tharga.Reporter.Tests.Rendering;
using Xunit;

namespace Tharga.Reporter.Tests.Documentation;

/// <summary>
/// Keeps the documentation true to the library (#50).
/// </summary>
public class Documentation_Tests
{
    // Not examples of this library's API: a list of namespaces, and a font resolver that the reader writes.
    private static readonly string[] _notCompiled = ["using Tharga.Reporter;            // Renderer, PageFormat", "PdfSharp.Fonts.GlobalFontSettings.FontResolver = new MyFontResolver();"];

    public static TheoryData<string> Pages => new("index.md", "articles/getting-started.md", "articles/templates.md", "articles/elements.md", "articles/data-and-rendering.md", "articles/fonts.md");

    [Theory]
    [MemberData(nameof(Pages))]
    public void Every_example_is_compiled(string page)
    {
        //Arrange
        var root = FindRepositoryRoot();
        var compiled = Normalize(File.ReadAllText(Path.Combine(root, "Tharga.Reporter.Tests", "Documentation", "Examples.cs")));
        var examples = Regex.Matches(File.ReadAllText(Path.Combine(root, "docs", page)), "```csharp\r?\n(.*?)```", RegexOptions.Singleline).Select(x => x.Groups[1].Value).ToArray();

        //Act
        var missing = examples.Where(x => !_notCompiled.Any(x.StartsWith) && !compiled.Contains(Normalize(x))).ToArray();

        //Assert
        examples.Should().NotBeEmpty();
        missing.Should().BeEmpty("every example in {0} should also be in Examples.cs, where it is compiled", page);
    }

    [Fact]
    public void Built_in_placeholders_and_a_missing_key_are_drawn_as_documented()
    {
        //Arrange
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Page {PageNumber} of {TotalPages}" });
        section.Pane.ElementList.Add(new Text { Value = "{Key}", Top = "1cm" });
        section.Pane.ElementList.Add(new TextBox { Value = "{Key}", Top = "2cm" });
        var table = new Table { Name = "Lines", Width = "100%", Top = "3cm" };
        table.AddColumn("{Key}", "Header", "100%");
        section.Pane.ElementList.Add(table);
        var lines = new DocumentDataTable("Lines");
        lines.AddRow(new Dictionary<string, string>());
        var data = new DocumentData();
        data.Add(lines);
        var graphics = new RecordingGraphicsFactory();

        //Act
        new Renderer(graphics, new Template(section), data).GetPdfBinary(PageSize.A4);

        //Assert
        graphics.Strings.Select(x => x.Text).Should().Equal("Page 1 of 1", "[Data 'Key' is missing]", "[Data 'Key' is missing]", "Header", "[Data row 'Key' is missing]");
    }

    [Theory]
    [InlineData("72pt")]
    [InlineData("72px")]
    [InlineData("72")]
    [InlineData("1in")]
    [InlineData("1inch")]
    [InlineData("2.54cm")]
    [InlineData("2,54cm")]
    [InlineData("25.4mm")]
    [InlineData("10%")]
    public void Every_documented_unit_is_accepted(string value)
    {
        //Arrange
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "A", Left = value });
        var graphics = new RecordingGraphicsFactory();

        //Act
        new Renderer(graphics, new Template(section)).GetPdfBinary(new PageFormat(254, 254));

        //Assert
        graphics.Strings.Single().Location.X.Should().BeApproximately(72, 0.1);
    }

    // Indentation, blank lines and the using directives at the top of an example do not matter.
    private static string Normalize(string code)
    {
        return string.Join('\n', code.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0 && !Regex.IsMatch(x, @"^using [\w.]+;")));
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "docs", "index.md"))) directory = directory.Parent;
        return directory?.FullName ?? throw new DirectoryNotFoundException($"There is no docs folder above {AppContext.BaseDirectory}.");
    }
}
