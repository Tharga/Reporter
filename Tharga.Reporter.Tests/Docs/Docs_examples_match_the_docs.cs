using AwesomeAssertions;
using Xunit;

namespace Tharga.Reporter.Tests.Docs;

public class Docs_examples_match_the_docs
{
    private static readonly string[] Pages =
    [
        "docs/index.md",
        "docs/articles/getting-started.md",
        "docs/articles/templates.md",
        "docs/articles/elements.md",
        "docs/articles/data-and-rendering.md"
    ];

    [Fact]
    public void Every_code_example_in_the_docs_is_compiled_by_the_examples_test()
    {
        //Arrange
        var root = RepositoryRoot();
        var examples = File.ReadAllText(Path.Combine(root, "Tharga.Reporter.Tests", "Docs", "Docs_examples.cs"));
        var pages = Pages.ToDictionary(x => x, x => File.ReadAllText(Path.Combine(root, x)));

        //Act
        var missing = Missing(examples, pages, out var checkedBlocks);

        //Assert
        checkedBlocks.Should().BeGreaterThan(20, "the scan has to find the examples to check anything");
        missing.Should().BeEmpty("every C# example in the docs has to be copied into Docs_examples, so it is compiled and run");
    }

    [Fact]
    public void A_changed_example_is_reported()
    {
        //Arrange
        var examples = "public void A()\n{\n    var x = new Text { Top = \"3cm\" };\n    Use(x);\n}";
        var pages = new Dictionary<string, string>
        {
            { "same.md", "Text\n```csharp\nvar x = new Text { Top = \"3cm\" };\nUse(x);\n```" },
            { "changed.md", "Text\n```csharp\nvar x = new Text { Top = \"4cm\" };\n```" },
            { "partial.md", "```csharp\nvar x = new Text { Top = \"3cm\" };\nUse(x)\n```" }
        };

        //Act
        var missing = Missing(examples, pages, out var checkedBlocks);

        //Assert
        checkedBlocks.Should().Be(3);
        missing.Should().HaveCount(2);
        missing.Should().Contain(x => x.StartsWith("changed.md")).And.Contain(x => x.StartsWith("partial.md"));
    }

    [Fact]
    public void The_normalisation_ignores_layout_using_directives_and_comment_lines()
    {
        //Act
        var result = Normalize("using PdfSharp;   // PageSize\r\n\r\n    var a = 1;  \n// note\nusing var b = Create();\n");

        //Assert
        result.Should().Be("var a = 1;\nusing var b = Create();");
    }

    private static string[] Missing(string examplesSource, IReadOnlyDictionary<string, string> pages, out int checkedBlocks)
    {
        var examples = "\n" + Normalize(examplesSource) + "\n";
        var blocks = pages.SelectMany(page => CodeBlocks(page.Value).Select(block => (Page: page.Key, Block: Normalize(block)))).Where(x => x.Block.Length > 0).ToArray();
        checkedBlocks = blocks.Length;
        return blocks.Where(x => !examples.Contains("\n" + x.Block + "\n")).Select(x => $"{x.Page}:\n{x.Block}").ToArray();
    }

    private static IEnumerable<string> CodeBlocks(string markdown)
    {
        var lines = markdown.Replace("\r\n", "\n").Split('\n');
        List<string> block = null;
        foreach (var line in lines)
        {
            if (block == null && line.TrimEnd() == "```csharp")
            {
                block = new List<string>();
            }
            else if (block != null && line.TrimEnd() == "```")
            {
                yield return string.Join("\n", block);
                block = null;
            }
            else
            {
                block?.Add(line);
            }
        }
    }

    private static string Normalize(string code)
    {
        var lines = code.Replace("\r\n", "\n").Split('\n')
            .Select(x => x.Trim())
            .Select(x => x.StartsWith("using ") && x.Contains("//") ? x[..x.IndexOf("//", StringComparison.Ordinal)].Trim() : x)
            .Where(x => x.Length > 0)
            .Where(x => !x.StartsWith("//"))
            .Where(x => !(x.StartsWith("using ") && !x.StartsWith("using var ") && x.EndsWith(";") && !x.Contains('(')));
        return string.Join("\n", lines);
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Tharga.Reporter.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
