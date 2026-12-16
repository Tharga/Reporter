using AwesomeAssertions;
using PdfSharp;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Tharga.Reporter.Entity.Element.Base;
using Tharga.Reporter.Extensions;
using Xunit;

namespace Tharga.Reporter.Tests.Rendering;

/// <summary>
/// Text is drawn as given, so pieces of a line drawn by separate elements read apart when the PDF is copied or searched (#53).
/// The spaces are not visible, so they must not move anything. Bar codes, image sources and table cells are still trimmed.
/// </summary>
public class When_parsing_a_string_that_ends_with_whitespace
{
    [Fact]
    public void The_whitespace_is_kept()
    {
        "A ".ParseValue(null, null).Should().Be("A ");
    }

    [Fact]
    public void A_text_is_drawn_with_its_trailing_spaces()
    {
        //Act
        var strings = Render(new Text { Value = "Choose " }, new TextBox { Value = "{Verb} ", Top = "2cm" });

        //Assert
        strings.Select(x => x.Text).Should().Equal("Choose ", "Open ");
    }

    [Fact]
    public void Trailing_spaces_do_not_move_right_aligned_text()
    {
        //Act
        var strings = Render(
            new Text { Value = "Total", TextAlignment = TextBase.Alignment.Right },
            new Text { Value = "Total  ", TextAlignment = TextBase.Alignment.Right, Top = "1cm" });

        //Assert
        strings[1].Text.Should().Be("Total  ");
        strings[1].Location.X.Should().BeApproximately(strings[0].Location.X, 0.001);
    }

    [Fact]
    public void Trailing_spaces_do_not_make_a_text_box_wrap()
    {
        //Arrange
        var width = Measure("One two");

        //Act
        var strings = Render(new TextBox { Value = "One two" + new string(' ', 20), Width = new UnitValue(width + 1, UnitValue.EUnit.Point) });

        //Assert
        strings.Should().ContainSingle().Which.Text.Should().StartWith("One two ");
    }

    [Fact]
    public void Trailing_spaces_do_not_add_an_empty_line_to_a_text_box_that_wraps()
    {
        //Arrange
        var width = Measure("One two");

        //Act
        var strings = Render(new TextBox { Value = "One two three" + new string(' ', 40), Width = new UnitValue(width + 1, UnitValue.EUnit.Point) });

        //Assert
        strings.Select(x => x.Text.TrimEnd()).Should().Equal("One", "two", "three");
    }

    [Fact]
    public void A_bar_code_does_not_encode_trailing_spaces()
    {
        //Act
        var bars = RenderCalls(new BarCode { Code = "123  ", Width = "5cm", Height = "1cm" }).Rectangles.Count();

        //Assert
        bars.Should().Be(RenderCalls(new BarCode { Code = "123", Width = "5cm", Height = "1cm" }).Rectangles.Count());
    }

    [Fact]
    public void A_table_cell_is_trimmed_so_padded_data_lines_up_and_can_be_hidden()
    {
        //Arrange
        var table = new Table { Name = "Lines", Width = "100%" };
        table.AddColumn("{Amount}", "Amount", "50%", alignment: Table.Alignment.Right);
        table.AddColumn("{Discount}", "Discount", "50%", hideValue: "0");
        var lines = new DocumentDataTable("Lines");
        lines.AddRow(new Dictionary<string, string> { { "Amount", "100" }, { "Discount", "0   " } });
        lines.AddRow(new Dictionary<string, string> { { "Amount", "100     " }, { "Discount", "0" } });

        //Act
        var strings = Render(lines, table);

        //Assert
        var amounts = strings.Where(x => x.Text == "100").ToArray();
        amounts.Should().HaveCount(2);
        amounts[1].Location.X.Should().BeApproximately(amounts[0].Location.X, 0.001);
        strings.Should().NotContain(x => x.Text.StartsWith("Discount"));
    }

    [Fact]
    public void An_image_source_is_trimmed()
    {
        //Act
        var strings = Render(new Image { Source = "no-such-file.png  ", Width = "5cm", Height = "1cm" });

        //Assert
        strings.Should().ContainSingle().Which.Text.Should().Be("Image 'no-such-file.png' is missing.");
    }

    private static double Measure(string text)
    {
        // The width of the text is how far right alignment moves it from the right edge.
        var strings = Render(new Text { Value = text, TextAlignment = TextBase.Alignment.Right, Width = "400" });
        return 400 - strings.Single().Location.X;
    }

    private static DrawnString[] Render(params Element[] elements) => Render(null, elements);

    private static DrawnString[] Render(DocumentDataTable table, params Element[] elements) => RenderCalls(table, elements).Strings.ToArray();

    private static RecordingGraphicsFactory RenderCalls(params Element[] elements) => RenderCalls(null, elements);

    private static RecordingGraphicsFactory RenderCalls(DocumentDataTable table, params Element[] elements)
    {
        var section = new Section();
        foreach (var element in elements) section.Pane.ElementList.Add(element);

        var data = new DocumentData();
        data.Add("Verb", "Open");
        if (table != null) data.Add(table);

        var graphics = new RecordingGraphicsFactory();
        new Renderer(graphics, new Template(section), data).GetPdfBinary(PageSize.A4);
        return graphics;
    }
}
